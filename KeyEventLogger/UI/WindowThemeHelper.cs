using System.Runtime.InteropServices;

namespace KeyEventLogger.UI;

/// <summary>
/// Pencere başlık çubuğunu ve kaydırma çubuklarını koyu temaya uyarlar.
/// Desteklenmeyen Windows sürümlerinde sessizce varsayılan görünüm kalır.
/// </summary>
internal static class WindowThemeHelper
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hwnd, string subAppName, string? subIdList);

    /// <summary>Başlık çubuğunu koyu yapar (Windows 10 20H1 ve sonrası).</summary>
    public static void ApplyDarkTitleBar(Form form)
    {
        try
        {
            int enabled = 1;
            DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref enabled, sizeof(int));
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Eski sistemlerde açık başlık çubuğu kalır
        }
    }

    /// <summary>Kontrolün kaydırma çubuklarını koyu yapar.</summary>
    public static void ApplyDarkScrollBars(Control control)
    {
        try
        {
            SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Desteklenmiyorsa varsayılan kaydırma çubuğu kalır
        }
    }
}
