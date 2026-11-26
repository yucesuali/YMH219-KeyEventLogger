namespace KeyEventLogger;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        headerPanel = new Panel();
        statusIndicator = new UI.StatusIndicator();
        lblSubtitle = new Label();
        lblTitle = new Label();
        toolbarPanel = new Panel();
        btnSave = new UI.DarkButton();
        btnClear = new UI.DarkButton();
        btnStop = new UI.DarkButton();
        btnStart = new UI.DarkButton();
        footerPanel = new Panel();
        lblStatus = new Label();
        contentPanel = new Panel();
        logPanel = new Panel();
        logListBox = new UI.LogListBox();
        logHeaderPanel = new Panel();
        logHeaderLine = new Panel();
        lblColKey = new Label();
        lblColEvent = new Label();
        lblColTime = new Label();
        lblLogCount = new Label();
        lblLogTitle = new Label();
        spacerPanel = new Panel();
        statsPanel = new Panel();
        lblPrivacyNote = new Label();
        topKeysView = new UI.TopKeysView();
        lblTopKeysCaption = new Label();
        statsLine = new Panel();
        lblTotalEvents = new Label();
        lblTotalKeys = new Label();
        lblTotalKeysCaption = new Label();
        lblStatsTitle = new Label();
        headerPanel.SuspendLayout();
        toolbarPanel.SuspendLayout();
        footerPanel.SuspendLayout();
        contentPanel.SuspendLayout();
        logPanel.SuspendLayout();
        logHeaderPanel.SuspendLayout();
        statsPanel.SuspendLayout();
        SuspendLayout();
        //
        // headerPanel
        //
        headerPanel.Controls.Add(statusIndicator);
        headerPanel.Controls.Add(lblSubtitle);
        headerPanel.Controls.Add(lblTitle);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Location = new Point(0, 0);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1000, 84);
        headerPanel.TabIndex = 0;
        //
        // statusIndicator
        //
        statusIndicator.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        statusIndicator.Location = new Point(718, 22);
        statusIndicator.Name = "statusIndicator";
        statusIndicator.Size = new Size(266, 40);
        statusIndicator.TabIndex = 2;
        //
        // lblSubtitle
        //
        lblSubtitle.AutoSize = true;
        lblSubtitle.Location = new Point(24, 52);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(470, 17);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Eğitsel klavye olayı kaydedici · Tuşlar yalnızca bu pencere odaktayken yakalanır";
        //
        // lblTitle
        //
        lblTitle.AutoSize = true;
        lblTitle.Location = new Point(20, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(180, 30);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Key Event Logger";
        //
        // toolbarPanel
        //
        toolbarPanel.Controls.Add(btnSave);
        toolbarPanel.Controls.Add(btnClear);
        toolbarPanel.Controls.Add(btnStop);
        toolbarPanel.Controls.Add(btnStart);
        toolbarPanel.Dock = DockStyle.Top;
        toolbarPanel.Location = new Point(0, 84);
        toolbarPanel.Name = "toolbarPanel";
        toolbarPanel.Size = new Size(1000, 68);
        toolbarPanel.TabIndex = 1;
        //
        // btnSave
        //
        btnSave.ColorStyle = UI.DarkButtonStyle.Navy;
        btnSave.Location = new Point(440, 14);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(134, 40);
        btnSave.TabIndex = 3;
        btnSave.Text = "Kaydet (.txt)";
        btnSave.Click += BtnSave_Click;
        //
        // btnClear
        //
        btnClear.Location = new Point(300, 14);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(130, 40);
        btnClear.TabIndex = 2;
        btnClear.Text = "Temizle";
        btnClear.Click += BtnClear_Click;
        //
        // btnStop
        //
        btnStop.Location = new Point(160, 14);
        btnStop.Name = "btnStop";
        btnStop.Size = new Size(130, 40);
        btnStop.TabIndex = 1;
        btnStop.Text = "■  Durdur";
        btnStop.Click += BtnStop_Click;
        //
        // btnStart
        //
        btnStart.ColorStyle = UI.DarkButtonStyle.Navy;
        btnStart.Location = new Point(20, 14);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(130, 40);
        btnStart.TabIndex = 0;
        btnStart.Text = "▶  Başlat";
        btnStart.Click += BtnStart_Click;
        //
        // footerPanel
        //
        footerPanel.Controls.Add(lblStatus);
        footerPanel.Dock = DockStyle.Bottom;
        footerPanel.Location = new Point(0, 630);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(1000, 30);
        footerPanel.TabIndex = 3;
        //
        // lblStatus
        //
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Location = new Point(0, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.Padding = new Padding(16, 0, 16, 0);
        lblStatus.Size = new Size(1000, 30);
        lblStatus.TabIndex = 0;
        lblStatus.Text = "Hazır. Kayda başlamak için \"Başlat\" butonuna basın.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // contentPanel
        //
        contentPanel.Controls.Add(logPanel);
        contentPanel.Controls.Add(spacerPanel);
        contentPanel.Controls.Add(statsPanel);
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.Location = new Point(0, 152);
        contentPanel.Name = "contentPanel";
        contentPanel.Padding = new Padding(20, 0, 20, 16);
        contentPanel.Size = new Size(1000, 478);
        contentPanel.TabIndex = 2;
        //
        // logPanel
        //
        logPanel.Controls.Add(logListBox);
        logPanel.Controls.Add(logHeaderPanel);
        logPanel.Dock = DockStyle.Fill;
        logPanel.Location = new Point(20, 0);
        logPanel.Name = "logPanel";
        logPanel.Size = new Size(668, 462);
        logPanel.TabIndex = 0;
        //
        // logListBox
        //
        logListBox.Dock = DockStyle.Fill;
        logListBox.Location = new Point(0, 66);
        logListBox.Name = "logListBox";
        logListBox.Size = new Size(668, 396);
        logListBox.TabIndex = 0;
        //
        // logHeaderPanel
        //
        logHeaderPanel.Controls.Add(logHeaderLine);
        logHeaderPanel.Controls.Add(lblColKey);
        logHeaderPanel.Controls.Add(lblColEvent);
        logHeaderPanel.Controls.Add(lblColTime);
        logHeaderPanel.Controls.Add(lblLogCount);
        logHeaderPanel.Controls.Add(lblLogTitle);
        logHeaderPanel.Dock = DockStyle.Top;
        logHeaderPanel.Location = new Point(0, 0);
        logHeaderPanel.Name = "logHeaderPanel";
        logHeaderPanel.Size = new Size(668, 66);
        logHeaderPanel.TabIndex = 1;
        //
        // logHeaderLine
        //
        logHeaderLine.Dock = DockStyle.Bottom;
        logHeaderLine.Location = new Point(0, 65);
        logHeaderLine.Name = "logHeaderLine";
        logHeaderLine.Size = new Size(668, 1);
        logHeaderLine.TabIndex = 5;
        //
        // lblColKey
        //
        lblColKey.AutoSize = true;
        lblColKey.Location = new Point(318, 42);
        lblColKey.Name = "lblColKey";
        lblColKey.Size = new Size(28, 13);
        lblColKey.TabIndex = 4;
        lblColKey.Text = "TUŞ";
        //
        // lblColEvent
        //
        lblColEvent.AutoSize = true;
        lblColEvent.Location = new Point(146, 42);
        lblColEvent.Name = "lblColEvent";
        lblColEvent.Size = new Size(36, 13);
        lblColEvent.TabIndex = 3;
        lblColEvent.Text = "OLAY";
        //
        // lblColTime
        //
        lblColTime.AutoSize = true;
        lblColTime.Location = new Point(14, 42);
        lblColTime.Name = "lblColTime";
        lblColTime.Size = new Size(34, 13);
        lblColTime.TabIndex = 2;
        lblColTime.Text = "SAAT";
        //
        // lblLogCount
        //
        lblLogCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLogCount.Location = new Point(468, 10);
        lblLogCount.Name = "lblLogCount";
        lblLogCount.Size = new Size(186, 22);
        lblLogCount.TabIndex = 1;
        lblLogCount.Text = "0 kayıt";
        lblLogCount.TextAlign = ContentAlignment.MiddleRight;
        //
        // lblLogTitle
        //
        lblLogTitle.AutoSize = true;
        lblLogTitle.Location = new Point(12, 10);
        lblLogTitle.Name = "lblLogTitle";
        lblLogTitle.Size = new Size(260, 19);
        lblLogTitle.TabIndex = 0;
        lblLogTitle.Text = "Olay Kayıtları  (saat – olay – tuş)";
        //
        // spacerPanel
        //
        spacerPanel.Dock = DockStyle.Right;
        spacerPanel.Location = new Point(688, 0);
        spacerPanel.Name = "spacerPanel";
        spacerPanel.Size = new Size(12, 462);
        spacerPanel.TabIndex = 1;
        //
        // statsPanel
        //
        statsPanel.Controls.Add(lblPrivacyNote);
        statsPanel.Controls.Add(topKeysView);
        statsPanel.Controls.Add(lblTopKeysCaption);
        statsPanel.Controls.Add(statsLine);
        statsPanel.Controls.Add(lblTotalEvents);
        statsPanel.Controls.Add(lblTotalKeys);
        statsPanel.Controls.Add(lblTotalKeysCaption);
        statsPanel.Controls.Add(lblStatsTitle);
        statsPanel.Dock = DockStyle.Right;
        statsPanel.Location = new Point(700, 0);
        statsPanel.Name = "statsPanel";
        statsPanel.Size = new Size(280, 462);
        statsPanel.TabIndex = 2;
        //
        // lblPrivacyNote
        //
        lblPrivacyNote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblPrivacyNote.Location = new Point(18, 382);
        lblPrivacyNote.Name = "lblPrivacyNote";
        lblPrivacyNote.Padding = new Padding(8, 6, 8, 6);
        lblPrivacyNote.Size = new Size(244, 64);
        lblPrivacyNote.TabIndex = 7;
        lblPrivacyNote.Text = "Yalnızca bu pencere odaktayken çalışır. Global hook, arka plan çalışması ve ağ bağlantısı yoktur.";
        //
        // topKeysView
        //
        topKeysView.Location = new Point(18, 186);
        topKeysView.Name = "topKeysView";
        topKeysView.Size = new Size(244, 170);
        topKeysView.TabIndex = 6;
        //
        // lblTopKeysCaption
        //
        lblTopKeysCaption.AutoSize = true;
        lblTopKeysCaption.Location = new Point(18, 160);
        lblTopKeysCaption.Name = "lblTopKeysCaption";
        lblTopKeysCaption.Size = new Size(80, 13);
        lblTopKeysCaption.TabIndex = 5;
        lblTopKeysCaption.Text = "EN SIK 5 TUŞ";
        //
        // statsLine
        //
        statsLine.Location = new Point(18, 144);
        statsLine.Name = "statsLine";
        statsLine.Size = new Size(244, 1);
        statsLine.TabIndex = 4;
        //
        // lblTotalEvents
        //
        lblTotalEvents.AutoSize = true;
        lblTotalEvents.Location = new Point(18, 114);
        lblTotalEvents.Name = "lblTotalEvents";
        lblTotalEvents.Size = new Size(190, 17);
        lblTotalEvents.TabIndex = 3;
        lblTotalEvents.Text = "Toplam olay: 0  ·  Farklı tuş: 0";
        //
        // lblTotalKeys
        //
        lblTotalKeys.AutoSize = true;
        lblTotalKeys.Location = new Point(12, 62);
        lblTotalKeys.Name = "lblTotalKeys";
        lblTotalKeys.Size = new Size(38, 47);
        lblTotalKeys.TabIndex = 2;
        lblTotalKeys.Text = "0";
        //
        // lblTotalKeysCaption
        //
        lblTotalKeysCaption.AutoSize = true;
        lblTotalKeysCaption.Location = new Point(18, 46);
        lblTotalKeysCaption.Name = "lblTotalKeysCaption";
        lblTotalKeysCaption.Size = new Size(72, 13);
        lblTotalKeysCaption.TabIndex = 1;
        lblTotalKeysCaption.Text = "TOPLAM TUŞ";
        //
        // lblStatsTitle
        //
        lblStatsTitle.AutoSize = true;
        lblStatsTitle.Location = new Point(16, 12);
        lblStatsTitle.Name = "lblStatsTitle";
        lblStatsTitle.Size = new Size(90, 19);
        lblStatsTitle.TabIndex = 0;
        lblStatsTitle.Text = "İstatistikler";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 660);
        Controls.Add(contentPanel);
        Controls.Add(footerPanel);
        Controls.Add(toolbarPanel);
        Controls.Add(headerPanel);
        Font = new Font("Segoe UI", 9.75F);
        KeyPreview = true;
        MinimumSize = new Size(900, 699);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Key Event Logger";
        KeyDown += MainForm_KeyDown;
        KeyUp += MainForm_KeyUp;
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        toolbarPanel.ResumeLayout(false);
        footerPanel.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        logPanel.ResumeLayout(false);
        logHeaderPanel.ResumeLayout(false);
        logHeaderPanel.PerformLayout();
        statsPanel.ResumeLayout(false);
        statsPanel.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel headerPanel;
    private UI.StatusIndicator statusIndicator;
    private Label lblSubtitle;
    private Label lblTitle;
    private Panel toolbarPanel;
    private UI.DarkButton btnSave;
    private UI.DarkButton btnClear;
    private UI.DarkButton btnStop;
    private UI.DarkButton btnStart;
    private Panel footerPanel;
    private Label lblStatus;
    private Panel contentPanel;
    private Panel logPanel;
    private UI.LogListBox logListBox;
    private Panel logHeaderPanel;
    private Panel logHeaderLine;
    private Label lblColKey;
    private Label lblColEvent;
    private Label lblColTime;
    private Label lblLogCount;
    private Label lblLogTitle;
    private Panel spacerPanel;
    private Panel statsPanel;
    private Label lblPrivacyNote;
    private UI.TopKeysView topKeysView;
    private Label lblTopKeysCaption;
    private Panel statsLine;
    private Label lblTotalEvents;
    private Label lblTotalKeys;
    private Label lblTotalKeysCaption;
    private Label lblStatsTitle;
}
