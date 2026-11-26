using KeyEventLogger.Services;
using KeyEventLogger.UI;

namespace KeyEventLogger;

/// <summary>
/// Ana pencere: kullanıcı etkileşimini yönetir, iş mantığını servislere bırakır.
/// </summary>
public partial class MainForm : Form
{
    private const string AppTitle = "Key Event Logger";

    private readonly KeyEventRecorder _recorder = new();

    public MainForm()
    {
        InitializeComponent();
        ApplyTheme();

        _recorder.RecordingStateChanged += (_, _) => UpdateUi();

        UpdateUi();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        WindowThemeHelper.ApplyDarkTitleBar(this);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        WindowThemeHelper.ApplyDarkScrollBars(logListBox);
        AlignColumnHeaders();
        logListBox.Focus();
    }

    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        AlignColumnHeaders();
    }

    // Sütun başlıkları, listedeki çizim konumlarıyla (DPI ölçekli) hizalanır
    private void AlignColumnHeaders()
    {
        lblColTime.Left = logListBox.ScaleColumn(LogListBox.TimeColumnX);
        lblColEvent.Left = logListBox.ScaleColumn(LogListBox.EventColumnX);
        lblColKey.Left = logListBox.ScaleColumn(LogListBox.KeyColumnX);
    }

    // ---------- Buton olayları ----------

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        _recorder.Start();
        logListBox.Focus();
        SetStatus("Kayıt başladı. Bu pencere odaktayken basılan tuşlar listelenir.");
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _recorder.Stop();
        SetStatus("Kayıt durduruldu.");
    }

    // ---------- Arayüz güncelleme ----------

    /// <summary>Butonları, göstergeyi ve başlığı kayıt durumuna göre günceller.</summary>
    private void UpdateUi()
    {
        bool recording = _recorder.IsRecording;
        bool hasEntries = _recorder.Entries.Count > 0;

        btnStart.Enabled = !recording;
        btnStop.Enabled = recording;
        btnClear.Enabled = hasEntries;
        btnSave.Enabled = hasEntries;

        statusIndicator.State = recording ? RecordingIndicatorState.On : RecordingIndicatorState.Off;
        Text = $"{AppTitle} — {statusIndicator.StateText}";
    }

    private void SetStatus(string message) => lblStatus.Text = message;

    /// <summary>Koyu tema renk ve yazı tiplerini kontrollere uygular.</summary>
    private void ApplyTheme()
    {
        BackColor = DarkTheme.Background;
        ForeColor = DarkTheme.Text;
        Font = DarkTheme.BaseFont;

        headerPanel.BackColor = DarkTheme.Surface;
        lblTitle.Font = DarkTheme.TitleFont;
        lblTitle.ForeColor = DarkTheme.Text;
        lblSubtitle.ForeColor = DarkTheme.TextMuted;

        toolbarPanel.BackColor = DarkTheme.Background;
        contentPanel.BackColor = DarkTheme.Background;
        spacerPanel.BackColor = DarkTheme.Background;

        footerPanel.BackColor = DarkTheme.Surface;
        lblStatus.ForeColor = DarkTheme.TextMuted;

        logPanel.BackColor = DarkTheme.Surface;
        logHeaderPanel.BackColor = DarkTheme.Surface;
        logHeaderLine.BackColor = DarkTheme.Border;
        lblLogTitle.Font = DarkTheme.SectionFont;
        lblLogCount.ForeColor = DarkTheme.TextMuted;
        foreach (Label column in new[] { lblColTime, lblColEvent, lblColKey })
        {
            column.Font = DarkTheme.CaptionFont;
            column.ForeColor = DarkTheme.TextMuted;
        }

        statsPanel.BackColor = DarkTheme.Surface;
        statsLine.BackColor = DarkTheme.Border;
        lblStatsTitle.Font = DarkTheme.SectionFont;
        lblTotalKeysCaption.Font = DarkTheme.CaptionFont;
        lblTotalKeysCaption.ForeColor = DarkTheme.TextMuted;
        lblTotalKeys.Font = DarkTheme.BigNumberFont;
        lblTotalKeys.ForeColor = DarkTheme.KeyDownColor;
        lblTotalEvents.ForeColor = DarkTheme.TextMuted;
        lblTopKeysCaption.Font = DarkTheme.CaptionFont;
        lblTopKeysCaption.ForeColor = DarkTheme.TextMuted;
        lblPrivacyNote.BackColor = DarkTheme.SurfaceAlt;
        lblPrivacyNote.ForeColor = DarkTheme.TextMuted;
        lblPrivacyNote.Font = new Font("Segoe UI", 8.5F);
    }
}
