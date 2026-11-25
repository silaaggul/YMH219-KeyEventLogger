using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Yalnızca bu uygulamanın kendi form olaylarını kaydeder.
/// Sistem genelinde dinleme (global hook) yapılmaz.
/// </summary>
public sealed class KeyLogService
{
    private readonly List<KeyLogEntry> _entries = new();

    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyLogEntry> Entries => _entries;

    public event EventHandler<KeyLogEntry>? EntryAdded;
    public event EventHandler? Cleared;

    public void Start() => IsRecording = true;

    public void Stop() => IsRecording = false;

    public void Clear()
    {
        _entries.Clear();
        Cleared?.Invoke(this, EventArgs.Empty);
    }

    public void TryAdd(KeyLogEntry entry)
    {
        if (!IsRecording)
        {
            return;
        }

        _entries.Add(entry);
        EntryAdded?.Invoke(this, entry);
    }

    public void SaveToFile(string path)
    {
        using var writer = new StreamWriter(path, append: false);
        writer.WriteLine("# YMH219 Key Event Logger");
        writer.WriteLine("# Yalnızca uygulama penceresi aktifken yakalanan tuşlar.");
        writer.WriteLine($"# Kayıt sayısı: {_entries.Count}");
        writer.WriteLine();

        foreach (KeyLogEntry entry in _entries)
        {
            writer.WriteLine(entry.ToString());
        }
    }

    public IEnumerable<string> BuildStatistics()
    {
        var downs = _entries.Where(e => e.EventType == "KeyDown").ToList();
        yield return $"Toplam KeyDown: {downs.Count}";

        if (downs.Count == 0)
        {
            yield return "En sık tuş: -";
            yield break;
        }

        IEnumerable<string> top = downs
            .GroupBy(e => e.KeyName)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .Select(g => $"{g.Key} ({g.Count()})");

        yield return "En sık tuşlar: " + string.Join(", ", top);
    }
}
