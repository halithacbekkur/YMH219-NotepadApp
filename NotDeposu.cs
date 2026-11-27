using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp;

public enum FiltreTuru { Tumu, Sabit, Kategori, Cop }

public enum Siralama { SonDuzenlenen, AZ, Olusturma }

/// <summary>Notları List&lt;Not&gt; olarak tutar; JSON'a kaydeder/yükler, filtreler, çöp kutusu ve içe/dışa aktarma işlemlerini yapar.</summary>
public class NotDeposu
{
    private static readonly JsonSerializerOptions Secenekler = new() { WriteIndented = true };

    public static readonly string[] VarsayilanKategoriler = { "Genel", "Ders", "Proje", "Kişisel", "Fikir" };

    public string DosyaYolu { get; }
    public List<Not> Notlar { get; private set; } = new();

    /// <summary>Yükleme sırasında oluşan uyarı (dosya bozuksa vb.). Yoksa null.</summary>
    public string? Uyari { get; private set; }

    public NotDeposu(string? dosyaYolu = null)
    {
        DosyaYolu = dosyaYolu ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp", "notlar.json");
    }

    // ---------- Kaydetme / yükleme ----------

    public void Yukle()
    {
        Uyari = null;
        Notlar = new List<Not>();
        if (!File.Exists(DosyaYolu)) return; // ilk açılış: eksik dosya hata değildir

        try
        {
            string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);
            Notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
            foreach (var n in Notlar)
                if (string.IsNullOrWhiteSpace(n.Kategori)) n.Kategori = "Genel";
        }
        catch (JsonException)
        {
            // Bozuk dosyayı yedekle, boş listeyle devam et
            try { File.Move(DosyaYolu, DosyaYolu + ".bozuk", true); } catch (IOException) { }
            Notlar = new List<Not>();
            Uyari = "Not dosyası bozuk olduğu için okunamadı. Yedeği '.bozuk' uzantısıyla saklandı; boş liste ile başlandı.";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Uyari = "Not dosyası okunamadı: " + ex.Message;
        }
    }

    /// <summary>Başarılıysa null, değilse hata mesajı döner.</summary>
    public string? Kaydet()
    {
        try
        {
            string? klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
            File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(Notlar, Secenekler), Encoding.UTF8);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.Message;
        }
    }

    // ---------- Not işlemleri ----------

    public Not Ekle(string baslik, string icerik, string kategori = "Genel")
    {
        var not = new Not { Baslik = baslik, Icerik = icerik, Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori };
        Notlar.Add(not);
        return not;
    }

    public void Guncelle(Not not, string baslik, string icerik, string? rtf = null)
    {
        not.Baslik = baslik;
        not.Icerik = icerik;
        if (rtf != null) not.Rtf = rtf;
        not.DuzenlemeTarihi = DateTime.Now;
    }

    public void KategoriDegistir(Not not, string kategori)
    {
        not.Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori.Trim();
        not.DuzenlemeTarihi = DateTime.Now;
    }

    public void SabitDegistir(Not not) => not.Sabit = !not.Sabit;

    /// <summary>Notu Çöp Kutusu'na taşır (geri yüklenebilir).</summary>
    public void CopeTasi(Not not)
    {
        not.Silindi = true;
        not.Sabit = false;
    }

    public void GeriYukle(Not not) => not.Silindi = false;

    /// <summary>Notu kalıcı olarak siler.</summary>
    public void Sil(Not not) => Notlar.Remove(not);

    // ---------- Listeleme / filtreleme ----------

    public IEnumerable<string> Kategoriler() =>
        VarsayilanKategoriler
            .Concat(Notlar.Where(n => !n.Silindi).Select(n => n.Kategori))
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Distinct(StringComparer.CurrentCultureIgnoreCase);

    private IEnumerable<Not> Filtrele(FiltreTuru tur, string? kategori) => tur switch
    {
        FiltreTuru.Cop => Notlar.Where(n => n.Silindi),
        FiltreTuru.Sabit => Notlar.Where(n => !n.Silindi && n.Sabit),
        FiltreTuru.Kategori => Notlar.Where(n => !n.Silindi &&
            string.Equals(n.Kategori, kategori, StringComparison.CurrentCultureIgnoreCase)),
        _ => Notlar.Where(n => !n.Silindi),
    };

    public int Say(FiltreTuru tur, string? kategori = null) => Filtrele(tur, kategori).Count();

    public IEnumerable<Not> Ara(string metin) =>
        string.IsNullOrWhiteSpace(metin)
            ? Notlar.Where(n => !n.Silindi)
            : Notlar.Where(n => !n.Silindi && Eslesir(n, metin));

    private static bool Eslesir(Not n, string metin) =>
        n.Baslik.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
        || n.Icerik.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
        || n.Kategori.Contains(metin, StringComparison.CurrentCultureIgnoreCase);

    /// <summary>Filtre + arama + sıralama uygular. Sabitlenen notlar her zaman başta gelir.</summary>
    public List<Not> Listele(FiltreTuru tur, string? kategori, string arama, Siralama siralama)
    {
        var liste = Filtrele(tur, kategori);
        if (!string.IsNullOrWhiteSpace(arama)) liste = liste.Where(n => Eslesir(n, arama));

        var sirali = liste.OrderByDescending(n => n.Sabit);
        sirali = siralama switch
        {
            Siralama.AZ => sirali.ThenBy(n => n.Baslik, StringComparer.CurrentCultureIgnoreCase),
            Siralama.Olusturma => sirali.ThenByDescending(n => n.OlusturmaTarihi),
            _ => sirali.ThenByDescending(n => n.DuzenlemeTarihi),
        };
        return sirali.ToList();
    }

    // ---------- İçe / dışa aktarma ----------

    /// <summary>Dosyaya yazar. Başarılıysa null, değilse hata mesajı döner.</summary>
    public static string? DosyaYaz(string yol, string icerik, bool bomluUtf8 = true)
    {
        try
        {
            File.WriteAllText(yol, icerik, new UTF8Encoding(bomluUtf8));
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.Message;
        }
    }

    /// <summary>Notu .txt olarak dışa aktarır. Başarılıysa null, değilse hata mesajı.</summary>
    public static string? TxtOlarakAktar(Not not, string yol)
    {
        string metin = $"{not.Baslik}{Environment.NewLine}" +
                       $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}  Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}" +
                       $"{Environment.NewLine}{Environment.NewLine}{not.Icerik}";
        return DosyaYaz(yol, metin);
    }

    /// <summary>Bir .txt dosyasını yeni not olarak içe aktarır. Hata varsa null döner ve hata mesajı verilir.</summary>
    public Not? TxtIceAktar(string yol, string kategori, out string? hata)
    {
        hata = null;
        try
        {
            string metin = File.ReadAllText(yol, Encoding.UTF8);
            return Ekle(Path.GetFileNameWithoutExtension(yol), metin, kategori);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            hata = ex.Message;
            return null;
        }
    }
}
