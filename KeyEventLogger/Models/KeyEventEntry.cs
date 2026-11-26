namespace KeyEventLogger.Models;

/// <summary>
/// Tek bir klavye olayının kaydı: saat – olay – tuş.
/// Nesne oluşturulduktan sonra değiştirilemez.
/// </summary>
public sealed class KeyEventEntry
{
    // Saat bilgisi milisaniye hassasiyetinde gösterilir
    public const string TimeFormat = "HH:mm:ss.fff";

    public KeyEventEntry(DateTime timestamp, KeyEventType eventType, string keyName, bool isRepeat = false)
    {
        if (string.IsNullOrWhiteSpace(keyName))
            throw new ArgumentException("Tuş adı boş olamaz.", nameof(keyName));

        Timestamp = timestamp;
        EventType = eventType;
        KeyName = keyName;
        IsRepeat = isRepeat;
    }

    /// <summary>Olayın gerçekleştiği an.</summary>
    public DateTime Timestamp { get; }

    /// <summary>Olay türü (KeyDown / KeyUp).</summary>
    public KeyEventType EventType { get; }

    /// <summary>Okunabilir tuş adı (ör. "Ctrl + C", "Enter").</summary>
    public string KeyName { get; }

    /// <summary>Tuş basılı tutulduğunda Windows'un gönderdiği tekrar KeyDown olayı mı?</summary>
    public bool IsRepeat { get; }

    /// <summary>Saat bilgisinin metin hâli.</summary>
    public string TimeText => Timestamp.ToString(TimeFormat);

    /// <summary>Listede ve dosyada görünen olay adı.</summary>
    public string EventName => EventType switch
    {
        KeyEventType.KeyDown => IsRepeat ? "KeyDown (tekrar)" : "KeyDown",
        KeyEventType.KeyUp => "KeyUp",
        _ => EventType.ToString()
    };

    /// <summary>"saat – olay – tuş" biçimindeki kayıt satırı.</summary>
    public string ToLogLine() => $"{TimeText} – {EventName,-16} – {KeyName}";

    public override string ToString() => ToLogLine();
}
