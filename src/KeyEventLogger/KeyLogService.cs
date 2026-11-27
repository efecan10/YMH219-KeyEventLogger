using System.Text;

namespace Homework;

public sealed record KeyEntry(DateTimeOffset Time, string Key, string Event)
{
    public override string ToString() => $"{Time:yyyy-MM-dd HH:mm:ss.fff zzz}\t{Event,-8}\t{Key}";
}

public sealed class KeyLogService
{
    public bool Recording { get; private set; }
    public List<KeyEntry> Entries { get; } = [];
    public void Start() => Recording = true;
    public void Stop() => Recording = false;
    public void Clear() => Entries.Clear();
    public KeyEntry? Record(string key, string eventName, bool active)
    {
        if (!Recording || !active) return null;
        var entry = new KeyEntry(DateTimeOffset.Now, key, eventName);
        Entries.Add(entry);
        if (Entries.Count > 10000) Entries.RemoveAt(0);
        return entry;
    }
    public void Save(string path) => File.WriteAllLines(path, Entries.Select(x => x.ToString()), new UTF8Encoding(true));
}
