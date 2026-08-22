using System.Globalization;
using System.Text.RegularExpressions;

if (args.Length is < 2 or > 3)
{
    Console.Error.WriteLine("Usage: MonsterEnumAudit <Crystal Enums.cs> <Vortice Enums.cs> [Vortice MonsterObject.cs]");
    return 2;
}

var crystal = ParseEnum(File.ReadAllText(Path.GetFullPath(args[0])), "Monster");
var vortice = ParseEnum(File.ReadAllText(Path.GetFullPath(args[1])), "Monster");

var sharedNames = crystal.Keys.Intersect(vortice.Keys, StringComparer.Ordinal).OrderBy(name => crystal[name]).ToList();
var mismatches = sharedNames.Where(name => crystal[name] != vortice[name]).ToList();
var crystalOnly = crystal.Keys.Except(vortice.Keys, StringComparer.Ordinal).OrderBy(name => crystal[name]).ToList();
var vorticeOnly = vortice.Keys.Except(crystal.Keys, StringComparer.Ordinal).OrderBy(name => vortice[name]).ToList();

Console.WriteLine($"SUMMARY\tCrystal={crystal.Count}\tVortice={vortice.Count}\tSharedNames={sharedNames.Count}\tValueMismatches={mismatches.Count}\tCrystalOnly={crystalOnly.Count}\tVorticeOnly={vorticeOnly.Count}");
foreach (var name in mismatches)
    Console.WriteLine($"MISMATCH\t{name}\tCrystal={crystal[name]}\tVortice={vortice[name]}");
foreach (var name in crystalOnly)
    Console.WriteLine($"CRYSTAL_ONLY\t{name}\tCrystal={crystal[name]}");
foreach (var name in vorticeOnly)
    Console.WriteLine($"VORTICE_ONLY\t{name}\tVortice={vortice[name]}");

if (args.Length == 3)
{
    var monsterObjectSource = File.ReadAllText(Path.GetFullPath(args[2]));
    var directLibraryNames = Regex.Matches(
            monsterObjectSource,
            @"Libraries\.Monsters\[\(ushort\)Monster\.(?<name>[A-Za-z_][A-Za-z0-9_]*)\]")
        .Select(match => match.Groups["name"].Value)
        .Distinct(StringComparer.Ordinal)
        .Where(name => crystal.ContainsKey(name) && vortice.ContainsKey(name) && crystal[name] != vortice[name])
        .OrderBy(name => crystal[name])
        .ToList();

    Console.WriteLine($"DIRECT_LIBRARY_CANDIDATES\tCount={directLibraryNames.Count}");
    foreach (var name in directLibraryNames)
        Console.WriteLine($"DIRECT_LIBRARY\t{name}\tCrystal={crystal[name]}\tVortice={vortice[name]}");
}

return 0;

static Dictionary<string, int> ParseEnum(string source, string enumName)
{
    var match = Regex.Match(
        source,
        $@"public\s+enum\s+{Regex.Escape(enumName)}\s*:\s*\w+\s*\{{(?<body>.*?)\r?\n\}}",
        RegexOptions.Singleline);
    if (!match.Success)
        throw new InvalidDataException($"Could not find enum {enumName}.");

    var result = new Dictionary<string, int>(StringComparer.Ordinal);
    var nextValue = 0;
    foreach (var rawLine in match.Groups["body"].Value.Split('\n'))
    {
        var line = Regex.Replace(rawLine, @"//.*$", string.Empty).Trim().TrimEnd(',').Trim();
        if (line.Length == 0)
            continue;

        var parts = line.Split('=', 2, StringSplitOptions.TrimEntries);
        var name = parts[0];
        if (!Regex.IsMatch(name, @"^[\p{L}_][\p{L}\p{N}_]*$"))
            continue;

        if (parts.Length == 2)
        {
            var value = parts[1];
            nextValue = value.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? int.Parse(value[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture)
                : int.Parse(value, CultureInfo.InvariantCulture);
        }

        result[name] = nextValue++;
    }

    return result;
}
