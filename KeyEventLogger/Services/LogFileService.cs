using System.Text;
using KeyEventLogger.Models;

namespace KeyEventLogger.Services;

/// <summary>
/// Kayıtları yerel bir .txt dosyasına yazar. Ağ üzerinden hiçbir veri gönderilmez.
/// </summary>
public sealed class LogFileService
{
    private const int TopKeyCount = 5;

    /// <summary>Kaydetme penceresinde önerilecek dosya adı.</summary>
    public static string CreateDefaultFileName() => $"tus-kayitlari_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

    /// <summary>
    /// Kayıtları ve özet istatistiği dosyaya yazar; yazılan kayıt sayısını döndürür.
    /// Dosya hataları (izin, kilitli dosya vb.) çağırana iletilir.
    /// </summary>
    public int Save(string filePath, IReadOnlyList<KeyEventEntry> entries, KeyStatistics statistics)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Dosya yolu boş olamaz.", nameof(filePath));
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(statistics);
        if (entries.Count == 0)
            throw new InvalidOperationException("Kaydedilecek kayıt bulunmuyor.");

        // UTF-8 (BOM'lu): Türkçe karakterler Not Defteri'nde doğru görünsün
        using var writer = new StreamWriter(filePath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

        writer.WriteLine("Key Event Logger – Tuş Olayı Kayıtları");
        writer.WriteLine($"Oluşturulma : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        writer.WriteLine($"Toplam olay : {entries.Count}");
        writer.WriteLine($"Toplam tuş  : {statistics.TotalKeyPresses}");
        writer.WriteLine(new string('-', 50));
        writer.WriteLine("Saat         – Olay             – Tuş");
        writer.WriteLine(new string('-', 50));

        foreach (KeyEventEntry entry in entries)
            writer.WriteLine(entry.ToLogLine());

        writer.WriteLine(new string('-', 50));
        writer.WriteLine($"En sık {TopKeyCount} tuş:");

        IReadOnlyList<KeyStat> topKeys = statistics.GetTopKeys(TopKeyCount);
        for (int i = 0; i < topKeys.Count; i++)
            writer.WriteLine($"  {i + 1}. {topKeys[i].KeyName,-14} {topKeys[i].Count} kez");

        return entries.Count;
    }
}
