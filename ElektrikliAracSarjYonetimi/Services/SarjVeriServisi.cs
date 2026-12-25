using ElektrikliAracSarjYonetimi.Data;
using ElektrikliAracSarjYonetimi.Models;
using Microsoft.EntityFrameworkCore;

namespace ElektrikliAracSarjYonetimi.Services;

public record IstasyonKartDto(
    int IstasyonID,
    string IstasyonAdi,
    string IstasyonDurumu,
    string Il,
    string Ilce,
    string Adres,
    decimal Enlem,
    decimal Boylam,
    string MapLink,
    string Aciklama,
    IReadOnlyList<MakineKartDto> Makineler,
    double OrtalamaPuan,
    int YorumSayisi);

public record MakineKartDto(
    int MakineID,
    string MakineKodu,
    string MakineDurumu,
    string UrunAdi,
    string ElektrikTuru,
    string SarjTipiAdi,
    double OrtalamaPuan);

public record KampanyaKartDto(
    int KampanyaID,
    string Baslik,
    DateTime Baslangic,
    DateTime Bitis,
    string Durum,
    string Metin,
    string? KuponKodu,
    decimal IndirimOrani);

public record UrunKartDto(
    int UrunID,
    string UrunAdi,
    string ElektrikTuru,
    string SarjTipiAdi,
    string Aciklama,
    decimal Fiyat,
    string MediaLink);

public record CanliSarjDto(
    int SarjIslemiID,
    string KullaniciAdSoyad,
    string AracBilgisi,
    string Plaka,
    string MakineKodu,
    string IstasyonAdi,
    decimal TuketilenKWh,
    byte AnlikYuzde,
    int KalanDakika);

public record YorumKartDto(
    int YorumID,
    int MakineID,
    string MakineKodu,
    int IstasyonID,
    string IstasyonAdi,
    string KullaniciAdSoyad,
    string YorumMetni,
    DateTime YorumTarihi,
    int BegeniSayisi,
    int BegenmemeSayisi,
    byte? KullaniciPuani);

public record TabloBilgiDto(
    int Sira,
    string Kategori,
    string TabloAdi,
    string BirincilAnahtar,
    string YabanciAnahtarlar,
    string Aciklama,
    int KayitSayisi);

public class SistemVeriOzeti
{
    public bool VeritabaniBagli { get; set; }
    public string BaglantiBilgisi { get; set; } = string.Empty;
    public IReadOnlyList<IstasyonKartDto> Istasyonlar { get; set; } = [];
    public IReadOnlyList<EnerjiTarifesi> Tarifeler { get; set; } = [];
    public IReadOnlyList<KampanyaKartDto> Kampanyalar { get; set; } = [];
    public IReadOnlyList<UrunKartDto> Urunler { get; set; } = [];
    public IReadOnlyList<Duyuru> Duyurular { get; set; } = [];
    public IReadOnlyList<SikcaSorulanSoru> Sorular { get; set; } = [];
    public IReadOnlyList<CanliSarjDto> CanliSarjlar { get; set; } = [];
    public IReadOnlyList<SarjRezervasyonu> Rezervasyonlar { get; set; } = [];
    public IReadOnlyList<BakimKaydi> Bakimlar { get; set; } = [];
    public IReadOnlyList<SarjMakinesiYorumu> Yorumlar { get; set; } = [];
    public IReadOnlyList<YorumKartDto> YorumKartlari { get; set; } = [];
    public IReadOnlyList<EnerjiTuketimi> EnerjiTuketimleri { get; set; } = [];
    public IReadOnlyList<TabloBilgiDto> TabloSemaListesi { get; set; } = [];

    public int ToplamIstasyon => Istasyonlar.Count(i => i.IstasyonDurumu == "Aktif");
    public int ToplamMakine => Istasyonlar.Sum(i => i.Makineler.Count);
    public int MusaitMakine => Istasyonlar
        .Where(i => i.IstasyonDurumu == "Aktif")
        .SelectMany(i => i.Makineler)
        .Count(m => m.MakineDurumu == "Boş");
    public decimal ToplamEnerjiKWh => EnerjiTuketimleri.Sum(e => e.TuketilenEnerjiKWh);
}

public class SarjVeriServisi
{
    private readonly SarjYonetimDbContext _db;

    public SarjVeriServisi(SarjYonetimDbContext db)
    {
        _db = db;
    }

    public async Task<SistemVeriOzeti> GetOverviewAsync(CancellationToken ct = default)
    {
        try
        {
            await DbSeeder.InitializeAsync(_db, ct);
            return await LoadFromDatabaseAsync(ct);
        }
        catch
        {
            // MSSQL sunucusu henüz başlatılmadıysa uygulama örnek veriyle sorunsuz açılır.
        }

        return BuildFallbackData("Demo Modu (MSSQL bağlantısı bekleniyor)");
    }

    private async Task<SistemVeriOzeti> LoadFromDatabaseAsync(CancellationToken ct)
    {
        var istasyonRaw = await _db.Istasyonlar
            .Include(i => i.Konum)
            .Include(i => i.Harita)
            .Include(i => i.Makineler).ThenInclude(m => m.Urun).ThenInclude(u => u!.SarjTipi)
            .Include(i => i.Makineler).ThenInclude(m => m.Puanlamalar)
            .Include(i => i.Makineler).ThenInclude(m => m.Yorumlar)
            .AsNoTracking()
            .ToListAsync(ct);

        var istasyonlar = istasyonRaw.Select(i =>
        {
            // Hiç puan yoksa 0 gönderilir, sayfada "Puan yok" yazılır.
            var makineler = i.Makineler.Select(m => new MakineKartDto(
                m.MakineID,
                m.MakineKodu,
                m.MakineDurumu,
                m.Urun?.UrunAdi ?? "Şarj Ünitesi",
                m.Urun?.ElektrikTuru ?? "DC",
                m.Urun?.SarjTipi?.SarjTipiAdi ?? "Hızlı Şarj",
                m.Puanlamalar.Any() ? Math.Round(m.Puanlamalar.Average(p => p.Puan), 1) : 0
            )).ToList();

            var tumPuanlar = i.Makineler.SelectMany(m => m.Puanlamalar).ToList();
            var ortPuan = tumPuanlar.Any() ? Math.Round(tumPuanlar.Average(p => p.Puan), 1) : 0;
            var yorumSayisi = i.Makineler.Sum(m => m.Yorumlar.Count);

            return new IstasyonKartDto(
                i.IstasyonID,
                i.IstasyonAdi,
                i.IstasyonDurumu,
                i.Konum?.Il ?? "-",
                i.Konum?.Ilce ?? "-",
                i.Konum?.Adres ?? "-",
                i.Konum?.Enlem ?? 41.0m,
                i.Konum?.Boylam ?? 29.0m,
                i.Harita?.MapLink ?? "#",
                i.Aciklama ?? string.Empty,
                makineler,
                ortPuan,
                yorumSayisi);
        }).ToList();

        var simdi = DateTime.Now;
        var bugun = simdi.Date;

        // Yalnızca bugün geçerli olan tarifeler
        var tarifeler = await _db.EnerjiTarifeleri
            .Where(t => t.BaslangicTarihi <= simdi && (t.BitisTarihi == null || t.BitisTarihi >= bugun))
            .AsNoTracking()
            .OrderBy(t => t.BirimFiyatKWh)
            .ToListAsync(ct);

        // Yalnızca bugün geçerli olan kampanyalar
        var kampanyalar = await _db.Kampanyalar
            .Where(k => k.KampanyaDurumu == "Aktif" &&
                        k.KampanyaBaslangicTarihi <= simdi &&
                        k.KampanyaBitisTarihi >= bugun)
            .AsNoTracking()
            .SelectMany(k => k.Detaylar.DefaultIfEmpty(), (k, d) => new KampanyaKartDto(
                k.KampanyaID,
                k.KampanyaBaslik,
                k.KampanyaBaslangicTarihi,
                k.KampanyaBitisTarihi,
                k.KampanyaDurumu,
                d != null ? d.KampanyaMetni : string.Empty,
                d != null ? d.IndirimKuponKodu : null,
                d != null ? d.IndirimOrani : 0m))
            .ToListAsync(ct);


        var urunler = await _db.Urunler
            .Include(u => u.SarjTipi)
            .Include(u => u.Fiyatlar)
            .Include(u => u.Medyalar)
            .AsNoTracking()
            .Select(u => new UrunKartDto(
                u.UrunID,
                u.UrunAdi,
                u.ElektrikTuru,
                u.SarjTipi != null ? u.SarjTipi.SarjTipiAdi : "-",
                u.UrunAciklama ?? string.Empty,
                u.Fiyatlar.OrderByDescending(f => f.BaslangicTarihi).Select(f => f.Fiyat).FirstOrDefault(),
                u.Medyalar.Select(m => m.MediaLink).FirstOrDefault() ?? string.Empty))
            .ToListAsync(ct);

        var duyurular = await _db.Duyurular
            .Where(d => d.YayinDurumu)
            .OrderByDescending(d => d.YayinTarihi)
            .AsNoTracking()
            .ToListAsync(ct);

        var sorular = await _db.SikcaSorulanSorular
            .Where(s => s.YayinDurumu)
            .AsNoTracking()
            .ToListAsync(ct);

        var canliSarjlar = await _db.AracSarjTakip
     .Where(t => t.SarjIslemi!.IslemDurumu == "Devam Ediyor")
     .Where(t => !_db.AracSarjTakip.Any(d =>
         d.SarjIslemiID == t.SarjIslemiID &&
         (d.OlcumTarihi > t.OlcumTarihi ||
          (d.OlcumTarihi == t.OlcumTarihi && d.TakipID > t.TakipID))))
     .Include(t => t.SarjIslemi).ThenInclude(s => s!.Kullanici)
.Include(t => t.SarjIslemi).ThenInclude(s => s!.Arac)
            .Include(t => t.SarjIslemi).ThenInclude(s => s!.Makine).ThenInclude(m => m!.Istasyon)
            .AsNoTracking()
            .OrderByDescending(t => t.OlcumTarihi)
            .Select(t => new CanliSarjDto(
                t.SarjIslemiID,
                t.SarjIslemi!.Kullanici != null
                    ? t.SarjIslemi.Kullanici.KullaniciAdi + " " + t.SarjIslemi.Kullanici.KullaniciSoyadi
                    : "Sürücü",
                t.SarjIslemi.Arac != null
                    ? t.SarjIslemi.Arac.AracMarkasi + " " + t.SarjIslemi.Arac.AracModel
                    : "EV",
                t.SarjIslemi.Arac != null ? t.SarjIslemi.Arac.Plaka : "-",
                t.SarjIslemi.Makine != null ? t.SarjIslemi.Makine.MakineKodu : "-",
                t.SarjIslemi.Makine != null && t.SarjIslemi.Makine.Istasyon != null
                    ? t.SarjIslemi.Makine.Istasyon.IstasyonAdi
                    : "-",
                t.SarjIslemi.TuketilenEnerjiKWh,
                t.AnlikSarjYuzdesi,
                t.TahminiTamamlanmaSuresi))
            .ToListAsync(ct);

        // Süresi geçmemiş aktif rezervasyonlar, en yakın olan en üstte
        var rezervasyonlar = await _db.SarjRezervasyonlari
            .Include(r => r.Makine).ThenInclude(m => m!.Istasyon)
            .Include(r => r.Kullanici)
            .Where(r => r.RezervasyonDurumu == "Aktif" && r.BitisTarihi > simdi)
            .OrderBy(r => r.BaslangicTarihi)
            .AsNoTracking()
            .ToListAsync(ct);

        var bakimlar = await _db.BakimKayitlari
            .Include(b => b.Makine).ThenInclude(m => m!.Istasyon)
            .OrderByDescending(b => b.BakimTarihi)
            .AsNoTracking()
            .ToListAsync(ct);

        var tumYorumlar = await _db.SarjMakinesiYorumlari
            .Include(y => y.Kullanici)
            .Include(y => y.Makine).ThenInclude(m => m!.Istasyon)
            .OrderByDescending(y => y.YorumTarihi)
            .AsNoTracking()
            .ToListAsync(ct);

        // Her istasyonun en yeni 5 yorumu
        var yorumlar = tumYorumlar
            .GroupBy(y => y.Makine?.IstasyonID ?? 0)
            .SelectMany(g => g.Take(5))
            .OrderByDescending(y => y.YorumTarihi)
            .ToList();


        var puanlar = await _db.SarjMakinesiPuanlamalari
            .AsNoTracking()
            .ToListAsync(ct);

        var puanMap = puanlar.ToDictionary(p => (p.KullaniciID, p.MakineID), p => p.Puan);

        var yorumKartlari = yorumlar.Select(y => new YorumKartDto(
            y.YorumID,
            y.MakineID,
            y.Makine?.MakineKodu ?? $"Ünite #{y.MakineID}",
            y.Makine?.IstasyonID ?? 0,
            y.Makine?.Istasyon?.IstasyonAdi ?? "YİM İstasyonu",
            y.Kullanici != null ? $"{y.Kullanici.KullaniciAdi} {y.Kullanici.KullaniciSoyadi}" : "Sürücü",
            y.YorumMetni,
            y.YorumTarihi,
            y.BegeniSayisi,
            y.BegenmemeSayisi,
            puanMap.TryGetValue((y.KullaniciID, y.MakineID), out var p) ? p : null
        )).ToList();

        var enerjiTuketimleri = await _db.EnerjiTuketimi
            .Include(e => e.Makine).ThenInclude(m => m!.Istasyon)
            .OrderByDescending(e => e.OlcumTarihi)
            .AsNoTracking()
            .ToListAsync(ct);

        var sema = await GetSchemaWithCountsAsync(ct);

        var dbConn = _db.Database.GetDbConnection();
        var serverInfo = $"{dbConn.DataSource} / {dbConn.Database}";

        return new SistemVeriOzeti
        {
            VeritabaniBagli = true,
            BaglantiBilgisi = $"MSSQL Bağlı: {serverInfo} (30 Tablo Aktif)",
            Istasyonlar = istasyonlar,
            Tarifeler = tarifeler,
            Kampanyalar = kampanyalar,
            Urunler = urunler,
            Duyurular = duyurular,
            Sorular = sorular,
            CanliSarjlar = canliSarjlar,
            Rezervasyonlar = rezervasyonlar,
            Bakimlar = bakimlar,
            Yorumlar = yorumlar,
            YorumKartlari = yorumKartlari,
            EnerjiTuketimleri = enerjiTuketimleri,
            TabloSemaListesi = sema
        };
    }

    public async Task<(bool Basarili, string Mesaj)> CreateReservationAsync(
        int makineId,
        DateTime baslangic,
        DateTime bitis,
        CancellationToken ct = default)
    {
        if (bitis <= baslangic)
            return (false, "Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");

        if (baslangic < DateTime.Now)
            return (false, "Geçmiş bir saate rezervasyon yapılamaz. Sayfayı yenileyip tekrar deneyin.");

        if (bitis - baslangic > TimeSpan.FromHours(4))
            return (false, "Bir rezervasyon en fazla 4 saat olabilir.");

        try
        {
            await DbSeeder.InitializeAsync(_db, ct);

            var makine = await _db.SarjMakineleri
                .Include(m => m.Istasyon)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.MakineID == makineId, ct);

            if (makine is null)
                return (false, "Seçilen şarj makinesi bulunamadı.");

            if (makine.MakineDurumu == "Arızalı" || makine.MakineDurumu == "Bakımda")
                return (false, "Bu makine arızalı veya bakımda olduğu için rezerve edilemez.");

            if (makine.Istasyon?.IstasyonDurumu != "Aktif")
                return (false, "Bu istasyon şu anda hizmet vermediği için rezervasyon yapılamaz.");


            var cakisma = await _db.SarjRezervasyonlari.AnyAsync(r =>
                r.MakineID == makineId &&
                r.RezervasyonDurumu == "Aktif" &&
                baslangic < r.BitisTarihi &&
                bitis > r.BaslangicTarihi, ct);

            if (cakisma)
                return (false, "Seçilen makine için bu zaman aralığında aktif bir rezervasyon zaten mevcut.");

            var kullanici = await _db.Kullanicilar.OrderBy(k => k.KullaniciID).FirstOrDefaultAsync(ct);
            if (kullanici is null)
                return (false, "Kayıtlı kullanıcı bulunamadı.");

            _db.SarjRezervasyonlari.Add(new SarjRezervasyonu
            {
                KullaniciID = kullanici.KullaniciID,
                MakineID = makineId,
                BaslangicTarihi = baslangic,
                BitisTarihi = bitis,
                RezervasyonDurumu = "Aktif"
            });

            await _db.SaveChangesAsync(ct);
            return (true, "Rezervasyonunuz başarıyla oluşturuldu.");
        }
        catch (Exception ex)
        {
            return (false, $"Rezervasyon oluşturulamadı: {ex.Message}");
        }
    }

    public async Task<(bool Basarili, string Mesaj)> CreateSupportOrFeedbackAsync(
     string tur,
     string mesajMetni,
     CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(mesajMetni))
            return (false, "Lütfen mesaj içeriğini doldurun.");

        if (mesajMetni.Trim().Length > 1500)
            return (false, "Mesajınız en fazla 1500 karakter olabilir.");

        try
        {
            await DbSeeder.InitializeAsync(_db, ct);
            var kullanici = await _db.Kullanicilar.OrderBy(k => k.KullaniciID).FirstOrDefaultAsync(ct);
            if (kullanici is null)
                return (false, "Kullanıcı kaydı bulunamadı.");

            var destekNo = $"DST-{DateTime.Now:yyyyMMdd-HHmmss}-{Random.Shared.Next(100, 1000)}";

            if (tur == "destek")
            {
                _db.MusteriHizmetleri.Add(new MusteriHizmeti
                {
                    KullaniciID = kullanici.KullaniciID,
                    DestekNo = destekNo,
                    DestekMetni = mesajMetni.Trim(),
                    DestekDurumu = "Açık"
                });
            }
            else
            {
                _db.SikayetOneriler.Add(new SikayetOneri
                {
                    KullaniciID = kullanici.KullaniciID,
                    MesajMetni = mesajMetni.Trim(),
                    Durum = "İnceleniyor"
                });
            }

            await _db.SaveChangesAsync(ct);
            return (true, tur == "destek"
                ? $"Destek talebiniz alındı. Talep numaranız: {destekNo}"
                : "Şikayet / öneri bildiriminiz başarıyla alındı. Değerli geri bildiriminiz için teşekkür ederiz.");
        }
        catch (Exception)
        {
            return (false, "Mesajınız kaydedilemedi. Lütfen biraz sonra tekrar deneyin.");
        }
    }

    public async Task<(bool Basarili, string Mesaj)> AddCommentAndRatingAsync(
        int makineId,
        byte? puan,
        string? yorumMetni,
        string? adSoyad,
        CancellationToken ct = default)
    {
        var hasComment = !string.IsNullOrWhiteSpace(yorumMetni);
        var hasRating = puan is >= 1 and <= 5;

        if (yorumMetni?.Trim().Length > 1000)
            return (false, "Yorumunuz en fazla 1000 karakter olabilir.");

        if (adSoyad?.Trim().Length > 80)
            return (false, "Ad soyad en fazla 80 karakter olabilir.");


        if (!hasComment && !hasRating)
            return (false, "Lütfen en az bir yıldız puanı seçin veya yorum yazın.");

        try
        {
            await DbSeeder.InitializeAsync(_db, ct);

            Kullanici? kullanici = null;
            if (!string.IsNullOrWhiteSpace(adSoyad))
            {
                var parcalar = adSoyad.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var ad = parcalar[0];
                var soyad = parcalar.Length > 1 ? parcalar[1] : "Sürücü";

                kullanici = await _db.Kullanicilar
                    .FirstOrDefaultAsync(k => k.KullaniciAdi == ad && k.KullaniciSoyadi == soyad, ct);

                if (kullanici is null)
                {
                    kullanici = new Kullanici
                    {
                        KullaniciAdi = ad,
                        KullaniciSoyadi = soyad,
                        KullaniciTelefon = "05000000000",
                        KullaniciEposta = $"surucu.{Guid.NewGuid():N}@yim.example"
                    };
                    _db.Kullanicilar.Add(kullanici);
                    await _db.SaveChangesAsync(ct);
                }
            }
            else
            {
                kullanici = await _db.Kullanicilar.OrderBy(k => k.KullaniciID).FirstOrDefaultAsync(ct);
            }

            if (kullanici is null)
                return (false, "Kullanıcı bilgisi oluşturulamadı.");

            if (hasRating)
            {
                var mevcutPuan = await _db.SarjMakinesiPuanlamalari
                    .FirstOrDefaultAsync(p => p.KullaniciID == kullanici.KullaniciID && p.MakineID == makineId, ct);

                if (mevcutPuan is not null)
                {
                    mevcutPuan.Puan = puan!.Value;
                    mevcutPuan.PuanTarihi = DateTime.Now;
                }
                else
                {
                    _db.SarjMakinesiPuanlamalari.Add(new SarjMakinesiPuanlamasi
                    {
                        MakineID = makineId,
                        KullaniciID = kullanici.KullaniciID,
                        Puan = puan!.Value,
                        PuanTarihi = DateTime.Now
                    });
                }
            }

            if (hasComment)
            {
                _db.SarjMakinesiYorumlari.Add(new SarjMakinesiYorumu
                {
                    MakineID = makineId,
                    KullaniciID = kullanici.KullaniciID,
                    YorumMetni = yorumMetni!.Trim(),
                    YorumTarihi = DateTime.Now
                });
            }

            await _db.SaveChangesAsync(ct);
            return (true, "Değerlendirmeniz ve yorumunuz başarıyla yayınlandı.");
        }
        catch (Exception ex)
        {
            return (false, $"Değerlendirme kaydedilemedi: {ex.Message}");
        }
    }

    public async Task<(bool Basarili, string Mesaj, bool? YeniTepki)> ReactToCommentAsync(
        int yorumId,
        bool begeniMi,
        bool? mevcutTepki,
        CancellationToken ct = default)
    {
        try
        {
            await DbSeeder.InitializeAsync(_db, ct);

            var yorum = await _db.SarjMakinesiYorumlari.FirstOrDefaultAsync(y => y.YorumID == yorumId, ct);
            if (yorum is null)
                return (false, "Yorum bulunamadı.", mevcutTepki);

            bool? yeniTepki;
            string mesaj;

            if (mevcutTepki == begeniMi)
            {
                // Aynı butona tekrar basılırsa mevcut tepkiyi geri al (birden fazla sayılmasını önler).
                if (begeniMi)
                    yorum.BegeniSayisi = Math.Max(0, yorum.BegeniSayisi - 1);
                else
                    yorum.BegenmemeSayisi = Math.Max(0, yorum.BegenmemeSayisi - 1);

                yeniTepki = null;
                mesaj = "Yorum tepkiniz geri çekildi.";
            }
            else if (mevcutTepki.HasValue)
            {
                // Beğeni ve beğenmeme aynı anda aktif olamaz; önceki tepkiyi düşürüp yenisini ekle.
                if (mevcutTepki.Value)
                {
                    yorum.BegeniSayisi = Math.Max(0, yorum.BegeniSayisi - 1);
                    yorum.BegenmemeSayisi += 1;
                }
                else
                {
                    yorum.BegenmemeSayisi = Math.Max(0, yorum.BegenmemeSayisi - 1);
                    yorum.BegeniSayisi += 1;
                }

                yeniTepki = begeniMi;
                mesaj = begeniMi ? "Tepkiniz beğeni olarak güncellendi." : "Tepkiniz beğenmeme olarak güncellendi.";
            }
            else
            {
                if (begeniMi)
                    yorum.BegeniSayisi += 1;
                else
                    yorum.BegenmemeSayisi += 1;

                yeniTepki = begeniMi;
                mesaj = begeniMi ? "Yorumu beğendiniz." : "Geri bildiriminiz kaydedildi.";
            }

            await _db.SaveChangesAsync(ct);
            return (true, mesaj, yeniTepki);
        }
        catch (Exception ex)
        {
            return (false, $"İşlem tamamlanamadı: {ex.Message}", mevcutTepki);
        }
    }

    private async Task<IReadOnlyList<TabloBilgiDto>> GetSchemaWithCountsAsync(CancellationToken ct)
    {
        var counts = new Dictionary<string, int>
        {
            ["Istasyonlar"] = await _db.Istasyonlar.CountAsync(ct),
            ["SarjMakineleri"] = await _db.SarjMakineleri.CountAsync(ct),
            ["SarjMakinesiYorumlari"] = await _db.SarjMakinesiYorumlari.CountAsync(ct),
            ["SarjMakinesiPuanlamalari"] = await _db.SarjMakinesiPuanlamalari.CountAsync(ct),
            ["IstasyonMap"] = await _db.IstasyonMap.CountAsync(ct),
            ["IstasyonKonumlari"] = await _db.IstasyonKonumlari.CountAsync(ct),
            ["Urunler"] = await _db.Urunler.CountAsync(ct),
            ["UrunMedia"] = await _db.UrunMedia.CountAsync(ct),
            ["UrunFiyatlari"] = await _db.UrunFiyatlari.CountAsync(ct),
            ["SarjTipleri"] = await _db.SarjTipleri.CountAsync(ct),
            ["Kampanyalar"] = await _db.Kampanyalar.CountAsync(ct),
            ["KampanyaDetaylari"] = await _db.KampanyaDetaylari.CountAsync(ct),
            ["Kullanicilar"] = await _db.Kullanicilar.CountAsync(ct),
            ["KullaniciKayitlari"] = await _db.KullaniciKayitlari.CountAsync(ct),
            ["Araclar"] = await _db.Araclar.CountAsync(ct),
            ["AracSarjTakip"] = await _db.AracSarjTakip.CountAsync(ct),
            ["FavoriIstasyonlar"] = await _db.FavoriIstasyonlar.CountAsync(ct),
            ["SarjIslemleri"] = await _db.SarjIslemleri.CountAsync(ct),
            ["EnerjiTuketimi"] = await _db.EnerjiTuketimi.CountAsync(ct),
            ["EnerjiTarifeleri"] = await _db.EnerjiTarifeleri.CountAsync(ct),
            ["Odemeler"] = await _db.Odemeler.CountAsync(ct),
            ["OdemeDetaylari"] = await _db.OdemeDetaylari.CountAsync(ct),
            ["OdemeYontemleri"] = await _db.OdemeYontemleri.CountAsync(ct),
            ["Faturalar"] = await _db.Faturalar.CountAsync(ct),
            ["SarjRezervasyonlari"] = await _db.SarjRezervasyonlari.CountAsync(ct),
            ["BakimKayitlari"] = await _db.BakimKayitlari.CountAsync(ct),
            ["MusteriHizmetleri"] = await _db.MusteriHizmetleri.CountAsync(ct),
            ["SikcaSorulanSorular"] = await _db.SikcaSorulanSorular.CountAsync(ct),
            ["SikayetOneriler"] = await _db.SikayetOneriler.CountAsync(ct),
            ["Duyurular"] = await _db.Duyurular.CountAsync(ct)
        };

        return GetStaticSchemaMetadata(counts);
    }

    private static IReadOnlyList<TabloBilgiDto> GetStaticSchemaMetadata(Dictionary<string, int>? counts = null)
    {
        int C(string name) => counts != null && counts.TryGetValue(name, out var v) ? v : 0;

        return
        [
            new(1, "1. İstasyon ve Makine", "Istasyonlar", "IstasyonID", "IstasyonKonumID", "İstasyonların temel bilgilerini tutar.", C("Istasyonlar")),
            new(2, "1. İstasyon ve Makine", "SarjMakineleri", "MakineID", "IstasyonID, UrunID", "Boş, Dolu, Şarj Ediyor, Arızalı, Bakımda durumları.", C("SarjMakineleri")),
            new(3, "1. İstasyon ve Makine", "SarjMakinesiYorumlari", "YorumID", "MakineID, KullaniciID", "Kullanıcı makine yorumları ve beğeni sayıları.", C("SarjMakinesiYorumlari")),
            new(4, "1. İstasyon ve Makine", "SarjMakinesiPuanlamalari", "PuanID", "MakineID, KullaniciID (UQ)", "Kullanıcı+Makine tekil 1-5 puan kayıtları.", C("SarjMakinesiPuanlamalari")),
            new(5, "1. İstasyon ve Makine", "IstasyonMap", "MapID", "IstasyonID", "İstasyon harita bağlantıları.", C("IstasyonMap")),
            new(6, "1. İstasyon ve Makine", "IstasyonKonumlari", "KonumID", "-", "İl, ilçe, adres, enlem ve boylam.", C("IstasyonKonumlari")),

            new(7, "2. Ürün ve Kampanya", "Urunler", "UrunID", "SarjTipiID", "AC/DC şarj ünite modelleri.", C("Urunler")),
            new(8, "2. Ürün ve Kampanya", "UrunMedia", "UrunMediaID", "UrunID", "Ürün görsel ve medya bağlantıları.", C("UrunMedia")),
            new(9, "2. Ürün ve Kampanya", "UrunFiyatlari", "UrunFiyatID", "UrunID", "Dönemsel donanım fiyatları.", C("UrunFiyatlari")),
            new(10, "2. Ürün ve Kampanya", "SarjTipleri", "SarjTipiID", "-", "AC, DC ve ultra hızlı şarj tipleri.", C("SarjTipleri")),
            new(11, "2. Ürün ve Kampanya", "Kampanyalar", "KampanyaID", "-", "Kampanya başlık ve geçerlilik tarihleri.", C("Kampanyalar")),
            new(12, "2. Ürün ve Kampanya", "KampanyaDetaylari", "KampanyaDetayID", "KampanyaID", "Kupon kodu ve indirim oranları.", C("KampanyaDetaylari")),

            new(13, "3. Kullanıcı ve Araç", "Kullanicilar", "KullaniciID", "-", "Kullanıcı kimlik, iletişim ve ParolaHash.", C("Kullanicilar")),
            new(14, "3. Kullanıcı ve Araç", "KullaniciKayitlari", "KullaniciKayitID", "KullaniciID", "Kayıt ve onay durumu takibi.", C("KullaniciKayitlari")),
            new(15, "3. Kullanıcı ve Araç", "Araclar", "AracID", "KullaniciID", "Kullanıcı elektrikli araç ve plaka bilgileri.", C("Araclar")),
            new(16, "3. Kullanıcı ve Araç", "AracSarjTakip", "TakipID", "SarjIslemiID", "Anlık şarj yüzdesi ve kalan süre takibi.", C("AracSarjTakip")),
            new(17, "3. Kullanıcı ve Araç", "FavoriIstasyonlar", "KullaniciID + IstasyonID", "KullaniciID, IstasyonID", "Bileşik PK ile tekrarlı favoriyi engeller.", C("FavoriIstasyonlar")),

            new(18, "4. Şarj, Enerji ve Finans", "SarjIslemleri", "SarjIslemiID", "KullaniciID, AracID, MakineID", "Şarj geçmişi, kWh ve işlem durumu.", C("SarjIslemleri")),
            new(19, "4. Şarj, Enerji ve Finans", "EnerjiTuketimi", "EnerjiTuketimiID", "MakineID", "Makine bazlı dönemsel kWh ölçümleri.", C("EnerjiTuketimi")),
            new(20, "4. Şarj, Enerji ve Finans", "EnerjiTarifeleri", "TarifeID", "-", "Birim kWh ücretleri ve dönemleri.", C("EnerjiTarifeleri")),
            new(21, "4. Şarj, Enerji ve Finans", "Odemeler", "OdemeID", "SarjIslemiID, OdemeYontemiID", "Ödeme tutarı ve durumu.", C("Odemeler")),
            new(22, "4. Şarj, Enerji ve Finans", "OdemeDetaylari", "OdemeDetayID", "OdemeID", "Sağlayıcı referansı ve maskeli kart no.", C("OdemeDetaylari")),
            new(23, "4. Şarj, Enerji ve Finans", "OdemeYontemleri", "OdemeYontemiID", "-", "Kart, QR, filo ödeme yöntemleri.", C("OdemeYontemleri")),
            new(24, "4. Şarj, Enerji ve Finans", "Faturalar", "FaturaID", "SarjIslemiID", "Şarj işlemi faturası ve kullanım süresi.", C("Faturalar")),
            new(25, "4. Şarj, Enerji ve Finans", "SarjRezervasyonlari", "RezervasyonID", "KullaniciID, MakineID", "Çakışma engelli şarj rezervasyonları.", C("SarjRezervasyonlari")),

            new(26, "5. Bakım ve Web Sitesi", "BakimKayitlari", "BakimID", "MakineID", "Makine bakım geçmişi ve sonuçları.", C("BakimKayitlari")),
            new(27, "5. Bakım ve Web Sitesi", "MusteriHizmetleri", "DestekID", "KullaniciID", "Destek talepleri ve takip no.", C("MusteriHizmetleri")),
            new(28, "5. Bakım ve Web Sitesi", "SikcaSorulanSorular", "SoruID", "-", "SSS içerikleri ve yayın durumu.", C("SikcaSorulanSorular")),
            new(29, "5. Bakım ve Web Sitesi", "SikayetOneriler", "SikayetOneriID", "KullaniciID", "Kullanıcı geri bildirimleri.", C("SikayetOneriler")),
            new(30, "5. Bakım ve Web Sitesi", "Duyurular", "DuyuruID", "-", "Web sitesi duyuruları.", C("Duyurular"))
        ];
    }

    private static SistemVeriOzeti BuildFallbackData(string info)
    {
        var istasyonlar = new List<IstasyonKartDto>
        {
            new(1, "YİM Zorlu Center Ultra Hub", "Aktif", "İstanbul", "Beşiktaş",
                "Levazım Mah. Koru Sok. No:2 Zorlu Center Otopark", 41.0662m, 29.0174m,
                "https://maps.google.com/?q=41.066200,29.017400",
                "7/24 açık, kapalı otopark içi ultra hızlı DC ve AC üniteler.",
                [
                    new(1, "IST-ZRL-DC01", "Boş", "HyperGrid DC-180 Çift Çıkışlı", "DC", "DC Ultra Hızlı (180 kW)", 5.0),
                    new(2, "IST-ZRL-DC02", "Şarj Ediyor", "HyperGrid DC-180 Çift Çıkışlı", "DC", "DC Ultra Hızlı (180 kW)", 4.8),
                    new(3, "IST-ZRL-AC01", "Boş", "VoltBox AC-22 Duvar Tipi Ünite", "AC", "AC Type-2 (22 kW)", 4.9)
                ], 4.9, 14),
            new(2, "YİM Ankara Enerji Meydanı", "Aktif", "Ankara", "Çankaya",
                "Mustafa Kemal Mah. Dumlupınar Blv. No:274 Enerji Plaza", 39.9102m, 32.7755m,
                "https://maps.google.com/?q=39.910200,32.775500",
                "Şehirlerarası geçiş güzergahında yüksek güçlü 300 kW şarj alanı.",
                [
                    new(4, "ANK-CNK-DC01", "Boş", "UltraVolt DC-300 Sıvı Soğutmalı", "DC", "DC HyperCharge (300 kW)", 5.0),
                    new(5, "ANK-CNK-DC02", "Dolu", "PowerFlow DC-60 Kompakt Ünite", "DC", "DC Hızlı Şarj (60 kW)", 4.7)
                ], 4.9, 9),
            new(3, "YİM İzmir Bornova İstasyonu", "Aktif", "İzmir", "Bornova",
                "Kazımdirik Mah. Ankara Cad. No:120 Ege Enerji Hub", 38.4581m, 27.2134m,
                "https://maps.google.com/?q=38.458100,27.213400",
                "Güneş enerjisi destekli hibrit hızlı şarj noktası.",
                [
                    new(6, "IZM-BRN-DC01", "Boş", "HyperGrid DC-180 Çift Çıkışlı", "DC", "DC Ultra Hızlı (180 kW)", 4.8)
                ], 4.8, 7),
            new(4, "YİM Bursa Nilüfer Hub", "Aktif", "Bursa", "Nilüfer",
                "Odunluk Mah. İzmir Yolu Cad. No:88", 40.2116m, 28.9834m,
                "https://maps.google.com/?q=40.211600,28.983400",
                "AVM otoparkı girişinde hızlı şarj noktası.",
                [
                    new(7, "BRS-NLF-DC01", "Boş", "PowerFlow DC-60 Kompakt Ünite", "DC", "DC Hızlı Şarj (60 kW)", 4.7)
                ], 4.7, 5),
            new(5, "YİM Antalya Lara Sahil", "Bakımda", "Antalya", "Muratpaşa",
                "Şirinyalı Mah. Lara Cad. No:145", 36.8548m, 30.7429m,
                "https://maps.google.com/?q=36.854800,30.742900",
                "Yeni nesil 180 kW ünite yükseltme çalışması devam etmektedir.",
                [
                    new(8, "ANT-LRA-DC01", "Bakımda", "HyperGrid DC-180 Çift Çıkışlı", "DC", "DC Ultra Hızlı (180 kW)", 4.6)
                ], 4.6, 4)
        };

        return new SistemVeriOzeti
        {
            VeritabaniBagli = false,
            BaglantiBilgisi = info,
            Istasyonlar = istasyonlar,
            Tarifeler =
            [
                new EnerjiTarifesi { TarifeID = 1, TarifeAdi = "AC Standart Tarife (22 kW'a kadar)", BirimFiyatKWh = 8.49m, BaslangicTarihi = new DateTime(2026, 10, 1) },
                new EnerjiTarifesi { TarifeID = 2, TarifeAdi = "DC Hızlı Tarife (60 kW)", BirimFiyatKWh = 10.99m, BaslangicTarihi = new DateTime(2026, 10, 1) },
                new EnerjiTarifesi { TarifeID = 3, TarifeAdi = "DC Ultra Hızlı Tarife (180 - 300 kW)", BirimFiyatKWh = 12.49m, BaslangicTarihi = new DateTime(2026, 10, 1) }
            ],
            Kampanyalar =
            [
                new(1, "Gece Tarifesi ile %20 Yeşil Enerji İndirimi", new DateTime(2026, 10, 1), new DateTime(2027, 3, 31), "Aktif", "00:00 - 06:00 saatleri arasında tüm AC ve DC şarjlarda %20 indirim.", "GECE20", 20m),
                new(2, "İlk DC Ultra Hızlı Şarjında %15 Hoş Geldin İndirimi", new DateTime(2026, 9, 1), new DateTime(2027, 6, 30), "Aktif", "Yeni üyelerin ilk 180 kW veya 300 kW DC şarj işleminde anında %15 indirim.", "HOSGELDIN15", 15m),
                new(3, "Kurumsal Filo İş Ortaklığı Avantajı", new DateTime(2026, 1, 1), new DateTime(2027, 12, 31), "Aktif", "5 ve üzeri elektrikli araca sahip kurumsal filolara aylık faturalamada %12 avantaj.", "FILO12", 12m)
            ],
            Urunler =
            [
                new(1, "VoltBox AC-22 Duvar Tipi Ünite", "AC", "AC Type-2 (22 kW)", "Ev, site ve iş yeri otoparkları için akıllı RFID destekli 22 kW AC şarj cihazı.", 38500m, ""),
                new(2, "PowerFlow DC-60 Kompakt Ünite", "DC", "DC Hızlı Şarj (60 kW)", "Filo ve ticari noktalar için çift soketli 60 kW DC hızlı şarj istasyonu.", 420000m, ""),
                new(3, "HyperGrid DC-180 Çift Çıkışlı", "DC", "DC Ultra Hızlı (180 kW)", "Dinamik yük dengelemeli, dokunmatik ekranlı 180 kW DC şarj ünitesi.", 890000m, ""),
                new(4, "UltraVolt DC-300 Sıvı Soğutmalı", "DC", "DC HyperCharge (300 kW)", "Otoyol dinlenme tesisleri için 300 kW sıvı soğutmalı süper hızlı şarj kulesi.", 1450000m, "")
            ],
            Duyurular =
            [
                new Duyuru { DuyuruID = 1, DuyuruBaslik = "Yeni 300 kW HyperCharge Noktaları Hizmette", DuyuruMetni = "İstanbul, Ankara ve İzmir ana arterlerinde %100 yenilenebilir enerji sertifikalı yeni ultra hızlı şarj noktalarımız aktif edildi.", YayinTarihi = DateTime.Now.AddDays(-2), YayinDurumu = true },
                new Duyuru { DuyuruID = 2, DuyuruBaslik = "Gece Tarifesi Kampanyası Başladı", DuyuruMetni = "00:00 - 06:00 saatleri arasında GECE20 kodu ile tüm istasyonlarda %20 indirimli enerji fırsatı.", YayinTarihi = DateTime.Now.AddDays(-5), YayinDurumu = true }
            ],
            Sorular =
            [
                new SikcaSorulanSoru { SoruID = 1, SoruMetni = "Şarj işlemini nasıl başlatabilirim?", CevapMetni = "İstasyon haritasından uygun makineyi seçip rezervasyon oluşturabilir veya soketi aracınıza bağlayarak QR kod üzerinden şarjı anında başlatabilirsiniz.", YayinDurumu = true },
                new SikcaSorulanSoru { SoruID = 2, SoruMetni = "AC ve DC şarj arasındaki fark nedir?", CevapMetni = "AC şarj (22 kW'a kadar) şehir içi ve uzun süreli parklar için idealdir. DC hızlı şarj (60 - 300 kW) bataryanızı 20-35 dakikada %80 doluluğa ulaştırır.", YayinDurumu = true },
                new SikcaSorulanSoru { SoruID = 3, SoruMetni = "Ödeme bilgilerim veritabanında nasıl korunuyor?", CevapMetni = "Ödeme işlemlerinde sağlayıcı referansı ve maskelenmiş kart numarası tutulur; gerçek kart numarası ve CVV kesinlikle saklanmaz.", YayinDurumu = true },
                new SikcaSorulanSoru { SoruID = 4, SoruMetni = "İstasyon rezervasyonu çakışması olur mu?", CevapMetni = "Hayır. Akıllı rezervasyon kontrolü sayesinde aynı makineye aynı zaman aralığında çakışan aktif rezervasyon engellenir.", YayinDurumu = true }
            ],
            YorumKartlari =
            [
                new(1, 1, "IST-ZRL-DC01", 1, "YİM Zorlu Center Ultra Hub", "Ahmet Yılmaz", "180 kW hız gerçekten kararlı, 25 dakikada %20'den %80'e sorunsuz ulaştım.", DateTime.Now.AddHours(-3), 18, 1, 5),
                new(2, 4, "ANK-CNK-DC01", 2, "YİM Ankara Enerji Meydanı", "Zeynep Kaya", "Ankara çıkışında 300 kW ünite çok hızlı ve kablo erişimi oldukça rahat.", DateTime.Now.AddHours(-8), 24, 0, 5),
                new(3, 6, "IZM-BRN-DC01", 3, "YİM İzmir Bornova İstasyonu", "Mehmet Demir", "İzmir Bornova istasyonunun konumu çok merkezi, bekleme olmadan şarj ettim.", DateTime.Now.AddDays(-1), 11, 0, 4)
            ],
            CanliSarjlar =
            [
                new(2, "Zeynep Kaya", "Tesla Model Y Long Range", "06 EV 2026", "IST-ZRL-DC02", "YİM Zorlu Center Ultra Hub", 34.8m, 68, 14)
            ],
            EnerjiTuketimleri =
            [
                new EnerjiTuketimi { EnerjiTuketimiID = 1, MakineID = 1, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 412.5m },
                new EnerjiTuketimi { EnerjiTuketimiID = 2, MakineID = 2, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 389.2m },
                new EnerjiTuketimi { EnerjiTuketimiID = 3, MakineID = 4, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 625.8m },
                new EnerjiTuketimi { EnerjiTuketimiID = 4, MakineID = 6, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 298.4m }
            ],
            Bakimlar =
            [
                new BakimKaydi { BakimID = 1, MakineID = 8, BakimTarihi = DateTime.Now.AddHours(-6), BakimAciklamasi = "180 kW güç modülü ve sıvı soğutma pompası periyodik kontrolü.", BakimSonucu = "Devam Ediyor" },
                new BakimKaydi { BakimID = 2, MakineID = 1, BakimTarihi = DateTime.Now.AddDays(-3), BakimAciklamasi = "CCS2 soket kilitleme mekanizması ve ekran kalibrasyonu kontrol edildi.", BakimSonucu = "Başarılı - Hizmete Hazır" }
            ],
            TabloSemaListesi = GetStaticSchemaMetadata()
        };
    }
}
