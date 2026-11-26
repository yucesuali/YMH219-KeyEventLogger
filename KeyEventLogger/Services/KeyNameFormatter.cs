using System.Globalization;
using System.Runtime.InteropServices;

namespace KeyEventLogger.Services;

/// <summary>
/// Windows Forms <see cref="Keys"/> değerlerini okunabilir tuş adlarına çevirir.
/// </summary>
public static class KeyNameFormatter
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    // Enum adı anlaşılır olmayan tuşlar için özel adlar
    private static readonly Dictionary<Keys, string> SpecialNames = new()
    {
        [Keys.ControlKey] = "Ctrl",
        [Keys.LControlKey] = "Ctrl",
        [Keys.RControlKey] = "Ctrl",
        [Keys.ShiftKey] = "Shift",
        [Keys.LShiftKey] = "Shift",
        [Keys.RShiftKey] = "Shift",
        [Keys.Menu] = "Alt",
        [Keys.LMenu] = "Alt",
        [Keys.RMenu] = "Alt",
        [Keys.LWin] = "Win",
        [Keys.RWin] = "Win",
        [Keys.Apps] = "Menü",
        [Keys.Return] = "Enter",
        [Keys.Back] = "Backspace",
        [Keys.Space] = "Space",
        [Keys.Escape] = "Esc",
        [Keys.Tab] = "Tab",
        [Keys.Capital] = "CapsLock",
        [Keys.NumLock] = "NumLock",
        [Keys.Scroll] = "ScrollLock",
        [Keys.Snapshot] = "PrintScreen",
        [Keys.Pause] = "Pause",
        [Keys.Insert] = "Insert",
        [Keys.Delete] = "Delete",
        [Keys.Home] = "Home",
        [Keys.End] = "End",
        [Keys.PageUp] = "PageUp",
        [Keys.PageDown] = "PageDown",
        [Keys.Left] = "Sol Ok",
        [Keys.Right] = "Sağ Ok",
        [Keys.Up] = "Yukarı Ok",
        [Keys.Down] = "Aşağı Ok",
        [Keys.Multiply] = "Num *",
        [Keys.Add] = "Num +",
        [Keys.Subtract] = "Num -",
        [Keys.Divide] = "Num /",
        [Keys.Decimal] = "Num ,"
    };

    /// <summary>
    /// Tuşu, basılı değiştirici tuşlarla birlikte biçimlendirir (ör. "Ctrl + Shift + S").
    /// </summary>
    public static string Format(Keys keyData)
    {
        Keys keyCode = keyData & Keys.KeyCode;
        string keyName = FormatKey(keyCode);

        // Tuşun kendisi değiştirici ise ("Ctrl" gibi) önek eklenmez
        if (IsModifierKey(keyCode))
            return keyName;

        var parts = new List<string>(4);
        if (keyData.HasFlag(Keys.Control)) parts.Add("Ctrl");
        if (keyData.HasFlag(Keys.Shift)) parts.Add("Shift");
        if (keyData.HasFlag(Keys.Alt)) parts.Add("Alt");
        parts.Add(keyName);

        return string.Join(" + ", parts);
    }

    /// <summary>
    /// Yalnızca tuşun adını döndürür (değiştiriciler olmadan). İstatistikte kullanılır.
    /// </summary>
    public static string FormatKey(Keys keyCode)
    {
        keyCode &= Keys.KeyCode;

        if (SpecialNames.TryGetValue(keyCode, out string? name))
            return name;

        // Üst sıradaki rakamlar: D0..D9 -> 0..9
        if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
            return ((char)('0' + (keyCode - Keys.D0))).ToString();

        // Sayısal tuş takımı: NumPad0..NumPad9 -> Num 0..Num 9
        if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
            return "Num " + (keyCode - Keys.NumPad0);

        // Noktalama / OEM tuşları klavye düzenine göre değişir (ör. Türkçe Ş, Ç, İ)
        string? oemChar = TryGetLayoutCharacter(keyCode);
        if (oemChar != null)
            return oemChar;

        return keyCode.ToString();
    }

    /// <summary>Ctrl, Shift, Alt veya Win tuşu mu?</summary>
    public static bool IsModifierKey(Keys keyCode) =>
        keyCode is Keys.ControlKey or Keys.LControlKey or Keys.RControlKey
            or Keys.ShiftKey or Keys.LShiftKey or Keys.RShiftKey
            or Keys.Menu or Keys.LMenu or Keys.RMenu
            or Keys.LWin or Keys.RWin;

    // OEM tuşlarının o anki klavye düzenindeki karakterini bulur
    private static string? TryGetLayoutCharacter(Keys keyCode)
    {
        if (!keyCode.ToString().StartsWith("Oem", StringComparison.Ordinal))
            return null;

        try
        {
            uint result = NativeMethods.MapVirtualKey((uint)keyCode, NativeMethods.MAPVK_VK_TO_CHAR);
            char c = (char)(result & 0x7FFF);
            return c == '\0' ? null : char.ToUpper(c, Turkish).ToString();
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            return null;
        }
    }

    private static class NativeMethods
    {
        public const uint MAPVK_VK_TO_CHAR = 2;

        // Yalnızca bir tuş kodunu karaktere çevirir; klavye dinleme (hook) yapmaz.
        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);
    }
}
