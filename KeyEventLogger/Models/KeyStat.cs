namespace KeyEventLogger.Models;

/// <summary>
/// Bir tuşun kaç kez basıldığını tutan istatistik satırı.
/// </summary>
/// <param name="KeyName">Tuş adı.</param>
/// <param name="Count">Basılma sayısı.</param>
public sealed record KeyStat(string KeyName, int Count);
