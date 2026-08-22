using System.Reflection;
using System.Text;
using Server.MirDatabase;
using Server.MirEnvir;
using Server.MirObjects;

if (args.Length < 2)
{
    Console.Error.WriteLine("Usage: MonsterRecordAudit <server-runtime-directory> <monster-name> [...]");
    return 2;
}

Directory.SetCurrentDirectory(Path.GetFullPath(args[0]));
if (!Envir.Main.LoadDB())
{
    Console.Error.WriteLine("Could not load Server.MirDB.");
    return 3;
}
Envir.Main.BuffInfoList.Clear();
Envir.Main.BuffInfoList.AddRange(BuffInfo.Load());

if (args[1].Equals("monster:csv", StringComparison.OrdinalIgnoreCase))
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: MonsterRecordAudit <server-runtime-directory> monster:csv <csv-output-path>");
        return 2;
    }

    Stat[] exportedStats =
    [
        Stat.HP, Stat.MinAC, Stat.MaxAC, Stat.MinMAC, Stat.MaxMAC,
        Stat.MinDC, Stat.MaxDC, Stat.MinMC, Stat.MaxMC, Stat.MinSC, Stat.MaxSC,
        Stat.Accuracy, Stat.Agility, Stat.PoisonAttack, Stat.PoisonResist,
        Stat.CriticalRate, Stat.CriticalDamage
    ];

    var outputPath = Path.GetFullPath(args[2]);
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    using var writer = new StreamWriter(outputPath, false, new UTF8Encoding(false));
    var fixedHeaders = new[]
    {
        "Index", "Name", "GameName", "ImageName", "Image", "AI", "Effect", "Factory",
        "Level", "ViewRange", "CoolEye", "Light", "AttackSpeed", "MoveSpeed", "Experience",
        "CanPush", "CanTame", "CanRecall", "AutoRev", "Undead", "IsBoss", "DropPath",
        "IndexCollision", "IndexPeers", "ResolvesByIndex",
        "RespawnEntries", "RespawnCount", "RespawnMaps"
    };
    writer.WriteLine(string.Join(',', fixedHeaders.Concat(exportedStats.Select(stat => stat.ToString())).Select(Csv)));

    foreach (var info in Envir.Main.MonsterInfoList.OrderBy(info => info.Index))
    {
        var indexPeers = Envir.Main.MonsterInfoList.Where(candidate => candidate.Index == info.Index).ToList();
        var resolvesByIndex = ReferenceEquals(indexPeers[0], info);
        var respawns = Envir.Main.MapInfoList
            .SelectMany(map => map.Respawns
                .Where(respawn => respawn.MonsterIndex == info.Index)
                .Select(respawn => (Map: map, Respawn: respawn)))
            .ToList();
        var respawnMaps = string.Join(" | ", respawns
            .Select(entry => $"{entry.Map.FileName}:{entry.Map.Title}")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase));
        var values = new List<string>
        {
            info.Index.ToString(), info.Name, info.GameName, info.Image.ToString(), ((ushort)info.Image).ToString(),
            info.AI.ToString(), info.Effect.ToString(), MonsterObject.GetMonster(info)?.GetType().FullName ?? "<null>",
            info.Level.ToString(), info.ViewRange.ToString(), info.CoolEye.ToString(), info.Light.ToString(),
            info.AttackSpeed.ToString(), info.MoveSpeed.ToString(), info.Experience.ToString(),
            info.CanPush.ToString(), info.CanTame.ToString(), info.CanRecall.ToString(), info.AutoRev.ToString(),
            info.Undead.ToString(), info.IsBoss.ToString(), info.DropPath,
            (indexPeers.Count > 1).ToString(), string.Join(" | ", indexPeers.Select(peer => peer.Name)), resolvesByIndex.ToString(),
            respawns.Count.ToString(), respawns.Sum(entry => (int)entry.Respawn.Count).ToString(), respawnMaps
        };
        values.AddRange(exportedStats.Select(stat => info.Stats[stat].ToString()));
        writer.WriteLine(string.Join(',', values.Select(Csv)));
    }

    var duplicateIndexCount = Envir.Main.MonsterInfoList.GroupBy(info => info.Index).Count(group => group.Count() > 1);
    Console.WriteLine($"Exported {Envir.Main.MonsterInfoList.Count} monster records to {outputPath}; duplicate indexes: {duplicateIndexCount}");
    return 0;
}

if (args[1].Equals("monster:export", StringComparison.OrdinalIgnoreCase))
{
    if (args.Length < 3)
    {
        Console.Error.WriteLine("Usage: MonsterRecordAudit <server-runtime-directory> monster:export <markdown-output-path>");
        return 2;
    }

    var spawnable = Envir.Main.MonsterInfoList
        .Select(info => (Info: info, Monster: MonsterObject.GetMonster(info)))
        .Where(entry => entry.Monster != null && entry.Monster is not IntelligentCreatureObject &&
                        entry.Info.AI is not (72 or 73 or 80 or 81 or 82))
        .GroupBy(entry => ((ushort)entry.Info.Image, entry.Info.AI, entry.Info.Effect))
        .Select(group => group.OrderBy(entry => entry.Info.Index).First().Info)
        .ToList();

    ushort[] priorityImages = [78, 79, 80, 117, 142, 214, 230, 348, 381, 414, 415, 416, 417];
    var priorityOrder = priorityImages.Select((image, order) => (image, order))
        .ToDictionary(entry => entry.image, entry => entry.order);
    var ordered = spawnable
        .OrderBy(info => priorityOrder.ContainsKey((ushort)info.Image) ? 0 : 1)
        .ThenBy(info => priorityOrder.GetValueOrDefault((ushort)info.Image, int.MaxValue))
        .ThenBy(info => (ushort)info.Image)
        .ThenBy(info => info.AI)
        .ThenBy(info => info.Effect)
        .ToList();

    var invalidCommands = ordered.Where(info =>
    {
        if (info.Name.Any(char.IsWhiteSpace)) return true;
        var resolved = Envir.Main.GetMonsterInfo(info.Name);
        return resolved == null || resolved.Index != info.Index;
    }).ToList();
    if (invalidCommands.Count != 0)
    {
        foreach (var info in invalidCommands)
            Console.Error.WriteLine($"Cannot safely summon by name: {info.Index} {info.Name}");
        return 4;
    }

    var builder = new StringBuilder();
    builder.AppendLine("# Vortice DX11 怪物逐项测试指令");
    builder.AppendLine();
    builder.AppendLine("> 生成依据：当前 runtime/Server/Server.MirDB。按“模型编号 + AI + Effect”去重，避免同模型同动作的重复记录。");
    builder.AppendLine("> 每次只召唤 1 只，扩散范围为 0。清场：`@clearmob`。");
    builder.AppendLine();
    builder.AppendLine($"共 {ordered.Count} 条可召唤的独立外观/行为组合。优先检查前 {ordered.Count(info => priorityOrder.ContainsKey((ushort)info.Image))} 条高风险映射。");

    const int batchSize = 25;
    for (var offset = 0; offset < ordered.Count; offset += batchSize)
    {
        var batch = ordered.Skip(offset).Take(batchSize).ToList();
        var batchNumber = offset / batchSize + 1;
        builder.AppendLine();
        builder.AppendLine($"## 第 {batchNumber} 批（{offset + 1}-{offset + batch.Count}）");
        builder.AppendLine();
        builder.AppendLine("```text");
        foreach (var info in batch)
            builder.AppendLine($"@mob {info.Name} 1 0");
        builder.AppendLine("@clearmob");
        builder.AppendLine("```");
    }

    var outputPath = Path.GetFullPath(args[2]);
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    File.WriteAllText(outputPath, builder.ToString(), new UTF8Encoding(false));
    Console.WriteLine($"Exported {ordered.Count} commands to {outputPath}");
    return 0;
}

foreach (string requestedName in args.Skip(1))
{
    if (requestedName.Equals("monster:*", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("MONSTER-INDEX\tNAME\tIMAGE\tAI\tEFFECT\tLEVEL\tFACTORY\tGM-SPAWNABLE\tCOMMAND");
        foreach (var info in Envir.Main.MonsterInfoList.OrderBy(info => info.Index))
        {
            MonsterObject? monster = MonsterObject.GetMonster(info);
            bool conquestObject = info.AI is 72 or 73 or 80 or 81 or 82;
            bool intelligentCreature = monster is IntelligentCreatureObject;
            bool spawnable = monster != null && !conquestObject && !intelligentCreature;
            string factory = monster?.GetType().FullName ?? "<null>";
            string command = spawnable ? $"@mob {info.Index} 1 0" : "-";
            Console.WriteLine($"MONSTER\t{info.Index}\t{info.Name}\t{info.Image} ({(ushort)info.Image})\t{info.AI}\t{info.Effect}\t{info.Level}\t{factory}\t{spawnable}\t{command}");
        }
        continue;
    }

    if (requestedName.StartsWith("character:", StringComparison.OrdinalIgnoreCase))
    {
        Envir.Main.LoadAccounts();
        string characterName = requestedName["character:".Length..];
        if (characterName == "*")
        {
            foreach (var candidate in Envir.Main.CharacterList.OrderBy(info => info.Name))
                Console.WriteLine($"CHARACTER-NAME\t{candidate.Name}\tPets={candidate.Pets.Count}");
            continue;
        }

        var character = Envir.Main.CharacterList.FirstOrDefault(info =>
            string.Equals(info.Name, characterName, StringComparison.OrdinalIgnoreCase));
        Console.WriteLine($"CHARACTER\t{characterName}\tFound={character != null}\tPets={character?.Pets.Count ?? 0}");
        if (character != null)
        {
            foreach (var entry in character.Equipment.Select((item, slot) => (item, slot)).Where(entry => entry.item != null))
            {
                var item = entry.item!;
                Console.WriteLine($"EQUIPMENT\tSlot={entry.slot}\t{item.Info?.Name ?? "<missing>"}\tType={item.Info?.Type}\tShape={item.Info?.Shape}\tCount={item.Count}");
            }

            foreach (var pet in character.Pets)
            {
                string petName = Envir.Main.MonsterInfoList.FirstOrDefault(info => info.Index == pet.MonsterIndex)?.Name ?? "<missing>";
                Console.WriteLine($"PET\t{pet.MonsterIndex}\t{petName}\tHP={pet.HP}\tLevel={pet.Level}\tMaxLevel={pet.MaxPetLevel}");
            }
        }
        continue;
    }

    var matches = Envir.Main.MonsterInfoList
        .Where(info => string.Equals(info.Name, requestedName, StringComparison.OrdinalIgnoreCase))
        .ToList();

    Console.WriteLine($"QUERY\t{requestedName}\tMatches={matches.Count}");
    foreach (var info in matches)
    {
        Console.WriteLine($"FACTORY\t{info.Name}\t{MonsterObject.GetMonster(info)?.GetType().FullName ?? "<null>"}");

        foreach (PropertyInfo property in info.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
                     .Where(property => property.CanRead && IsScalar(property.PropertyType))
                     .OrderBy(property => property.Name))
        {
            Console.WriteLine($"FIELD\t{property.Name}\t{FormatValue(property.GetValue(info), property.PropertyType)}");
        }

        foreach (FieldInfo field in info.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public)
                     .Where(field => IsScalar(field.FieldType))
                     .OrderBy(field => field.Name))
        {
            Console.WriteLine($"FIELD\t{field.Name}\t{FormatValue(field.GetValue(info), field.FieldType)}");
        }
    }
}

return 0;

static bool IsScalar(Type type)
{
    type = Nullable.GetUnderlyingType(type) ?? type;
    return type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal) ||
           type == typeof(DateTime) || type == typeof(TimeSpan) || type == typeof(Guid);
}

static string FormatValue(object? value, Type type)
{
    type = Nullable.GetUnderlyingType(type) ?? type;
    if (value != null && type.IsEnum)
        return $"{value} ({Convert.ToUInt64(value)})";
    return value?.ToString() ?? "<null>";
}

static string Csv(string value)
{
    if (!value.Contains(',') && !value.Contains('"') && !value.Contains('\r') && !value.Contains('\n'))
        return value;
    return $"\"{value.Replace("\"", "\"\"")}\"";
}
