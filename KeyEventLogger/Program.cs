namespace KeyEventLogger;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Arayüz iş parçacığında yakalanmayan hatalar kullanıcıya gösterilir, uygulama kapanmaz
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);

        // Diğer iş parçacıklarındaki hatalar için son güvenlik ağı
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                ShowUnexpectedError(ex);
        };

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }

    private static void ShowUnexpectedError(Exception ex)
    {
        MessageBox.Show(
            $"Beklenmeyen bir hata oluştu. İşleminize devam edebilirsiniz.\n\nAyrıntı: {ex.Message}",
            "Key Event Logger", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
