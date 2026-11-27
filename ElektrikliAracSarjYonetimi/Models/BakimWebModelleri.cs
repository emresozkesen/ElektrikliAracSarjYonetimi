using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElektrikliAracSarjYonetimi.Models;

/// <summary>
/// 26. Şarj makinelerinin bakım geçmişini tutar.
/// </summary>
[Table("BakimKayitlari")]
public class BakimKaydi
{
    [Key]
    public int BakimID { get; set; }

    public int MakineID { get; set; }
    public DateTime BakimTarihi { get; set; } = DateTime.Now;

    [Required, MaxLength(600)]
    public string BakimAciklamasi { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string BakimSonucu { get; set; } = string.Empty;

    [ForeignKey(nameof(MakineID))]
    public SarjMakinesi? Makine { get; set; }
}

/// <summary>
/// 27. Kullanıcıların müşteri hizmetleri destek taleplerini tutar.
/// </summary>
[Table("MusteriHizmetleri")]
public class MusteriHizmeti
{
    [Key]
    public int DestekID { get; set; }

    public int KullaniciID { get; set; }

    [Required, MaxLength(30)]
    public string DestekNo { get; set; } = string.Empty;

    [Required, MaxLength(1500)]
    public string DestekMetni { get; set; } = string.Empty;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Required, MaxLength(30)]
    public string DestekDurumu { get; set; } = "Açık";

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }
}

/// <summary>
/// 28. Web sitesindeki sıkça sorulan soruları ve cevaplarını tutar.
/// </summary>
[Table("SikcaSorulanSorular")]
public class SikcaSorulanSoru
{
    [Key]
    public int SoruID { get; set; }

    [Required, MaxLength(400)]
    public string SoruMetni { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string CevapMetni { get; set; } = string.Empty;

    public bool YayinDurumu { get; set; } = true;
}

/// <summary>
/// 29. Kullanıcı şikayet ve öneri geri bildirimlerini tutar.
/// </summary>
[Table("SikayetOneriler")]
public class SikayetOneri
{
    [Key]
    public int SikayetOneriID { get; set; }

    public int KullaniciID { get; set; }

    [Required, MaxLength(1500)]
    public string MesajMetni { get; set; } = string.Empty;

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Required, MaxLength(30)]
    public string Durum { get; set; } = "İnceleniyor";

    [ForeignKey(nameof(KullaniciID))]
    public Kullanici? Kullanici { get; set; }
}

/// <summary>
/// 30. Web sitesindeki duyuruları yönetir.
/// </summary>
[Table("Duyurular")]
public class Duyuru
{
    [Key]
    public int DuyuruID { get; set; }

    [Required, MaxLength(200)]
    public string DuyuruBaslik { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string DuyuruMetni { get; set; } = string.Empty;

    public DateTime YayinTarihi { get; set; } = DateTime.Now;
    public bool YayinDurumu { get; set; } = true;
}
