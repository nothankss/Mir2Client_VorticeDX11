using Server.MirDatabase;
using Server.MirEnvir;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: MonsterConfigFix <server-runtime-directory> <explicit-backup-path>");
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

Directory.SetCurrentDirectory(runtimeDirectory);
if (!Envir.Main.LoadDB())
{
    Console.Error.WriteLine("Could not load Server.MirDB.");
    return 4;
}

var changes = new[]
{
    new ExpectedChange("HellFireHammer", Monster.TrollHammer, 2, 0),
    new ExpectedChange("DarkSpirit", Monster.DarkSpirit, 181, 8),
    new ExpectedChange("SandStorm", Monster.ArcherGuard3, 0, 8)
};

var resolved = new List<(MonsterInfo Info, ExpectedChange Change)>();
foreach (var change in changes)
{
    var matches = Envir.Main.MonsterInfoList
        .Where(info => string.Equals(info.Name, change.Name, StringComparison.OrdinalIgnoreCase))
        .ToList();

    if (matches.Count != 1)
    {
        Console.Error.WriteLine($"Expected exactly one {change.Name} record, found {matches.Count}.");
        return 5;
    }

    var info = matches[0];
    if (info.Image != change.ExpectedImage || info.AI != change.ExpectedAI)
    {
        Console.Error.WriteLine($"Refusing unexpected {change.Name}: Image={info.Image}, AI={info.AI}; expected Image={change.ExpectedImage}, AI={change.ExpectedAI}.");
        return 6;
    }

    resolved.Add((info, change));
}

Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
if (File.Exists(backupPath))
{
    Console.Error.WriteLine($"Refusing to overwrite backup: {backupPath}");
    return 7;
}
File.Copy(databasePath, backupPath);

foreach (var (info, change) in resolved)
{
    info.AI = change.NewAI;
    Console.WriteLine($"CHANGE\t{info.Index}\t{info.Name}\tImage={info.Image}\tAI={change.ExpectedAI}->{change.NewAI}");
}

Envir.Main.SaveDB();
Console.WriteLine($"BACKUP\t{backupPath}");
Console.WriteLine($"SAVED\t{databasePath}");
return 0;

internal sealed record ExpectedChange(string Name, Monster ExpectedImage, byte ExpectedAI, byte NewAI);
