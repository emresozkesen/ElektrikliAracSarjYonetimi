/*
===============================================================================
  YİM - Elektrikli Araç Şarj İstasyonu ve Enerji Yönetim Sistemi
  2 Adet T-SQL Stored Procedure
  Yeni tablo oluşturmaz; mevcut 30 tablo üzerinde raporlama ve filtreleme yapar.
===============================================================================
*/

USE [ElektrikliAracSarjYonetimiDb];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. İstasyon ve şarj makinelerini şehir ve duruma göre listeleyen procedure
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
END;
GO

-- 2. Tarih aralığına göre şarj işlemlerini listeleyen ve toplam kayıt sayısını OUTPUT ile döndüren procedure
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
END;
GO

PRINT N'2 adet Stored Procedure başarıyla oluşturuldu / güncellendi.';
GO
