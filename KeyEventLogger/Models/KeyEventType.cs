namespace KeyEventLogger.Models;

/// <summary>
/// Kaydedilen klavye olayının türü.
/// </summary>
public enum KeyEventType
{
    /// <summary>Tuşa basıldı (KeyDown olayı).</summary>
    KeyDown,

    /// <summary>Tuş bırakıldı (KeyUp olayı).</summary>
    KeyUp
}
