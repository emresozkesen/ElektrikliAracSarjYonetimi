using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElektrikliAracSarjYonetimi.Models;

/// <summary>
/// 6. İstasyonların adres ve coğrafi konum bilgilerini tutar.
/// </summary>
[Table("IstasyonKonumlari")]
public class IstasyonKonumu
{
    [Key]
    public int KonumID { get; set; }

    [Required, MaxLength(60)]
    public string Il { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string Ilce { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Adres { get; set; } = string.Empty;

    [Column(TypeName = "decimal(9,6)")]
    public decimal Enlem { get; set; }

    [Column(TypeName = "decimal(9,6)")]
    public decimal Boylam { get; set; }

    public ICollection<Istasyon> Istasyonlar { get; set; } = new List<Istasyon>();
}

/// <summary>
/// 1. Şarj istasyonlarının temel bilgilerini tutar.
/// </summary>
[Table("Istasyonlar")]
public class Istasyon
{
    [Key]
    public int IstasyonID { get; set; }

    [Required, MaxLength(150)]
    public string IstasyonAdi { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string IstasyonDurumu { get; set; } = "Aktif";

    public int IstasyonKonumID { get; set; }

    [MaxLength(500)]
    public string? Aciklama { get; set; }

    [ForeignKey(nameof(IstasyonKonumID))]
    public IstasyonKonumu? Konum { get; set; }

    public IstasyonMap? Harita { get; set; }
    public ICollection<SarjMakinesi> Makineler { get; set; } = new List<SarjMakinesi>();
    public ICollection<FavoriIstasyon> Favorileyenler { get; set; } = new List<FavoriIstasyon>();
}

/// <summary>
/// 5. İstasyon harita bağlantısını tutar (isteğe bağlı).
/// </summary>
[Table("IstasyonMap")]
public class IstasyonMap
{
    [Key]
    public int MapID { get; set; }

    public int IstasyonID { get; set; }

    [Required, MaxLength(500)]
    public string MapLink { get; set; } = string.Empty;

    [ForeignKey(nameof(IstasyonID))]
    public Istasyon? Istasyon { get; set; }
}

/// <summary>
/// 2. Her istasyondaki şarj makinelerini ve anlık durumunu tutar.
/// </summary>
[Table("SarjMakineleri")]
public class SarjMakinesi
{
    [Key]
    public int MakineID { get; set; }

    public int IstasyonID { get; set; }
    public int UrunID { get; set; }

    [Required, MaxLength(50)]
    public string MakineKodu { get; set; } = string.Empty;

    /// <summary>
    /// Boş, Dolu, Şarj Ediyor, Arızalı, Bakımda
    /// </summary>
    [Required, MaxLength(30)]
    public string MakineDurumu { get; set; } = "Boş";

    [ForeignKey(nameof(IstasyonID))]
    public Istasyon? Istasyon { get; set; }

    [ForeignKey(nameof(UrunID))]
    public Urun? Urun { get; set; }

    public ICollection<SarjMakinesiYorumu> Yorumlar { get; set; } = new List<SarjMakinesiYorumu>();
    public ICollection<SarjMakinesiPuanlamasi> Puanlamalar { get; set; } = new List<SarjMakinesiPuanlamasi>();
    public ICollection<SarjIslemi> SarjIslemleri { get; set; } = new List<SarjIslemi>();
    public ICollection<EnerjiTuketimi> EnerjiTuketimleri { get; set; } = new List<EnerjiTuketimi>();
    public ICollection<SarjRezervasyonu> Rezervasyonlar { get; set; } = new List<SarjRezervasyonu>();
    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();
}

/// <summary>
/// 3. Kullanıcıların şarj makineleri hakkındaki yorumlarını tutar.
/// </summary>
[Table("SarjMakinesiYorumlari")]
public class SarjMakinesiYorumu
{
    [Key]
    public int YorumID { get; set; }

    public int MakineID { get; set; }
    public int KullaniciID { get; set; }

    [Required, MaxLength(1000)]
    public string YorumMetni { get; set; } = string.Empty;

    public DateTime YorumTarihi { get; set; } = DateTime.Now;
    public int BegeniSayisi { get; set; }
    public int BegenmemeSayisi { get; set; }

    [ForeignKey(nameof(MakineID))]
    public SarjMakinesi? Makine { get; set; }

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }
}

/// <summary>
/// 4. Her kullanıcının makineye verdiği puanı tutar (kullanıcı + makine bazında tekil).
/// </summary>
[Table("SarjMakinesiPuanlamalari")]
public class SarjMakinesiPuanlamasi
{
    [Key]
    public int PuanID { get; set; }

    public int MakineID { get; set; }
    public int KullaniciID { get; set; }

    [Range(1, 5)]
    public byte Puan { get; set; }

    public DateTime PuanTarihi { get; set; } = DateTime.Now;

    [ForeignKey(nameof(MakineID))]
    public SarjMakinesi? Makine { get; set; }

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }
}
