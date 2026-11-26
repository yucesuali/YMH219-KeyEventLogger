using System.Drawing.Drawing2D;
using KeyEventLogger.Models;

namespace KeyEventLogger.UI;

/// <summary>
/// En sık basılan tuşları sıra, ad, çubuk ve sayı olarak çizer.
/// </summary>
public class TopKeysView : Control
{
    private const int RowHeight = 34;
    private const int RankWidth = 24;
    private const int NameWidth = 92;
    private const int CountWidth = 44;

    private IReadOnlyList<KeyStat> _stats = Array.Empty<KeyStat>();

    public TopKeysView()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        BackColor = DarkTheme.Surface;
        ForeColor = DarkTheme.Text;
        Font = DarkTheme.BaseFont;
        Size = new Size(240, RowHeight * 5);
    }

    /// <summary>Gösterilecek istatistikleri ayarlar ve yeniden çizer.</summary>
    public void SetData(IReadOnlyList<KeyStat>? stats)
    {
        _stats = stats ?? Array.Empty<KeyStat>();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);

        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                      TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;

        if (_stats.Count == 0)
        {
            TextRenderer.DrawText(g, "Henüz tuş basılmadı.", Font,
                new Rectangle(0, 0, Width, LogicalToDeviceUnits(RowHeight)), DarkTheme.TextMuted, flags);
            return;
        }

        // Ölçüler ekran ölçeğine (DPI) göre piksele çevrilir
        int rowHeight = LogicalToDeviceUnits(RowHeight);
        int rankWidth = LogicalToDeviceUnits(RankWidth);
        int nameWidth = LogicalToDeviceUnits(NameWidth);
        int countWidth = LogicalToDeviceUnits(CountWidth);
        float barHeight = LogicalToDeviceUnits(10);

        int max = Math.Max(1, _stats.Max(s => s.Count));
        int barLeft = rankWidth + nameWidth;
        int barMaxWidth = Math.Max(10, Width - barLeft - countWidth - 6);

        for (int i = 0; i < _stats.Count; i++)
        {
            KeyStat stat = _stats[i];
            int y = i * rowHeight;

            TextRenderer.DrawText(g, $"{i + 1}.", Font, new Rectangle(0, y, rankWidth, rowHeight), DarkTheme.TextMuted, flags);
            TextRenderer.DrawText(g, stat.KeyName, DarkTheme.SectionFont, new Rectangle(rankWidth, y, nameWidth - 6, rowHeight), ForeColor, flags);

            // Arka plan çubuğu ve sayıyla orantılı dolu çubuk
            var track = new RectangleF(barLeft, y + (rowHeight - barHeight) / 2f, barMaxWidth, barHeight);
            float fillWidth = Math.Max(barHeight, barMaxWidth * stat.Count / (float)max);
            var bar = new RectangleF(track.X, track.Y, fillWidth, track.Height);

            using (GraphicsPath trackPath = DarkButton.CreateRoundedRectangle(track, barHeight / 2f))
            using (var trackBrush = new SolidBrush(DarkTheme.Border))
                g.FillPath(trackBrush, trackPath);

            using (GraphicsPath barPath = DarkButton.CreateRoundedRectangle(bar, barHeight / 2f))
            using (var barBrush = new SolidBrush(i == 0 ? DarkTheme.KeyDownColor : DarkTheme.BarColor))
                g.FillPath(barBrush, barPath);

            TextRenderer.DrawText(g, stat.Count.ToString(), Font,
                new Rectangle(Width - countWidth, y, countWidth, rowHeight), ForeColor,
                flags | TextFormatFlags.Right);
        }
    }
}
