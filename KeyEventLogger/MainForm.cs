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
    private readonly LogFileService _fileService = new();

    // Pencere etkin (odakta) mı? Etkin değilken hiçbir tuş kaydedilmez.
    private bool _windowActive = true;

    public MainForm()
    {
        InitializeComponent();
        ApplyTheme();

        _recorder.RecordingStateChanged += (_, _) => UpdateUi();
        _recorder.EntryAdded += Recorder_EntryAdded;
        _recorder.Cleared += Recorder_Cleared;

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

    // ---------- Odak yönetimi ----------

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        _windowActive = true;
        UpdateUi();
        if (_recorder.IsRecording)
            SetStatus("Pencere odakta: tuş olayları kaydediliyor.");
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        _windowActive = false;

        // Odak gidince bırakılma (KeyUp) olayları gelmez; basılı tuş listesi sıfırlanır
        _recorder.ResetPressedKeys();
        UpdateUi();
        if (_recorder.IsRecording)
            SetStatus("Pencere odakta değil: başka pencerelerdeki tuşlar yakalanmaz.");
    }

    // Sütun başlıkları, listedeki çizim konumlarıyla (DPI ölçekli) hizalanır
    private void AlignColumnHeaders()
    {
        lblColTime.Left = logListBox.ScaleColumn(LogListBox.TimeColumnX);
        lblColEvent.Left = logListBox.ScaleColumn(LogListBox.EventColumnX);
        lblColKey.Left = logListBox.ScaleColumn(LogListBox.KeyColumnX);
    }

    // ---------- Klavye olayları ----------
    // KeyPreview = true olduğundan, odaktaki kontrol ne olursa olsun tuş olayları önce forma gelir.
    // Olaylar yalnızca bu pencere etkinken oluşur; başka uygulamaların tuşları görülmez.

    private void MainForm_KeyDown(object? sender, KeyEventArgs e)
    {
        try
        {
            // Güvenlik sınırı: yalnızca kendi penceremiz etkinken kayıt yapılır
            if (!_windowActive || _recorder.RecordKeyDown(e.KeyData) == null)
                return;

            // Kayıt sırasında tuşun listede gezinme yapmasını engelle (Alt+F4 gibi
            // sistem kısayolları çalışmaya devam etsin diye Alt kombinasyonları bırakılır)
            if (!e.Alt)
                e.SuppressKeyPress = true;
        }
        catch (Exception ex)
        {
            ShowError("Tuş olayı kaydedilirken bir hata oluştu.", ex);
        }
    }

    private void MainForm_KeyUp(object? sender, KeyEventArgs e)
    {
        try
        {
            if (!_windowActive || _recorder.RecordKeyUp(e.KeyData) == null)
                return;

            // Alt veya F10 bırakılınca Windows pencere menüsünü etkinleştirir ve
            // sonraki tuşlar menüye gider; kayıt sırasında bu engellenir
            if (e.KeyCode is Keys.Menu or Keys.F10)
                e.Handled = true;
        }
        catch (Exception ex)
        {
            ShowError("Tuş olayı kaydedilirken bir hata oluştu.", ex);
        }
    }

    // Yeni kayıt listeye eklenir ve liste en alta kaydırılır
    private void Recorder_EntryAdded(object? sender, Models.KeyEventEntry entry)
    {
        logListBox.Items.Add(entry);
        logListBox.ScrollToEnd();
        lblLogCount.Text = $"{_recorder.Entries.Count} kayıt";
        RefreshStatistics();

        // İlk kayıtla birlikte Temizle/Kaydet butonları aktif olur
        if (_recorder.Entries.Count == 1)
            UpdateUi();
    }

    private void Recorder_Cleared(object? sender, EventArgs e)
    {
        logListBox.Items.Clear();
        lblLogCount.Text = "0 kayıt";
        RefreshStatistics();
        UpdateUi();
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

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        if (_recorder.Entries.Count == 0)
            return;

        DialogResult answer = MessageBox.Show(this,
            $"Ekrandaki {_recorder.Entries.Count} kayıt ve istatistikler silinecek. Devam edilsin mi?",
            AppTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
            return;

        _recorder.Clear();
        SetStatus("Kayıtlar temizlendi.");
        logListBox.Focus();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_recorder.Entries.Count == 0)
        {
            SetStatus("Kaydedilecek kayıt yok.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Kayıtları metin dosyasına kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = LogFileService.CreateDefaultFileName(),
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            SetStatus("Kaydetme iptal edildi.");
            return;
        }

        try
        {
            int count = _fileService.Save(dialog.FileName, _recorder.Entries, _recorder.Statistics);
            SetStatus($"{count} kayıt \"{Path.GetFileName(dialog.FileName)}\" dosyasına kaydedildi.");
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowError("Seçilen konuma yazma izniniz yok. Lütfen başka bir klasör seçin.", ex);
        }
        catch (DirectoryNotFoundException ex)
        {
            ShowError("Seçilen klasör bulunamadı.", ex);
        }
        catch (IOException ex)
        {
            ShowError("Dosya yazılamadı. Dosya başka bir programda açık olabilir.", ex);
        }
        catch (Exception ex)
        {
            ShowError("Kayıtlar dosyaya kaydedilemedi.", ex);
        }
        finally
        {
            logListBox.Focus();
        }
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

        statusIndicator.State = !recording
            ? RecordingIndicatorState.Off
            : _windowActive ? RecordingIndicatorState.On : RecordingIndicatorState.Waiting;
        Text = $"{AppTitle} — {statusIndicator.StateText}";
    }

    /// <summary>Toplam tuş sayısını ve en sık 5 tuşu panele yansıtır.</summary>
    private void RefreshStatistics()
    {
        KeyStatistics stats = _recorder.Statistics;
        lblTotalKeys.Text = stats.TotalKeyPresses.ToString();
        lblTotalEvents.Text = $"Toplam olay: {_recorder.Entries.Count}  ·  Farklı tuş: {stats.DistinctKeyCount}";
        topKeysView.SetData(stats.GetTopKeys(5));
    }

    private void SetStatus(string message) => lblStatus.Text = message;

    /// <summary>Hatayı kullanıcıya anlaşılır bir mesajla gösterir; uygulama çalışmaya devam eder.</summary>
    private void ShowError(string message, Exception ex)
    {
        SetStatus("Hata: " + message);
        MessageBox.Show(this, $"{message}\n\nAyrıntı: {ex.Message}", AppTitle,
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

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
