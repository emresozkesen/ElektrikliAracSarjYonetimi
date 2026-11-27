using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElektrikliAracSarjYonetimi.Models;

/// <summary>
/// 10. AC, DC veya ultra hızlı şarj tiplerini tanımlar.
/// </summary>
[Table("SarjTipleri")]
public class SarjTipi
{
    [Key]
    public int SarjTipiID { get; set; }

    [Required, MaxLength(100)]
    public string SarjTipiAdi { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Aciklama { get; set; }

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();
}

/// <summary>
/// 7. Şarj makinesi modellerini ve özelliklerini tanımlar.
/// </summary>
[Table("Urunler")]
public class Urun
{
    [Key]
    public int UrunID { get; set; }

    [Required, MaxLength(150)]
    public string UrunAdi { get; set; } = string.Empty;

    public int SarjTipiID { get; set; }

    /// <summary>
    /// AC veya DC
    /// </summary>
    [Required, MaxLength(10)]
    public string ElektrikTuru { get; set; } = "DC";

    [MaxLength(600)]
    public string? UrunAciklama { get; set; }

    [ForeignKey(nameof(SarjTipiID))]
    public SarjTipi? SarjTipi { get; set; }

    public ICollection<UrunMedia> Medyalar { get; set; } = new List<UrunMedia>();
    public ICollection<UrunFiyati> Fiyatlar { get; set; } = new List<UrunFiyati>();
    public ICollection<SarjMakinesi> Makineler { get; set; } = new List<SarjMakinesi>();
}

/// <summary>
/// 8. Ürün görsellerini ve medya bağlantılarını tutar.
/// </summary>
[Table("UrunMedia")]
public class UrunMedia
{
    [Key]
    public int UrunMediaID { get; set; }

    public int UrunID { get; set; }

    [Required, MaxLength(500)]
    public string MediaLink { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string MediaTuru { get; set; } = "Görsel";

    [ForeignKey(nameof(UrunID))]
    public Urun? Urun { get; set; }
}

/// <summary>
/// 9. Ürün donanım fiyatlarını dönemlere göre tutar.
/// </summary>
[Table("UrunFiyatlari")]
public class UrunFiyati
{
    [Key]
    public int UrunFiyatID { get; set; }

    public int UrunID { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Fiyat { get; set; }

    public DateTime BaslangicTarihi { get; set; }
    public DateTime? BitisTarihi { get; set; }

    [ForeignKey(nameof(UrunID))]
    public Urun? Urun { get; set; }
}

/// <summary>
/// 11. Kampanyaları ve geçerlilik dönemlerini tutar.
/// </summary>
[Table("Kampanyalar")]
public class Kampanya
{
    [Key]
    public int KampanyaID { get; set; }

    [Required, MaxLength(200)]
    public string KampanyaBaslik { get; set; } = string.Empty;

    public DateTime KampanyaBaslangicTarihi { get; set; }
    public DateTime KampanyaBitisTarihi { get; set; }

    [Required, MaxLength(30)]
    public string KampanyaDurumu { get; set; } = "Aktif";

    public ICollection<KampanyaDetayi> Detaylar { get; set; } = new List<KampanyaDetayi>();
}

/// <summary>
/// 12. Kampanya açıklamalarını ve indirim kupon detaylarını tutar.
/// </summary>
[Table("KampanyaDetaylari")]
public class KampanyaDetayi
{
    [Key]
    public int KampanyaDetayID { get; set; }

    public int KampanyaID { get; set; }

    [Required, MaxLength(600)]
    public string KampanyaMetni { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? IndirimKuponKodu { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal IndirimOrani { get; set; }

    [ForeignKey(nameof(KampanyaID))]
    public Kampanya? Kampanya { get; set; }
}
