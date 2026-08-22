using Server.MirDatabase;
using Server.MirEnvir;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: DemonWolfConfigFix <server-runtime-directory> <explicit-backup-path>");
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

var matches = Envir.Main.MonsterInfoList
    .Where(info => string.Equals(info.Name, "DemonWolf", StringComparison.OrdinalIgnoreCase))
    .ToList();

if (matches.Count != 1)
{
    Console.Error.WriteLine($"Expected exactly one DemonWolf record, found {matches.Count}.");
    return 6;
}

var info = matches[0];
if ((ushort)info.Image != 266 || info.AI != 110 || info.Effect != 0)
{
    Console.Error.WriteLine($"Refusing unexpected DemonWolf: Image={(ushort)info.Image}, AI={info.AI}, Effect={info.Effect}.");
    return 7;
}

Directory.CreateDirectory(Path.GetDirectoryName(backupPath)!);
File.Copy(databasePath, backupPath);

info.Effect = 1;
Envir.Main.SaveDB();

Console.WriteLine($"CHANGE\t{info.Index}\t{info.Name}\tImage={(ushort)info.Image}\tAI={info.AI}\tEffect=0->1");
Console.WriteLine($"BACKUP\t{backupPath}");
Console.WriteLine($"SAVED\t{databasePath}");
return 0;
