/*
===============================================================================
  Elektrikli Araç Şarj İstasyonu ve Enerji Yönetim Sistemi
  MSSQL Veritabanı ve 30 Tablo Oluşturma Betiği
  SQL Server 2019 / 2022 / LocalDB uyumlu
===============================================================================
*/

IF DB_ID(N'ElektrikliAracSarjYonetimiDb') IS NULL
BEGIN
    CREATE DATABASE [ElektrikliAracSarjYonetimiDb];
END
GO

USE [ElektrikliAracSarjYonetimiDb];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================================
   1. İSTASYON VE KONUM TABLOLARI
============================================================================ */

-- 6. IstasyonKonumlari
IF OBJECT_ID(N'dbo.IstasyonKonumlari', N'U') IS NULL
CREATE TABLE dbo.IstasyonKonumlari (
    KonumID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IstasyonKonumlari PRIMARY KEY,
    Il NVARCHAR(60) NOT NULL,
    Ilce NVARCHAR(80) NOT NULL,
    Adres NVARCHAR(300) NOT NULL,
    Enlem DECIMAL(9,6) NOT NULL,
    Boylam DECIMAL(9,6) NOT NULL
);
GO

-- 1. Istasyonlar
IF OBJECT_ID(N'dbo.Istasyonlar', N'U') IS NULL
CREATE TABLE dbo.Istasyonlar (
    IstasyonID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Istasyonlar PRIMARY KEY,
    IstasyonAdi NVARCHAR(150) NOT NULL,
    IstasyonDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_Istasyonlar_Durum DEFAULT N'Aktif',
    IstasyonKonumID INT NOT NULL,
    Aciklama NVARCHAR(500) NULL,
    CONSTRAINT FK_Istasyonlar_IstasyonKonumlari FOREIGN KEY (IstasyonKonumID)
        REFERENCES dbo.IstasyonKonumlari(KonumID) ON DELETE NO ACTION,
    CONSTRAINT CK_Istasyonlar_Durum CHECK (IstasyonDurumu IN (N'Aktif', N'Pasif', N'Bakımda', N'Planlanıyor'))
);
GO

-- 5. IstasyonMap (İsteğe bağlı harita bağlantısı tablosu)
IF OBJECT_ID(N'dbo.IstasyonMap', N'U') IS NULL
CREATE TABLE dbo.IstasyonMap (
    MapID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IstasyonMap PRIMARY KEY,
    IstasyonID INT NOT NULL,
    MapLink NVARCHAR(500) NOT NULL,
    CONSTRAINT FK_IstasyonMap_Istasyonlar FOREIGN KEY (IstasyonID)
        REFERENCES dbo.Istasyonlar(IstasyonID) ON DELETE CASCADE
);
GO

/* ============================================================================
   2. ÜRÜN VE KAMPANYA TABLOLARI
============================================================================ */

-- 10. SarjTipleri
IF OBJECT_ID(N'dbo.SarjTipleri', N'U') IS NULL
CREATE TABLE dbo.SarjTipleri (
    SarjTipiID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SarjTipleri PRIMARY KEY,
    SarjTipiAdi NVARCHAR(100) NOT NULL,
    Aciklama NVARCHAR(300) NULL
);
GO

-- 7. Urunler
IF OBJECT_ID(N'dbo.Urunler', N'U') IS NULL
CREATE TABLE dbo.Urunler (
    UrunID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Urunler PRIMARY KEY,
    UrunAdi NVARCHAR(150) NOT NULL,
    SarjTipiID INT NOT NULL,
    ElektrikTuru NVARCHAR(10) NOT NULL,
    UrunAciklama NVARCHAR(600) NULL,
    CONSTRAINT FK_Urunler_SarjTipleri FOREIGN KEY (SarjTipiID)
        REFERENCES dbo.SarjTipleri(SarjTipiID) ON DELETE NO ACTION,
    CONSTRAINT CK_Urunler_ElektrikTuru CHECK (ElektrikTuru IN (N'AC', N'DC'))
);
GO

-- 8. UrunMedia
IF OBJECT_ID(N'dbo.UrunMedia', N'U') IS NULL
CREATE TABLE dbo.UrunMedia (
    UrunMediaID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UrunMedia PRIMARY KEY,
    UrunID INT NOT NULL,
    MediaLink NVARCHAR(500) NOT NULL,
    MediaTuru NVARCHAR(40) NOT NULL,
    CONSTRAINT FK_UrunMedia_Urunler FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler(UrunID) ON DELETE CASCADE
);
GO

-- 9. UrunFiyatlari
IF OBJECT_ID(N'dbo.UrunFiyatlari', N'U') IS NULL
CREATE TABLE dbo.UrunFiyatlari (
    UrunFiyatID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_UrunFiyatlari PRIMARY KEY,
    UrunID INT NOT NULL,
    Fiyat DECIMAL(18,2) NOT NULL,
    BaslangicTarihi DATETIME2 NOT NULL,
    BitisTarihi DATETIME2 NULL,
    CONSTRAINT FK_UrunFiyatlari_Urunler FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler(UrunID) ON DELETE CASCADE,
    CONSTRAINT CK_UrunFiyatlari_Fiyat CHECK (Fiyat >= 0)
);
GO

-- 11. Kampanyalar
IF OBJECT_ID(N'dbo.Kampanyalar', N'U') IS NULL
CREATE TABLE dbo.Kampanyalar (
    KampanyaID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kampanyalar PRIMARY KEY,
    KampanyaBaslik NVARCHAR(200) NOT NULL,
    KampanyaBaslangicTarihi DATETIME2 NOT NULL,
    KampanyaBitisTarihi DATETIME2 NOT NULL,
    KampanyaDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_Kampanyalar_Durum DEFAULT N'Aktif',
    CONSTRAINT CK_Kampanyalar_Tarih CHECK (KampanyaBitisTarihi >= KampanyaBaslangicTarihi)
);
GO

-- 12. KampanyaDetaylari
IF OBJECT_ID(N'dbo.KampanyaDetaylari', N'U') IS NULL
CREATE TABLE dbo.KampanyaDetaylari (
    KampanyaDetayID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KampanyaDetaylari PRIMARY KEY,
    KampanyaID INT NOT NULL,
    KampanyaMetni NVARCHAR(600) NOT NULL,
    IndirimKuponKodu NVARCHAR(50) NULL,
    IndirimOrani DECIMAL(5,2) NOT NULL,
    CONSTRAINT FK_KampanyaDetaylari_Kampanyalar FOREIGN KEY (KampanyaID)
        REFERENCES dbo.Kampanyalar(KampanyaID) ON DELETE CASCADE,
    CONSTRAINT CK_KampanyaDetaylari_Oran CHECK (IndirimOrani >= 0 AND IndirimOrani <= 100)
);
GO

/* ============================================================================
   3. KULLANICI VE ARAÇ TABLOLARI
============================================================================ */

-- 13. Kullanicilar
IF OBJECT_ID(N'dbo.Kullanicilar', N'U') IS NULL
CREATE TABLE dbo.Kullanicilar (
    KullaniciID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kullanicilar PRIMARY KEY,
    KullaniciAdi NVARCHAR(80) NOT NULL,
    KullaniciSoyadi NVARCHAR(80) NOT NULL,
    KullaniciTelefon NVARCHAR(20) NOT NULL,
    KullaniciEposta NVARCHAR(150) NOT NULL,
    ParolaHash NVARCHAR(256) NULL, -- Düz metin parola yerine güvenli özet saklanır
    KayitTarihi DATETIME2 NOT NULL CONSTRAINT DF_Kullanicilar_KayitTarihi DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_Kullanicilar_Eposta UNIQUE (KullaniciEposta)
);
GO

-- 14. KullaniciKayitlari
IF OBJECT_ID(N'dbo.KullaniciKayitlari', N'U') IS NULL
CREATE TABLE dbo.KullaniciKayitlari (
    KullaniciKayitID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KullaniciKayitlari PRIMARY KEY,
    KullaniciID INT NOT NULL,
    KayitTarihi DATETIME2 NOT NULL CONSTRAINT DF_KullaniciKayitlari_KayitTarihi DEFAULT SYSDATETIME(),
    OnayDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_KullaniciKayitlari_Onay DEFAULT N'Onay Bekliyor',
    CONSTRAINT FK_KullaniciKayitlari_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE CASCADE,
    CONSTRAINT CK_KullaniciKayitlari_Onay CHECK (OnayDurumu IN (N'Onay Bekliyor', N'Onaylandı', N'Reddedildi'))
);
GO

-- 15. Araclar
IF OBJECT_ID(N'dbo.Araclar', N'U') IS NULL
CREATE TABLE dbo.Araclar (
    AracID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Araclar PRIMARY KEY,
    KullaniciID INT NOT NULL,
    AracModel NVARCHAR(100) NOT NULL,
    AracMarkasi NVARCHAR(100) NOT NULL,
    Plaka NVARCHAR(20) NOT NULL,
    CONSTRAINT FK_Araclar_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE CASCADE,
    CONSTRAINT UQ_Araclar_Plaka UNIQUE (Plaka)
);
GO

-- 17. FavoriIstasyonlar
IF OBJECT_ID(N'dbo.FavoriIstasyonlar', N'U') IS NULL
CREATE TABLE dbo.FavoriIstasyonlar (
    KullaniciID INT NOT NULL,
    IstasyonID INT NOT NULL,
    FavoriyeEklemeTarihi DATETIME2 NOT NULL CONSTRAINT DF_FavoriIstasyonlar_Tarih DEFAULT SYSDATETIME(),
    CONSTRAINT PK_FavoriIstasyonlar PRIMARY KEY (KullaniciID, IstasyonID),
    CONSTRAINT FK_FavoriIstasyonlar_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE CASCADE,
    CONSTRAINT FK_FavoriIstasyonlar_Istasyonlar FOREIGN KEY (IstasyonID)
        REFERENCES dbo.Istasyonlar(IstasyonID) ON DELETE CASCADE
);
GO

/* ============================================================================
   ŞARJ MAKİNELERİ, YORUMLAR VE PUANLAMALAR
============================================================================ */

-- 2. SarjMakineleri
IF OBJECT_ID(N'dbo.SarjMakineleri', N'U') IS NULL
CREATE TABLE dbo.SarjMakineleri (
    MakineID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SarjMakineleri PRIMARY KEY,
    IstasyonID INT NOT NULL,
    UrunID INT NOT NULL,
    MakineKodu NVARCHAR(50) NOT NULL,
    MakineDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_SarjMakineleri_Durum DEFAULT N'Boş',
    CONSTRAINT FK_SarjMakineleri_Istasyonlar FOREIGN KEY (IstasyonID)
        REFERENCES dbo.Istasyonlar(IstasyonID) ON DELETE NO ACTION,
    CONSTRAINT FK_SarjMakineleri_Urunler FOREIGN KEY (UrunID)
        REFERENCES dbo.Urunler(UrunID) ON DELETE NO ACTION,
    CONSTRAINT UQ_SarjMakineleri_MakineKodu UNIQUE (MakineKodu),
    CONSTRAINT CK_SarjMakineleri_Durum CHECK (MakineDurumu IN (N'Boş', N'Dolu', N'Şarj Ediyor', N'Arızalı', N'Bakımda'))
);
GO

-- 3. SarjMakinesiYorumlari
IF OBJECT_ID(N'dbo.SarjMakinesiYorumlari', N'U') IS NULL
CREATE TABLE dbo.SarjMakinesiYorumlari (
    YorumID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SarjMakinesiYorumlari PRIMARY KEY,
    MakineID INT NOT NULL,
    KullaniciID INT NOT NULL,
    YorumMetni NVARCHAR(1000) NOT NULL,
    YorumTarihi DATETIME2 NOT NULL CONSTRAINT DF_SarjMakinesiYorumlari_Tarih DEFAULT SYSDATETIME(),
    BegeniSayisi INT NOT NULL CONSTRAINT DF_SarjMakinesiYorumlari_Begeni DEFAULT 0,
    BegenmemeSayisi INT NOT NULL CONSTRAINT DF_SarjMakinesiYorumlari_Begenmeme DEFAULT 0,
    CONSTRAINT FK_SarjMakinesiYorumlari_Makineler FOREIGN KEY (MakineID)
        REFERENCES dbo.SarjMakineleri(MakineID) ON DELETE CASCADE,
    CONSTRAINT FK_SarjMakinesiYorumlari_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE NO ACTION
);
GO

-- 4. SarjMakinesiPuanlamalari (Aynı kullanıcı ve makine için tek puan kuralı)
IF OBJECT_ID(N'dbo.SarjMakinesiPuanlamalari', N'U') IS NULL
CREATE TABLE dbo.SarjMakinesiPuanlamalari (
    PuanID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SarjMakinesiPuanlamalari PRIMARY KEY,
    MakineID INT NOT NULL,
    KullaniciID INT NOT NULL,
    Puan TINYINT NOT NULL,
    PuanTarihi DATETIME2 NOT NULL CONSTRAINT DF_SarjMakinesiPuanlamalari_Tarih DEFAULT SYSDATETIME(),
    CONSTRAINT FK_SarjMakinesiPuanlamalari_Makineler FOREIGN KEY (MakineID)
        REFERENCES dbo.SarjMakineleri(MakineID) ON DELETE CASCADE,
    CONSTRAINT FK_SarjMakinesiPuanlamalari_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE NO ACTION,
    CONSTRAINT UQ_SarjMakinesiPuanlamalari_KullaniciMakine UNIQUE (KullaniciID, MakineID),
    CONSTRAINT CK_SarjMakinesiPuanlamalari_Puan CHECK (Puan BETWEEN 1 AND 5)
);
GO

/* ============================================================================
   4. ŞARJ, ENERJİ VE FİNANS TABLOLARI
============================================================================ */

-- 18. SarjIslemleri
IF OBJECT_ID(N'dbo.SarjIslemleri', N'U') IS NULL
CREATE TABLE dbo.SarjIslemleri (
    SarjIslemiID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SarjIslemleri PRIMARY KEY,
    KullaniciID INT NOT NULL,
    AracID INT NOT NULL,
    MakineID INT NOT NULL,
    BaslangicTarihi DATETIME2 NOT NULL CONSTRAINT DF_SarjIslemleri_Baslangic DEFAULT SYSDATETIME(),
    BitisTarihi DATETIME2 NULL,
    TuketilenEnerjiKWh DECIMAL(10,3) NOT NULL CONSTRAINT DF_SarjIslemleri_Enerji DEFAULT 0,
    IslemDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_SarjIslemleri_Durum DEFAULT N'Devam Ediyor',
    CONSTRAINT FK_SarjIslemleri_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE NO ACTION,
    CONSTRAINT FK_SarjIslemleri_Araclar FOREIGN KEY (AracID)
        REFERENCES dbo.Araclar(AracID) ON DELETE NO ACTION,
    CONSTRAINT FK_SarjIslemleri_Makineler FOREIGN KEY (MakineID)
        REFERENCES dbo.SarjMakineleri(MakineID) ON DELETE NO ACTION,
    CONSTRAINT CK_SarjIslemleri_Enerji CHECK (TuketilenEnerjiKWh >= 0)
);
GO

-- 16. AracSarjTakip
IF OBJECT_ID(N'dbo.AracSarjTakip', N'U') IS NULL
CREATE TABLE dbo.AracSarjTakip (
    TakipID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AracSarjTakip PRIMARY KEY,
    SarjIslemiID INT NOT NULL,
    AnlikSarjYuzdesi TINYINT NOT NULL,
    TahminiTamamlanmaSuresi INT NOT NULL, -- Dakika cinsinden kalan süre
    OlcumTarihi DATETIME2 NOT NULL CONSTRAINT DF_AracSarjTakip_Olcum DEFAULT SYSDATETIME(),
    CONSTRAINT FK_AracSarjTakip_SarjIslemleri FOREIGN KEY (SarjIslemiID)
        REFERENCES dbo.SarjIslemleri(SarjIslemiID) ON DELETE CASCADE,
    CONSTRAINT CK_AracSarjTakip_Yuzde CHECK (AnlikSarjYuzdesi BETWEEN 0 AND 100)
);
GO

-- 19. EnerjiTuketimi
IF OBJECT_ID(N'dbo.EnerjiTuketimi', N'U') IS NULL
CREATE TABLE dbo.EnerjiTuketimi (
    EnerjiTuketimiID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EnerjiTuketimi PRIMARY KEY,
    MakineID INT NOT NULL,
    OlcumTarihi DATETIME2 NOT NULL CONSTRAINT DF_EnerjiTuketimi_Olcum DEFAULT SYSDATETIME(),
    TuketilenEnerjiKWh DECIMAL(12,3) NOT NULL,
    CONSTRAINT FK_EnerjiTuketimi_Makineler FOREIGN KEY (MakineID)
        REFERENCES dbo.SarjMakineleri(MakineID) ON DELETE CASCADE,
    CONSTRAINT CK_EnerjiTuketimi_KWh CHECK (TuketilenEnerjiKWh >= 0)
);
GO

-- 20. EnerjiTarifeleri
IF OBJECT_ID(N'dbo.EnerjiTarifeleri', N'U') IS NULL
CREATE TABLE dbo.EnerjiTarifeleri (
    TarifeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_EnerjiTarifeleri PRIMARY KEY,
    TarifeAdi NVARCHAR(120) NOT NULL,
    BirimFiyatKWh DECIMAL(10,4) NOT NULL,
    BaslangicTarihi DATETIME2 NOT NULL,
    BitisTarihi DATETIME2 NULL,
    CONSTRAINT CK_EnerjiTarifeleri_Fiyat CHECK (BirimFiyatKWh >= 0)
);
GO

-- 23. OdemeYontemleri
IF OBJECT_ID(N'dbo.OdemeYontemleri', N'U') IS NULL
CREATE TABLE dbo.OdemeYontemleri (
    OdemeYontemiID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OdemeYontemleri PRIMARY KEY,
    OdemeYontemiAdi NVARCHAR(80) NOT NULL
);
GO

-- 21. Odemeler
IF OBJECT_ID(N'dbo.Odemeler', N'U') IS NULL
CREATE TABLE dbo.Odemeler (
    OdemeID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Odemeler PRIMARY KEY,
    SarjIslemiID INT NOT NULL,
    OdemeTarihi DATETIME2 NOT NULL CONSTRAINT DF_Odemeler_Tarih DEFAULT SYSDATETIME(),
    Tutar DECIMAL(18,2) NOT NULL,
    OdemeDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_Odemeler_Durum DEFAULT N'Bekliyor',
    OdemeYontemiID INT NOT NULL,
    CONSTRAINT FK_Odemeler_SarjIslemleri FOREIGN KEY (SarjIslemiID)
        REFERENCES dbo.SarjIslemleri(SarjIslemiID) ON DELETE NO ACTION,
    CONSTRAINT FK_Odemeler_OdemeYontemleri FOREIGN KEY (OdemeYontemiID)
        REFERENCES dbo.OdemeYontemleri(OdemeYontemiID) ON DELETE NO ACTION,
    CONSTRAINT CK_Odemeler_Durum CHECK (OdemeDurumu IN (N'Başarılı', N'Bekliyor', N'Başarısız', N'İade Edildi')),
    CONSTRAINT CK_Odemeler_Tutar CHECK (Tutar >= 0)
);
GO

-- 22. OdemeDetaylari (Gerçek kart numarası ve CVV kesinlikle saklanmaz)
IF OBJECT_ID(N'dbo.OdemeDetaylari', N'U') IS NULL
CREATE TABLE dbo.OdemeDetaylari (
    OdemeDetayID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OdemeDetaylari PRIMARY KEY,
    OdemeID INT NOT NULL,
    OdemeSaglayiciReferansi NVARCHAR(120) NOT NULL,
    KartMarkasi NVARCHAR(40) NOT NULL,
    MaskelenmisKartNumarasi NVARCHAR(25) NOT NULL,
    CONSTRAINT FK_OdemeDetaylari_Odemeler FOREIGN KEY (OdemeID)
        REFERENCES dbo.Odemeler(OdemeID) ON DELETE CASCADE
);
GO

-- 24. Faturalar
IF OBJECT_ID(N'dbo.Faturalar', N'U') IS NULL
CREATE TABLE dbo.Faturalar (
    FaturaID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Faturalar PRIMARY KEY,
    SarjIslemiID INT NOT NULL,
    FaturaTarihi DATETIME2 NOT NULL CONSTRAINT DF_Faturalar_Tarih DEFAULT SYSDATETIME(),
    KullanimSuresi INT NOT NULL, -- Dakika cinsinden süre
    Tutar DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_Faturalar_SarjIslemleri FOREIGN KEY (SarjIslemiID)
        REFERENCES dbo.SarjIslemleri(SarjIslemiID) ON DELETE NO ACTION,
    CONSTRAINT CK_Faturalar_Tutar CHECK (Tutar >= 0)
);
GO

-- 25. SarjRezervasyonlari
IF OBJECT_ID(N'dbo.SarjRezervasyonlari', N'U') IS NULL
CREATE TABLE dbo.SarjRezervasyonlari (
    RezervasyonID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SarjRezervasyonlari PRIMARY KEY,
    KullaniciID INT NOT NULL,
    MakineID INT NOT NULL,
    BaslangicTarihi DATETIME2 NOT NULL,
    BitisTarihi DATETIME2 NOT NULL,
    RezervasyonDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_SarjRezervasyonlari_Durum DEFAULT N'Aktif',
    CONSTRAINT FK_SarjRezervasyonlari_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE NO ACTION,
    CONSTRAINT FK_SarjRezervasyonlari_Makineler FOREIGN KEY (MakineID)
        REFERENCES dbo.SarjMakineleri(MakineID) ON DELETE NO ACTION,
    CONSTRAINT CK_SarjRezervasyonlari_Tarih CHECK (BitisTarihi > BaslangicTarihi),
    CONSTRAINT CK_SarjRezervasyonlari_Durum CHECK (RezervasyonDurumu IN (N'Aktif', N'Tamamlandı', N'İptal Edildi'))
);
GO

-- Aynı makine için çakışan aktif rezervasyonları engelleyen trigger
CREATE OR ALTER TRIGGER dbo.TR_SarjRezervasyonlari_CakismaEngelle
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
           AND r.RezervasyonDurumu = N'Aktif'
           AND i.RezervasyonDurumu = N'Aktif'
           AND i.BaslangicTarihi < r.BitisTarihi
           AND i.BitisTarihi > r.BaslangicTarihi
    )
    BEGIN
        RAISERROR(N'Seçilen şarj makinesi için belirtilen tarih aralığında çakışan aktif bir rezervasyon bulunmaktadır.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO

/* ============================================================================
   5. BAKIM VE WEB SİTESİ TABLOLARI
============================================================================ */

-- 26. BakimKayitlari
IF OBJECT_ID(N'dbo.BakimKayitlari', N'U') IS NULL
CREATE TABLE dbo.BakimKayitlari (
    BakimID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BakimKayitlari PRIMARY KEY,
    MakineID INT NOT NULL,
    BakimTarihi DATETIME2 NOT NULL CONSTRAINT DF_BakimKayitlari_Tarih DEFAULT SYSDATETIME(),
    BakimAciklamasi NVARCHAR(600) NOT NULL,
    BakimSonucu NVARCHAR(150) NOT NULL,
    CONSTRAINT FK_BakimKayitlari_Makineler FOREIGN KEY (MakineID)
        REFERENCES dbo.SarjMakineleri(MakineID) ON DELETE CASCADE
);
GO

-- 27. MusteriHizmetleri
IF OBJECT_ID(N'dbo.MusteriHizmetleri', N'U') IS NULL
CREATE TABLE dbo.MusteriHizmetleri (
    DestekID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MusteriHizmetleri PRIMARY KEY,
    KullaniciID INT NOT NULL,
    DestekNo NVARCHAR(30) NOT NULL,
    DestekMetni NVARCHAR(1500) NOT NULL,
    OlusturmaTarihi DATETIME2 NOT NULL CONSTRAINT DF_MusteriHizmetleri_Tarih DEFAULT SYSDATETIME(),
    DestekDurumu NVARCHAR(30) NOT NULL CONSTRAINT DF_MusteriHizmetleri_Durum DEFAULT N'Açık',
    CONSTRAINT FK_MusteriHizmetleri_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE CASCADE,
    CONSTRAINT UQ_MusteriHizmetleri_DestekNo UNIQUE (DestekNo)
);
GO

-- 28. SikcaSorulanSorular
IF OBJECT_ID(N'dbo.SikcaSorulanSorular', N'U') IS NULL
CREATE TABLE dbo.SikcaSorulanSorular (
    SoruID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SikcaSorulanSorular PRIMARY KEY,
    SoruMetni NVARCHAR(400) NOT NULL,
    CevapMetni NVARCHAR(2000) NOT NULL,
    YayinDurumu BIT NOT NULL CONSTRAINT DF_SikcaSorulanSorular_Yayin DEFAULT 1
);
GO

-- 29. SikayetOneriler
IF OBJECT_ID(N'dbo.SikayetOneriler', N'U') IS NULL
CREATE TABLE dbo.SikayetOneriler (
    SikayetOneriID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SikayetOneriler PRIMARY KEY,
    KullaniciID INT NOT NULL,
    MesajMetni NVARCHAR(1500) NOT NULL,
    OlusturmaTarihi DATETIME2 NOT NULL CONSTRAINT DF_SikayetOneriler_Tarih DEFAULT SYSDATETIME(),
    Durum NVARCHAR(30) NOT NULL CONSTRAINT DF_SikayetOneriler_Durum DEFAULT N'İnceleniyor',
    CONSTRAINT FK_SikayetOneriler_Kullanicilar FOREIGN KEY (KullaniciID)
        REFERENCES dbo.Kullanicilar(KullaniciID) ON DELETE CASCADE
);
GO

-- 30. Duyurular
IF OBJECT_ID(N'dbo.Duyurular', N'U') IS NULL
CREATE TABLE dbo.Duyurular (
    DuyuruID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Duyurular PRIMARY KEY,
    DuyuruBaslik NVARCHAR(200) NOT NULL,
    DuyuruMetni NVARCHAR(2000) NOT NULL,
    YayinTarihi DATETIME2 NOT NULL CONSTRAINT DF_Duyurular_Tarih DEFAULT SYSDATETIME(),
    YayinDurumu BIT NOT NULL CONSTRAINT DF_Duyurular_Yayin DEFAULT 1
);
GO

/* ============================================================================
   PERFORMANS İNDEKSLERİ
============================================================================ */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SarjMakineleri_IstasyonID' AND object_id = OBJECT_ID(N'dbo.SarjMakineleri'))
    CREATE INDEX IX_SarjMakineleri_IstasyonID ON dbo.SarjMakineleri(IstasyonID);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SarjIslemleri_Makine_Tarih' AND object_id = OBJECT_ID(N'dbo.SarjIslemleri'))
    CREATE INDEX IX_SarjIslemleri_Makine_Tarih ON dbo.SarjIslemleri(MakineID, BaslangicTarihi DESC);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_SarjRezervasyonlari_Makine_Tarih' AND object_id = OBJECT_ID(N'dbo.SarjRezervasyonlari'))
    CREATE INDEX IX_SarjRezervasyonlari_Makine_Tarih ON dbo.SarjRezervasyonlari(MakineID, BaslangicTarihi, BitisTarihi);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_EnerjiTuketimi_Makine_Olcum' AND object_id = OBJECT_ID(N'dbo.EnerjiTuketimi'))
    CREATE INDEX IX_EnerjiTuketimi_Makine_Olcum ON dbo.EnerjiTuketimi(MakineID, OlcumTarihi DESC);
GO

PRINT N'ElektrikliAracSarjYonetimiDb için 30 tablo başarıyla oluşturuldu.';
GO
