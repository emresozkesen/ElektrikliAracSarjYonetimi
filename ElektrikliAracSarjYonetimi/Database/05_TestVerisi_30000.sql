/*
===============================================================================
  Elektrikli Araç Şarj Yönetimi - 30 TABLOYA TOPLAM ~30.000 TEST VERİSİ
-------------------------------------------------------------------------------
  NASIL ÇALIŞTIRILIR?
    1) SQL Server Management Studio (SSMS) açın, sunucunuza bağlanın (EMKA\MSSQL).
    2) Bu dosyayı açın (File > Open > File...).
    3) F5 (Execute) tuşuna basın. Birkaç saniye içinde biter.
    4) En altta her tablonun satır sayısı ve GENEL TOPLAM listelenir.

  - Betik TEK SEFER çalışacak şekilde yazıldı. İkinci kez çalıştırırsanız
    veri eklemez, sadece satır sayılarını gösterir.
  - Tüm ekleme tek bir transaction içindedir: bir hata olursa hiçbir şey
    eklenmez, veritabanı eski hâlinde kalır.
  - Mevcut verilere dokunmaz, sadece yeni satır ekler.
===============================================================================
*/

USE [ElektrikliAracSarjYonetimiDb];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciEposta LIKE N'%@ornekposta.com')
BEGIN
    PRINT N'Test verileri daha önce eklenmiş. Tekrar eklenmedi. (Satır sayıları aşağıda.)';
END
ELSE
BEGIN
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Simdi DATETIME2(0) = SYSDATETIME();

    /* ---------- Kaç satır eklenecek? (toplam ~30.000) ---------- */
    DECLARE @KonumSayisi      INT = 100,   -- IstasyonKonumlari / Istasyonlar / IstasyonMap
            @UrunSayisi       INT = 36,
            @KampanyaSayisi   INT = 30,
            @KullaniciSayisi  INT = 1800,
            @AracSayisi       INT = 2000,
            @FavoriSayisi     INT = 1500,
            @MakineSayisi     INT = 350,
            @YorumSayisi      INT = 1000,
            @PuanSayisi       INT = 1200,
            @IslemSayisi      INT = 5200,
            @DevamEdenSayisi  INT = 30,
            @TakipIslemSayisi INT = 150,   -- her birine 4 ölçüm = 600 satır
            @EnerjiSayisi     INT = 1500,
            @OdemeSayisi      INT = 4200,
            @OdemeDetaySayisi INT = 3200,
            @FaturaSayisi     INT = 4200,
            @GecmisRezSayisi  INT = 700,
            @AktifRezSayisi   INT = 300,   -- makine sayısından az olmalı (çakışma olmasın)
            @BakimSayisi      INT = 300,
            @DestekSayisi     INT = 400,
            @SikayetSayisi    INT = 400;

    /* ---------- Sayı tablosu (1..10000) ---------- */
    CREATE TABLE #N (n INT NOT NULL PRIMARY KEY);
    INSERT INTO #N (n)
    SELECT TOP (10000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL))
    FROM sys.all_objects a CROSS JOIN sys.all_objects b;

    /* ---------- Yardımcı listeler ---------- */
    CREATE TABLE #Ad (i INT PRIMARY KEY, Ad NVARCHAR(40) COLLATE DATABASE_DEFAULT, Ascii NVARCHAR(40) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Ad VALUES
    (1,N'Ahmet','ahmet'),(2,N'Mehmet','mehmet'),(3,N'Mustafa','mustafa'),(4,N'Ali','ali'),(5,N'Hüseyin','huseyin'),
    (6,N'Hasan','hasan'),(7,N'İbrahim','ibrahim'),(8,N'Murat','murat'),(9,N'Emre','emre'),(10,N'Burak','burak'),
    (11,N'Can','can'),(12,N'Kerem','kerem'),(13,N'Onur','onur'),(14,N'Serkan','serkan'),(15,N'Okan','okan'),
    (16,N'Yusuf','yusuf'),(17,N'Ömer','omer'),(18,N'Furkan','furkan'),(19,N'Barış','baris'),(20,N'Tolga','tolga'),
    (21,N'Ayşe','ayse'),(22,N'Fatma','fatma'),(23,N'Zeynep','zeynep'),(24,N'Elif','elif'),(25,N'Merve','merve'),
    (26,N'Esra','esra'),(27,N'Büşra','busra'),(28,N'Selin','selin'),(29,N'Ece','ece'),(30,N'Deniz','deniz'),
    (31,N'Gamze','gamze'),(32,N'Özge','ozge'),(33,N'Sevgi','sevgi'),(34,N'Derya','derya'),(35,N'İrem','irem'),
    (36,N'Gizem','gizem'),(37,N'Ebru','ebru'),(38,N'Hande','hande'),(39,N'Cansu','cansu'),(40,N'Melis','melis');

    CREATE TABLE #Soyad (i INT PRIMARY KEY, Soyad NVARCHAR(40) COLLATE DATABASE_DEFAULT, Ascii NVARCHAR(40) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Soyad VALUES
    (1,N'Yılmaz','yilmaz'),(2,N'Kaya','kaya'),(3,N'Demir','demir'),(4,N'Şahin','sahin'),(5,N'Çelik','celik'),
    (6,N'Yıldız','yildiz'),(7,N'Yıldırım','yildirim'),(8,N'Öztürk','ozturk'),(9,N'Aydın','aydin'),(10,N'Özdemir','ozdemir'),
    (11,N'Arslan','arslan'),(12,N'Doğan','dogan'),(13,N'Kılıç','kilic'),(14,N'Aslan','aslan'),(15,N'Çetin','cetin'),
    (16,N'Kara','kara'),(17,N'Koç','koc'),(18,N'Kurt','kurt'),(19,N'Özkan','ozkan'),(20,N'Şimşek','simsek'),
    (21,N'Polat','polat'),(22,N'Korkmaz','korkmaz'),(23,N'Erdoğan','erdogan'),(24,N'Güneş','gunes'),(25,N'Aksoy','aksoy'),
    (26,N'Tekin','tekin'),(27,N'Bulut','bulut'),(28,N'Acar','acar'),(29,N'Uçar','ucar'),(30,N'Keskin','keskin'),
    (31,N'Ünal','unal'),(32,N'Tuncer','tuncer'),(33,N'Akın','akin'),(34,N'Güler','guler'),(35,N'Avcı','avci'),
    (36,N'Bozkurt','bozkurt'),(37,N'Sarı','sari'),(38,N'Taş','tas'),(39,N'Erdem','erdem'),(40,N'Sözen','sozen');

    CREATE TABLE #Il (i INT PRIMARY KEY, Il NVARCHAR(40) COLLATE DATABASE_DEFAULT, PlakaKod CHAR(2) COLLATE DATABASE_DEFAULT, Kod3 CHAR(3) COLLATE DATABASE_DEFAULT,
                      Enlem DECIMAL(9,6), Boylam DECIMAL(9,6), Ilce1 NVARCHAR(40) COLLATE DATABASE_DEFAULT, Ilce2 NVARCHAR(40) COLLATE DATABASE_DEFAULT, Ilce3 NVARCHAR(40) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Il VALUES
    (1,N'İstanbul','34','IST',41.008200,28.978400,N'Kadıköy',N'Ataşehir',N'Beylikdüzü'),
    (2,N'Ankara','06','ANK',39.933400,32.859700,N'Çankaya',N'Yenimahalle',N'Keçiören'),
    (3,N'İzmir','35','IZM',38.423700,27.142800,N'Karşıyaka',N'Bornova',N'Buca'),
    (4,N'Bursa','16','BRS',40.188500,29.061000,N'Nilüfer',N'Osmangazi',N'Yıldırım'),
    (5,N'Antalya','07','ANT',36.896900,30.713300,N'Muratpaşa',N'Konyaaltı',N'Kepez'),
    (6,N'Konya','42','KNY',37.874600,32.493200,N'Selçuklu',N'Meram',N'Karatay'),
    (7,N'Adana','01','ADA',37.000000,35.321300,N'Seyhan',N'Çukurova',N'Yüreğir'),
    (8,N'Gaziantep','27','GZT',37.066200,37.383300,N'Şahinbey',N'Şehitkamil',N'Nizip'),
    (9,N'Kocaeli','41','KOC',40.765400,29.940800,N'İzmit',N'Gebze',N'Darıca'),
    (10,N'Eskişehir','26','ESK',39.776700,30.520600,N'Tepebaşı',N'Odunpazarı',N'Sivrihisar'),
    (11,N'Kayseri','38','KYS',38.731200,35.478700,N'Melikgazi',N'Kocasinan',N'Talas'),
    (12,N'Mersin','33','MRS',36.812100,34.641500,N'Yenişehir',N'Mezitli',N'Tarsus'),
    (13,N'Samsun','55','SMS',41.286700,36.330000,N'Atakum',N'İlkadım',N'Canik'),
    (14,N'Trabzon','61','TRB',41.001500,39.717800,N'Ortahisar',N'Akçaabat',N'Yomra'),
    (15,N'Muğla','48','MGL',37.215300,28.363600,N'Bodrum',N'Fethiye',N'Marmaris');

    CREATE TABLE #Mah (i INT PRIMARY KEY, Ad NVARCHAR(40) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Mah VALUES (1,N'Cumhuriyet'),(2,N'Atatürk'),(3,N'Fatih'),(4,N'Yeni'),(5,N'Merkez'),(6,N'Gazi'),
    (7,N'İstiklal'),(8,N'Barbaros'),(9,N'Mimar Sinan'),(10,N'Hürriyet'),(11,N'Zafer'),(12,N'Kültür'),
    (13,N'Bahçelievler'),(14,N'Yunus Emre'),(15,N'Fevzi Çakmak');

    CREATE TABLE #Cad (i INT PRIMARY KEY, Ad NVARCHAR(40) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Cad VALUES (1,N'Atatürk Blv.'),(2,N'İnönü Cad.'),(3,N'Cumhuriyet Cad.'),(4,N'İstasyon Cad.'),
    (5,N'Gazi Mustafa Kemal Blv.'),(6,N'Fevzipaşa Cad.'),(7,N'Menderes Cad.'),(8,N'Çevre Yolu Cad.'),
    (9,N'Sanayi Cad.'),(10,N'Organize Sanayi Blv.'),(11,N'Sahil Yolu Cad.'),(12,N'Lise Cad.');

    CREATE TABLE #Arac (i INT PRIMARY KEY, Marka NVARCHAR(50) COLLATE DATABASE_DEFAULT, Model NVARCHAR(60) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Arac VALUES
    (1,N'Togg',N'T10X V1 Standart Menzil'),(2,N'Togg',N'T10X V2 Uzun Menzil'),(3,N'Tesla',N'Model Y Long Range'),
    (4,N'Tesla',N'Model 3 RWD'),(5,N'BMW',N'iX1 xDrive30'),(6,N'BMW',N'i4 eDrive40'),(7,N'Mercedes-Benz',N'EQA 250'),
    (8,N'Mercedes-Benz',N'EQE 300'),(9,N'Volkswagen',N'ID.4 Pro'),(10,N'Volkswagen',N'ID.3 Pro S'),
    (11,N'Renault',N'Megane E-Tech'),(12,N'Renault',N'Zoe R135'),(13,N'Hyundai',N'Ioniq 5'),(14,N'Hyundai',N'Kona Electric'),
    (15,N'Kia',N'EV6 GT-Line'),(16,N'Kia',N'Niro EV'),(17,N'BYD',N'Atto 3'),(18,N'BYD',N'Seal'),
    (19,N'MG',N'MG4 Electric'),(20,N'Peugeot',N'e-2008'),(21,N'Fiat',N'500e'),(22,N'Volvo',N'EX30');

    CREATE TABLE #YorumMetni (i INT PRIMARY KEY, Metin NVARCHAR(300) COLLATE DATABASE_DEFAULT);
    INSERT INTO #YorumMetni VALUES
    (1,N'Şarj hızı gayet stabil, 30 dakikada %80''e ulaştım.'),
    (2,N'İstasyon temiz ve aydınlık, gece kullanımı için güvenli.'),
    (3,N'Kablo biraz kısa, aracı tam yanaştırmak gerekiyor.'),
    (4,N'Uygulama üzerinden başlatmak çok kolay oldu.'),
    (5,N'Ekran güneşte zor okunuyor ama şarj sorunsuz.'),
    (6,N'Bekleme yapmadan hemen şarja başladım, teşekkürler.'),
    (7,N'Fiyat/performans olarak bölgedeki en iyi istasyon.'),
    (8,N'İlk denemede kart okumadı, ikinci denemede çalıştı.'),
    (9,N'Otoyol üzerinde olması uzun yolda çok işime yaradı.'),
    (10,N'Yanında kafe olması beklerken büyük avantaj.'),
    (11,N'Gösterilen güce ulaşmadı, 60 kW civarında kaldı.'),
    (12,N'Personel çok ilgiliydi, sorunumu hemen çözdüler.'),
    (13,N'Park yeri dar, büyük SUV ile manevra zor.'),
    (14,N'AC soket ile gece boyunca rahatça doldurdum.'),
    (15,N'Rezervasyon sistemi harika, gidince makine hazırdı.'),
    (16,N'Bir ünite arızalıydı ama diğeri sorunsuz çalıştı.'),
    (17,N'Şarj bitince bildirim gelmesi çok kullanışlı.'),
    (18,N'Kapalı otoparkta olduğu için yağmurda bile rahat.'),
    (19,N'Fatura e-postaya anında geldi, her şey şeffaf.'),
    (20,N'Hafta sonu biraz kalabalık, sıra bekledim.');

    /* =====================================================================
       1) SABİT / KÜÇÜK TABLOLAR
    ===================================================================== */

    -- SarjTipleri
    INSERT INTO dbo.SarjTipleri (SarjTipiAdi, Aciklama)
    SELECT v.Ad, v.Acik FROM (VALUES
        (N'AC Type-2 (7.4 kW) Ev Tipi', N'Ev ve site otoparkları için tek fazlı yavaş şarj.'),
        (N'AC Type-2 (11 kW)', N'İş yeri otoparkları için üç fazlı standart şarj.'),
        (N'DC CHAdeMO (50 kW)', N'CHAdeMO soketli araçlar için hızlı doğru akım şarjı.'),
        (N'DC Hızlı Şarj (120 kW)', N'Şehirlerarası yollar için CCS2 hızlı şarj.')
    ) v(Ad, Acik)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.SarjTipleri s WHERE s.SarjTipiAdi = v.Ad);

    -- OdemeYontemleri
    INSERT INTO dbo.OdemeYontemleri (OdemeYontemiAdi)
    SELECT v.Ad FROM (VALUES (N'Havale / EFT'), (N'Ön Ödemeli YİM Kart'),
                             (N'Kurumsal Cari Hesap'), (N'Apple Pay / Google Pay')) v(Ad)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.OdemeYontemleri o WHERE o.OdemeYontemiAdi = v.Ad);

    -- EnerjiTarifeleri (5 tarife x 4 dönem = 20)
    INSERT INTO dbo.EnerjiTarifeleri (TarifeAdi, BirimFiyatKWh, BaslangicTarihi, BitisTarihi)
    SELECT CONCAT(t.Ad, N' - ', d.Etiket),
           CAST(t.Fiyat * d.Carpan AS DECIMAL(10,4)),
           d.Bas, d.Bit
    FROM (VALUES (N'AC Standart Tarife', 7.20), (N'AC Gece Tarifesi', 5.90), (N'DC Hızlı Tarife', 9.40),
                 (N'DC Ultra Hızlı Tarife', 10.80), (N'Kurumsal Filo Tarifesi', 8.10)) t(Ad, Fiyat)
    CROSS JOIN (VALUES (N'2025 1. Dönem', CAST('2025-01-01' AS DATETIME2), CAST('2025-06-30' AS DATETIME2), 1.00),
                       (N'2025 2. Dönem', CAST('2025-07-01' AS DATETIME2), CAST('2025-12-31' AS DATETIME2), 1.06),
                       (N'2026 1. Dönem', CAST('2026-01-01' AS DATETIME2), CAST('2026-06-30' AS DATETIME2), 1.12),
                       (N'2026 2. Dönem', CAST('2026-07-01' AS DATETIME2), CAST('2026-09-30' AS DATETIME2), 1.17)) d(Etiket, Bas, Bit, Carpan);

    -- SikcaSorulanSorular (20)
    INSERT INTO dbo.SikcaSorulanSorular (SoruMetni, CevapMetni, YayinDurumu) VALUES
    (N'Üyelik ücretli mi?', N'Hayır, YİM üyeliği tamamen ücretsizdir. Sadece kullandığınız enerji için ödeme yaparsınız.', 1),
    (N'Hangi araçlar istasyonlarınızda şarj edilebilir?', N'Type-2 (AC), CCS2 (DC) ve CHAdeMO soketli tüm elektrikli araçlar şarj edilebilir.', 1),
    (N'Şarj ücreti nasıl hesaplanır?', N'Ücret, tüketilen kWh miktarı ile ilgili tarifenin birim fiyatının çarpılmasıyla hesaplanır.', 1),
    (N'Rezervasyonumu nasıl iptal ederim?', N'Hesabım > Rezervasyonlarım ekranından başlangıç saatinden önce ücretsiz iptal edebilirsiniz.', 1),
    (N'Rezervasyon saatine geç kalırsam ne olur?', N'15 dakika tolerans süresi vardır; sonrasında rezervasyon otomatik olarak iptal edilir.', 1),
    (N'Faturamı nereden görebilirim?', N'Her şarj işleminden sonra fatura e-posta adresinize gönderilir ve Hesabım > Faturalar bölümünde listelenir.', 1),
    (N'Şarj sırasında aracımın başında beklemem gerekir mi?', N'Hayır. Uygulama şarj yüzdesini ve kalan süreyi anlık olarak bildirir.', 1),
    (N'Kurumsal filo üyeliği nasıl alınır?', N'Kurumsal satış ekibimize destek formundan ulaşarak filo sözleşmesi başlatabilirsiniz.', 1),
    (N'Şarj makinesi arızalıysa ne yapmalıyım?', N'Makine üzerindeki QR kodu okutarak veya destek hattından arıza kaydı oluşturabilirsiniz.', 1),
    (N'Gece tarifesi hangi saatlerde geçerli?', N'Gece tarifesi her gün 00:00 - 06:00 saatleri arasında otomatik uygulanır.', 1),
    (N'Ödeme yöntemlerimi nasıl değiştiririm?', N'Hesabım > Ödeme Yöntemleri ekranından kart ekleyip silebilirsiniz.', 1),
    (N'Kartım neden reddedildi?', N'Bakiye yetersizliği veya bankanızın 3D Secure onayı gibi nedenler olabilir. Bankanızla iletişime geçin.', 1),
    (N'Şarj bittiğinde araç park yerinde kalabilir mi?', N'Şarj bittikten 15 dakika sonra dakika başı park ücreti uygulanabilir.', 1),
    (N'İstasyonlar 7/24 açık mı?', N'İstasyonlarımızın büyük kısmı 7/24 hizmet verir; AVM otoparkları AVM saatlerine bağlıdır.', 1),
    (N'Kampanya kodunu nasıl kullanırım?', N'Ödeme ekranındaki "Kupon Kodu" alanına kodu yazmanız yeterlidir.', 1),
    (N'Aynı anda iki araç şarj edebilir miyim?', N'Evet, farklı makinelerde hesabınıza bağlı birden fazla aracı şarj edebilirsiniz.', 1),
    (N'Bataryamı %100 doldurmalı mıyım?', N'Batarya ömrü için günlük kullanımda %80, uzun yolda %100 şarj önerilir.', 1),
    (N'Yeşil enerji kullanıyor musunuz?', N'İstasyonlarımızda kullanılan enerjinin tamamı yenilenebilir enerji sertifikalıdır.', 1),
    (N'Hesabımı nasıl silerim?', N'Destek talebi oluşturarak KVKK kapsamında hesabınızın silinmesini isteyebilirsiniz.', 0),
    (N'Mobil uygulamanız var mı?', N'Evet, YİM uygulaması iOS ve Android mağazalarında ücretsiz olarak bulunmaktadır.', 1);

    /* =====================================================================
       2) İSTASYON, KONUM, HARİTA
    ===================================================================== */
    DECLARE @MaxKonum INT = ISNULL((SELECT MAX(KonumID) FROM dbo.IstasyonKonumlari), 0);

    INSERT INTO dbo.IstasyonKonumlari (Il, Ilce, Adres, Enlem, Boylam)
    SELECT il.Il,
           CASE (x.n / 15) % 3 WHEN 0 THEN il.Ilce1 WHEN 1 THEN il.Ilce2 ELSE il.Ilce3 END,
           CONCAT(m.Ad, N' Mah. ', c.Ad, N' No:', (x.n * 7) % 180 + 1),
           CAST(il.Enlem  + ((x.n * 37) % 200 - 100) / 2000.0 AS DECIMAL(9,6)),
           CAST(il.Boylam + ((x.n * 53) % 200 - 100) / 2000.0 AS DECIMAL(9,6))
    FROM #N x
    JOIN #Il il ON il.i = (x.n - 1) % 15 + 1
    JOIN #Mah m ON m.i = (x.n * 7) % 15 + 1
    JOIN #Cad c ON c.i = (x.n * 11) % 12 + 1
    WHERE x.n <= @KonumSayisi
    ORDER BY x.n;

    CREATE TABLE #Konum (rn INT PRIMARY KEY, KonumID INT);
    INSERT INTO #Konum SELECT ROW_NUMBER() OVER (ORDER BY KonumID), KonumID
    FROM dbo.IstasyonKonumlari WHERE KonumID > @MaxKonum;

    DECLARE @MaxIst INT = ISNULL((SELECT MAX(IstasyonID) FROM dbo.Istasyonlar), 0);

    INSERT INTO dbo.Istasyonlar (IstasyonAdi, IstasyonDurumu, IstasyonKonumID, Aciklama)
    SELECT CONCAT(N'YİM ', ik.Il, N' ', ik.Ilce, N' ',
                  CASE (k.rn / 45) % 5 WHEN 0 THEN N'Şarj Noktası' WHEN 1 THEN N'Hub'
                                       WHEN 2 THEN N'Enerji Merkezi' WHEN 3 THEN N'AVM Otoparkı' ELSE N'Otoyol Tesisi' END),
           CASE WHEN k.rn % 33 = 0 THEN N'Planlanıyor'
                WHEN k.rn % 20 = 0 THEN N'Bakımda'
                WHEN k.rn % 20 = 1 AND k.rn > 1 THEN N'Pasif'
                ELSE N'Aktif' END,
           k.KonumID,
           CASE k.rn % 5 WHEN 0 THEN N'7/24 açık, kapalı otopark içi hızlı şarj alanı.'
                         WHEN 1 THEN N'Şehirlerarası güzergahta yüksek güçlü DC üniteler.'
                         WHEN 2 THEN N'Güneş paneli destekli yeşil enerji istasyonu.'
                         WHEN 3 THEN N'AVM otoparkı girişinde AC ve DC şarj noktaları.'
                         ELSE N'Kafe ve dinlenme alanı bulunan şarj noktası.' END
    FROM #Konum k
    JOIN dbo.IstasyonKonumlari ik ON ik.KonumID = k.KonumID
    ORDER BY k.rn;

    CREATE TABLE #Ist (rn INT PRIMARY KEY, IstasyonID INT, KonumID INT);
    INSERT INTO #Ist SELECT ROW_NUMBER() OVER (ORDER BY IstasyonID), IstasyonID, IstasyonKonumID
    FROM dbo.Istasyonlar WHERE IstasyonID > @MaxIst;
    DECLARE @IstSay INT = (SELECT COUNT(*) FROM #Ist);

    INSERT INTO dbo.IstasyonMap (IstasyonID, MapLink)
    SELECT s.IstasyonID,
           CONCAT(N'https://maps.google.com/?q=', CONVERT(VARCHAR(20), k.Enlem), ',', CONVERT(VARCHAR(20), k.Boylam))
    FROM #Ist s JOIN dbo.IstasyonKonumlari k ON k.KonumID = s.KonumID;

    /* =====================================================================
       3) ÜRÜN, MEDYA, FİYAT
    ===================================================================== */
    CREATE TABLE #Tip (rn INT PRIMARY KEY, SarjTipiID INT, Ad NVARCHAR(100) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Tip SELECT ROW_NUMBER() OVER (ORDER BY SarjTipiID), SarjTipiID, SarjTipiAdi FROM dbo.SarjTipleri;
    DECLARE @TipSay INT = (SELECT COUNT(*) FROM #Tip);

    DECLARE @MaxUrun INT = ISNULL((SELECT MAX(UrunID) FROM dbo.Urunler), 0);

    INSERT INTO dbo.Urunler (UrunAdi, SarjTipiID, ElektrikTuru, UrunAciklama)
    SELECT CONCAT(b.Ad, N' ', s.Ad, N' - ', t.Ad),
           t.SarjTipiID,
           CASE WHEN t.Ad LIKE N'AC%' THEN N'AC' ELSE N'DC' END,
           CONCAT(b.Ad, N' ', s.Ad, N' serisi; ', t.Ad, N' destekli, RFID ve uygulama ile başlatma, OCPP 2.0 uyumlu şarj ünitesi.')
    FROM #N x
    JOIN (VALUES (0,N'VoltBox'),(1,N'PowerFlow'),(2,N'HyperGrid'),(3,N'UltraVolt'),(4,N'EcoCharge'),
                 (5,N'GridLine'),(6,N'Anadolu Şarj'),(7,N'E-Kule'),(8,N'Akım Pro')) b(k, Ad) ON b.k = (x.n - 1) / 4 % 9
    JOIN (VALUES (0,N'Lite'),(1,N'Pro'),(2,N'Max'),(3,N'Plus')) s(k, Ad) ON s.k = (x.n - 1) % 4
    JOIN #Tip t ON t.rn = (x.n - 1) % @TipSay + 1
    WHERE x.n <= @UrunSayisi
    ORDER BY x.n;

    CREATE TABLE #Urun (rn INT PRIMARY KEY, UrunID INT, ElektrikTuru NVARCHAR(10) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Urun SELECT ROW_NUMBER() OVER (ORDER BY UrunID), UrunID, ElektrikTuru
    FROM dbo.Urunler WHERE UrunID > @MaxUrun;
    DECLARE @UrunSay INT = (SELECT COUNT(*) FROM #Urun);

    INSERT INTO dbo.UrunMedia (UrunID, MediaLink, MediaTuru)
    SELECT u.UrunID, CONCAT(N'/assets/products/urun-', u.UrunID, N'.jpg'), N'Görsel' FROM #Urun u
    UNION ALL
    SELECT u.UrunID, CONCAT(N'/assets/docs/urun-', u.UrunID, N'-teknik-sartname.pdf'), N'Teknik Doküman' FROM #Urun u;

    INSERT INTO dbo.UrunFiyatlari (UrunID, Fiyat, BaslangicTarihi, BitisTarihi)
    SELECT u.UrunID,
           CAST(CASE WHEN u.ElektrikTuru = N'AC' THEN 24000 + (u.rn * 1730) % 30000
                     ELSE 320000 + (u.rn * 41700) % 1200000 END * d.Carpan AS DECIMAL(18,2)),
           d.Bas, d.Bit
    FROM #Urun u
    CROSS JOIN (VALUES (CAST('2025-01-01' AS DATETIME2), CAST('2025-12-31' AS DATETIME2), 1.00),
                       (CAST('2026-01-01' AS DATETIME2), CAST('2026-06-30' AS DATETIME2), 1.15),
                       (CAST('2026-07-01' AS DATETIME2), CAST(NULL AS DATETIME2), 1.22)) d(Bas, Bit, Carpan);

    /* =====================================================================
       4) KAMPANYALAR
    ===================================================================== */
    CREATE TABLE #KampSablon (k INT PRIMARY KEY, Baslik NVARCHAR(120) COLLATE DATABASE_DEFAULT, Metin NVARCHAR(300) COLLATE DATABASE_DEFAULT, Kod NVARCHAR(20) COLLATE DATABASE_DEFAULT, Oran DECIMAL(5,2));
    INSERT INTO #KampSablon VALUES
    (0,N'Hafta Sonu %10 İndirim',N'Cumartesi ve pazar günleri yapılan tüm şarjlarda %10 indirim.',N'HAFTASONU',10),
    (1,N'Gece Şarjında %20 İndirim',N'00:00 - 06:00 arasında yapılan şarjlarda %20 indirim.',N'GECE',20),
    (2,N'Öğrencilere Özel %15',N'Öğrenci belgesi onaylı üyelere tüm şarjlarda %15 indirim.',N'OGRENCI',15),
    (3,N'Yeni Üyeye İlk Şarj %25',N'Yeni üyelerin ilk şarj işleminde %25 hoş geldin indirimi.',N'HOSGELDIN',25),
    (4,N'Filo Müşterilerine %12',N'5 ve üzeri araçlı kurumsal filolara aylık faturada %12 indirim.',N'FILO',12),
    (5,N'Yaz Tatili Yol Kampanyası',N'Otoyol istasyonlarında DC hızlı şarjlarda %18 indirim.',N'YAZ',18),
    (6,N'Bayram Özel %30',N'Bayram süresince tüm istasyonlarda %30 indirim.',N'BAYRAM',30),
    (7,N'Arkadaşını Getir',N'Davet ettiğiniz her arkadaş için bir sonraki şarjda %10 indirim.',N'DAVET',10),
    (8,N'Sadakat Programı %8',N'Ayda 10 ve üzeri şarj yapan üyelere %8 indirim.',N'SADAKAT',8),
    (9,N'Yeşil Enerji Haftası',N'Güneş destekli istasyonlarda %22 indirim.',N'YESIL',22);

    DECLARE @MaxKamp INT = ISNULL((SELECT MAX(KampanyaID) FROM dbo.Kampanyalar), 0);

    INSERT INTO dbo.Kampanyalar (KampanyaBaslik, KampanyaBaslangicTarihi, KampanyaBitisTarihi, KampanyaDurumu)
    SELECT CONCAT(il.Il, N' - ', s.Baslik),
           DATEADD(DAY, (x.n * 23) % 700, CAST('2025-01-01' AS DATETIME2)),
           DATEADD(DAY, (x.n * 23) % 700 + 30 + (x.n * 7) % 150, CAST('2025-01-01' AS DATETIME2)),
           CASE WHEN DATEADD(DAY, (x.n * 23) % 700 + 30 + (x.n * 7) % 150, CAST('2025-01-01' AS DATETIME2)) < @Simdi
                THEN N'Sona Erdi' ELSE N'Aktif' END
    FROM #N x
    JOIN #KampSablon s ON s.k = (x.n - 1) % 10
    JOIN #Il il ON il.i = (x.n * 4) % 15 + 1
    WHERE x.n <= @KampanyaSayisi
    ORDER BY x.n;

    INSERT INTO dbo.KampanyaDetaylari (KampanyaID, KampanyaMetni, IndirimKuponKodu, IndirimOrani)
    SELECT k.KampanyaID,
           CONCAT(k.KampanyaBaslik, N': ', s.Metin),
           CONCAT(s.Kod, k.rn + 100),
           s.Oran
    FROM (SELECT KampanyaID, KampanyaBaslik, ROW_NUMBER() OVER (ORDER BY KampanyaID) AS rn
          FROM dbo.Kampanyalar WHERE KampanyaID > @MaxKamp) k
    JOIN #KampSablon s ON s.k = (k.rn - 1) % 10;

    /* =====================================================================
       5) KULLANICILAR, KAYITLAR, ARAÇLAR, FAVORİLER
    ===================================================================== */
    DECLARE @MaxKul INT = ISNULL((SELECT MAX(KullaniciID) FROM dbo.Kullanicilar), 0);

    INSERT INTO dbo.Kullanicilar (KullaniciAdi, KullaniciSoyadi, KullaniciTelefon, KullaniciEposta, ParolaHash, KayitTarihi)
    SELECT a.Ad, s.Soyad,
           CONCAT('05', 30 + x.n % 26, RIGHT(CONCAT('0000000', (x.n * 7919 + 1234567) % 10000000), 7)),
           CONCAT(a.Ascii, '.', s.Ascii, x.n, N'@ornekposta.com'),
           CONCAT('AQAAAAIAAYagAAAAE', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', CONCAT('Parola', x.n)), 2)),
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (900 * 1440)), @Simdi)
    FROM #N x
    JOIN #Ad a ON a.i = (x.n * 7) % 40 + 1
    JOIN #Soyad s ON s.i = (x.n * 11 + x.n / 40) % 40 + 1
    WHERE x.n <= @KullaniciSayisi
    ORDER BY x.n;

    CREATE TABLE #Kul (rn INT PRIMARY KEY, KullaniciID INT, KayitTarihi DATETIME2);
    INSERT INTO #Kul SELECT ROW_NUMBER() OVER (ORDER BY KullaniciID), KullaniciID, KayitTarihi
    FROM dbo.Kullanicilar WHERE KullaniciID > @MaxKul;
    DECLARE @KulSay INT = (SELECT COUNT(*) FROM #Kul);

    INSERT INTO dbo.KullaniciKayitlari (KullaniciID, KayitTarihi, OnayDurumu)
    SELECT KullaniciID, KayitTarihi,
           CASE WHEN rn % 25 = 0 THEN N'Reddedildi' WHEN rn % 15 = 0 THEN N'Onay Bekliyor' ELSE N'Onaylandı' END
    FROM #Kul;

    DECLARE @MaxArac INT = ISNULL((SELECT MAX(AracID) FROM dbo.Araclar), 0);
    DECLARE @Harf CHAR(21) = 'ABCDEFGHJKLMNPRSTUVYZ';

    INSERT INTO dbo.Araclar (KullaniciID, AracModel, AracMarkasi, Plaka)
    SELECT k.KullaniciID, ar.Model, ar.Marka, p.Plaka
    FROM #N x
    JOIN #Kul k ON k.rn = (x.n - 1) % @KulSay + 1
    JOIN #Arac ar ON ar.i = (x.n * 7) % 22 + 1
    JOIN #Il il ON il.i = (x.n * 3) % 15 + 1
    CROSS APPLY (SELECT CONCAT(il.PlakaKod, ' ',
                               SUBSTRING(@Harf, x.n % 21 + 1, 1),
                               SUBSTRING(@Harf, (x.n / 21) % 21 + 1, 1),
                               SUBSTRING(@Harf, (x.n * 5) % 21 + 1, 1),
                               ' ', 1000 + x.n) AS Plaka) p
    WHERE x.n <= @AracSayisi
      AND NOT EXISTS (SELECT 1 FROM dbo.Araclar e WHERE e.Plaka = p.Plaka)
    ORDER BY x.n;

    CREATE TABLE #AracYeni (rn INT PRIMARY KEY, AracID INT, KullaniciID INT, Marka NVARCHAR(100) COLLATE DATABASE_DEFAULT);
    INSERT INTO #AracYeni SELECT ROW_NUMBER() OVER (ORDER BY AracID), AracID, KullaniciID, AracMarkasi
    FROM dbo.Araclar WHERE AracID > @MaxArac;
    DECLARE @AracSay INT = (SELECT COUNT(*) FROM #AracYeni);

    -- FavoriIstasyonlar: (KullaniciID, IstasyonID) birleşik anahtar -> tekrar yok
    INSERT INTO dbo.FavoriIstasyonlar (KullaniciID, IstasyonID, FavoriyeEklemeTarihi)
    SELECT k.KullaniciID, s.IstasyonID,
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (600 * 1440)), @Simdi)
    FROM #N x
    CROSS APPLY (SELECT (x.n - 1) % 1000 + 1 AS u, (x.n - 1) / 1000 AS tur) h
    JOIN #Kul k ON k.rn = h.u
    JOIN #Ist s ON s.rn = (h.u * 13 + h.tur * 37) % @IstSay + 1
    WHERE x.n <= @FavoriSayisi;

    /* =====================================================================
       6) ŞARJ MAKİNELERİ, YORUM, PUAN
    ===================================================================== */
    DECLARE @MaxMak INT = ISNULL((SELECT MAX(MakineID) FROM dbo.SarjMakineleri), 0);

    INSERT INTO dbo.SarjMakineleri (IstasyonID, UrunID, MakineKodu, MakineDurumu)
    SELECT s.IstasyonID, u.UrunID,
           CONCAT(il.Kod3, '-', RIGHT(CONCAT('0000', x.n), 4), '-', u.ElektrikTuru),
           CASE x.n % 20 WHEN 0 THEN N'Arızalı' WHEN 1 THEN N'Bakımda'
                         WHEN 2 THEN N'Dolu' WHEN 3 THEN N'Dolu' WHEN 4 THEN N'Dolu'
                         WHEN 5 THEN N'Şarj Ediyor' WHEN 6 THEN N'Şarj Ediyor' WHEN 7 THEN N'Şarj Ediyor'
                         ELSE N'Boş' END
    FROM #N x
    JOIN #Ist s ON s.rn = (x.n - 1) % @IstSay + 1
    JOIN #Il il ON il.i = (s.rn - 1) % 15 + 1
    JOIN #Urun u ON u.rn = (x.n * 7) % @UrunSay + 1
    WHERE x.n <= @MakineSayisi
      AND NOT EXISTS (SELECT 1 FROM dbo.SarjMakineleri e
                      WHERE e.MakineKodu = CONCAT(il.Kod3, '-', RIGHT(CONCAT('0000', x.n), 4), '-', u.ElektrikTuru))
    ORDER BY x.n;

    CREATE TABLE #Mak (rn INT PRIMARY KEY, MakineID INT, ElektrikTuru NVARCHAR(10) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Mak SELECT ROW_NUMBER() OVER (ORDER BY m.MakineID), m.MakineID, u.ElektrikTuru
    FROM dbo.SarjMakineleri m JOIN dbo.Urunler u ON u.UrunID = m.UrunID
    WHERE m.MakineID > @MaxMak;
    DECLARE @MakSay INT = (SELECT COUNT(*) FROM #Mak);

    INSERT INTO dbo.SarjMakinesiYorumlari (MakineID, KullaniciID, YorumMetni, YorumTarihi, BegeniSayisi, BegenmemeSayisi)
    SELECT m.MakineID, k.KullaniciID, y.Metin,
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (700 * 1440)), @Simdi),
           ABS(CHECKSUM(NEWID())) % 40,
           ABS(CHECKSUM(NEWID())) % 6
    FROM #N x
    JOIN #Mak m ON m.rn = (x.n * 29) % @MakSay + 1
    JOIN #Kul k ON k.rn = (x.n * 17) % @KulSay + 1
    JOIN #YorumMetni y ON y.i = (x.n * 3) % 20 + 1
    WHERE x.n <= @YorumSayisi;

    -- Her yeni kullanıcı en fazla 1 puan verir -> (KullaniciID, MakineID) benzersiz kalır
    INSERT INTO dbo.SarjMakinesiPuanlamalari (MakineID, KullaniciID, Puan, PuanTarihi)
    SELECT m.MakineID, k.KullaniciID,
           CASE WHEN x.n % 37 = 0 THEN 1
                WHEN (x.n * 7) % 10 = 0 THEN 2
                WHEN (x.n * 7) % 10 IN (1, 2) THEN 3
                WHEN (x.n * 7) % 10 IN (3, 4, 5) THEN 4
                ELSE 5 END,
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (700 * 1440)), @Simdi)
    FROM #N x
    JOIN #Kul k ON k.rn = x.n
    JOIN #Mak m ON m.rn = (x.n * 31) % @MakSay + 1
    WHERE x.n <= @PuanSayisi AND x.n <= @KulSay;

    /* =====================================================================
       7) ŞARJ İŞLEMLERİ VE CANLI TAKİP
    ===================================================================== */
    CREATE TABLE #IslemKaynak (
        rn INT PRIMARY KEY, KullaniciID INT, AracID INT, MakineID INT, ElektrikTuru NVARCHAR(10) COLLATE DATABASE_DEFAULT,
        Baslangic DATETIME2, Sure INT, Durum NVARCHAR(30) COLLATE DATABASE_DEFAULT);

    INSERT INTO #IslemKaynak
    SELECT x.n, a.KullaniciID, a.AracID, m.MakineID, m.ElektrikTuru,
           CASE WHEN x.n <= @DevamEdenSayisi
                THEN DATEADD(MINUTE, -(10 + ABS(CHECKSUM(NEWID())) % 50), @Simdi)
                ELSE DATEADD(MINUTE, -(180 + ABS(CHECKSUM(NEWID())) % (730 * 1440)), @Simdi) END,
           CASE WHEN m.ElektrikTuru = N'AC' THEN 60 + ABS(CHECKSUM(NEWID())) % 300
                ELSE 15 + ABS(CHECKSUM(NEWID())) % 50 END,
           CASE WHEN x.n <= @DevamEdenSayisi THEN N'Devam Ediyor'
                WHEN x.n % 40 = 0 THEN N'İptal Edildi'
                ELSE N'Tamamlandı' END
    FROM #N x
    JOIN #AracYeni a ON a.rn = (x.n * 37) % @AracSay + 1
    JOIN #Mak m ON m.rn = (x.n * 53) % @MakSay + 1
    WHERE x.n <= @IslemSayisi;

    DECLARE @MaxIslem INT = ISNULL((SELECT MAX(SarjIslemiID) FROM dbo.SarjIslemleri), 0);

    INSERT INTO dbo.SarjIslemleri (KullaniciID, AracID, MakineID, BaslangicTarihi, BitisTarihi, TuketilenEnerjiKWh, IslemDurumu)
    SELECT KullaniciID, AracID, MakineID, Baslangic,
           CASE WHEN Durum = N'Devam Ediyor' THEN NULL
                WHEN Durum = N'İptal Edildi' THEN DATEADD(MINUTE, 2 + rn % 5, Baslangic)
                ELSE DATEADD(MINUTE, Sure, Baslangic) END,
           CAST(CASE WHEN Durum = N'İptal Edildi' THEN 0.3 + ((rn / 40) % 15) / 10.0
                     WHEN Durum = N'Devam Ediyor' THEN DATEDIFF(MINUTE, Baslangic, @Simdi) * (CASE WHEN ElektrikTuru = N'AC' THEN 0.15 ELSE 1.3 END)
                     WHEN ElektrikTuru = N'AC' THEN Sure / 60.0 * (7 + rn % 5)
                     ELSE CASE WHEN Sure / 60.0 * (50 + rn % 70) > 95 THEN 85 + rn % 10
                               ELSE Sure / 60.0 * (50 + rn % 70) END
                END AS DECIMAL(10,3)),
           Durum
    FROM #IslemKaynak
    ORDER BY rn;

    CREATE TABLE #Islem (rn INT PRIMARY KEY, SarjIslemiID INT, Baslangic DATETIME2, Bitis DATETIME2,
                         KWh DECIMAL(10,3), Durum NVARCHAR(30) COLLATE DATABASE_DEFAULT, ElektrikTuru NVARCHAR(10) COLLATE DATABASE_DEFAULT, Marka NVARCHAR(100) COLLATE DATABASE_DEFAULT);
    INSERT INTO #Islem
    SELECT ROW_NUMBER() OVER (ORDER BY s.SarjIslemiID), s.SarjIslemiID, s.BaslangicTarihi, s.BitisTarihi,
           s.TuketilenEnerjiKWh, s.IslemDurumu, u.ElektrikTuru, a.AracMarkasi
    FROM dbo.SarjIslemleri s
    JOIN dbo.SarjMakineleri m ON m.MakineID = s.MakineID
    JOIN dbo.Urunler u ON u.UrunID = m.UrunID
    JOIN dbo.Araclar a ON a.AracID = s.AracID
    WHERE s.SarjIslemiID > @MaxIslem;

    -- AracSarjTakip: ilk işlemlerin her birine 4 ölçüm
    INSERT INTO dbo.AracSarjTakip (SarjIslemiID, AnlikSarjYuzdesi, TahminiTamamlanmaSuresi, OlcumTarihi)
    SELECT i.SarjIslemiID,
           CASE WHEN i.Durum = N'Devam Ediyor' THEN 25 + o.k * 12 ELSE 20 + o.k * 20 END,
           CASE WHEN i.Durum = N'Devam Ediyor' THEN 50 - o.k * 10
                ELSE DATEDIFF(MINUTE, i.Baslangic, i.Bitis) * (4 - o.k) / 4 END,
           CASE WHEN i.Durum = N'Devam Ediyor'
                THEN DATEADD(MINUTE, DATEDIFF(MINUTE, i.Baslangic, @Simdi) * o.k / 4, i.Baslangic)
                ELSE DATEADD(MINUTE, DATEDIFF(MINUTE, i.Baslangic, i.Bitis) * o.k / 4, i.Baslangic) END
    FROM #Islem i
    CROSS JOIN (VALUES (1), (2), (3), (4)) o(k)
    WHERE i.rn <= @TakipIslemSayisi AND i.Durum <> N'İptal Edildi';

    -- EnerjiTuketimi: makine başına aylık toplam ölçüm
    INSERT INTO dbo.EnerjiTuketimi (MakineID, OlcumTarihi, TuketilenEnerjiKWh)
    SELECT m.MakineID,
           DATEADD(MONTH, -((x.n - 1) / @MakSay), DATEFROMPARTS(YEAR(@Simdi), MONTH(@Simdi), 1)),
           CAST(CASE WHEN m.ElektrikTuru = N'AC' THEN 1200 + ABS(CHECKSUM(NEWID())) % 3800
                     ELSE 6000 + ABS(CHECKSUM(NEWID())) % 24000 END
                + (ABS(CHECKSUM(NEWID())) % 1000) / 1000.0 AS DECIMAL(12,3))
    FROM #N x
    JOIN #Mak m ON m.rn = (x.n - 1) % @MakSay + 1
    WHERE x.n <= @EnerjiSayisi;

    /* =====================================================================
       8) ÖDEMELER, ÖDEME DETAYLARI, FATURALAR
    ===================================================================== */
    CREATE TABLE #Tamam (rn INT PRIMARY KEY, SarjIslemiID INT, Bitis DATETIME2, Sure INT, Tutar DECIMAL(18,2));
    INSERT INTO #Tamam
    SELECT ROW_NUMBER() OVER (ORDER BY rn), SarjIslemiID, Bitis,
           DATEDIFF(MINUTE, Baslangic, Bitis),
           CAST(KWh * CASE WHEN ElektrikTuru = N'AC' THEN 8.49 WHEN KWh > 60 THEN 12.49 ELSE 10.99 END AS DECIMAL(18,2))
    FROM #Islem WHERE Durum = N'Tamamlandı';

    CREATE TABLE #Yontem (rn INT PRIMARY KEY, OdemeYontemiID INT);
    INSERT INTO #Yontem SELECT ROW_NUMBER() OVER (ORDER BY OdemeYontemiID), OdemeYontemiID FROM dbo.OdemeYontemleri;
    DECLARE @YontemSay INT = (SELECT COUNT(*) FROM #Yontem);

    DECLARE @MaxOdeme INT = ISNULL((SELECT MAX(OdemeID) FROM dbo.Odemeler), 0);

    INSERT INTO dbo.Odemeler (SarjIslemiID, OdemeTarihi, Tutar, OdemeDurumu, OdemeYontemiID)
    SELECT t.SarjIslemiID, DATEADD(MINUTE, 1, t.Bitis), t.Tutar,
           CASE WHEN t.rn % 50 = 0 THEN N'İade Edildi'
                WHEN t.rn % 33 = 0 THEN N'Başarısız'
                WHEN t.rn % 29 = 0 THEN N'Bekliyor'
                ELSE N'Başarılı' END,
           y.OdemeYontemiID
    FROM #Tamam t
    JOIN #Yontem y ON y.rn = CASE WHEN t.rn % 10 < 6 THEN 1 ELSE (t.rn * 7) % @YontemSay + 1 END
    WHERE t.rn <= @OdemeSayisi
    ORDER BY t.rn;

    INSERT INTO dbo.OdemeDetaylari (OdemeID, OdemeSaglayiciReferansi, KartMarkasi, MaskelenmisKartNumarasi)
    SELECT o.OdemeID,
           CONCAT(N'IYZ-', FORMAT(o.OdemeTarihi, 'yyyyMMdd'), N'-', RIGHT(CONCAT('000000', o.OdemeID), 6)),
           CASE o.OdemeID % 4 WHEN 0 THEN N'Visa' WHEN 1 THEN N'Mastercard' WHEN 2 THEN N'Troy' ELSE N'American Express' END,
           CONCAT(N'**** **** **** ', RIGHT(CONCAT('0000', (o.OdemeID * 7919) % 10000), 4))
    FROM (SELECT TOP (@OdemeDetaySayisi) * FROM dbo.Odemeler WHERE OdemeID > @MaxOdeme ORDER BY OdemeID) o;

    INSERT INTO dbo.Faturalar (SarjIslemiID, FaturaTarihi, KullanimSuresi, Tutar)
    SELECT t.SarjIslemiID, DATEADD(MINUTE, 2, t.Bitis), t.Sure, t.Tutar
    FROM #Tamam t
    WHERE t.rn <= @FaturaSayisi;

    /* =====================================================================
       9) REZERVASYONLAR (çakışma trigger'ına takılmayacak şekilde)
    ===================================================================== */
    -- Geçmiş rezervasyonlar (Tamamlandı / İptal Edildi -> trigger kontrol etmez)
    INSERT INTO dbo.SarjRezervasyonlari (KullaniciID, MakineID, BaslangicTarihi, BitisTarihi, RezervasyonDurumu)
    SELECT k.KullaniciID, m.MakineID, r.Bas, DATEADD(MINUTE, 30 + (x.n % 3) * 30, r.Bas),
           CASE WHEN x.n % 7 = 0 THEN N'İptal Edildi' ELSE N'Tamamlandı' END
    FROM #N x
    JOIN #Kul k ON k.rn = (x.n * 41) % @KulSay + 1
    JOIN #Mak m ON m.rn = (x.n - 1) % @MakSay + 1
    CROSS APPLY (SELECT DATEADD(HOUR, -(24 + ABS(CHECKSUM(NEWID())) % (700 * 24)),
                        DATETIMEFROMPARTS(YEAR(@Simdi), MONTH(@Simdi), DAY(@Simdi), 0, 0, 0, 0)) AS Bas) r
    WHERE x.n <= @GecmisRezSayisi;

    -- Gelecek AKTİF rezervasyonlar: her makineye en fazla 1 tane ve mevcut tüm
    -- rezervasyonların bitişinden SONRA başlar -> çakışma olamaz
    DECLARE @RezBaz DATETIME2 = (SELECT MAX(BitisTarihi) FROM dbo.SarjRezervasyonlari);
    IF @RezBaz IS NULL OR @RezBaz < @Simdi SET @RezBaz = @Simdi;
    SET @RezBaz = DATEADD(DAY, 1, CAST(CAST(@RezBaz AS DATE) AS DATETIME2));

    INSERT INTO dbo.SarjRezervasyonlari (KullaniciID, MakineID, BaslangicTarihi, BitisTarihi, RezervasyonDurumu)
    SELECT k.KullaniciID, m.MakineID, r.Bas, DATEADD(MINUTE, 30 + (x.n % 3) * 30, r.Bas), N'Aktif'
    FROM #N x
    JOIN #Kul k ON k.rn = (x.n * 43) % @KulSay + 1
    JOIN #Mak m ON m.rn = x.n
    CROSS APPLY (SELECT DATEADD(HOUR, 8 + x.n % 12, DATEADD(DAY, x.n % 14, @RezBaz)) AS Bas) r
    WHERE x.n <= @AktifRezSayisi AND x.n <= @MakSay;

    /* =====================================================================
       10) BAKIM, MÜŞTERİ HİZMETLERİ, ŞİKAYET/ÖNERİ, DUYURULAR
    ===================================================================== */
    INSERT INTO dbo.BakimKayitlari (MakineID, BakimTarihi, BakimAciklamasi, BakimSonucu)
    SELECT m.MakineID,
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (700 * 1440)), @Simdi),
           a.Metin,
           CASE x.n % 6 WHEN 0 THEN N'Devam Ediyor' WHEN 1 THEN N'Parça Değişimi Yapıldı'
                        WHEN 2 THEN N'Yazılım Güncellendi' WHEN 3 THEN N'Arıza Giderildi'
                        ELSE N'Başarılı - Hizmete Hazır' END
    FROM #N x
    JOIN #Mak m ON m.rn = (x.n * 7) % @MakSay + 1
    JOIN (VALUES (0,N'Periyodik genel bakım ve güvenlik kontrolü yapıldı.'),
                 (1,N'CCS2 soket kilit mekanizması kontrol edildi.'),
                 (2,N'Sıvı soğutma pompası ve hortumları kontrol edildi.'),
                 (3,N'Dokunmatik ekran kalibrasyonu yapıldı.'),
                 (4,N'RFID kart okuyucu değiştirildi.'),
                 (5,N'Güç modülü fanları temizlendi.'),
                 (6,N'OCPP yazılımı son sürüme güncellendi.'),
                 (7,N'Şarj kablosunda aşınma tespit edildi, kablo değiştirildi.'),
                 (8,N'Kaçak akım rölesi test edildi.'),
                 (9,N'Enerji sayacı doğrulama ölçümü yapıldı.')) a(k, Metin) ON a.k = x.n % 10
    WHERE x.n <= @BakimSayisi;

    INSERT INTO dbo.MusteriHizmetleri (KullaniciID, DestekNo, DestekMetni, OlusturmaTarihi, DestekDurumu)
    SELECT k.KullaniciID,
           CONCAT(N'DST-T', RIGHT(CONCAT('000000', x.n), 6)),
           d.Metin,
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (600 * 1440)), @Simdi),
           CASE x.n % 5 WHEN 0 THEN N'Açık' WHEN 1 THEN N'İnceleniyor' ELSE N'Çözüldü' END
    FROM #N x
    JOIN #Kul k ON k.rn = (x.n * 19) % @KulSay + 1
    JOIN (VALUES (0,N'Şarj işlemi başladı ancak 5 dakika sonra kendiliğinden durdu.'),
                 (1,N'Faturam e-posta adresime gelmedi.'),
                 (2,N'Kartımdan iki kez ödeme çekildi, iade talep ediyorum.'),
                 (3,N'Rezervasyonumu iptal edemiyorum.'),
                 (4,N'Uygulamada istasyon haritası yüklenmiyor.'),
                 (5,N'Makine ekranında hata kodu E-104 görünüyor.'),
                 (6,N'Kampanya kodum ödeme ekranında kabul edilmedi.'),
                 (7,N'Hesabıma ikinci aracımı ekleyemiyorum.'),
                 (8,N'Kurumsal filo sözleşmesi hakkında bilgi almak istiyorum.'),
                 (9,N'Şarj kablosu soketten çıkmıyor, kilit açılmadı.'),
                 (10,N'Telefon numaramı güncellemek istiyorum.'),
                 (11,N'Fatura adresimi değiştirmek istiyorum.'),
                 (12,N'İstasyonda park yeri benzinli araç tarafından işgal edilmişti.'),
                 (13,N'Ödeme başarısız göründü ama kartımdan para çekildi.'),
                 (14,N'Gece tarifesi indirimim faturaya yansımamış.')) d(k, Metin) ON d.k = x.n % 15
    WHERE x.n <= @DestekSayisi
      AND NOT EXISTS (SELECT 1 FROM dbo.MusteriHizmetleri e WHERE e.DestekNo = CONCAT(N'DST-T', RIGHT(CONCAT('000000', x.n), 6)));

    INSERT INTO dbo.SikayetOneriler (KullaniciID, MesajMetni, OlusturmaTarihi, Durum)
    SELECT k.KullaniciID, d.Metin,
           DATEADD(MINUTE, -(ABS(CHECKSUM(NEWID())) % (600 * 1440)), @Simdi),
           CASE x.n % 4 WHEN 0 THEN N'İnceleniyor' WHEN 1 THEN N'Değerlendirildi' ELSE N'Çözüldü' END
    FROM #N x
    JOIN #Kul k ON k.rn = (x.n * 23) % @KulSay + 1
    JOIN (VALUES (0,N'Karadeniz sahil yoluna daha fazla istasyon açılmasını öneriyorum.'),
                 (1,N'İstasyonlara kamera ve güvenlik görevlisi eklenmeli.'),
                 (2,N'Uygulamaya karanlık tema eklenebilir.'),
                 (3,N'Bekleme alanlarında oturma yeri yetersiz.'),
                 (4,N'Fiyatlar son dönemde çok arttı.'),
                 (5,N'Rezervasyon süresi 2 saate çıkarılabilir.'),
                 (6,N'Şarj bittiğinde SMS ile de bilgilendirme yapılsın.'),
                 (7,N'Bazı istasyonlarda tuvalet bulunmuyor.'),
                 (8,N'Kablolar kalın ve ağır, yaşlılar için zorlayıcı.'),
                 (9,N'Sadakat puanı sistemi getirilmesini öneriyorum.'),
                 (10,N'Engelli park yeri olan şarj noktaları artırılmalı.'),
                 (11,N'Uygulamada geçmiş faturaları PDF indirme özelliği olsun.'),
                 (12,N'İstasyon görevlisi çok yardımcı oldu, teşekkür ederim.'),
                 (13,N'Ekranlar gün ışığında daha parlak olmalı.'),
                 (14,N'Otoyol istasyonlarında sıra bekleme süresi çok uzun.')) d(k, Metin) ON d.k = x.n % 15
    WHERE x.n <= @SikayetSayisi;

    -- Duyurular: 30 yeni istasyon açılışı + 10 genel duyuru
    INSERT INTO dbo.Duyurular (DuyuruBaslik, DuyuruMetni, YayinTarihi, YayinDurumu)
    SELECT CONCAT(i.IstasyonAdi, N' Hizmete Açıldı'),
           CONCAT(i.IstasyonAdi, N' artık hizmetinizde. Adres: ', k.Adres, N', ', k.Ilce, N' / ', k.Il, N'.'),
           DATEADD(DAY, -(s.rn * 11), @Simdi),
           1
    FROM #Ist s
    JOIN dbo.Istasyonlar i ON i.IstasyonID = s.IstasyonID
    JOIN dbo.IstasyonKonumlari k ON k.KonumID = s.KonumID
    WHERE s.rn <= 30;

    INSERT INTO dbo.Duyurular (DuyuruBaslik, DuyuruMetni, YayinTarihi, YayinDurumu) VALUES
    (N'Mobil Uygulama 3.0 Yayında', N'Yeni arayüz, canlı şarj takibi ve tek dokunuşla ödeme özellikleri eklendi.', DATEADD(DAY, -3, @Simdi), 1),
    (N'Planlı Sistem Bakımı', N'Pazar gecesi 02:00 - 04:00 arasında ödeme sistemimizde planlı bakım yapılacaktır.', DATEADD(DAY, -8, @Simdi), 1),
    (N'Troy Kart ile Ödeme Desteği', N'Artık tüm istasyonlarımızda Troy logolu kartlarla ödeme yapabilirsiniz.', DATEADD(DAY, -20, @Simdi), 1),
    (N'Yeni Tarife Dönemi', N'2026 2. dönem enerji tarifelerimiz yürürlüğe girmiştir.', DATEADD(DAY, -45, @Simdi), 1),
    (N'Kurumsal Filo Paketleri', N'Şirketlere özel aylık faturalama ve filo raporlama hizmeti başladı.', DATEADD(DAY, -60, @Simdi), 1),
    (N'Bayram Kampanyası Sona Erdi', N'Bayram boyunca %30 indirimden yararlanan tüm üyelerimize teşekkür ederiz.', DATEADD(DAY, -90, @Simdi), 0),
    (N'Güneş Enerjili İstasyonlar', N'10 istasyonumuz çatı güneş panelleri ile kendi enerjisini üretmeye başladı.', DATEADD(DAY, -120, @Simdi), 1),
    (N'Müşteri Hizmetleri 7/24', N'Destek hattımız artık haftanın her günü 24 saat hizmet vermektedir.', DATEADD(DAY, -150, @Simdi), 1),
    (N'CHAdeMO Desteği Genişliyor', N'CHAdeMO soketli araçlar için 50 kW üniteler 20 istasyona eklendi.', DATEADD(DAY, -200, @Simdi), 1),
    (N'Kış Dönemi Şarj Önerileri', N'Soğuk havalarda bataryayı ön ısıtma ile şarja hazırlamanız süreyi kısaltır.', DATEADD(DAY, -250, @Simdi), 1);

    COMMIT TRANSACTION;
    PRINT N'Test verileri başarıyla eklendi.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'HATA! Hiçbir veri eklenmedi. Hata mesajı:';
    PRINT ERROR_MESSAGE();
    THROW;
END CATCH;
END
GO

/* ===========================================================================
   SONUÇ: Her tablodaki satır sayısı ve genel toplam
=========================================================================== */
SELECT Tablo, SatirSayisi FROM (
    SELECT N'IstasyonKonumlari' AS Tablo, COUNT(*) AS SatirSayisi FROM dbo.IstasyonKonumlari UNION ALL
    SELECT N'Istasyonlar', COUNT(*) FROM dbo.Istasyonlar UNION ALL
    SELECT N'IstasyonMap', COUNT(*) FROM dbo.IstasyonMap UNION ALL
    SELECT N'SarjTipleri', COUNT(*) FROM dbo.SarjTipleri UNION ALL
    SELECT N'Urunler', COUNT(*) FROM dbo.Urunler UNION ALL
    SELECT N'UrunMedia', COUNT(*) FROM dbo.UrunMedia UNION ALL
    SELECT N'UrunFiyatlari', COUNT(*) FROM dbo.UrunFiyatlari UNION ALL
    SELECT N'Kampanyalar', COUNT(*) FROM dbo.Kampanyalar UNION ALL
    SELECT N'KampanyaDetaylari', COUNT(*) FROM dbo.KampanyaDetaylari UNION ALL
    SELECT N'Kullanicilar', COUNT(*) FROM dbo.Kullanicilar UNION ALL
    SELECT N'KullaniciKayitlari', COUNT(*) FROM dbo.KullaniciKayitlari UNION ALL
    SELECT N'Araclar', COUNT(*) FROM dbo.Araclar UNION ALL
    SELECT N'FavoriIstasyonlar', COUNT(*) FROM dbo.FavoriIstasyonlar UNION ALL
    SELECT N'SarjMakineleri', COUNT(*) FROM dbo.SarjMakineleri UNION ALL
    SELECT N'SarjMakinesiYorumlari', COUNT(*) FROM dbo.SarjMakinesiYorumlari UNION ALL
    SELECT N'SarjMakinesiPuanlamalari', COUNT(*) FROM dbo.SarjMakinesiPuanlamalari UNION ALL
    SELECT N'SarjIslemleri', COUNT(*) FROM dbo.SarjIslemleri UNION ALL
    SELECT N'AracSarjTakip', COUNT(*) FROM dbo.AracSarjTakip UNION ALL
    SELECT N'EnerjiTuketimi', COUNT(*) FROM dbo.EnerjiTuketimi UNION ALL
    SELECT N'EnerjiTarifeleri', COUNT(*) FROM dbo.EnerjiTarifeleri UNION ALL
    SELECT N'OdemeYontemleri', COUNT(*) FROM dbo.OdemeYontemleri UNION ALL
    SELECT N'Odemeler', COUNT(*) FROM dbo.Odemeler UNION ALL
    SELECT N'OdemeDetaylari', COUNT(*) FROM dbo.OdemeDetaylari UNION ALL
    SELECT N'Faturalar', COUNT(*) FROM dbo.Faturalar UNION ALL
    SELECT N'SarjRezervasyonlari', COUNT(*) FROM dbo.SarjRezervasyonlari UNION ALL
    SELECT N'BakimKayitlari', COUNT(*) FROM dbo.BakimKayitlari UNION ALL
    SELECT N'MusteriHizmetleri', COUNT(*) FROM dbo.MusteriHizmetleri UNION ALL
    SELECT N'SikcaSorulanSorular', COUNT(*) FROM dbo.SikcaSorulanSorular UNION ALL
    SELECT N'SikayetOneriler', COUNT(*) FROM dbo.SikayetOneriler UNION ALL
    SELECT N'Duyurular', COUNT(*) FROM dbo.Duyurular
) t
UNION ALL
SELECT N'>>> GENEL TOPLAM', SUM(c) FROM (
    SELECT COUNT(*) c FROM dbo.IstasyonKonumlari UNION ALL SELECT COUNT(*) FROM dbo.Istasyonlar UNION ALL
    SELECT COUNT(*) FROM dbo.IstasyonMap UNION ALL SELECT COUNT(*) FROM dbo.SarjTipleri UNION ALL
    SELECT COUNT(*) FROM dbo.Urunler UNION ALL SELECT COUNT(*) FROM dbo.UrunMedia UNION ALL
    SELECT COUNT(*) FROM dbo.UrunFiyatlari UNION ALL SELECT COUNT(*) FROM dbo.Kampanyalar UNION ALL
    SELECT COUNT(*) FROM dbo.KampanyaDetaylari UNION ALL SELECT COUNT(*) FROM dbo.Kullanicilar UNION ALL
    SELECT COUNT(*) FROM dbo.KullaniciKayitlari UNION ALL SELECT COUNT(*) FROM dbo.Araclar UNION ALL
    SELECT COUNT(*) FROM dbo.FavoriIstasyonlar UNION ALL SELECT COUNT(*) FROM dbo.SarjMakineleri UNION ALL
    SELECT COUNT(*) FROM dbo.SarjMakinesiYorumlari UNION ALL SELECT COUNT(*) FROM dbo.SarjMakinesiPuanlamalari UNION ALL
    SELECT COUNT(*) FROM dbo.SarjIslemleri UNION ALL SELECT COUNT(*) FROM dbo.AracSarjTakip UNION ALL
    SELECT COUNT(*) FROM dbo.EnerjiTuketimi UNION ALL SELECT COUNT(*) FROM dbo.EnerjiTarifeleri UNION ALL
    SELECT COUNT(*) FROM dbo.OdemeYontemleri UNION ALL SELECT COUNT(*) FROM dbo.Odemeler UNION ALL
    SELECT COUNT(*) FROM dbo.OdemeDetaylari UNION ALL SELECT COUNT(*) FROM dbo.Faturalar UNION ALL
    SELECT COUNT(*) FROM dbo.SarjRezervasyonlari UNION ALL SELECT COUNT(*) FROM dbo.BakimKayitlari UNION ALL
    SELECT COUNT(*) FROM dbo.MusteriHizmetleri UNION ALL SELECT COUNT(*) FROM dbo.SikcaSorulanSorular UNION ALL
    SELECT COUNT(*) FROM dbo.SikayetOneriler UNION ALL SELECT COUNT(*) FROM dbo.Duyurular
) x;
GO
