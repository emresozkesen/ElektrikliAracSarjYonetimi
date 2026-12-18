using ElektrikliAracSarjYonetimi.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace ElektrikliAracSarjYonetimi.Data;

/// <summary>
/// MSSQL bağlantısı kurulduğunda veritabanını ve 30 tabloyu otomatik oluşturup
/// örnek verilerle besleyen yardımcı sınıf.
/// </summary>
public static class DbSeeder
{
    private static volatile bool _initialized;

    /// <summary>
    /// Önce appsettings.json içindeki bağlantıyı dener; kurulu değilse yaygın MSSQL örneklerini
    /// (.\SQLEXPRESS, .\SQLEXPRESS01, (localdb)\mssqllocaldb, .) sırayla kontrol eder.
    /// </summary>
    public static string ResolveConnectionString(string? configuredConnectionString)
    {
        var candidates = new List<string>();
        if (!string.IsNullOrWhiteSpace(configuredConnectionString))
            candidates.Add(configuredConnectionString);

        var fallbackServers = new[] { @".\SQLEXPRESS", @".\SQLEXPRESS01", ".", @"(localdb)\mssqllocaldb" };
        foreach (var srv in fallbackServers)
        {
            var cs = $"Server={srv};Database=ElektrikliAracSarjYonetimiDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;Connect Timeout=2";
            if (!candidates.Contains(cs, StringComparer.OrdinalIgnoreCase))
                candidates.Add(cs);
        }

        foreach (var cs in candidates)
        {
            try
            {
                var sb = new SqlConnectionStringBuilder(cs)
                {
                    InitialCatalog = "master",
                    ConnectTimeout = 2
                };
                using var conn = new SqlConnection(sb.ConnectionString);
                conn.Open();
                return cs;
            }
            catch
            {
                // Bu SQL Server örneği bu bilgisayarda mevcut değil; bir sonrakini dene.
            }
        }

        return configuredConnectionString ?? candidates[0];
    }

    public static async Task InitializeAsync(SarjYonetimDbContext db, CancellationToken cancellationToken = default)
    {
        if (_initialized && await db.Database.CanConnectAsync(cancellationToken))
            return;

        // Veritabanı ve 30 tablo yoksa Code-First şemasına göre oluşturur.
        await db.Database.EnsureCreatedAsync(cancellationToken);

        // ACID - Durability (Ders 11, slayt 10 ve 14-16):
        // Her COMMIT önce transaction log'a (LDF) diske yazılır (WAL).
        // Elektrik kesilse bile commit edilmiş işlemler kaybolmaz,
        // yarım kalan işlemler SQL Server açılınca geri alınır.
        // DELAYED_DURABILITY = DISABLED -> tam dayanıklı commit zorunlu.
        await db.Database.ExecuteSqlRawAsync(
            "ALTER DATABASE CURRENT SET DELAYED_DURABILITY = DISABLED;",
            cancellationToken);
        /*
        // ===== INDEX'LER (Ders 9) =====
        await db.Database.ExecuteSqlRawAsync(@"
-- 1) Basit Nonclustered Index (slayt 11)
CREATE NONCLUSTERED INDEX IX_SarjMakinesiPuanlamalari_KullaniciID
ON dbo.SarjMakinesiPuanlamalari(KullaniciID);

-- 2) Composite Index (slayt 16)
CREATE INDEX IX_SarjIslemleri_Makine_Kullanici
ON dbo.SarjIslemleri(MakineID, KullaniciID);

-- 3) INCLUDE Index (slayt 18)
CREATE INDEX IX_Faturalar_SarjIslemi_Tutar
ON dbo.Faturalar(SarjIslemiID)
INCLUDE (Tutar);

-- 4) Filtered Index (slayt 19)
CREATE INDEX IX_SarjRezervasyonlari_Makine_Aktif
ON dbo.SarjRezervasyonlari(MakineID)
WHERE RezervasyonDurumu = N'Aktif';", cancellationToken);
        */
        /*
                // ===== JOB (Ders 10, slayt 67: T-SQL ile Basit Job Oluşturma) =====
                await db.Database.ExecuteSqlRawAsync(@"
        EXEC msdb.dbo.sp_add_job
            @job_name = N'IstasyonJob';

        EXEC msdb.dbo.sp_add_jobstep
            @job_name = N'IstasyonJob',
            @step_name = N'Listele',
            @subsystem = N'TSQL',
            @database_name = N'ElektrikliAracSarjYonetimiDb',
            @command =
              N'EXEC dbo.usp_IstasyonMakineleriListele;';

        EXEC msdb.dbo.sp_add_jobserver
            @job_name = N'IstasyonJob';", cancellationToken);
        */
        // Çakışan rezervasyonları engelleyen trigger MSSQL üzerinde yoksa oluştur.
        const string triggerSql = @"
IF OBJECT_ID(N'dbo.TR_SarjRezervasyonlari_CakismaEngelle', N'TR') IS NULL
BEGIN
    EXEC(N'
    CREATE TRIGGER dbo.TR_SarjRezervasyonlari_CakismaEngelle
    ON dbo.SarjRezervasyonlari
    AFTER INSERT, UPDATE
    AS
    BEGIN
        SET NOCOUNT ON;
        IF EXISTS (
            SELECT 1
            FROM inserted i
            INNER JOIN dbo.SarjRezervasyonlari r
                ON r.MakineID = i.MakineID
               AND r.RezervasyonID <> i.RezervasyonID
               AND r.RezervasyonDurumu = N''Aktif''
               AND i.RezervasyonDurumu = N''Aktif''
               AND i.BaslangicTarihi < r.BitisTarihi
               AND i.BitisTarihi > r.BaslangicTarihi
        )
        BEGIN
            RAISERROR(N''Seçilen şarj makinesi için belirtilen tarih aralığında çakışan aktif bir rezervasyon bulunmaktadır.'', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END
    END');
END";
        await db.Database.ExecuteSqlRawAsync(triggerSql, cancellationToken);
        // ===== Ders 12 sayfa 40 örneği: Odemeler ve Faturalar log trigger'ları =====
        // Log tabloları yoksa oluştur
        await db.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'dbo.OdemeIslemListesi', N'U') IS NULL
CREATE TABLE dbo.OdemeIslemListesi (
    OdemeIslemID INT IDENTITY(1,1) PRIMARY KEY,
    OdemeID INT NOT NULL,
    IslemTipi TINYINT NOT NULL,          -- 0 Insert, 1 Update, 2 Delete
    Tutar DECIMAL(18,2) NOT NULL,
    OdemeDurumu NVARCHAR(30) NOT NULL,
    IslemTarihi DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
IF OBJECT_ID(N'dbo.FaturaIslemListesi', N'U') IS NULL
CREATE TABLE dbo.FaturaIslemListesi (
    FaturaIslemID INT IDENTITY(1,1) PRIMARY KEY,
    FaturaID INT NOT NULL,
    IslemTipi TINYINT NOT NULL,
    Tutar DECIMAL(18,2) NOT NULL,
    IslemTarihi DATETIME NOT NULL
);", cancellationToken);

        // Trigger 1: Odemeler
        await db.Database.ExecuteSqlRawAsync(@"
EXEC(N'
CREATE OR ALTER TRIGGER dbo.trg_Odemeler_Islem
ON dbo.Odemeler
AFTER INSERT, UPDATE, DELETE
AS
DECLARE
--0 Insert, 1 update, 2 delete
@Islem INT
BEGIN
    IF NOT EXISTS(SELECT * FROM INSERTED)
        SET @Islem=2
    ELSE
    BEGIN
        IF NOT EXISTS(SELECT * FROM DELETED)
            SET @Islem=0
        ELSE
            SET @Islem=1
    END
    IF (@Islem=0 OR @Islem=1)
    BEGIN
        DECLARE C_InsertUrUpdate CURSOR FOR SELECT OdemeID, Tutar, OdemeDurumu FROM inserted
        DECLARE @OdemeID INT, @Tutar DECIMAL(18,2), @Durum NVARCHAR(30)
        OPEN C_InsertUrUpdate
        FETCH NEXT FROM C_InsertUrUpdate INTO @OdemeID, @Tutar, @Durum
        WHILE @@FETCH_STATUS = 0
        BEGIN
            INSERT INTO OdemeIslemListesi(OdemeID, IslemTipi, Tutar, OdemeDurumu, IslemTarihi)
            VALUES(@OdemeID, @Islem, @Tutar, @Durum, GETDATE());
            FETCH NEXT FROM C_InsertUrUpdate INTO @OdemeID, @Tutar, @Durum
        END
        CLOSE C_InsertUrUpdate
        DEALLOCATE C_InsertUrUpdate
    END
END');", cancellationToken);

        // Trigger 2: Faturalar
        await db.Database.ExecuteSqlRawAsync(@"
EXEC(N'
CREATE OR ALTER TRIGGER dbo.trg_Faturalar_Islem
ON dbo.Faturalar
AFTER INSERT, UPDATE, DELETE
AS
DECLARE
--0 Insert, 1 update, 2 delete
@Islem INT
BEGIN
    IF NOT EXISTS(SELECT * FROM INSERTED)
        SET @Islem=2
    ELSE
    BEGIN
        IF NOT EXISTS(SELECT * FROM DELETED)
            SET @Islem=0
        ELSE
            SET @Islem=1
    END
    IF (@Islem=0 OR @Islem=1)
    BEGIN
        DECLARE C_InsertUrUpdate CURSOR FOR SELECT FaturaID, Tutar FROM inserted
        DECLARE @FaturaID INT, @Tutar DECIMAL(18,2)
        OPEN C_InsertUrUpdate
        FETCH NEXT FROM C_InsertUrUpdate INTO @FaturaID, @Tutar
        WHILE @@FETCH_STATUS = 0
        BEGIN
            INSERT INTO FaturaIslemListesi(FaturaID, IslemTipi, Tutar, IslemTarihi)
            VALUES(@FaturaID, @Islem, @Tutar, GETDATE());
            FETCH NEXT FROM C_InsertUrUpdate INTO @FaturaID, @Tutar
        END
        CLOSE C_InsertUrUpdate
        DEALLOCATE C_InsertUrUpdate
    END
END');", cancellationToken);
        // ===== Ders 12 sayfa 72-74: Ödeme tutarı audit trigger'ı =====
        await db.Database.ExecuteSqlRawAsync(@"
IF OBJECT_ID(N'dbo.OdemeAudit', N'U') IS NULL
CREATE TABLE dbo.OdemeAudit (
    AuditID INT IDENTITY(1,1) PRIMARY KEY,
    OdemeID INT NOT NULL,
    EskiTutar DECIMAL(18,2) NOT NULL,
    YeniTutar DECIMAL(18,2) NOT NULL,
    DegisimZamani DATETIME2 NOT NULL
);

EXEC(N'
CREATE OR ALTER TRIGGER
dbo.trg_Odemeler_TutarAudit
ON dbo.Odemeler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

   INSERT dbo.OdemeAudit
   (
     OdemeID,
     EskiTutar,
     YeniTutar,
     DegisimZamani
   )
          SELECT
            i.OdemeID,
            d.Tutar,
            i.Tutar,
            SYSUTCDATETIME()
          FROM inserted AS i
          JOIN deleted AS d
            ON d.OdemeID = i.OdemeID
          WHERE i.Tutar <> d.Tutar;
  END;');", cancellationToken);


        await EnsureFunctionsAsync(db, cancellationToken);
        await EnsureProceduresAsync(db, cancellationToken);

        if (await db.IstasyonKonumlari.AnyAsync(cancellationToken))
        {
            _initialized = true;
            return;
        }

        var konumlar = new[]
        {
            new IstasyonKonumu { Il = "İstanbul", Ilce = "Beşiktaş", Adres = "Levazım Mah. Koru Sok. No:2 Zorlu Center Otopark", Enlem = 41.066200m, Boylam = 29.017400m },
            new IstasyonKonumu { Il = "Ankara", Ilce = "Çankaya", Adres = "Mustafa Kemal Mah. Dumlupınar Blv. No:274 Enerji Plaza", Enlem = 39.910200m, Boylam = 32.775500m },
            new IstasyonKonumu { Il = "İzmir", Ilce = "Bornova", Adres = "Kazımdirik Mah. Ankara Cad. No:120 Ege Enerji Hub", Enlem = 38.458100m, Boylam = 27.213400m },
            new IstasyonKonumu { Il = "Bursa", Ilce = "Nilüfer", Adres = "Odunluk Mah. İzmir Yolu Cad. No:88", Enlem = 40.211600m, Boylam = 28.983400m },
            new IstasyonKonumu { Il = "Antalya", Ilce = "Muratpaşa", Adres = "Şirinyalı Mah. Lara Cad. No:145", Enlem = 36.854800m, Boylam = 30.742900m }
        };
        db.IstasyonKonumlari.AddRange(konumlar);
        await db.SaveChangesAsync(cancellationToken);

        var istasyonlar = new[]
        {
            new Istasyon { IstasyonAdi = "YİM Zorlu Center Ultra Hub", IstasyonDurumu = "Aktif", IstasyonKonumID = konumlar[0].KonumID, Aciklama = "7/24 açık, kapalı otopark içi ultra hızlı DC ve AC üniteler." },
            new Istasyon { IstasyonAdi = "YİM Ankara Enerji Meydanı", IstasyonDurumu = "Aktif", IstasyonKonumID = konumlar[1].KonumID, Aciklama = "Şehirlerarası geçiş güzergahında yüksek güçlü 300 kW şarj alanı." },
            new Istasyon { IstasyonAdi = "YİM İzmir Bornova İstasyonu", IstasyonDurumu = "Aktif", IstasyonKonumID = konumlar[2].KonumID, Aciklama = "Güneş enerjisi destekli hibrit hızlı şarj noktası." },
            new Istasyon { IstasyonAdi = "YİM Bursa Nilüfer Hub", IstasyonDurumu = "Aktif", IstasyonKonumID = konumlar[3].KonumID, Aciklama = "AVM otoparkı girişinde hızlı şarj noktası." },
            new Istasyon { IstasyonAdi = "YİM Antalya Lara Sahil", IstasyonDurumu = "Bakımda", IstasyonKonumID = konumlar[4].KonumID, Aciklama = "Yeni nesil 180 kW ünite yükseltme çalışması devam etmektedir." }
        };
        db.Istasyonlar.AddRange(istasyonlar);
        await db.SaveChangesAsync(cancellationToken);

        db.IstasyonMap.AddRange(
            new IstasyonMap { IstasyonID = istasyonlar[0].IstasyonID, MapLink = "https://maps.google.com/?q=41.066200,29.017400" },
            new IstasyonMap { IstasyonID = istasyonlar[1].IstasyonID, MapLink = "https://maps.google.com/?q=39.910200,32.775500" },
            new IstasyonMap { IstasyonID = istasyonlar[2].IstasyonID, MapLink = "https://maps.google.com/?q=38.458100,27.213400" },
            new IstasyonMap { IstasyonID = istasyonlar[3].IstasyonID, MapLink = "https://maps.google.com/?q=40.211600,28.983400" },
            new IstasyonMap { IstasyonID = istasyonlar[4].IstasyonID, MapLink = "https://maps.google.com/?q=36.854800,30.742900" }
        );

        var tipler = new[]
        {
            new SarjTipi { SarjTipiAdi = "AC Type-2 (22 kW)", Aciklama = "Şehir içi ve AVM otoparkları için dengeli alternatif akım şarjı." },
            new SarjTipi { SarjTipiAdi = "DC Hızlı Şarj (60 kW)", Aciklama = "Orta hızlı doğru akım şarj çözümü." },
            new SarjTipi { SarjTipiAdi = "DC Ultra Hızlı (180 kW)", Aciklama = "Uzun yol ve hızlı dolum için yüksek güçlü CCS2 şarj ünitesi." },
            new SarjTipi { SarjTipiAdi = "DC HyperCharge (300 kW)", Aciklama = "Yeni nesil 800V mimarili araçlar için ultra hızlı enerji aktarımı." }
        };
        db.SarjTipleri.AddRange(tipler);
        await db.SaveChangesAsync(cancellationToken);

        var urunler = new[]
        {
            new Urun { UrunAdi = "VoltBox AC-22 Duvar Tipi Ünite", SarjTipiID = tipler[0].SarjTipiID, ElektrikTuru = "AC", UrunAciklama = "Ev, site ve iş yeri otoparkları için akıllı RFID destekli 22 kW AC şarj cihazı." },
            new Urun { UrunAdi = "PowerFlow DC-60 Kompakt Ünite", SarjTipiID = tipler[1].SarjTipiID, ElektrikTuru = "DC", UrunAciklama = "Filo ve ticari noktalar için çift soketli 60 kW DC hızlı şarj istasyonu." },
            new Urun { UrunAdi = "HyperGrid DC-180 Çift Çıkışlı", SarjTipiID = tipler[2].SarjTipiID, ElektrikTuru = "DC", UrunAciklama = "Dinamik yük dengelemeli, dokunmatik ekranlı 180 kW DC şarj ünitesi." },
            new Urun { UrunAdi = "UltraVolt DC-300 Sıvı Soğutmalı", SarjTipiID = tipler[3].SarjTipiID, ElektrikTuru = "DC", UrunAciklama = "Otoyol dinlenme tesisleri için 300 kW sıvı soğutmalı süper hızlı şarj kulesi." }
        };
        db.Urunler.AddRange(urunler);
        await db.SaveChangesAsync(cancellationToken);

        db.UrunMedia.AddRange(
            new UrunMedia { UrunID = urunler[0].UrunID, MediaLink = "/assets/products/voltbox-ac22.svg", MediaTuru = "Görsel" },
            new UrunMedia { UrunID = urunler[1].UrunID, MediaLink = "/assets/products/powerflow-dc60.svg", MediaTuru = "Görsel" },
            new UrunMedia { UrunID = urunler[2].UrunID, MediaLink = "/assets/products/hypergrid-dc180.svg", MediaTuru = "Görsel" },
            new UrunMedia { UrunID = urunler[3].UrunID, MediaLink = "/assets/products/ultravolt-dc300.svg", MediaTuru = "Görsel" }
        );

        db.UrunFiyatlari.AddRange(
            new UrunFiyati { UrunID = urunler[0].UrunID, Fiyat = 38500m, BaslangicTarihi = new DateTime(2026, 1, 1) },
            new UrunFiyati { UrunID = urunler[1].UrunID, Fiyat = 420000m, BaslangicTarihi = new DateTime(2026, 1, 1) },
            new UrunFiyati { UrunID = urunler[2].UrunID, Fiyat = 890000m, BaslangicTarihi = new DateTime(2026, 1, 1) },
            new UrunFiyati { UrunID = urunler[3].UrunID, Fiyat = 1450000m, BaslangicTarihi = new DateTime(2026, 1, 1) }
        );

        var kampanyalar = new[]
        {
            new Kampanya { KampanyaBaslik = "Gece Tarifesi ile %20 Yeşil Enerji İndirimi", KampanyaBaslangicTarihi = new DateTime(2026, 10, 1), KampanyaBitisTarihi = new DateTime(2027, 3, 31), KampanyaDurumu = "Aktif" },
            new Kampanya { KampanyaBaslik = "İlk DC Ultra Hızlı Şarjında %15 Hoş Geldin İndirimi", KampanyaBaslangicTarihi = new DateTime(2026, 9, 1), KampanyaBitisTarihi = new DateTime(2027, 6, 30), KampanyaDurumu = "Aktif" },
            new Kampanya { KampanyaBaslik = "Kurumsal Filo İş Ortaklığı Avantajı", KampanyaBaslangicTarihi = new DateTime(2026, 1, 1), KampanyaBitisTarihi = new DateTime(2027, 12, 31), KampanyaDurumu = "Aktif" }
        };
        db.Kampanyalar.AddRange(kampanyalar);
        await db.SaveChangesAsync(cancellationToken);

        db.KampanyaDetaylari.AddRange(
            new KampanyaDetayi { KampanyaID = kampanyalar[0].KampanyaID, KampanyaMetni = "00:00 - 06:00 saatleri arasında yapılan tüm AC ve DC şarjlarda %20 indirim uygulanır.", IndirimKuponKodu = "GECE20", IndirimOrani = 20m },
            new KampanyaDetayi { KampanyaID = kampanyalar[1].KampanyaID, KampanyaMetni = "Yeni üyelerin ilk 180 kW veya 300 kW DC şarj işleminde anında %15 indirim.", IndirimKuponKodu = "HOSGELDIN15", IndirimOrani = 15m },
            new KampanyaDetayi { KampanyaID = kampanyalar[2].KampanyaID, KampanyaMetni = "5 ve üzeri elektrikli araca sahip kurumsal filolara aylık faturalamada %12 avantaj.", IndirimKuponKodu = "FILO12", IndirimOrani = 12m }
        );

        var kullanicilar = new[]
        {
            new Kullanici { KullaniciAdi = "Ahmet", KullaniciSoyadi = "Yılmaz", KullaniciTelefon = "05321112233", KullaniciEposta = "ahmet.yilmaz@example.com", ParolaHash = "AQAAAAIAAYagAAAAEExampleHashedPassword01" },
            new Kullanici { KullaniciAdi = "Zeynep", KullaniciSoyadi = "Kaya", KullaniciTelefon = "05334445566", KullaniciEposta = "zeynep.kaya@example.com", ParolaHash = "AQAAAAIAAYagAAAAEExampleHashedPassword02" },
            new Kullanici { KullaniciAdi = "Mehmet", KullaniciSoyadi = "Demir", KullaniciTelefon = "05427778899", KullaniciEposta = "mehmet.demir@example.com", ParolaHash = "AQAAAAIAAYagAAAAEExampleHashedPassword03" }
        };
        db.Kullanicilar.AddRange(kullanicilar);
        await db.SaveChangesAsync(cancellationToken);

        db.KullaniciKayitlari.AddRange(
            new KullaniciKaydi { KullaniciID = kullanicilar[0].KullaniciID, OnayDurumu = "Onaylandı" },
            new KullaniciKaydi { KullaniciID = kullanicilar[1].KullaniciID, OnayDurumu = "Onaylandı" },
            new KullaniciKaydi { KullaniciID = kullanicilar[2].KullaniciID, OnayDurumu = "Onaylandı" }
        );

        var araclar = new[]
        {
            new Arac { KullaniciID = kullanicilar[0].KullaniciID, AracMarkasi = "Togg", AracModel = "T10X V2 Uzun Menzil", Plaka = "34 ZES 1923" },
            new Arac { KullaniciID = kullanicilar[1].KullaniciID, AracMarkasi = "Tesla", AracModel = "Model Y Long Range", Plaka = "06 EV 2026" },
            new Arac { KullaniciID = kullanicilar[2].KullaniciID, AracMarkasi = "BMW", AracModel = "iX1 xDrive30", Plaka = "35 EGE 450" }
        };
        db.Araclar.AddRange(araclar);
        await db.SaveChangesAsync(cancellationToken);

        db.FavoriIstasyonlar.AddRange(
            new FavoriIstasyon { KullaniciID = kullanicilar[0].KullaniciID, IstasyonID = istasyonlar[0].IstasyonID },
            new FavoriIstasyon { KullaniciID = kullanicilar[0].KullaniciID, IstasyonID = istasyonlar[1].IstasyonID },
            new FavoriIstasyon { KullaniciID = kullanicilar[1].KullaniciID, IstasyonID = istasyonlar[1].IstasyonID }
        );

        var makineler = new[]
        {
            new SarjMakinesi { IstasyonID = istasyonlar[0].IstasyonID, UrunID = urunler[2].UrunID, MakineKodu = "IST-ZRL-DC01", MakineDurumu = "Boş" },
            new SarjMakinesi { IstasyonID = istasyonlar[0].IstasyonID, UrunID = urunler[2].UrunID, MakineKodu = "IST-ZRL-DC02", MakineDurumu = "Şarj Ediyor" },
            new SarjMakinesi { IstasyonID = istasyonlar[0].IstasyonID, UrunID = urunler[0].UrunID, MakineKodu = "IST-ZRL-AC01", MakineDurumu = "Boş" },
            new SarjMakinesi { IstasyonID = istasyonlar[1].IstasyonID, UrunID = urunler[3].UrunID, MakineKodu = "ANK-CNK-DC01", MakineDurumu = "Boş" },
            new SarjMakinesi { IstasyonID = istasyonlar[1].IstasyonID, UrunID = urunler[1].UrunID, MakineKodu = "ANK-CNK-DC02", MakineDurumu = "Dolu" },
            new SarjMakinesi { IstasyonID = istasyonlar[2].IstasyonID, UrunID = urunler[2].UrunID, MakineKodu = "IZM-BRN-DC01", MakineDurumu = "Boş" },
            new SarjMakinesi { IstasyonID = istasyonlar[3].IstasyonID, UrunID = urunler[1].UrunID, MakineKodu = "BRS-NLF-DC01", MakineDurumu = "Boş" },
            new SarjMakinesi { IstasyonID = istasyonlar[4].IstasyonID, UrunID = urunler[2].UrunID, MakineKodu = "ANT-LRA-DC01", MakineDurumu = "Bakımda" }
        };
        db.SarjMakineleri.AddRange(makineler);
        await db.SaveChangesAsync(cancellationToken);

        db.SarjMakinesiYorumlari.AddRange(
            new SarjMakinesiYorumu { MakineID = makineler[0].MakineID, KullaniciID = kullanicilar[0].KullaniciID, YorumMetni = "180 kW hız gerçekten kararlı, 25 dakikada %20'den %80'e sorunsuz ulaştım.", BegeniSayisi = 18, BegenmemeSayisi = 1 },
            new SarjMakinesiYorumu { MakineID = makineler[3].MakineID, KullaniciID = kullanicilar[1].KullaniciID, YorumMetni = "Ankara çıkışında 300 kW ünite çok hızlı ve kablo erişimi oldukça rahat.", BegeniSayisi = 24, BegenmemeSayisi = 0 },
            new SarjMakinesiYorumu { MakineID = makineler[5].MakineID, KullaniciID = kullanicilar[2].KullaniciID, YorumMetni = "İzmir Bornova istasyonunun konumu çok merkezi, bekleme olmadan şarj ettim.", BegeniSayisi = 11, BegenmemeSayisi = 0 }
        );

        db.SarjMakinesiPuanlamalari.AddRange(
            new SarjMakinesiPuanlamasi { MakineID = makineler[0].MakineID, KullaniciID = kullanicilar[0].KullaniciID, Puan = 5 },
            new SarjMakinesiPuanlamasi { MakineID = makineler[0].MakineID, KullaniciID = kullanicilar[1].KullaniciID, Puan = 5 },
            new SarjMakinesiPuanlamasi { MakineID = makineler[3].MakineID, KullaniciID = kullanicilar[1].KullaniciID, Puan = 5 },
            new SarjMakinesiPuanlamasi { MakineID = makineler[5].MakineID, KullaniciID = kullanicilar[2].KullaniciID, Puan = 4 }
        );

        db.EnerjiTarifeleri.AddRange(
            new EnerjiTarifesi { TarifeAdi = "AC Standart Tarife (22 kW'a kadar)", BirimFiyatKWh = 8.49m, BaslangicTarihi = new DateTime(2026, 10, 1) },
            new EnerjiTarifesi { TarifeAdi = "DC Hızlı Tarife (60 kW)", BirimFiyatKWh = 10.99m, BaslangicTarihi = new DateTime(2026, 10, 1) },
            new EnerjiTarifesi { TarifeAdi = "DC Ultra Hızlı Tarife (180 - 300 kW)", BirimFiyatKWh = 12.49m, BaslangicTarihi = new DateTime(2026, 10, 1) }
        );

        var islemler = new[]
        {
            new SarjIslemi { KullaniciID = kullanicilar[0].KullaniciID, AracID = araclar[0].AracID, MakineID = makineler[0].MakineID, BaslangicTarihi = DateTime.Now.AddHours(-5), BitisTarihi = DateTime.Now.AddHours(-4), TuketilenEnerjiKWh = 52.400m, IslemDurumu = "Tamamlandı" },
            new SarjIslemi { KullaniciID = kullanicilar[1].KullaniciID, AracID = araclar[1].AracID, MakineID = makineler[1].MakineID, BaslangicTarihi = DateTime.Now.AddMinutes(-22), BitisTarihi = null, TuketilenEnerjiKWh = 34.800m, IslemDurumu = "Devam Ediyor" },
            new SarjIslemi { KullaniciID = kullanicilar[2].KullaniciID, AracID = araclar[2].AracID, MakineID = makineler[5].MakineID, BaslangicTarihi = DateTime.Now.AddDays(-1), BitisTarihi = DateTime.Now.AddDays(-1).AddMinutes(31), TuketilenEnerjiKWh = 41.250m, IslemDurumu = "Tamamlandı" }
        };
        db.SarjIslemleri.AddRange(islemler);
        await db.SaveChangesAsync(cancellationToken);

        db.AracSarjTakip.Add(new AracSarjTakip
        {
            SarjIslemiID = islemler[1].SarjIslemiID,
            AnlikSarjYuzdesi = 68,
            TahminiTamamlanmaSuresi = 14
        });

        db.EnerjiTuketimi.AddRange(
            new EnerjiTuketimi { MakineID = makineler[0].MakineID, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 412.500m },
            new EnerjiTuketimi { MakineID = makineler[1].MakineID, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 389.200m },
            new EnerjiTuketimi { MakineID = makineler[3].MakineID, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 625.800m },
            new EnerjiTuketimi { MakineID = makineler[5].MakineID, OlcumTarihi = DateTime.Now.AddDays(-1), TuketilenEnerjiKWh = 298.400m }
        );

        var odemeYontemleri = new[]
        {
            new OdemeYontemi { OdemeYontemiAdi = "Kredi / Banka Kartı" },
            new OdemeYontemi { OdemeYontemiAdi = "Mobil Cüzdan / QR Ödeme" },
            new OdemeYontemi { OdemeYontemiAdi = "Kurumsal Filo Kartı" }
        };
        db.OdemeYontemleri.AddRange(odemeYontemleri);
        await db.SaveChangesAsync(cancellationToken);

        var odemeler = new[]
        {
            new Odeme { SarjIslemiID = islemler[0].SarjIslemiID, Tutar = 654.48m, OdemeDurumu = "Başarılı", OdemeYontemiID = odemeYontemleri[0].OdemeYontemiID },
            new Odeme { SarjIslemiID = islemler[2].SarjIslemiID, Tutar = 515.21m, OdemeDurumu = "Başarılı", OdemeYontemiID = odemeYontemleri[1].OdemeYontemiID }
        };
        db.Odemeler.AddRange(odemeler);
        await db.SaveChangesAsync(cancellationToken);

        db.OdemeDetaylari.AddRange(
            new OdemeDetayi { OdemeID = odemeler[0].OdemeID, OdemeSaglayiciReferansi = "PAY-TR-20261127-88421", KartMarkasi = "Mastercard", MaskelenmisKartNumarasi = "5400 61** **** 4821" },
            new OdemeDetayi { OdemeID = odemeler[1].OdemeID, OdemeSaglayiciReferansi = "PAY-TR-20261126-77310", KartMarkasi = "Visa", MaskelenmisKartNumarasi = "4543 60** **** 1904" }
        );

        db.Faturalar.AddRange(
            new Fatura { SarjIslemiID = islemler[0].SarjIslemiID, KullanimSuresi = 36, Tutar = 654.48m },
            new Fatura { SarjIslemiID = islemler[2].SarjIslemiID, KullanimSuresi = 31, Tutar = 515.21m }
        );

        db.SarjRezervasyonlari.AddRange(
            new SarjRezervasyonu { KullaniciID = kullanicilar[0].KullaniciID, MakineID = makineler[3].MakineID, BaslangicTarihi = DateTime.Now.AddHours(2), BitisTarihi = DateTime.Now.AddHours(3), RezervasyonDurumu = "Aktif" },
            new SarjRezervasyonu { KullaniciID = kullanicilar[1].KullaniciID, MakineID = makineler[5].MakineID, BaslangicTarihi = DateTime.Now.AddHours(4), BitisTarihi = DateTime.Now.AddHours(5), RezervasyonDurumu = "Aktif" }
        );

        db.BakimKayitlari.AddRange(
            new BakimKaydi { MakineID = makineler[7].MakineID, BakimAciklamasi = "180 kW güç modülü ve sıvı soğutma pompası periyodik kontrolü.", BakimSonucu = "Devam Ediyor" },
            new BakimKaydi { MakineID = makineler[0].MakineID, BakimAciklamasi = "CCS2 soket kilitleme mekanizması ve ekran kalibrasyonu kontrol edildi.", BakimSonucu = "Başarılı - Hizmete Hazır" }
        );

        db.MusteriHizmetleri.Add(new MusteriHizmeti
        {
            KullaniciID = kullanicilar[0].KullaniciID,
            DestekNo = "DST-2026-1001",
            DestekMetni = "Fatura e-posta gönderimi kurumsal adresime yönlendirilsin.",
            DestekDurumu = "Çözüldü"
        });

        db.SikcaSorulanSorular.AddRange(
            new SikcaSorulanSoru { SoruMetni = "Şarj işlemini nasıl başlatabilirim?", CevapMetni = "İstasyon haritasından uygun makineyi seçip rezervasyon oluşturabilir veya soketi aracınıza bağlayarak mobil uygulama / QR kod üzerinden şarjı anında başlatabilirsiniz.", YayinDurumu = true },
            new SikcaSorulanSoru { SoruMetni = "AC ve DC şarj arasındaki fark nedir?", CevapMetni = "AC şarj (22 kW'a kadar) şehir içi ve uzun süreli parklar için idealdir. DC hızlı ve ultra hızlı şarj (60 kW - 300 kW) ise bataryanızı 20-35 dakika içinde %80 doluluğa ulaştırır.", YayinDurumu = true },
            new SikcaSorulanSoru { SoruMetni = "Ödeme bilgilerim veritabanında nasıl korunuyor?", CevapMetni = "Ödeme işlemlerinde PCI-DSS uyumlu ödeme sağlayıcı referansı kullanılır; gerçek kart numaranız ve CVV bilginiz kesinlikle saklanmaz, yalnızca maskelenmiş kart bilgisi tutulur.", YayinDurumu = true },
            new SikcaSorulanSoru { SoruMetni = "İstasyon rezervasyonu çakışması olur mu?", CevapMetni = "Hayır. Veritabanı düzeyindeki trigger ve sistem kuralları sayesinde aynı makine için aynı zaman aralığında ikinci bir aktif rezervasyon oluşturulması engellenir.", YayinDurumu = true }
        );

        db.SikayetOneriler.Add(new SikayetOneri
        {
            KullaniciID = kullanicilar[1].KullaniciID,
            MesajMetni = "Otoyol dinlenme tesislerindeki 300 kW ünite sayısının artırılmasını öneriyorum.",
            Durum = "Değerlendirildi"
        });

        db.Duyurular.AddRange(
            new Duyuru { DuyuruBaslik = "Yeni 300 kW HyperCharge Noktaları Hizmette", DuyuruMetni = "İstanbul, Ankara ve İzmir ana arterlerinde %100 yenilenebilir enerji sertifikalı yeni ultra hızlı şarj noktalarımız aktif edildi.", YayinDurumu = true },
            new Duyuru { DuyuruBaslik = "Gece Tarifesi Kampanyası Başladı", DuyuruMetni = "00:00 - 06:00 saatleri arasında GECE20 kodu ile tüm istasyonlarda %20 indirimli enerji fırsatı.", YayinDurumu = true }
        );

        await db.SaveChangesAsync(cancellationToken);
        _initialized = true;
    }

    private static async Task EnsureFunctionsAsync(SarjYonetimDbContext db, CancellationToken cancellationToken)
    {
        try
        {
            await db.Database.ExecuteSqlRawAsync(@"
CREATE OR ALTER FUNCTION dbo.fn_IndirimliSarjTutari
(
    @TuketilenKWh DECIMAL(10,3),
    @BirimFiyatKWh DECIMAL(10,4),
    @IndirimYuzdesi DECIMAL(5,2)
)
RETURNS DECIMAL(18,2)
WITH INLINE = ON
AS
BEGIN
    RETURN CAST(
        COALESCE(@TuketilenKWh, 0) * COALESCE(@BirimFiyatKWh, 0)
        * (1 - (COALESCE(@IndirimYuzdesi, 0) / 100.0))
        AS DECIMAL(18,2)
    );
END;", cancellationToken);
        }
        catch
        {
            await db.Database.ExecuteSqlRawAsync(@"
CREATE OR ALTER FUNCTION dbo.fn_IndirimliSarjTutari
(
    @TuketilenKWh DECIMAL(10,3),
    @BirimFiyatKWh DECIMAL(10,4),
    @IndirimYuzdesi DECIMAL(5,2)
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    RETURN CAST(
        COALESCE(@TuketilenKWh, 0) * COALESCE(@BirimFiyatKWh, 0)
        * (1 - (COALESCE(@IndirimYuzdesi, 0) / 100.0))
        AS DECIMAL(18,2)
    );
END;", cancellationToken);
        }

        var sqlStatements = new[]
        {
            @"
CREATE OR ALTER FUNCTION dbo.fn_MakineOrtalamaPuan
(
    @MakineID INT
)
RETURNS DECIMAL(3,2)
AS
BEGIN
    DECLARE @Ortalama DECIMAL(3,2);
    SELECT @Ortalama = AVG(CAST(Puan AS DECIMAL(3,2)))
    FROM dbo.SarjMakinesiPuanlamalari
    WHERE MakineID = @MakineID;
    RETURN COALESCE(@Ortalama, 0.00);
END;",
            @"
CREATE OR ALTER FUNCTION dbo.fn_KullaniciToplamEnerjiKWh
(
    @KullaniciID INT
)
RETURNS DECIMAL(12,3)
AS
BEGIN
    DECLARE @ToplamKWh DECIMAL(12,3);
    SELECT @ToplamKWh = SUM(TuketilenEnerjiKWh)
    FROM dbo.SarjIslemleri
    WHERE KullaniciID = @KullaniciID
      AND IslemDurumu = N'Tamamlandı';
    RETURN COALESCE(@ToplamKWh, 0.000);
END;",
            @"
CREATE OR ALTER FUNCTION dbo.fn_IstasyonMusaitMakineSayisi
(
    @IstasyonID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @MusaitSayi INT;
    SELECT @MusaitSayi = COUNT(*)
    FROM dbo.SarjMakineleri
    WHERE IstasyonID = @IstasyonID
      AND MakineDurumu = N'Boş';
    RETURN COALESCE(@MusaitSayi, 0);
END;",
            @"
CREATE OR ALTER FUNCTION dbo.fn_SehreGoreMusaitMakineler
(
    @Il NVARCHAR(60)
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        i.IstasyonID,
        i.IstasyonAdi,
        k.Il,
        k.Ilce,
        k.Adres,
        m.MakineID,
        m.MakineKodu,
        m.MakineDurumu,
        u.UrunAdi,
        u.ElektrikTuru,
        st.SarjTipiAdi
    FROM dbo.Istasyonlar AS i
    INNER JOIN dbo.IstasyonKonumlari AS k ON k.KonumID = i.IstasyonKonumID
    INNER JOIN dbo.SarjMakineleri AS m ON m.IstasyonID = i.IstasyonID
    INNER JOIN dbo.Urunler AS u ON u.UrunID = m.UrunID
    INNER JOIN dbo.SarjTipleri AS st ON st.SarjTipiID = u.SarjTipiID
    WHERE k.Il = @Il
      AND i.IstasyonDurumu = N'Aktif'
      AND m.MakineDurumu = N'Boş'
);",
            @"
CREATE OR ALTER FUNCTION dbo.fn_TarihAraligiSarjOzeti
(
    @Baslangic DATETIME2,
    @Bitis DATETIME2
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        i.IstasyonID,
        i.IstasyonAdi,
        COUNT(DISTINCT s.SarjIslemiID) AS ToplamIslemSayisi,
        COALESCE(SUM(s.TuketilenEnerjiKWh), 0) AS ToplamEnerjiKWh,
        COALESCE(SUM(CASE WHEN o.OdemeDurumu = N'Başarılı' THEN o.Tutar ELSE 0 END), 0) AS ToplamGelirTL
    FROM dbo.Istasyonlar AS i
    LEFT JOIN dbo.SarjMakineleri AS m ON m.IstasyonID = i.IstasyonID
    LEFT JOIN dbo.SarjIslemleri AS s
        ON s.MakineID = m.MakineID
       AND s.IslemDurumu = N'Tamamlandı'
       AND s.BaslangicTarihi >= @Baslangic
       AND s.BaslangicTarihi < @Bitis
    LEFT JOIN dbo.Odemeler AS o ON o.SarjIslemiID = s.SarjIslemiID
    GROUP BY i.IstasyonID, i.IstasyonAdi
);"
        };

        foreach (var sql in sqlStatements)
        {
            await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
        }
    }

    private static async Task EnsureProceduresAsync(SarjYonetimDbContext db, CancellationToken cancellationToken)
    {
        var procStatements = new[]
        {
            @"
CREATE OR ALTER PROCEDURE dbo.usp_IstasyonMakineleriListele
    @Il NVARCHAR(60) = NULL,
    @MakineDurumu NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        i.IstasyonID,
        i.IstasyonAdi,
        k.Il,
        k.Ilce,
        m.MakineID,
        m.MakineKodu,
        m.MakineDurumu,
        u.UrunAdi,
        u.ElektrikTuru,
        dbo.fn_MakineOrtalamaPuan(m.MakineID) AS OrtalamaPuan
    FROM dbo.Istasyonlar AS i
    INNER JOIN dbo.IstasyonKonumlari AS k ON k.KonumID = i.IstasyonKonumID
    INNER JOIN dbo.SarjMakineleri AS m ON m.IstasyonID = i.IstasyonID
    INNER JOIN dbo.Urunler AS u ON u.UrunID = m.UrunID
    WHERE (@Il IS NULL OR k.Il = @Il)
      AND (@MakineDurumu IS NULL OR m.MakineDurumu = @MakineDurumu)
    ORDER BY k.Il, i.IstasyonAdi, m.MakineKodu;
END;",
            @"
CREATE OR ALTER PROCEDURE dbo.usp_TarihAraligiIslemRaporu
    @Baslangic DATETIME2,
    @Bitis DATETIME2,
    @ToplamKayit INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SarjIslemiID,
        ku.KullaniciAdi + N' ' + ku.KullaniciSoyadi AS Surucu,
        a.Plaka,
        i.IstasyonAdi,
        m.MakineKodu,
        s.BaslangicTarihi,
        s.BitisTarihi,
        s.TuketilenEnerjiKWh,
        s.IslemDurumu
    FROM dbo.SarjIslemleri AS s
    INNER JOIN dbo.Kullanicilar AS ku ON ku.KullaniciID = s.KullaniciID
    INNER JOIN dbo.Araclar AS a ON a.AracID = s.AracID
    INNER JOIN dbo.SarjMakineleri AS m ON m.MakineID = s.MakineID
    INNER JOIN dbo.Istasyonlar AS i ON i.IstasyonID = m.IstasyonID
    WHERE s.BaslangicTarihi >= @Baslangic
      AND s.BaslangicTarihi < @Bitis
    ORDER BY s.BaslangicTarihi DESC;


    SET @ToplamKayit = @@ROWCOUNT;
END;",
            @"
CREATE OR ALTER PROCEDURE dbo.usp_SarjiBitir
    @SarjIslemiID INT, @Tutar DECIMAL(18,2), @Dakika INT, @OdemeYontemiID INT
AS
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        UPDATE dbo.SarjIslemleri
        SET IslemDurumu = N'Tamamlandı', BitisTarihi = SYSDATETIME()
        WHERE SarjIslemiID = @SarjIslemiID;

        INSERT INTO dbo.Faturalar (SarjIslemiID, KullanimSuresi, Tutar)
        VALUES (@SarjIslemiID, @Dakika, @Tutar);

        INSERT INTO dbo.Odemeler (SarjIslemiID, Tutar, OdemeDurumu, OdemeYontemiID)
        VALUES (@SarjIslemiID, @Tutar, N'Başarılı', @OdemeYontemiID);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;"
        };

        foreach (var sql in procStatements)
        {
            await db.Database.ExecuteSqlRawAsync(sql, cancellationToken);
        }
    }
}