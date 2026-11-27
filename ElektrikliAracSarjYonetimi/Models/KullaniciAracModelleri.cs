using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElektrikliAracSarjYonetimi.Models;

/// <summary>
/// 13. Kullanıcıların temel bilgilerini ve güvenli parola özetini tutar.
/// </summary>
[Table("Kullanicilar")]
public class Kullanici
{
    [Key]
    public int KullaniciID { get; set; }

    [Required, MaxLength(80)]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string KullaniciSoyadi { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string KullaniciTelefon { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string KullaniciEposta { get; set; } = string.Empty;

    [MaxLength(256)]
    public string? ParolaHash { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public ICollection<KullaniciKaydi> KayitSurecleri { get; set; } = new List<KullaniciKaydi>();
    public ICollection<Arac> Araclar { get; set; } = new List<Arac>();
    public ICollection<FavoriIstasyon> FavoriIstasyonlar { get; set; } = new List<FavoriIstasyon>();
    public ICollection<SarjIslemi> SarjIslemleri { get; set; } = new List<SarjIslemi>();
    public ICollection<SarjRezervasyonu> Rezervasyonlar { get; set; } = new List<SarjRezervasyonu>();
    public ICollection<MusteriHizmeti> DestekTalepleri { get; set; } = new List<MusteriHizmeti>();
    public ICollection<SikayetOneri> SikayetOneriler { get; set; } = new List<SikayetOneri>();
    public ICollection<SarjMakinesiYorumu> Yorumlar { get; set; } = new List<SarjMakinesiYorumu>();
    public ICollection<SarjMakinesiPuanlamasi> Puanlamalar { get; set; } = new List<SarjMakinesiPuanlamasi>();
}

/// <summary>
/// 14. Kullanıcı kayıt ve onay sürecini takip eder.
/// </summary>
[Table("KullaniciKayitlari")]
public class KullaniciKaydi
{
    [Key]
    public int KullaniciKayitID { get; set; }

    public int KullaniciID { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    [Required, MaxLength(30)]
    public string OnayDurumu { get; set; } = "Onay Bekliyor";

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }
}

/// <summary>
/// 15. Kullanıcıların elektrikli araçlarını tutar.
/// </summary>
[Table("Araclar")]
public class Arac
{
    [Key]
    public int AracID { get; set; }

    public int KullaniciID { get; set; }

    [Required, MaxLength(100)]
    public string AracModel { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string AracMarkasi { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Plaka { get; set; } = string.Empty;

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }

    public ICollection<SarjIslemi> SarjIslemleri { get; set; } = new List<SarjIslemi>();
}

/// <summary>
/// 17. Kullanıcıların favori istasyonlarını tutar (bileşik birincil anahtar).
/// </summary>
[Table("FavoriIstasyonlar")]
public class FavoriIstasyon
{
    public int KullaniciID { get; set; }
    public int IstasyonID { get; set; }
    public DateTime FavoriyeEklemeTarihi { get; set; } = DateTime.Now;

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }

    [ForeignKey(nameof(IstasyonID))]
    public Istasyon? Istasyon { get; set; }
}
