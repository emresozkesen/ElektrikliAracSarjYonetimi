using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElektrikliAracSarjYonetimi.Models;

/// <summary>
/// 18. Sistemin temel şarj işlemi kayıtlarını tutar.
/// </summary>
[Table("SarjIslemleri")]
public class SarjIslemi
{
    [Key]
    public int SarjIslemiID { get; set; }

    public int KullaniciID { get; set; }
    public int AracID { get; set; }
    public int MakineID { get; set; }

    public DateTime BaslangicTarihi { get; set; } = DateTime.Now;
    public DateTime? BitisTarihi { get; set; }

    [Column(TypeName = "decimal(10,3)")]
    public decimal TuketilenEnerjiKWh { get; set; }

    [Required, MaxLength(30)]
    public string IslemDurumu { get; set; } = "Devam Ediyor";

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }

    [ForeignKey(nameof(AracID))]
    public Arac? Arac { get; set; }

    [ForeignKey(nameof(MakineID))]
    public SarjMakinesi? Makine { get; set; }

    public ICollection<AracSarjTakip> TakipKayitlari { get; set; } = new List<AracSarjTakip>();
    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
    public ICollection<Fatura> Faturalar { get; set; } = new List<Fatura>();
}

/// <summary>
/// 16. Devam eden şarj işleminin anlık durumunu izler.
/// </summary>
[Table("AracSarjTakip")]
public class AracSarjTakip
{
    [Key]
    public int TakipID { get; set; }

    public int SarjIslemiID { get; set; }

    [Range(0, 100)]
    public byte AnlikSarjYuzdesi { get; set; }

    /// <summary>
    /// Dakika cinsinden tahmini tamamlanma süresi.
    /// </summary>
    public int TahminiTamamlanmaSuresi { get; set; }

    public DateTime OlcumTarihi { get; set; } = DateTime.Now;

    [ForeignKey(nameof(SarjIslemiID))]
    public SarjIslemi? SarjIslemi { get; set; }
}

/// <summary>
/// 19. Makine bazında dönemsel enerji tüketim ölçümlerini tutar.
/// </summary>
[Table("EnerjiTuketimi")]
public class EnerjiTuketimi
{
    [Key]
    public int EnerjiTuketimiID { get; set; }

    public int MakineID { get; set; }
    public DateTime OlcumTarihi { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(12,3)")]
    public decimal TuketilenEnerjiKWh { get; set; }

    [ForeignKey(nameof(MakineID))]
    public SarjMakinesi? Makine { get; set; }
}

/// <summary>
/// 20. Şarj hizmeti için geçerli kWh birim fiyatlarını tutar.
/// </summary>
[Table("EnerjiTarifeleri")]
public class EnerjiTarifesi
{
    [Key]
    public int TarifeID { get; set; }

    [Required, MaxLength(120)]
    public string TarifeAdi { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,4)")]
    public decimal BirimFiyatKWh { get; set; }

    public DateTime BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }
}

/// <summary>
/// 23. Desteklenen ödeme yöntemlerini tanımlar.
/// </summary>
[Table("OdemeYontemleri")]
public class OdemeYontemi
{
    [Key]
    public int OdemeYontemiID { get; set; }

    [Required, MaxLength(80)]
    public string OdemeYontemiAdi { get; set; } = string.Empty;

    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
}

/// <summary>
/// 21. Şarj işlemlerine ait ödemeleri ve durumlarını tutar.
/// </summary>
[Table("Odemeler")]
public class Odeme
{
    [Key]
    public int OdemeID { get; set; }

    public int SarjIslemiID { get; set; }
    public DateTime OdemeTarihi { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Tutar { get; set; }

    [Required, MaxLength(30)]
    public string OdemeDurumu { get; set; } = "Bekliyor";

    public int OdemeYontemiID { get; set; }

    [ForeignKey(nameof(SarjIslemiID))]
    public SarjIslemi? SarjIslemi { get; set; }

    [ForeignKey(nameof(OdemeYontemiID))]
    public OdemeYontemi? OdemeYontemi { get; set; }

    public ICollection<OdemeDetayi> Detaylar { get; set; } = new List<OdemeDetayi>();
}

/// <summary>
/// 22. Ödeme sağlayıcı referansı ve maskelenmiş kart bilgisini tutar (CVV ve açık kart no tutulmaz).
/// </summary>
[Table("OdemeDetaylari")]
public class OdemeDetayi
{
    [Key]
    public int OdemeDetayID { get; set; }

    public int OdemeID { get; set; }

    [Required, MaxLength(120)]
    public string OdemeSaglayiciReferansi { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string KartMarkasi { get; set; } = string.Empty;

    [Required, MaxLength(25)]
    public string MaskelenmisKartNumarasi { get; set; } = string.Empty;

    [ForeignKey(nameof(OdemeID))]
    public Odeme? Odeme { get; set; }
}

/// <summary>
/// 24. Her şarj işleminin faturasını tutar.
/// </summary>
[Table("Faturalar")]
public class Fatura
{
    [Key]
    public int FaturaID { get; set; }

    public int SarjIslemiID { get; set; }
    public DateTime FaturaTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// Dakika cinsinden kullanım süresi.
    /// </summary>
    public int KullanimSuresi { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Tutar { get; set; }

    [ForeignKey(nameof(SarjIslemiID))]
    public SarjIslemi? SarjIslemi { get; set; }
}

/// <summary>
/// 25. Şarj makinesi rezervasyonlarını tutar.
/// </summary>
[Table("SarjRezervasyonlari")]
public class SarjRezervasyonu
{
    [Key]
    public int RezervasyonID { get; set; }

    public int KullaniciID { get; set; }
    public int MakineID { get; set; }

    public DateTime BaslangicTarihi { get; set; }
    public DateTime BitisTarihi { get; set; }

    [Required, MaxLength(30)]
    public string RezervasyonDurumu { get; set; } = "Aktif";

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }

    [ForeignKey(nameof(MakineID))]
    public SarjMakinesi? Makine { get; set; }
}
