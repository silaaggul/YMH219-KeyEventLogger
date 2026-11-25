namespace KeyEventLogger.Models;

/// <summary>
/// Form odaktayken yakalanan tek bir klavye olayını temsil eder.
/// </summary>
public sealed class KeyLogEntry
{
    public DateTime Timestamp { get; }
    public string EventType { get; }
    public string KeyName { get; }
    public string? Character { get; }

    public KeyLogEntry(DateTime timestamp, string eventType, string keyName, string? character)
    {
        Timestamp = timestamp;
        EventType = eventType;
        KeyName = keyName;
        Character = character;
    }

    public override string ToString()
    {
        string extra = string.IsNullOrEmpty(Character) ? string.Empty : $"  karakter='{Character}'";
        return $"{Timestamp:yyyy-MM-dd HH:mm:ss.fff}  [{EventType}]  {KeyName}{extra}";
    }
}
