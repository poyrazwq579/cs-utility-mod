using System.Text.Json;
using System.Text.Json.Serialization;
using CounterStrikeSharp.API;

namespace CsUtilityMod.Storage;

/// <summary>
/// Harita başına JSON dosyası: lineups/&lt;map&gt;.json.
/// Disk I/O oyun thread'i dışında yapılır; liste değişmez (immutable) kopya olarak değiştirilir,
/// böylece oyun thread'inde kilit gerekmez.
/// </summary>
internal sealed class LineupStore(string directory)
{
    private static readonly JsonSerializerOptions Json = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private IReadOnlyList<Lineup> _current = [];
    private string _map = "";

    public IReadOnlyList<Lineup> Current => Volatile.Read(ref _current);

    public void LoadAsync(string map)
    {
        _map = map;
        Volatile.Write(ref _current, []);
        var path = PathFor(map);

        Task.Run(() =>
        {
            List<Lineup> loaded = [];
            try
            {
                if (File.Exists(path))
                    loaded = JsonSerializer.Deserialize<List<Lineup>>(File.ReadAllText(path), Json) ?? [];
            }
            catch (Exception ex)
            {
                Server.NextFrame(() => Console.WriteLine($"[CSU] {path} okunamadı: {ex.Message}"));
            }

            Server.NextFrame(() =>
            {
                if (_map == map) Volatile.Write(ref _current, loaded);
            });
        });
    }

    public void Upsert(Lineup lineup)
    {
        var next = Current.Where(l => !NameEquals(l, lineup.Name)).Append(lineup)
            .OrderBy(l => l.Name, StringComparer.OrdinalIgnoreCase).ToList();
        Commit(next);
    }

    public bool Remove(string name)
    {
        var next = Current.Where(l => !NameEquals(l, name)).ToList();
        if (next.Count == Current.Count) return false;
        Commit(next);
        return true;
    }

    private void Commit(List<Lineup> next)
    {
        Volatile.Write(ref _current, next);
        var path = PathFor(_map);
        var snapshot = next.ToArray();

        Task.Run(() =>
        {
            try
            {
                Directory.CreateDirectory(directory);
                var tmp = path + ".tmp";
                File.WriteAllText(tmp, JsonSerializer.Serialize(snapshot, Json));
                File.Move(tmp, path, overwrite: true); // atomik değiştirme
            }
            catch (Exception ex)
            {
                Server.NextFrame(() => Console.WriteLine($"[CSU] {path} yazılamadı: {ex.Message}"));
            }
        });
    }

    private string PathFor(string map) => Path.Combine(directory, $"{map}.json");

    private static bool NameEquals(Lineup l, string name) =>
        string.Equals(l.Name, name, StringComparison.OrdinalIgnoreCase);
}
