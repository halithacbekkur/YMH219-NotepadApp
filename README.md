# YMH219-NotepadApp

**Ad Soyad:** Halid Hacbekkur  
**Öğrenci No:** 250541608  
**Ders:** Nesne Tabanlı Programlama (YMH219)

## Proje Açıklaması
C# / .NET Windows Forms ile geliştirilmiş, modern 3 sütunlu arayüze sahip bir Not Defteri uygulamasıdır. Notlar `Not` sınıfı ile modellenir ve `List<Not>` içinde tutulur; JSON olarak diske kaydedilir ve uygulama açılırken otomatik yüklenir.

Arayüz; Apple Notes, Bear, UpNote ve Simplenote gibi uygulamalardan esinlenmiştir: solda kategoriler, ortada önizlemeli not kartları, sağda zengin metin editörü.

## Kullanılan Teknolojiler
- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Text.Json` (ek NuGet paketi gerekmez)
- `RichTextBox` (biçimlendirme), GDI+ ile özel çizilen not kartları

## Özellikler
**Temel (föy gereksinimleri)**
- Not **ekleme, listeleme, düzenleme, silme** (başlık, içerik, oluşturma ve düzenleme tarihi)
- JSON ile **kalıcı kaydetme**, açılışta **otomatik yükleme** (`%APPDATA%\YMH219-NotepadApp\notlar.json`)
- Seçili notu **.txt (veya .rtf) olarak dışa aktarma**
- Hata yönetimi: dosya yoksa boş başlar, bozuk JSON `.bozuk` olarak yedeklenip uyarı verilir, okuma/yazma hataları kullanıcıya bildirilir

**İsteğe bağlı / ek özellikler**
- **Arama/filtreleme** (başlık, içerik ve kategoride) ve sıralama (son düzenlenen, A-Z, oluşturma tarihi)
- **Kategori** sistemi (hazır kategoriler + yazarak yeni kategori oluşturma) ve kategoriye göre filtreleme
- **RichTextBox biçimlendirme:** kalın, italik, altı çizili, madde işareti, yazı boyutu, metin vurgulama
- **Not sabitleme** (sabit notlar listenin başında kalır)
- **Çöp Kutusu:** silinen notlar önce çöp kutusuna gider; geri yüklenebilir veya kalıcı silinebilir
- **Koyu / Açık tema** (tercih hatırlanır) ve **Odak Modu** (yan panelleri gizler, `F11`)
- **Otomatik kaydetme** (5 sn'de bir, not değişince ve kapanışta)
- **.txt dosyasını not olarak içe aktarma**
- Canlı **kelime / karakter / okuma süresi** sayacı
- Kısayollar: `Ctrl+N` yeni not, `Ctrl+S` kaydet, `Ctrl+F` arama, `Ctrl+B/I/U` biçim, `F11` odak modu

## Kod Yapısı (OOP)
| Dosya | Görev |
|---|---|
| `Not.cs` | Not modeli |
| `NotDeposu.cs` | Liste yönetimi, JSON kaydet/yükle, filtreleme/sıralama, çöp kutusu, içe/dışa aktarma (arayüzden bağımsız iş mantığı) |
| `Tema.cs` | Açık/koyu tema renkleri ve temayı denetimlere uygulama |
| `Form1.cs` | Arayüz, özel kart çizimi ve olay yönetimi |

## Kurulum ve Çalıştırma
1. [.NET 10 SDK](https://dotnet.microsoft.com/download) ve Windows gerekir.
2. Depoyu klonlayın:
   ```
   git clone https://github.com/halithacbekkur/YMH219-NotepadApp.git
   cd YMH219-NotepadApp
   ```
3. Visual Studio ile `YMH219-NotepadApp.csproj` dosyasını açıp **F5** ile çalıştırın veya:
   ```
   dotnet run
   ```

## Ekran Görüntüleri
**Açık tema — kategoriler, not kartları ve biçimlendirilmiş not**

![Ana ekran](screenshots/ana-ekran.png)

**Koyu tema**

![Koyu tema](screenshots/koyu-tema.png)

**Çöp Kutusu (geri yükle / kalıcı sil)**

![Çöp kutusu](screenshots/cop-kutusu.png)

## Bilinen Sınırlamalar
- Yalnızca Windows'ta çalışır.
- Etiket (çoklu tag) yerine tek kategori desteklenir.
- Not senkronizasyonu / bulut desteği yoktur; veriler yerel JSON dosyasında tutulur.
