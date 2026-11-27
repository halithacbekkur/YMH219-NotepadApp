using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp;

/// <summary>Notları List&lt;Not&gt; olarak tutar; JSON'a kaydeder/yükler ve .txt'ye aktarır.</summary>
public class NotDeposu
{
    private static readonly JsonSerializerOptions Secenekler = new() { WriteIndented = true };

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

    public void Yukle()
    {
        Uyari = null;
        Notlar = new List<Not>();
        if (!File.Exists(DosyaYolu)) return; // ilk açılış: eksik dosya hata değildir

        try
        {
            string json = File.ReadAllText(DosyaYolu, Encoding.UTF8);
            Notlar = JsonSerializer.Deserialize<List<Not>>(json) ?? new List<Not>();
        }
        catch (JsonException)
        {
            // Bozuk dosyayı yedekle, boş listeyle devam et
            try { File.Move(DosyaYolu, DosyaYolu + ".bozuk", true); } catch (IOException) { }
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

    public Not Ekle(string baslik, string icerik)
    {
        var not = new Not { Baslik = baslik, Icerik = icerik };
        Notlar.Add(not);
        return not;
    }

    public void Guncelle(Not not, string baslik, string icerik)
    {
        not.Baslik = baslik;
        not.Icerik = icerik;
        not.DuzenlemeTarihi = DateTime.Now;
    }

    public void Sil(Not not) => Notlar.Remove(not);

    public IEnumerable<Not> Ara(string metin) =>
        string.IsNullOrWhiteSpace(metin)
            ? Notlar
            : Notlar.Where(n => n.Baslik.Contains(metin, StringComparison.CurrentCultureIgnoreCase)
                             || n.Icerik.Contains(metin, StringComparison.CurrentCultureIgnoreCase));

    /// <summary>Notu .txt olarak dışa aktarır. Başarılıysa null, değilse hata mesajı.</summary>
    public static string? TxtOlarakAktar(Not not, string yol)
    {
        try
        {
            string metin = $"{not.Baslik}{Environment.NewLine}" +
                           $"Oluşturma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}  Düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}" +
                           $"{Environment.NewLine}{Environment.NewLine}{not.Icerik}";
            File.WriteAllText(yol, metin, Encoding.UTF8);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.Message;
        }
    }
}
