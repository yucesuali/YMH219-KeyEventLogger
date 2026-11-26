namespace KeyEventLogger.UI;

/// <summary>
/// Uygulamanın koyu tema renkleri ve yazı tipleri tek yerden yönetilir.
/// </summary>
internal static class DarkTheme
{
    // Zemin ve yüzeyler
    public static readonly Color Background = Color.FromArgb(22, 24, 29);
    public static readonly Color Surface = Color.FromArgb(31, 34, 41);
    public static readonly Color SurfaceAlt = Color.FromArgb(38, 42, 50);
    public static readonly Color Border = Color.FromArgb(52, 57, 67);
    public static readonly Color Selection = Color.FromArgb(44, 56, 84);

    // Yazı renkleri
    public static readonly Color Text = Color.FromArgb(230, 232, 237);
    public static readonly Color TextMuted = Color.FromArgb(145, 152, 166);
    public static readonly Color TextDisabled = Color.FromArgb(96, 101, 112);

    // Butonlar: antrasit ve koyu lacivert (normal / üzerine gelince / basılıyken)
    public static readonly Color Anthracite = Color.FromArgb(55, 59, 66);
    public static readonly Color AnthraciteHover = Color.FromArgb(73, 78, 87);
    public static readonly Color AnthracitePressed = Color.FromArgb(45, 48, 54);
    public static readonly Color Navy = Color.FromArgb(29, 43, 76);
    public static readonly Color NavyHover = Color.FromArgb(42, 61, 104);
    public static readonly Color NavyPressed = Color.FromArgb(23, 34, 60);
    public static readonly Color ButtonDisabled = Color.FromArgb(36, 39, 45);

    // Durum renkleri
    public static readonly Color RecordingOn = Color.FromArgb(46, 175, 80);
    public static readonly Color RecordingOff = Color.FromArgb(220, 64, 60);
    public static readonly Color Waiting = Color.FromArgb(224, 165, 40);

    // Olay türü renkleri
    public static readonly Color KeyDownColor = Color.FromArgb(102, 170, 255);
    public static readonly Color KeyUpColor = Color.FromArgb(160, 140, 230);
    public static readonly Color RepeatColor = Color.FromArgb(224, 165, 40);
    public static readonly Color BarColor = Color.FromArgb(52, 92, 168);

    // Yazı tipleri
    public static readonly Font BaseFont = new("Segoe UI", 9.75F);
    public static readonly Font TitleFont = new("Segoe UI Semibold", 16F);
    public static readonly Font SectionFont = new("Segoe UI Semibold", 10.5F);
    public static readonly Font ButtonFont = new("Segoe UI Semibold", 10F);
    public static readonly Font BigNumberFont = new("Segoe UI Semibold", 26F);
    public static readonly Font MonoFont = new("Consolas", 10.5F);
    public static readonly Font MonoBoldFont = new("Consolas", 10.5F, FontStyle.Bold);
    public static readonly Font CaptionFont = new("Segoe UI", 8.25F, FontStyle.Bold);
}
