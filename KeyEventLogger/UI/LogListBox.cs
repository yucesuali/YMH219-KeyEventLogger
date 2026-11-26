using KeyEventLogger.Models;

namespace KeyEventLogger.UI;

/// <summary>
/// Kayıtları "saat – olay – tuş" sütunlarıyla, olay türüne göre renkli gösteren liste.
/// </summary>
public class LogListBox : ListBox
{
    // Sütunların yatay konumları (başlık etiketleri de bu değerlere hizalanır)
    public const int TimeColumnX = 14;
    public const int EventColumnX = 146;
    public const int KeyColumnX = 318;

    private static readonly Color RowAlternate = Color.FromArgb(35, 38, 46);

    public LogListBox()
    {
        Font = DarkTheme.MonoFont;
        DrawMode = DrawMode.OwnerDrawFixed;
        BorderStyle = BorderStyle.None;
        IntegralHeight = false;
        BackColor = DarkTheme.Surface;
        ForeColor = DarkTheme.Text;
        UpdateItemHeight();
    }

    /// <summary>Mantıksal sütun konumunu ekran ölçeğine (DPI) göre piksele çevirir.</summary>
    public int ScaleColumn(int logicalX) => LogicalToDeviceUnits(logicalX);

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateItemHeight();
    }

    // Satır yüksekliği yazı tipine göre belirlenir; böylece yüksek DPI'da da sığar
    private void UpdateItemHeight() => ItemHeight = Font.Height + 8;

    /// <summary>
    /// Tab ve ok tuşları normalde gezinme için kullanılır; burada hepsi
    /// KeyDown olayı olarak forma ulaşsın diye giriş tuşu sayılır.
    /// </summary>
    protected override bool IsInputKey(Keys keyData) => true;

    /// <summary>Son eklenen kaydın görünmesi için listeyi en alta kaydırır.</summary>
    public void ScrollToEnd()
    {
        if (Items.Count == 0)
            return;

        int visibleRows = Math.Max(1, ClientSize.Height / ItemHeight);
        TopIndex = Math.Max(0, Items.Count - visibleRows);
    }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= Items.Count)
            return;

        Graphics g = e.Graphics;
        bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
        Color rowBack = selected ? DarkTheme.Selection : (e.Index % 2 == 0 ? DarkTheme.Surface : RowAlternate);

        using (var back = new SolidBrush(rowBack))
            g.FillRectangle(back, e.Bounds);

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                      TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
        Rectangle b = e.Bounds;

        if (Items[e.Index] is not KeyEventEntry entry)
        {
            TextRenderer.DrawText(g, Items[e.Index]?.ToString(), Font, b, ForeColor, flags);
            return;
        }

        Color eventColor = entry.EventType == KeyEventType.KeyUp
            ? DarkTheme.KeyUpColor
            : entry.IsRepeat ? DarkTheme.RepeatColor : DarkTheme.KeyDownColor;

        int timeX = ScaleColumn(TimeColumnX);
        int eventX = ScaleColumn(EventColumnX);
        int keyX = ScaleColumn(KeyColumnX);
        int dashWidth = ScaleColumn(20);

        // saat – olay – tuş
        DrawCell(g, entry.TimeText, Font, DarkTheme.TextMuted, b, timeX, eventX - dashWidth, flags);
        DrawCell(g, "–", Font, DarkTheme.TextDisabled, b, eventX - dashWidth, eventX, flags);
        DrawCell(g, entry.EventName, Font, eventColor, b, eventX, keyX - dashWidth, flags);
        DrawCell(g, "–", Font, DarkTheme.TextDisabled, b, keyX - dashWidth, keyX, flags);
        DrawCell(g, entry.KeyName, DarkTheme.MonoBoldFont, DarkTheme.Text, b, keyX, b.Width - 8, flags);
    }

    private static void DrawCell(Graphics g, string text, Font font, Color color, Rectangle row,
                                 int left, int right, TextFormatFlags flags)
    {
        var cell = new Rectangle(row.Left + left, row.Top, Math.Max(0, right - left), row.Height);
        TextRenderer.DrawText(g, text, font, cell, color, flags);
    }
}
