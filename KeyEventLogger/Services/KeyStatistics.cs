using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Toplam tuş sayısını ve tuş bazında basılma sayılarını tutar.
/// </summary>
public sealed class KeyStatistics
{
    private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);

    /// <summary>Toplam basılan tuş sayısı (tekrar olayları hariç).</summary>
    public int TotalKeyPresses { get; private set; }

    /// <summary>Kaç farklı tuşa basıldığı.</summary>
    public int DistinctKeyCount => _counts.Count;

    /// <summary>Bir tuş basımını istatistiğe ekler.</summary>
    public void Register(string keyName)
    {
        if (string.IsNullOrWhiteSpace(keyName))
            throw new ArgumentException("Tuş adı boş olamaz.", nameof(keyName));

        _counts.TryGetValue(keyName, out int current);
        _counts[keyName] = current + 1;
        TotalKeyPresses++;
    }

    /// <summary>En sık basılan tuşları çoktan aza sıralı döndürür.</summary>
    public IReadOnlyList<KeyStat> GetTopKeys(int count = 5)
    {
        if (count <= 0)
            return Array.Empty<KeyStat>();

        // Eşit sayıda basılan tuşlar alfabetik sıralanır
        return _counts
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Take(count)
            .Select(pair => new KeyStat(pair.Key, pair.Value))
            .ToList();
    }

    /// <summary>Tüm istatistikleri sıfırlar.</summary>
    public void Reset()
    {
        _counts.Clear();
        TotalKeyPresses = 0;
    }
}
