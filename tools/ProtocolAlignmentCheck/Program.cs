using System.Text.RegularExpressions;
using C = ClientPackets;
using S = ServerPackets;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: ProtocolAlignmentCheck <Crystal Shared/Enums.cs>");
    return 2;
}

var crystalEnumsPath = Path.GetFullPath(args[0]);
if (!File.Exists(crystalEnumsPath))
{
    Console.Error.WriteLine($"Crystal enum source was not found: {crystalEnumsPath}");
    return 2;
}

var source = File.ReadAllText(crystalEnumsPath);
var failures = new List<string>();

var spellAliases = new Dictionary<string, string>(StringComparer.Ordinal)
{
    ["HornedCommanderRockFall"] = nameof(Spell.Mon409BRockFall),
    ["HornedCommanderRockSpike"] = nameof(Spell.Mon409BRockSpike)
};

var crystalSpells = ParseEnum(source, "Spell");
foreach (var (crystalName, wireValue) in crystalSpells)
{
    if (wireValue is < byte.MinValue or > byte.MaxValue)
    {
        failures.Add($"Crystal Spell.{crystalName} has non-byte value {wireValue}.");
        continue;
    }

    var expectedVorticeName = spellAliases.GetValueOrDefault(crystalName, crystalName);
    try
    {
        var vorticeSpell = CrystalSkillProtocol.FromWireSpell((byte)wireValue);
        if (!string.Equals(vorticeSpell.ToString(), expectedVorticeName, StringComparison.Ordinal))
            failures.Add($"Spell wire {wireValue}: expected {expectedVorticeName}, got {vorticeSpell}.");

        if ((ushort)vorticeSpell != wireValue)
            failures.Add($"Spell {vorticeSpell}: Vortice enum value {(ushort)vorticeSpell} does not match Crystal {wireValue}.");

        var roundTrip = CrystalSkillProtocol.ToWireSpell(vorticeSpell);
        if (roundTrip != wireValue)
            failures.Add($"Spell {vorticeSpell}: round trip returned {roundTrip}, expected {wireValue}.");
    }
    catch (Exception ex)
    {
        failures.Add($"Spell wire {wireValue} ({crystalName}) failed: {ex.Message}");
    }
}

var crystalEffects = ParseEnum(source, "SpellEffect");
foreach (var (crystalName, wireValue) in crystalEffects)
{
    if (wireValue is < byte.MinValue or > byte.MaxValue)
    {
        failures.Add($"Crystal SpellEffect.{crystalName} has non-byte value {wireValue}.");
        continue;
    }

    try
    {
        var vorticeEffect = CrystalSkillProtocol.FromWireSpellEffect((byte)wireValue);
        if (!string.Equals(vorticeEffect.ToString(), crystalName, StringComparison.Ordinal))
            failures.Add($"SpellEffect wire {wireValue}: expected {crystalName}, got {vorticeEffect}.");

        if ((byte)vorticeEffect != wireValue)
            failures.Add($"SpellEffect {vorticeEffect}: Vortice enum value {(byte)vorticeEffect} does not match Crystal {wireValue}.");

        var roundTrip = CrystalSkillProtocol.ToWireSpellEffect(vorticeEffect);
        if (roundTrip != wireValue)
            failures.Add($"SpellEffect {vorticeEffect}: round trip returned {roundTrip}, expected {wireValue}.");
    }
    catch (Exception ex)
    {
        failures.Add($"SpellEffect wire {wireValue} ({crystalName}) failed: {ex.Message}");
    }
}

VerifyMagicPacketBytes(failures);
VerifyPoisonCloudPacketBytes(failures);
var crystalMonsters = ParseEnum(source, "Monster");
VerifyMonsterImageMappings(crystalMonsters, failures);
VerifyWizardSoundIds(failures);
VerifyUnsupportedValuesAreRejected(failures);
VerifyNoRawSkillSerialization(Environment.CurrentDirectory, failures);

if (failures.Count != 0)
{
    Console.Error.WriteLine($"Protocol alignment FAILED with {failures.Count} issue(s):");
    foreach (var failure in failures)
        Console.Error.WriteLine($"- {failure}");
    return 1;
}

Console.WriteLine($"Protocol alignment passed: {crystalSpells.Count} spells, {crystalEffects.Count} spell effects, {crystalMonsters.Count} Crystal monster images, wizard sound IDs, packet round trip, unsupported-value guards, serialization-source audit.");
return 0;

static Dictionary<string, int> ParseEnum(string source, string enumName)
{
    var match = Regex.Match(
        source,
        $@"public\s+enum\s+{Regex.Escape(enumName)}\s*:\s*\w+\s*\{{(?<body>.*?)\r?\n\}}",
        RegexOptions.Singleline);

    if (!match.Success)
        throw new InvalidDataException($"Could not find enum {enumName} in Crystal source.");

    var result = new Dictionary<string, int>(StringComparer.Ordinal);
    var nextValue = 0;
    foreach (var rawLine in match.Groups["body"].Value.Split('\n'))
    {
        var line = Regex.Replace(rawLine, @"//.*$", string.Empty).Trim();
        if (line.Length == 0)
            continue;

        line = line.TrimEnd(',').Trim();
        var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
        var name = parts[0];
        if (!Regex.IsMatch(name, @"^[A-Za-z_][A-Za-z0-9_]*$"))
            continue;

        if (parts.Length == 2)
            nextValue = int.Parse(parts[1]);

        result.Add(name, nextValue);
        nextValue++;
    }

    return result;
}

static void VerifyMagicPacketBytes(List<string> failures)
{
    var packet = new C.Magic
    {
        ObjectID = 0x01020304,
        Spell = Spell.FireBall,
        Direction = MirDirection.Up,
        TargetID = 0x05060708,
        Location = new System.Drawing.Point(123, 456),
        SpellTargetLock = true
    };

    var bytes = packet.GetPacketBytes().ToArray();
    const int spellOffset = 4 + sizeof(uint);
    if (bytes[spellOffset] != 31)
        failures.Add($"C.Magic FireBall wrote wire byte {bytes[spellOffset]}, expected 31.");

    Packet.IsServer = true;
    var parsed = Packet.ReceivePacket(bytes, out var extra) as C.Magic;
    if (parsed is null || parsed.Spell != Spell.FireBall || extra.Length != 0)
        failures.Add("C.Magic FireBall packet did not round trip through Packet.ReceivePacket.");
}

static void VerifyPoisonCloudPacketBytes(List<string> failures)
{
    var packet = new S.ObjectSpell
    {
        ObjectID = 0x01020304,
        Location = new System.Drawing.Point(12, 34),
        Spell = Spell.PoisonCloud,
        Direction = MirDirection.Down
    };

    var bytes = packet.GetPacketBytes().ToArray();
    Packet.IsServer = false;
    var parsed = Packet.ReceivePacket(bytes, out var extra) as S.ObjectSpell;
    if (parsed is null || parsed.Spell != Spell.PoisonCloud || extra.Length != 0)
        failures.Add("S.ObjectSpell PoisonCloud packet did not round trip through Packet.ReceivePacket.");
}

static void VerifyMonsterImageMappings(Dictionary<string, int> crystalMonsters, List<string> failures)
{
    var aliases = new Dictionary<string, Monster>(StringComparer.Ordinal)
    {
        ["Pig"] = Monster.CrystalPig,
        ["Catapult1"] = Monster.CrystalCatapult1,
        ["Catapult2"] = Monster.CrystalCatapult2,
        ["OldSpittingSpider"] = Monster.CrystalOldSpittingSpider,
        ["SiegeRepairman"] = Monster.CrystalSiegeRepairman,
        ["WingedBullLord"] = Monster.CrystalWingedBullLord,
        ["LionRiderMale"] = Monster.CrystalLionRiderMale,
        ["LionRiderFemale"] = Monster.CrystalLionRiderFemale,
        ["Tornado"] = Monster.CrystalTornado,
        ["SpiderBarbarian"] = Monster.Mon271N,
        ["Blank2"] = Monster.Blank3,
        ["CaveStatue"] = Monster.Mon380P,
        ["HornedCommander"] = Monster.Mon409B,
        ["FrozenAxeman"] = Monster.Mon443N,
        ["RedFaeFlower"] = Monster.Mon472N,
        ["WarriorScroll"] = Monster.CallScroll,
        ["TaoistScroll"] = Monster.PoisonScroll,
        ["WizardScroll"] = Monster.FireballScroll,
        ["AssassinScroll"] = Monster.LightningScroll,
        ["ArcaneTotem"] = Monster.CrystalArcaneTotem
    };

    var checkedCount = 0;
    foreach (var (name, wireValue) in crystalMonsters)
    {
        if (wireValue is < ushort.MinValue or > ushort.MaxValue)
            continue;

        var hasExpectedSemantic = aliases.TryGetValue(name, out var semantic) ||
                                  Enum.TryParse(name, out semantic);

        // Crystal's intelligent-pet names are localized in Vortice, but retain
        // exactly the same 10000+ enum values and therefore round-trip safely.
        if (!hasExpectedSemantic && wireValue is >= 10000 and <= 10014)
            semantic = (Monster)wireValue;
        else if (!hasExpectedSemantic)
        {
            failures.Add($"Crystal monster {name} ({wireValue}) has no Vortice semantic mapping.");
            continue;
        }

        checkedCount++;
        var wire = (ushort)wireValue;
        if (CrystalMonsterProtocol.FromWireImage(wire) != semantic)
            failures.Add($"Crystal monster wire image {wire} did not map to Vortice {semantic}.");

        if (CrystalMonsterProtocol.ToWireImage(semantic) != wire)
            failures.Add($"Vortice monster {semantic} did not map back to Crystal wire image {wire}.");

        var decoded = CrystalMonsterProtocol.FromWireImage(wire);
        if (CrystalMonsterProtocol.ToWireImage(decoded) != wire)
            failures.Add($"Crystal monster wire image {wire} failed identity round trip through {decoded}.");
    }

    if (checkedCount == 0)
        failures.Add("No shared Crystal/Vortice monster names were checked.");
}

static void VerifyWizardSoundIds(List<string> failures)
{
    var expected = new Dictionary<Spell, int>
    {
        [Spell.ThunderBolt] = 20360,
        [Spell.Teleport] = 20370,
        [Spell.FireBang] = 20380,
        [Spell.FireWall] = 20390,
        [Spell.Lightning] = 20400,
        [Spell.FrostCrunch] = 20410,
        [Spell.ThunderStorm] = 20420,
        [Spell.MagicShield] = 20430,
        [Spell.TurnUndead] = 20440,
        [Spell.Vampirism] = 20450,
        [Spell.IceStorm] = 20460,
        [Spell.FlameDisruptor] = 20470,
        [Spell.Mirroring] = 20480,
        [Spell.FlameField] = 20490,
        [Spell.Blizzard] = 20500,
        [Spell.MagicBooster] = 20510
    };

    foreach (var (spell, soundId) in expected)
    {
        var actual = 20000 + (ushort)spell * 10;
        if (actual != soundId)
            failures.Add($"Wizard sound base for {spell} is {actual}, expected Crystal sound ID {soundId}.");
    }
}

static void VerifyUnsupportedValuesAreRejected(List<string> failures)
{
    try
    {
        CrystalSkillProtocol.ToWireSpell(Spell.GreatFireBallRare);
        failures.Add("Unsupported Vortice-only Spell.GreatFireBallRare was written to the Crystal protocol.");
    }
    catch (InvalidDataException)
    {
    }

    try
    {
        CrystalSkillProtocol.ToWireSpellEffect(SpellEffect.HealingRare);
        failures.Add("Unsupported Vortice-only SpellEffect.HealingRare was written to the Crystal protocol.");
    }
    catch (InvalidDataException)
    {
    }
}

static void VerifyNoRawSkillSerialization(string repositoryRoot, List<string> failures)
{
    var sharedRoot = Path.Combine(repositoryRoot, "Shared");
    if (!Directory.Exists(sharedRoot))
    {
        failures.Add($"Shared source directory was not found for serialization audit: {sharedRoot}");
        return;
    }

    var forbiddenPatterns = new[]
    {
        new Regex(@"\(Spell\)\s*reader\.Read(?:Byte|UInt16)\(\)"),
        new Regex(@"writer\.Write\(\s*\((?:byte|ushort)\)\s*Spell\s*\)"),
        new Regex(@"\(SpellEffect\)\s*reader\.ReadByte\(\)"),
        new Regex(@"writer\.Write\(\s*\(byte\)\s*Effect\s*\)")
    };

    foreach (var file in Directory.EnumerateFiles(sharedRoot, "*.cs", SearchOption.AllDirectories))
    {
        if (file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
            file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase) ||
            file.EndsWith("CrystalSkillProtocol.cs", StringComparison.OrdinalIgnoreCase))
            continue;

        var text = File.ReadAllText(file);
        foreach (var pattern in forbiddenPatterns)
        {
            if (pattern.IsMatch(text))
                failures.Add($"Raw skill serialization remains in {Path.GetRelativePath(repositoryRoot, file)}: {pattern}");
        }
    }
}
