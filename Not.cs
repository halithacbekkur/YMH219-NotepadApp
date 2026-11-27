namespace YMH219_NotepadApp;

/// <summary>Tek bir notu temsil eder.</summary>
public class Not
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Baslik { get; set; } = "";

    /// <summary>Düz metin içerik (arama, önizleme ve TXT aktarımı için).</summary>
    public string Icerik { get; set; } = "";

    /// <summary>Biçimli (RTF) içerik. Eski kayıtlarda null olabilir.</summary>
    public string? Rtf { get; set; }

    public string Kategori { get; set; } = "Genel";
    public bool Sabit { get; set; }

    /// <summary>true ise not Çöp Kutusu'ndadır.</summary>
    public bool Silindi { get; set; }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

    public override string ToString() =>
        string.IsNullOrWhiteSpace(Baslik) ? "(Başlıksız)" : Baslik;
}
