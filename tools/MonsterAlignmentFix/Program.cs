using Server.MirDatabase;
using Server.MirEnvir;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: MonsterAlignmentFix <server-runtime-directory> <explicit-backup-path>");
    return 2;
}

var runtimeDirectory = Path.GetFullPath(args[0]);
var databasePath = Path.Combine(runtimeDirectory, "Server.MirDB");
var backupPath = Path.GetFullPath(args[1]);

if (!File.Exists(databasePath))
{
    Console.Error.WriteLine($"Database not found: {databasePath}");
    return 3;
}

if (File.Exists(backupPath))
{
    Console.Error.WriteLine($"Refusing to overwrite backup: {backupPath}");
    return 4;
}

Directory.SetCurrentDirectory(runtimeDirectory);
if (!Envir.Main.LoadDB())
{
    Console.Error.WriteLine("Could not load Server.MirDB.");
    return 5;
}

var fieldChanges = new[]
{
    Ai("WingedOma", 121, 0, 8),
    AiEffect("CyanoGhast", 153, 0, 0, 28, 1),
    Ai("MutatedManworm", 154, 0, 65),
    Ai("CrazyManworm", 155, 0, 66),
    Ai("DarkDevourer", 159, 0, 67),
    AiEffect("DreamDevourer", 163, 0, 0, 67, 1),
    Ai("StoningStatue", 201, 0, 135),
    Ai("FlyingStatue", 202, 0, 136),
    Ai("ValeBat", 203, 0, 7),
    Ai("VenomWeaver", 205, 0, 4),
    Ai("ArmingWeaver", 207, 0, 4),
    Ai("CrystalWeaver", 208, 0, 37),
    new FieldChange("GreaterWeaver", 212, 0, 0, 39, 0, true, false, 2000, 0, null, null),
    Ai("HellSlasher", 215, 0, 76),
    Ai("HellPirate", 216, 0, 77),
    Ai("HellCannibal", 217, 0, 78),
    Ai("HellBolt", 219, 0, 31),
    Ai("WitchDoctor", 220, 0, 75),
    Ai("ManectricClaw", 223, 0, 86),
    Ai("ManectricStaff", 224, 0, 44),
    Ai("ManectricBlest", 228, 0, 87),
    Ai("ManectricKing", 229, 0, 88),
    Ai("IcePilar", 231, 0, 89),
    Ai("DeathCrawler", 261, 0, 106),
    Ai("BurningZombie", 262, 0, 107),
    AiEffect("DemonWolf", 266, 0, 0, 110, 1),
    Ai("WhiteMammoth", 267, 0, 111),
    Ai("DarkBeast", 268, 0, 112),
    Ai("LightBeast", 269, 0, 112),
    AiEffect("BloodBaboon", 270, 0, 0, 112, 1),
    Ai("HardenRhino", 271, 0, 109),
    Ai("FrozenKnight", 366, 0, 177),
    Undead("BoneSpearman22", 90, false, true),
    Undead("BoneBlademan22", 0, false, true),
    Undead("BoneArcher22", 92, false, true)
};

var renumbers = new[]
{
    new Renumber("HellFireHammer", 234, 565, 574, 1, 50),
    new Renumber("HellFireBomber", 235, 566, 575, 3, 110),
    new Renumber("HellFireStoner", 236, 567, 576, 3, 110),
    new Renumber("HellFireKing", 237, 568, 577, 1, 1),
    new Renumber("HellFireSpear", 238, 569, 578, 4, 160),
    new Renumber("HellFireMage", 239, 570, 579, 4, 160),
    new Renumber("HellFireScythe", 240, 571, 580, 2, 90),
    new Renumber("HellFireAssassin", 241, 572, 581, 2, 90)
};

var resolvedFields = new List<(MonsterInfo Info, FieldChange Change)>();
foreach (var change in fieldChanges)
{
    var info = ResolveUnique(change.Name);
    if ((ushort)info.Image != change.Image || info.AI != change.OldAi || info.Effect != change.OldEffect ||
        change.OldCanPush.HasValue && info.CanPush != change.OldCanPush.Value ||
        change.OldMoveSpeed.HasValue && info.MoveSpeed != change.OldMoveSpeed.Value ||
        change.OldUndead.HasValue && info.Undead != change.OldUndead.Value)
    {
        Console.Error.WriteLine($"Refusing unexpected {change.Name}: Image={(ushort)info.Image}, AI={info.AI}, Effect={info.Effect}, CanPush={info.CanPush}, MoveSpeed={info.MoveSpeed}, Undead={info.Undead}.");
        return 6;
    }
    resolvedFields.Add((info, change));
}

var hellFireMaps = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "hell301", "hell302", "hell302e", "hell303", "hell_boss"
};
var resolvedRenumbers = new List<(MonsterInfo Info, Renumber Change, List<RespawnInfo> Respawns)>();
foreach (var change in renumbers)
{
    var info = ResolveUnique(change.Name);
    if ((ushort)info.Image != change.Image || info.Index != change.OldIndex)
    {
        Console.Error.WriteLine($"Refusing unexpected {change.Name}: Image={(ushort)info.Image}, Index={info.Index}.");
        return 7;
    }
    if (Envir.Main.MonsterInfoList.Any(candidate => candidate.Index == change.NewIndex))
    {
        Console.Error.WriteLine($"Refusing occupied target Index {change.NewIndex} for {change.Name}.");
        return 8;
    }

    var entries = Envir.Main.MapInfoList
        .SelectMany(map => map.Respawns
            .Where(respawn => respawn.MonsterIndex == change.OldIndex)
            .Select(respawn => (Map: map, Respawn: respawn)))
        .ToList();
    if (entries.Count != change.ExpectedEntries || entries.Sum(entry => (int)entry.Respawn.Count) != change.ExpectedCount ||
        entries.Any(entry => !hellFireMaps.Contains(entry.Map.FileName)))
    {
        Console.Error.WriteLine($"Refusing unexpected respawns for {change.Name}: entries={entries.Count}, count={entries.Sum(entry => (int)entry.Respawn.Count)}, maps={string.Join('|', entries.Select(entry => entry.Map.FileName).Distinct())}.");
        return 9;
    }
    resolvedRenumbers.Add((info, change, entries.Select(entry => entry.Respawn).ToList()));
}

Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
File.Copy(databasePath, backupPath);

foreach (var (info, change) in resolvedFields)
{
    info.AI = change.NewAi;
    info.Effect = change.NewEffect;
    if (change.NewCanPush.HasValue) info.CanPush = change.NewCanPush.Value;
    if (change.NewMoveSpeed.HasValue) info.MoveSpeed = change.NewMoveSpeed.Value;
    if (change.NewUndead.HasValue) info.Undead = change.NewUndead.Value;
    Console.WriteLine($"FIELD\t{info.Index}\t{info.Name}\tAI={change.OldAi}->{info.AI}\tEffect={change.OldEffect}->{info.Effect}\tCanPush={change.OldCanPush}->{change.NewCanPush}\tMoveSpeed={change.OldMoveSpeed}->{change.NewMoveSpeed}\tUndead={change.OldUndead}->{change.NewUndead}");
}

foreach (var (info, change, respawns) in resolvedRenumbers)
{
    info.Index = change.NewIndex;
    foreach (var respawn in respawns) respawn.MonsterIndex = change.NewIndex;
    Console.WriteLine($"RENUMBER\t{change.Name}\t{change.OldIndex}->{change.NewIndex}\tRespawns={respawns.Count}\tCount={respawns.Sum(respawn => (int)respawn.Count)}");
}

Envir.Main.MonsterIndex = Math.Max(Envir.Main.MonsterIndex, renumbers.Max(change => change.NewIndex));

var duplicateIndexes = Envir.Main.MonsterInfoList.GroupBy(info => info.Index).Where(group => group.Count() > 1).ToList();
if (duplicateIndexes.Count != 0)
{
    Console.Error.WriteLine($"Refusing save: {duplicateIndexes.Count} duplicate indexes remain.");
    File.Copy(backupPath, databasePath, true);
    return 10;
}

Envir.Main.SaveDB();
Console.WriteLine($"MONSTER_INDEX\t{Envir.Main.MonsterIndex}");
Console.WriteLine($"BACKUP\t{backupPath}");
Console.WriteLine($"SAVED\t{databasePath}");
return 0;

MonsterInfo ResolveUnique(string name)
{
    var matches = Envir.Main.MonsterInfoList
        .Where(info => string.Equals(info.Name, name, StringComparison.OrdinalIgnoreCase))
        .ToList();
    if (matches.Count != 1)
        throw new InvalidOperationException($"Expected exactly one {name} record, found {matches.Count}.");
    return matches[0];
}

static FieldChange Ai(string name, ushort image, byte oldAi, byte newAi) =>
    new(name, image, oldAi, 0, newAi, 0, null, null, null, null, null, null);

static FieldChange AiEffect(string name, ushort image, byte oldAi, byte oldEffect, byte newAi, byte newEffect) =>
    new(name, image, oldAi, oldEffect, newAi, newEffect, null, null, null, null, null, null);

static FieldChange Undead(string name, ushort image, bool oldUndead, bool newUndead) =>
    new(name, image, name == "BoneSpearman22" ? (byte)29 : name == "BoneArcher22" ? (byte)8 : (byte)0,
        0, name == "BoneSpearman22" ? (byte)29 : name == "BoneArcher22" ? (byte)8 : (byte)0,
        0, null, null, null, null, oldUndead, newUndead);

internal sealed record FieldChange(
    string Name, ushort Image, byte OldAi, byte OldEffect, byte NewAi, byte NewEffect,
    bool? OldCanPush, bool? NewCanPush, ushort? OldMoveSpeed, ushort? NewMoveSpeed,
    bool? OldUndead, bool? NewUndead);

internal sealed record Renumber(
    string Name, ushort Image, int OldIndex, int NewIndex, int ExpectedEntries, int ExpectedCount);
