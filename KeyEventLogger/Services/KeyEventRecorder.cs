using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Kayıt durumunu (açık/kapalı) ve kaydedilen olayları yönetir.
/// Olaylar yalnızca form tarafından iletilir; bu sınıf klavyeyi kendisi dinlemez.
/// </summary>
public sealed class KeyEventRecorder
{
    private readonly List<KeyEventEntry> _entries = new();

    // Şu an basılı olan tuşlar: tekrar eden KeyDown olaylarını ayırt etmek için
    private readonly HashSet<Keys> _pressedKeys = new();

    /// <summary>Kayıt açık mı?</summary>
    public bool IsRecording { get; private set; }

    /// <summary>Kaydedilen tüm olaylar (salt okunur).</summary>
    public IReadOnlyList<KeyEventEntry> Entries => _entries;

    /// <summary>Tuş istatistikleri.</summary>
    public KeyStatistics Statistics { get; } = new();

    /// <summary>Yeni bir olay kaydedildiğinde tetiklenir.</summary>
    public event EventHandler<KeyEventEntry>? EntryAdded;

    /// <summary>Kayıt başlatıldığında veya durdurulduğunda tetiklenir.</summary>
    public event EventHandler? RecordingStateChanged;

    /// <summary>Kayıtlar temizlendiğinde tetiklenir.</summary>
    public event EventHandler? Cleared;

    /// <summary>Kaydı başlatır.</summary>
    public void Start()
    {
        if (IsRecording)
            return;

        _pressedKeys.Clear();
        IsRecording = true;
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Kaydı durdurur. Mevcut kayıtlar silinmez.</summary>
    public void Stop()
    {
        if (!IsRecording)
            return;

        IsRecording = false;
        _pressedKeys.Clear();
        RecordingStateChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Tüm kayıtları ve istatistikleri siler.</summary>
    public void Clear()
    {
        _entries.Clear();
        _pressedKeys.Clear();
        Statistics.Reset();
        Cleared?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Pencere odağı kaybettiğinde çağrılır; bırakılma olayı gelmeyecek tuşlar unutulur.
    /// </summary>
    public void ResetPressedKeys() => _pressedKeys.Clear();

    /// <summary>KeyDown olayını kaydeder. Kayıt kapalıysa null döner.</summary>
    public KeyEventEntry? RecordKeyDown(Keys keyData)
    {
        Keys keyCode = keyData & Keys.KeyCode;
        if (!IsRecording || keyCode == Keys.None)
            return null;

        // Tuş zaten basılıysa bu, basılı tutmadan gelen tekrar olayıdır
        bool isRepeat = !_pressedKeys.Add(keyCode);

        var entry = new KeyEventEntry(DateTime.Now, KeyEventType.KeyDown, KeyNameFormatter.Format(keyData), isRepeat);

        // İstatistiğe yalnızca gerçek basımlar eklenir
        if (!isRepeat)
            Statistics.Register(KeyNameFormatter.FormatKey(keyCode));

        AddEntry(entry);
        return entry;
    }

    /// <summary>KeyUp olayını kaydeder. Kayıt kapalıysa null döner.</summary>
    public KeyEventEntry? RecordKeyUp(Keys keyData)
    {
        Keys keyCode = keyData & Keys.KeyCode;
        if (!IsRecording || keyCode == Keys.None)
            return null;

        _pressedKeys.Remove(keyCode);

        var entry = new KeyEventEntry(DateTime.Now, KeyEventType.KeyUp, KeyNameFormatter.Format(keyData));
        AddEntry(entry);
        return entry;
    }

    private void AddEntry(KeyEventEntry entry)
    {
        _entries.Add(entry);
        EntryAdded?.Invoke(this, entry);
    }
}
