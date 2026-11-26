# YMH219 – Key Event Logger (Eğitsel Keylogger)

Windows Forms ile geliştirilmiş, **yalnızca kendi penceresi odaktayken** basılan tuşların olaylarını (KeyDown / KeyUp) yakalayıp
"saat – olay – tuş" biçiminde listeleyen eğitsel bir masaüstü uygulamasıdır. Kayıtlar istenirse yerel bir `.txt` dosyasına
kaydedilebilir. Amaç; klavye olaylarının nasıl yakalandığını, olay bilgisinin nesne tabanlı bir yapıda nasıl işlendiğini ve
dosya işlemlerini göstermektir.

> **Kapsam ve güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı değildir. Global keyboard hook, gizli/arka plan
> çalışma, başlangıçta otomatik çalışma, parola/kimlik bilgisi yakalama, başka uygulamalardan veri toplama ve ağ üzerinden
> veri gönderme **yoktur**. Pencere odağı kaybettiğinde kayıt otomatik olarak askıya alınır.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 8 | `net8.0-windows`, `RollForward=Major` (daha yeni .NET çalışma zamanlarında da açılır) |
| Windows Forms | Form kontrolleri, `KeyPreview`, `KeyDown`/`KeyUp` olayları, özel çizim (owner-draw) kontroller |
| System.IO | `StreamWriter` ile UTF-8 `.txt` dosyası yazma |
| NuGet paketleri | **Yok** – yalnızca .NET'in standart kütüphaneleri kullanıldı |

## Kurulum ve Çalıştırma

Gereksinimler: Windows 10/11 ve [.NET 8 SDK](https://dotnet.microsoft.com/download) (veya daha yeni bir SDK).

```bash
git clone https://github.com/yucesuali/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

Visual Studio ile: `KeyEventLogger.sln` dosyasını açın ve **F5** ile çalıştırın.

## Uygulamanın Temel Özellikleri

- **Başlat / Durdur:** Kayıt durumu butonlarla kontrol edilir. Butonlar duruma göre aktif/pasif olur
  (kayıt açıkken *Başlat* pasif, kapalıyken *Durdur* pasif; kayıt yokken *Temizle* ve *Kaydet* pasif).
- **Olay listesi:** Her olay `saat – olay – tuş` biçiminde (milisaniye hassasiyetinde) gösterilir.
  KeyDown, KeyUp ve tuş basılı tutulduğunda gelen **KeyDown (tekrar)** olayları farklı renklerle ayrılır.
  Değiştirici tuşlar birleşik gösterilir (ör. `Ctrl + C`, `Shift + M`).
- **Belirgin kayıt göstergesi:** Sağ üstte renkli gösterge – kırmızı **KAYIT KAPALI**, yeşil ve yanıp sönen **KAYIT AÇIK**,
  pencere odakta değilken sarı **KAYIT AÇIK · ODAK YOK**. Pencere başlığı da durumu gösterir.
- **Temizle:** Onay sorulduktan sonra ekrandaki kayıtlar ve istatistikler silinir.
- **Kaydet (.txt):** `SaveFileDialog` ile konum seçilir; kayıtlar ve özet istatistik UTF-8 metin dosyasına yazılır.
  İzin hatası, kilitli dosya gibi durumlarda anlaşılır bir hata mesajı gösterilir, uygulama çökmez.
- **İstatistik:** Toplam tuş sayısı (tekrar olayları hariç), toplam olay sayısı, farklı tuş sayısı ve
  **en sık basılan 5 tuş** çubuk grafikle gösterilir.
- **Koyu tema:** Antrasit / koyu lacivert butonlar (üzerine gelince hafifçe açılır), koyu başlık çubuğu ve kaydırma çubuğu.

### Proje Yapısı

```
YMH219-KeyEventLogger/
├── KeyEventLogger.sln
├── KeyEventLogger/
│   ├── Program.cs                 # Giriş noktası, genel hata yakalama
│   ├── MainForm.cs                # Arayüz olayları (iş mantığı servislerde)
│   ├── MainForm.Designer.cs       # Form düzeni
│   ├── Models/
│   │   ├── KeyEventEntry.cs       # Tek kayıt: saat – olay – tuş
│   │   ├── KeyEventType.cs        # KeyDown / KeyUp
│   │   └── KeyStat.cs             # Tuş + basılma sayısı
│   ├── Services/
│   │   ├── KeyEventRecorder.cs    # Başlat/Durdur/Temizle, tekrar tespiti, olaylar (event)
│   │   ├── KeyStatistics.cs       # Toplam tuş ve en sık tuşlar
│   │   ├── KeyNameFormatter.cs    # Keys değerlerini okunabilir ada çevirir
│   │   └── LogFileService.cs      # StreamWriter ile .txt kaydetme
│   └── UI/
│       ├── DarkTheme.cs           # Renkler ve yazı tipleri
│       ├── DarkButton.cs          # Koyu, hover efektli buton
│       ├── StatusIndicator.cs     # Kayıt durumu göstergesi
│       ├── LogListBox.cs          # Renkli, sütunlu kayıt listesi
│       ├── TopKeysView.cs         # En sık 5 tuş çubuk görünümü
│       └── WindowThemeHelper.cs   # Koyu başlık / kaydırma çubuğu
└── screenshots/
```

### Nasıl Çalışır?

Formun `KeyPreview` özelliği açıktır; böylece odaktaki kontrol ne olursa olsun `KeyDown` ve `KeyUp` olayları önce forma
ulaşır. Form bu olayları `KeyEventRecorder` sınıfına iletir; sınıf kayıt açıksa yeni bir `KeyEventEntry` nesnesi oluşturur,
istatistiği günceller ve `EntryAdded` olayını tetikler. Form bu olayı dinleyerek listeyi ve istatistik panelini günceller.
Pencere etkin değilken (`Deactivate`) hiçbir tuş kaydedilmez.

Örnek `.txt` çıktısı:

```
Key Event Logger – Tuş Olayı Kayıtları
Oluşturulma : 27.11.2026 00:49:59
Toplam olay : 8
Toplam tuş  : 4
--------------------------------------------------
Saat         – Olay             – Tuş
--------------------------------------------------
00:49:16.360 – KeyDown          – K
00:49:16.390 – KeyUp            – K
...
--------------------------------------------------
En sık 5 tuş:
  1. E              1 kez
  ...
```

## Ekran Görüntüleri

**1. Uygulama açılışı – kayıt kapalı**

![Kayıt kapalı](screenshots/screenshot1.png)

**2. Kayıt açık – olay listesi ve istatistikler dolu**

![Kayıt açık, liste ve istatistik](screenshots/screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Tuşlar yalnızca uygulama penceresi odaktayken yakalanır; bu bilinçli bir tasarım kararıdır (güvenlik sınırı).
- `PrintScreen` gibi bazı tuşlar Windows tarafından işlendiği için yalnızca `KeyUp` olayı gelebilir.
- Alt+F4 gibi sistem kısayollarının çalışmaya devam etmesi için Alt kombinasyonları liste gezinmesinden muaf tutulur.
- Noktalama (OEM) tuşlarının adı o anki klavye düzenine göre belirlenir (ör. Türkçe Q klavyede `Ş`, `Ç`).
- Kayıtlar yalnızca bellekte tutulur; kaydedilmeden uygulama kapatılırsa kaybolur.
- İsteğe bağlı geliştirme olarak tarih/saat aralığına göre filtreleme eklenebilir.

## Öğrenci

**Muhammed Ali Yücesu – 250541065**

Nesne Tabanlı Programlama (YMH 219) – Ek Uygulama Ödevi 4
