/*
===============================================================================
  Elektrikli Araç Şarj İstasyonu ve Enerji Yönetim Sistemi
  Örnek Başlangıç Verileri (30 Tablo)
===============================================================================
*/

USE [ElektrikliAracSarjYonetimiDb];
GO

SET NOCOUNT ON;

IF NOT EXISTS (SELECT 1 FROM dbo.IstasyonKonumlari)
BEGIN
    -- 6. IstasyonKonumlari
    INSERT INTO dbo.IstasyonKonumlari (Il, Ilce, Adres, Enlem, Boylam) VALUES
    (N'İstanbul', N'Beşiktaş', N'Levazım Mah. Koru Sok. No:2 Zorlu Center Otopark', 41.066200, 29.017400),
    (N'Ankara', N'Çankaya', N'Mustafa Kemal Mah. Dumlupınar Blv. No:274 Enerji Plaza', 39.910200, 32.775500),
    (N'İzmir', N'Bornova', N'Kazımdirik Mah. Ankara Cad. No:120 Ege Enerji Hub', 38.458100, 27.213400),
    (N'Bursa', N'Nilüfer', N'Odunluk Mah. İzmir Yolu Cad. No:88', 40.211600, 28.983400),
    (N'Antalya', N'Muratpaşa', N'Şirinyalı Mah. Lara Cad. No:145', 36.854800, 30.742900);

    -- 1. Istasyonlar
    INSERT INTO dbo.Istasyonlar (IstasyonAdi, IstasyonDurumu, IstasyonKonumID, Aciklama) VALUES
    (N'YİM Zorlu Center Ultra Hub', N'Aktif', 1, N'7/24 açık, kapalı otopark içi ultra hızlı DC ve AC üniteler.'),
    (N'YİM Ankara Enerji Meydanı', N'Aktif', 2, N'Şehirlerarası geçiş güzergahında yüksek güçlü 300 kW şarj alanı.'),
    (N'YİM İzmir Bornova İstasyonu', N'Aktif', 3, N'Güneş enerjisi destekli hibrit hızlı şarj noktası.'),
    (N'YİM Bursa Nilüfer Hub', N'Aktif', 4, N'AVM otoparkı girişinde 4 soketli hızlı şarj noktası.'),
    (N'YİM Antalya Lara Sahil', N'Bakımda', 5, N'Yeni nesil 180 kW ünite yükseltme çalışması devam etmektedir.');

    -- 5. IstasyonMap
    INSERT INTO dbo.IstasyonMap (IstasyonID, MapLink) VALUES
    (1, N'https://maps.google.com/?q=41.066200,29.017400'),
    (2, N'https://maps.google.com/?q=39.910200,32.775500'),
    (3, N'https://maps.google.com/?q=38.458100,27.213400'),
    (4, N'https://maps.google.com/?q=40.211600,28.983400'),
    (5, N'https://maps.google.com/?q=36.854800,30.742900');

    -- 10. SarjTipleri
    INSERT INTO dbo.SarjTipleri (SarjTipiAdi, Aciklama) VALUES
    (N'AC Type-2 (22 kW)', N'Şehir içi ve AVM otoparkları için dengeli alternatif akım şarjı.'),
    (N'DC Hızlı Şarj (60 kW)', N'Orta hızlı doğru akım şarj çözümü.'),
    (N'DC Ultra Hızlı (180 kW)', N'Uzun yol ve hızlı dolum için yüksek güçlü CCS2 şarj ünitesi.'),
    (N'DC HyperCharge (300 kW)', N'Yeni nesil 800V mimarili araçlar için ultra hızlı enerji aktarımı.');

    -- 7. Urunler
    INSERT INTO dbo.Urunler (UrunAdi, SarjTipiID, ElektrikTuru, UrunAciklama) VALUES
    (N'VoltBox AC-22 Duvar Tipi Ünite', 1, N'AC', N'Ev, site ve iş yeri otoparkları için akıllı RFID destekli 22 kW AC şarj cihazı.'),
    (N'PowerFlow DC-60 Kompakt Ünite', 2, N'DC', N'Filo ve ticari noktalar için çift soketli 60 kW DC hızlı şarj istasyonu.'),
    (N'HyperGrid DC-180 Çift Çıkışlı', 3, N'DC', N'Dinamik yük dengelemeli, dokunmatik ekranlı 180 kW DC şarj ünitesi.'),
    (N'UltraVolt DC-300 Sıvı Soğutmalı', 4, N'DC', N'Otoyol dinlenme tesisleri için 300 kW sıvı soğutmalı süper hızlı şarj kulesi.');

    -- 8. UrunMedia
    INSERT INTO dbo.UrunMedia (UrunID, MediaLink, MediaTuru) VALUES
    (1, N'/assets/products/voltbox-ac22.svg', N'Görsel'),
    (2, N'/assets/products/powerflow-dc60.svg', N'Görsel'),
    (3, N'/assets/products/hypergrid-dc180.svg', N'Görsel'),
    (4, N'/assets/products/ultravolt-dc300.svg', N'Görsel');

    -- 9. UrunFiyatlari
    INSERT INTO dbo.UrunFiyatlari (UrunID, Fiyat, BaslangicTarihi, BitisTarihi) VALUES
    (1, 38500.00, '2026-01-01', NULL),
    (2, 420000.00, '2026-01-01', NULL),
    (3, 890000.00, '2026-01-01', NULL),
    (4, 1450000.00, '2026-01-01', NULL);

    -- 11. Kampanyalar
    INSERT INTO dbo.Kampanyalar (KampanyaBaslik, KampanyaBaslangicTarihi, KampanyaBitisTarihi, KampanyaDurumu) VALUES
    (N'Gece Tarifesi ile %20 Yeşil Enerji İndirimi', '2026-10-01', '2027-03-31', N'Aktif'),
    (N'İlk DC Ultra Hızlı Şarjında %15 Hoş Geldin İndirimi', '2026-09-01', '2027-06-30', N'Aktif'),
    (N'Kurumsal Filo İş Ortaklığı Avantajı', '2026-01-01', '2027-12-31', N'Aktif');

    -- 12. KampanyaDetaylari
    INSERT INTO dbo.KampanyaDetaylari (KampanyaID, KampanyaMetni, IndirimKuponKodu, IndirimOrani) VALUES
    (1, N'00:00 - 06:00 saatleri arasında yapılan tüm AC ve DC şarjlarda %20 indirim uygulanır.', N'GECE20', 20.00),
    (2, N'Yeni üyelerin ilk 180 kW veya 300 kW DC şarj işleminde anında %15 indirim.', N'HOSGELDIN15', 15.00),
    (3, N'5 ve üzeri elektrikli araca sahip kurumsal filolara aylık faturalamada %12 avantaj.', N'FILO12', 12.00);

    -- 13. Kullanicilar (Örnek SHA-256 parola özeti temsilidir)
    INSERT INTO dbo.Kullanicilar (KullaniciAdi, KullaniciSoyadi, KullaniciTelefon, KullaniciEposta, ParolaHash) VALUES
    (N'Ahmet', N'Yılmaz', N'05321112233', N'ahmet.yilmaz@example.com', N'AQAAAAIAAYagAAAAEExampleHashedPassword01'),
    (N'Zeynep', N'Kaya', N'05334445566', N'zeynep.kaya@example.com', N'AQAAAAIAAYagAAAAEExampleHashedPassword02'),
    (N'Mehmet', N'Demir', N'05427778899', N'mehmet.demir@example.com', N'AQAAAAIAAYagAAAAEExampleHashedPassword03');

    -- 14. KullaniciKayitlari
    INSERT INTO dbo.KullaniciKayitlari (KullaniciID, OnayDurumu) VALUES
    (1, N'Onaylandı'),
    (2, N'Onaylandı'),
    (3, N'Onaylandı');

    -- 15. Araclar
    INSERT INTO dbo.Araclar (KullaniciID, AracModel, AracMarkasi, Plaka) VALUES
    (1, N'T10X V2 Uzun Menzil', N'Togg', N'34 ZES 1923'),
    (2, N'Model Y Long Range', N'Tesla', N'06 EV 2026'),
    (3, N'iX1 xDrive30', N'BMW', N'35 EGE 450');

    -- 17. FavoriIstasyonlar
    INSERT INTO dbo.FavoriIstasyonlar (KullaniciID, IstasyonID) VALUES
    (1, 1),
    (1, 2),
    (2, 2);

    -- 2. SarjMakineleri
    INSERT INTO dbo.SarjMakineleri (IstasyonID, UrunID, MakineKodu, MakineDurumu) VALUES
    (1, 3, N'IST-ZRL-DC01', N'Boş'),
    (1, 3, N'IST-ZRL-DC02', N'Şarj Ediyor'),
    (1, 1, N'IST-ZRL-AC01', N'Boş'),
    (2, 4, N'ANK-CNK-DC01', N'Boş'),
    (2, 2, N'ANK-CNK-DC02', N'Dolu'),
    (3, 3, N'IZM-BRN-DC01', N'Boş'),
    (4, 2, N'BRS-NLF-DC01', N'Boş'),
    (5, 3, N'ANT-LRA-DC01', N'Bakımda');

    -- 3. SarjMakinesiYorumlari
    INSERT INTO dbo.SarjMakinesiYorumlari (MakineID, KullaniciID, YorumMetni, BegeniSayisi, BegenmemeSayisi) VALUES
    (1, 1, N'180 kW hız gerçekten kararlı, 25 dakikada %20''den %80''e sorunsuz ulaştım.', 18, 1),
    (4, 2, N'Ankara çıkışında 300 kW ünite çok hızlı ve kablo erişimi oldukça rahat.', 24, 0),
    (6, 3, N'İzmir Bornova istasyonunun konumu çok merkezi, bekleme olmadan şarj ettim.', 11, 0);

    -- 4. SarjMakinesiPuanlamalari
    INSERT INTO dbo.SarjMakinesiPuanlamalari (MakineID, KullaniciID, Puan) VALUES
    (1, 1, 5),
    (1, 2, 5),
    (4, 2, 5),
    (6, 3, 4);

    -- 20. EnerjiTarifeleri
    INSERT INTO dbo.EnerjiTarifeleri (TarifeAdi, BirimFiyatKWh, BaslangicTarihi, BitisTarihi) VALUES
    (N'AC Standart Tarife (22 kW''a kadar)', 8.4900, '2026-10-01', NULL),
    (N'DC Hızlı Tarife (60 kW)', 10.9900, '2026-10-01', NULL),
    (N'DC Ultra Hızlı Tarife (180 - 300 kW)', 12.4900, '2026-10-01', NULL);

    -- 18. SarjIslemleri
    INSERT INTO dbo.SarjIslemleri (KullaniciID, AracID, MakineID, BaslangicTarihi, BitisTarihi, TuketilenEnerjiKWh, IslemDurumu) VALUES
    (1, 1, 1, DATEADD(HOUR, -5, SYSDATETIME()), DATEADD(HOUR, -4, SYSDATETIME()), 52.400, N'Tamamlandı'),
    (2, 2, 2, DATEADD(MINUTE, -22, SYSDATETIME()), NULL, 34.800, N'Devam Ediyor'),
    (3, 3, 6, DATEADD(DAY, -1, SYSDATETIME()), DATEADD(HOUR, -23, SYSDATETIME()), 41.250, N'Tamamlandı');

    -- 16. AracSarjTakip
    INSERT INTO dbo.AracSarjTakip (SarjIslemiID, AnlikSarjYuzdesi, TahminiTamamlanmaSuresi) VALUES
    (2, 68, 14);

    -- 19. EnerjiTuketimi
    INSERT INTO dbo.EnerjiTuketimi (MakineID, OlcumTarihi, TuketilenEnerjiKWh) VALUES
    (1, DATEADD(DAY, -1, SYSDATETIME()), 412.500),
    (2, DATEADD(DAY, -1, SYSDATETIME()), 389.200),
    (4, DATEADD(DAY, -1, SYSDATETIME()), 625.800),
    (6, DATEADD(DAY, -1, SYSDATETIME()), 298.400);

    -- 23. OdemeYontemleri
    INSERT INTO dbo.OdemeYontemleri (OdemeYontemiAdi) VALUES
    (N'Kredi / Banka Kartı'),
    (N'Mobil Cüzdan / QR Ödeme'),
    (N'Kurumsal Filo Kartı');

    -- 21. Odemeler
    INSERT INTO dbo.Odemeler (SarjIslemiID, Tutar, OdemeDurumu, OdemeYontemiID) VALUES
    (1, 654.48, N'Başarılı', 1),
    (3, 515.21, N'Başarılı', 2);

    -- 22. OdemeDetaylari
    INSERT INTO dbo.OdemeDetaylari (OdemeID, OdemeSaglayiciReferansi, KartMarkasi, MaskelenmisKartNumarasi) VALUES
    (1, N'PAY-TR-20261127-88421', N'Mastercard', N'5400 61** **** 4821'),
    (2, N'PAY-TR-20261126-77310', N'Visa', N'4543 60** **** 1904');

    -- 24. Faturalar
    INSERT INTO dbo.Faturalar (SarjIslemiID, KullanimSuresi, Tutar) VALUES
    (1, 36, 654.48),
    (3, 31, 515.21);

    -- 25. SarjRezervasyonlari
    INSERT INTO dbo.SarjRezervasyonlari (KullaniciID, MakineID, BaslangicTarihi, BitisTarihi, RezervasyonDurumu) VALUES
    (1, 4, DATEADD(HOUR, 2, SYSDATETIME()), DATEADD(HOUR, 3, SYSDATETIME()), N'Aktif'),
    (2, 6, DATEADD(HOUR, 4, SYSDATETIME()), DATEADD(HOUR, 5, SYSDATETIME()), N'Aktif');

    -- 26. BakimKayitlari
    INSERT INTO dbo.BakimKayitlari (MakineID, BakimAciklamasi, BakimSonucu) VALUES
    (8, N'180 kW güç modülü ve sıvı soğutma pompası periyodik kontrolü.', N'Devam Ediyor'),
    (1, N'CCS2 soket kilitleme mekanizması ve ekran kalibrasyonu kontrol edildi.', N'Başarılı - Hizmete Hazır');

    -- 27. MusteriHizmetleri
    INSERT INTO dbo.MusteriHizmetleri (KullaniciID, DestekNo, DestekMetni, DestekDurumu) VALUES
    (1, N'DST-2026-1001', N'Fatura e-posta gönderimi kurumsal adresime yönlendirilsin.', N'Çözüldü');

    -- 28. SikcaSorulanSorular
    INSERT INTO dbo.SikcaSorulanSorular (SoruMetni, CevapMetni, YayinDurumu) VALUES
    (N'Şarj işlemini nasıl başlatabilirim?', N'İstasyon haritasından uygun makineyi seçip rezervasyon oluşturabilir veya soketi aracınıza bağlayarak mobil uygulama / QR kod üzerinden şarjı anında başlatabilirsiniz.', 1),
    (N'AC ve DC şarj arasındaki fark nedir?', N'AC şarj (22 kW''a kadar) şehir içi ve uzun süreli parklar için idealdir. DC hızlı ve ultra hızlı şarj (60 kW - 300 kW) ise bataryanızı 20-35 dakika içinde %80 doluluğa ulaştırır.', 1),
    (N'Ödeme bilgilerim veritabanında nasıl korunuyor?', N'Ödeme işlemlerinde PCI-DSS uyumlu ödeme sağlayıcı referansı kullanılır; gerçek kart numaranız ve CVV bilginiz kesinlikle saklanmaz, yalnızca maskelenmiş kart bilgisi tutulur.', 1),
    (N'İstasyon rezervasyonu çakışması olur mu?', N'Hayır. Veritabanı düzeyindeki kontrol ve sistem kuralları sayesinde aynı makine için aynı zaman aralığında ikinci bir aktif rezervasyon oluşturulması engellenir.', 1);

    -- 29. SikayetOneriler
    INSERT INTO dbo.SikayetOneriler (KullaniciID, MesajMetni, Durum) VALUES
    (2, N'Otoyol dinlenme tesislerindeki 300 kW ünite sayısının artırılmasını öneriyorum.', N'Değerlendirildi');

    -- 30. Duyurular
    INSERT INTO dbo.Duyurular (DuyuruBaslik, DuyuruMetni, YayinDurumu) VALUES
    (N'Yeni 300 kW HyperCharge Noktaları Hizmette', N'İstanbul, Ankara ve İzmir ana arterlerinde %100 yenilenebilir enerji sertifikalı yeni ultra hızlı şarj noktalarımız aktif edildi.', 1),
    (N'Gece Tarifesi Kampanyası Başladı', N'00:00 - 06:00 saatleri arasında GECE20 kodu ile tüm istasyonlarda %20 indirimli enerji fırsatı.', 1);
END
GO
