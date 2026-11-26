using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace KeyEventLogger.UI;

/// <summary>Kayıt göstergesinin durumları.</summary>
public enum RecordingIndicatorState
{
    /// <summary>Kayıt kapalı.</summary>
    Off,

    /// <summary>Kayıt açık ve pencere odakta; tuşlar yakalanıyor.</summary>
    On,

    /// <summary>Kayıt açık ama pencere odakta değil; tuş yakalanmıyor.</summary>
    Waiting
}

/// <summary>
/// Kaydın açık/kapalı olduğunu renkli nokta ve yazı ile belirgin şekilde gösterir.
/// Kayıt açıkken nokta yanıp söner.
/// </summary>
public class StatusIndicator : Control
{
    private readonly System.Windows.Forms.Timer _pulseTimer;
    private RecordingIndicatorState _state = RecordingIndicatorState.Off;
    private bool _pulseBright = true;

    public StatusIndicator()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        Size = new Size(260, 40);
        Font = new Font("Segoe UI Semibold", 10.5F);

        _pulseTimer = new System.Windows.Forms.Timer { Interval = 600 };
        _pulseTimer.Tick += (_, _) =>
        {
            _pulseBright = !_pulseBright;
            Invalidate();
        };
    }

    /// <summary>Göstergenin durumu.</summary>
    [Category("Appearance")]
    [DefaultValue(RecordingIndicatorState.Off)]
    public RecordingIndicatorState State
    {
        get => _state;
        set
        {
            if (_state == value)
                return;

            _state = value;
            _pulseBright = true;
            // Yanıp sönme yalnızca aktif kayıtta çalışır
            _pulseTimer.Enabled = value == RecordingIndicatorState.On;
            Invalidate();
        }
    }

    /// <summary>Göstergede yazan metin.</summary>
    [Browsable(false)]
    public string StateText => _state switch
    {
        RecordingIndicatorState.On => "KAYIT AÇIK",
        RecordingIndicatorState.Waiting => "KAYIT AÇIK · ODAK YOK",
        _ => "KAYIT KAPALI"
    };

    private Color StateColor => _state switch
    {
        RecordingIndicatorState.On => DarkTheme.RecordingOn,
        RecordingIndicatorState.Waiting => DarkTheme.Waiting,
        _ => DarkTheme.RecordingOff
    };

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        Color background = Parent?.BackColor ?? DarkTheme.Background;
        g.Clear(background);

        Color color = StateColor;
        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

        // Hap şeklinde zemin: durum renginin koyu tonu
        using (GraphicsPath path = DarkButton.CreateRoundedRectangle(bounds, (Height - 1) / 2f))
        using (var fill = new SolidBrush(Blend(color, background, 0.18f)))
        using (var border = new Pen(Blend(color, background, 0.65f), 1.2f))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }

        // Durum noktası (kayıt açıkken yanıp söner)
        const int dot = 14;
        int dotX = 16;
        int dotY = (Height - dot) / 2;
        Color dotColor = _pulseBright ? color : Blend(color, background, 0.35f);
        using (var halo = new SolidBrush(Color.FromArgb(60, color)))
            g.FillEllipse(halo, dotX - 4, dotY - 4, dot + 8, dot + 8);
        using (var dotBrush = new SolidBrush(dotColor))
            g.FillEllipse(dotBrush, dotX, dotY, dot, dot);

        var textRect = new Rectangle(dotX + dot + 12, 0, Width - (dotX + dot + 12) - 10, Height);
        TextRenderer.DrawText(g, StateText, Font, textRect, ControlPaint.Light(color, 0.6f),
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    // İki rengi verilen orana göre karıştırır (amount: ön plan rengin payı)
    private static Color Blend(Color foreground, Color background, float amount)
    {
        int r = (int)(foreground.R * amount + background.R * (1 - amount));
        int g = (int)(foreground.G * amount + background.G * (1 - amount));
        int b = (int)(foreground.B * amount + background.B * (1 - amount));
        return Color.FromArgb(r, g, b);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _pulseTimer.Dispose();
        base.Dispose(disposing);
    }
}
