# YMH219-NotepadApp

**Ad Soyad:** Halid Hacbekkur  
**Öğrenci No:** 250541608  
**Ders:** Nesne Tabanlı Programlama (YMH219)

## Proje Açıklaması
C# / .NET Windows Forms ile geliştirilmiş basit bir Not Defteri uygulamasıdır. Notlar `Not` sınıfı ile modellenir ve `List<Not>` içinde tutulur; JSON olarak diske kaydedilir ve uygulama açılırken otomatik yüklenir.

## Kullanılan Teknolojiler
- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Text.Json` (ek NuGet paketi gerekmez)

## Özellikler
- Not **ekleme, listeleme, düzenleme, silme** (başlık, içerik, oluşturma ve düzenleme tarihi)
- JSON ile **kalıcı kaydetme**, açılışta **otomatik yükleme** (`%APPDATA%\YMH219-NotepadApp\notlar.json`)
- Seçili notu **.txt olarak dışa aktarma**
- **Arama/filtreleme** (başlık ve içerikte)
- **Otomatik kaydetme** (5 sn'de bir, not değiştirilirken seçim değişince ve kapanışta)
- Hata yönetimi: dosya yoksa boş başlar, bozuk JSON `.bozuk` olarak yedeklenip uyarı verilir, yazma/okuma hataları kullanıcıya bildirilir

## Kod Yapısı
| Dosya | Görev |
|---|---|
| `Not.cs` | Not modeli |
| `NotDeposu.cs` | Liste yönetimi, JSON kaydet/yükle, arama, TXT aktarma |
| `Form1.cs` | Arayüz ve olay yönetimi |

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
![Ana ekran](screenshots/ana-ekran.png)
![Not düzenleme](screenshots/ekran-2.png)

## Bilinen Sınırlamalar
- Yalnızca düz metin desteklenir (biçimlendirme yok).
- Kategori/etiket özelliği bulunmaz.
- Yalnızca Windows'ta çalışır.
