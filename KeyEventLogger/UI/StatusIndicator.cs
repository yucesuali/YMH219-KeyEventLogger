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
        int dot = LogicalToDeviceUnits(14);
        int halo = LogicalToDeviceUnits(4);
        int dotX = LogicalToDeviceUnits(16);
        int dotY = (Height - dot) / 2;
        Color dotColor = _pulseBright ? color : Blend(color, background, 0.35f);
        using (var haloBrush = new SolidBrush(Color.FromArgb(60, color)))
            g.FillEllipse(haloBrush, dotX - halo, dotY - halo, dot + 2 * halo, dot + 2 * halo);
        using (var dotBrush = new SolidBrush(dotColor))
            g.FillEllipse(dotBrush, dotX, dotY, dot, dot);

        int textLeft = dotX + dot + LogicalToDeviceUnits(12);
        var textRect = new Rectangle(textLeft, 0, Width - textLeft - 10, Height);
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
