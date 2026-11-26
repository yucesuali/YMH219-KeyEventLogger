using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace KeyEventLogger.UI;

/// <summary>Butonun renk tonu.</summary>
public enum DarkButtonStyle
{
    Anthracite,
    Navy
}

/// <summary>
/// Koyu tonlu, köşeleri yuvarlatılmış buton. Üzerine gelince hafifçe açılır.
/// Odak almaz; böylece basılan tuşlar butona değil kayıt listesine gider
/// (ör. Space tuşu yanlışlıkla butona tıklamaz).
/// </summary>
public class DarkButton : Button
{
    private const int CornerRadius = 6;

    private bool _hover;
    private bool _pressed;
    private DarkButtonStyle _colorStyle = DarkButtonStyle.Anthracite;

    public DarkButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        ForeColor = DarkTheme.Text;
        Font = DarkTheme.ButtonFont;
        Cursor = Cursors.Hand;
    }

    /// <summary>Butonun renk tonu (antrasit veya koyu lacivert).</summary>
    [Category("Appearance")]
    [DefaultValue(DarkButtonStyle.Anthracite)]
    public DarkButtonStyle ColorStyle
    {
        get => _colorStyle;
        set
        {
            _colorStyle = value;
            Invalidate();
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        // Pasif butonda el imleci gösterilmez
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        if (!Enabled)
        {
            _hover = false;
            _pressed = false;
        }
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? DarkTheme.Background);

        Color fill = GetFillColor();
        Color border = Enabled ? ControlPaint.Light(fill, 0.25f) : DarkTheme.Border;

        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using (GraphicsPath path = CreateRoundedRectangle(bounds, CornerRadius))
        using (var brush = new SolidBrush(fill))
        using (var pen = new Pen(border))
        {
            g.FillPath(brush, path);
            g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(g, Text, Font, ClientRectangle,
            Enabled ? ForeColor : DarkTheme.TextDisabled,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    // Duruma göre (pasif / basılı / üzerinde / normal) dolgu rengi
    private Color GetFillColor()
    {
        if (!Enabled)
            return DarkTheme.ButtonDisabled;

        bool navy = _colorStyle == DarkButtonStyle.Navy;
        if (_pressed)
            return navy ? DarkTheme.NavyPressed : DarkTheme.AnthracitePressed;
        if (_hover)
            return navy ? DarkTheme.NavyHover : DarkTheme.AnthraciteHover;
        return navy ? DarkTheme.Navy : DarkTheme.Anthracite;
    }

    internal static GraphicsPath CreateRoundedRectangle(RectangleF r, float radius)
    {
        float d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
