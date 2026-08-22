using System.Text.Encodings.Web;
using System.Text.Json;

public sealed class DatabaseTextMap
{
    public Dictionary<string, string> Items { get; set; } = new();
    public Dictionary<string, string> Spells { get; set; } = new();
    public Dictionary<string, string> Maps { get; set; } = new();
    public Dictionary<string, string> Monsters { get; set; } = new();
    public Dictionary<string, string> NPCs { get; set; } = new();
    public Dictionary<string, string> Quests { get; set; } = new();
}

public static class DatabaseLanguage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private static DatabaseTextMap _text = new();

    public static void Load(string path)
    {
        if (!File.Exists(path))
        {
            File.WriteAllText(path, JsonSerializer.Serialize(_text, JsonOptions));
            return;
        }

        _text = JsonSerializer.Deserialize<DatabaseTextMap>(File.ReadAllText(path), JsonOptions) ?? new DatabaseTextMap();
    }

    public static string Item(int index, string fallback) => Find(_text.Items, index.ToString(), fallback);
    public static string Spell(Spell spell, string fallback) => Find(_text.Spells, spell.ToString(), fallback);
    public static string Map(int index, string fallback) => Find(_text.Maps, index.ToString(), fallback);
    public static string Monster(int index, string fallback) => Find(_text.Monsters, index.ToString(), fallback);
    public static string NPC(int index, string fallback) => Find(_text.NPCs, index.ToString(), fallback);
    public static string Quest(int index, string fallback) => Find(_text.Quests, index.ToString(), fallback);

    private static string Find(IReadOnlyDictionary<string, string> values, string key, string fallback)
        => values.TryGetValue(key, out string value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
}
