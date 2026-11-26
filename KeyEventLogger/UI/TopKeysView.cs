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
                new Rectangle(0, 0, Width, RowHeight), DarkTheme.TextMuted, flags);
            return;
        }

        int max = Math.Max(1, _stats.Max(s => s.Count));
        int barLeft = RankWidth + NameWidth;
        int barMaxWidth = Math.Max(10, Width - barLeft - CountWidth - 6);

        for (int i = 0; i < _stats.Count; i++)
        {
            KeyStat stat = _stats[i];
            int y = i * RowHeight;

            TextRenderer.DrawText(g, $"{i + 1}.", Font, new Rectangle(0, y, RankWidth, RowHeight), DarkTheme.TextMuted, flags);
            TextRenderer.DrawText(g, stat.KeyName, DarkTheme.SectionFont, new Rectangle(RankWidth, y, NameWidth - 6, RowHeight), ForeColor, flags);

            // Arka plan çubuğu ve sayıyla orantılı dolu çubuk
            var track = new RectangleF(barLeft, y + RowHeight / 2f - 5, barMaxWidth, 10);
            float fillWidth = Math.Max(10, barMaxWidth * stat.Count / (float)max);
            var bar = new RectangleF(track.X, track.Y, fillWidth, track.Height);

            using (GraphicsPath trackPath = DarkButton.CreateRoundedRectangle(track, 5))
            using (var trackBrush = new SolidBrush(DarkTheme.Border))
                g.FillPath(trackBrush, trackPath);

            using (GraphicsPath barPath = DarkButton.CreateRoundedRectangle(bar, 5))
            using (var barBrush = new SolidBrush(i == 0 ? DarkTheme.KeyDownColor : DarkTheme.BarColor))
                g.FillPath(barBrush, barPath);

            TextRenderer.DrawText(g, stat.Count.ToString(), Font,
                new Rectangle(Width - CountWidth, y, CountWidth, RowHeight), ForeColor,
                flags | TextFormatFlags.Right);
        }
    }
}
