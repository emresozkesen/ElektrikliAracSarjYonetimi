/*
===============================================================================
  YİM - Elektrikli Araç Şarj İstasyonu ve Enerji Yönetim Sistemi
  6 Adet T-SQL Fonksiyonu (4 Scalar UDF + 2 Inline TVF)
  Yeni tablo oluşturmaz; mevcut 30 tablo üzerinde hesaplama ve sorgulama yapar.
===============================================================================
*/

USE [ElektrikliAracSarjYonetimiDb];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- 1. Scalar UDF: İndirimli net şarj tutarını TL olarak hesaplar
CREATE OR ALTER FUNCTION dbo.fn_IndirimliSarjTutari
(
    @TuketilenKWh DECIMAL(10,3),
    @BirimFiyatKWh DECIMAL(10,4),
    @IndirimYuzdesi DECIMAL(5,2) -- Örn: %20 indirim için 20 gönderilir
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
END;
GO

-- 2. Scalar UDF: Şarj makinesinin ortalama yıldız puanını döndürür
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
END;
GO

-- 3. Scalar UDF: Kullanıcının tamamlanmış şarj işlemlerindeki toplam kWh tüketimini döndürür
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
END;
GO

-- 4. Scalar UDF: İstasyondaki müsait ('Boş') şarj makinesi sayısını döndürür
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
END;
GO

-- 5. Inline TVF: Seçilen şehirdeki aktif istasyonların müsait ('Boş') makinelerini listeler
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
);
GO

-- 6. Inline TVF: Verilen tarih aralığında istasyon bazlı tamamlanan işlem, kWh ve gelir özeti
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
);
GO

PRINT N'6 adet T-SQL fonksiyonu başarıyla oluşturuldu / güncellendi.';
GO
