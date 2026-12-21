USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

IF EXISTS (SELECT 1 FROM dbo.Hastalar)
   OR EXISTS (SELECT 1 FROM dbo.TedaviKategorileri)
BEGIN
    PRINT N'Örnek veri zaten mevcut. Çekirdek seed tekrar çalıştırılmadı.';
END
ELSE
BEGIN

INSERT INTO dbo.TedaviKategorileri (KategoriAdi, Aciklama)
VALUES
    (N'Koruyucu Diş Hekimliği', N'Koruyucu ve önleyici diş sağlığı uygulamaları'),
    (N'Restoratif Tedaviler',   N'Dolgu ve diş dokusu onarım işlemleri'),
    (N'Endodonti',              N'Kanal tedavisi ve kök kanal işlemleri'),
    (N'Periodontoloji',         N'Diş eti ve periodontal doku tedavileri'),
    (N'Ortodonti',              N'Diş teli ve şeffaf plak tedavileri'),
    (N'Ağız ve Diş Cerrahisi',  N'Çekim, implant ve cerrahi işlemler'),
    (N'Protetik Tedaviler',     N'Kaplama, protez ve restorasyon işlemleri'),
    (N'Estetik Diş Hekimliği',  N'Beyazlatma, lamina ve estetik uygulamalar');

DECLARE @K1 INT, @K2 INT, @K3 INT, @K4 INT,
        @K5 INT, @K6 INT, @K7 INT, @K8 INT;

SELECT @K1 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Koruyucu Diş Hekimliği';
SELECT @K2 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Restoratif Tedaviler';
SELECT @K3 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Endodonti';
SELECT @K4 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Periodontoloji';
SELECT @K5 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Ortodonti';
SELECT @K6 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Ağız ve Diş Cerrahisi';
SELECT @K7 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Protetik Tedaviler';
SELECT @K8 = KategoriID FROM dbo.TedaviKategorileri WHERE KategoriAdi = N'Estetik Diş Hekimliği';


INSERT INTO dbo.MalzemeTedarikcileri
    (FirmaAdi, VergiNo, YetkiliKisi, Telefon, Eposta, Adres, Sehir, VergiDairesi, SozlesmeTarihi)
VALUES
    (N'Dentmalzeme A.Ş.',     '1234567890', N'Selim Aksu',    '03124567890', N'satis@dentmalzeme.com', N'Ostim Cad. No:12',     N'Ankara',  N'Ostim',     '2023-01-15'),
    (N'MedTek Dental Ltd.',   '2345678901', N'Leyla Yıldırım','02129876543', N'info@medtekdental.com', N'Maslak Mah. No:44',    N'İstanbul',N'Maslak',    '2022-06-01'),
    (N'Ege Dental Tedarik',   '3456789012', N'Burak Erdem',   '02324561234', N'siparis@egedental.com', N'Alsancak Cad. No:7',   N'İzmir',   N'Alsancak',  '2024-03-10'),
    (N'Anadolu Medikal',      '4567890123', N'Fatma Korkmaz', '03323214567', N'satis@anadolumedikal.com', N'Meram Cad. No:21',   N'Konya',   N'Meram',     '2021-09-20'),
    (N'GlobalDent İthalat',   '5678901234', N'Kerem Şen',     '02165559876', N'export@globaldent.com', N'Levent Mah. No:18',    N'İstanbul',N'Levent',    '2023-11-05');

DECLARE @T1 INT, @T2 INT, @T3 INT, @T4 INT, @T5 INT;

SELECT @T1 = TedarikciID FROM dbo.MalzemeTedarikcileri WHERE FirmaAdi = N'Dentmalzeme A.Ş.';
SELECT @T2 = TedarikciID FROM dbo.MalzemeTedarikcileri WHERE FirmaAdi = N'MedTek Dental Ltd.';
SELECT @T3 = TedarikciID FROM dbo.MalzemeTedarikcileri WHERE FirmaAdi = N'Ege Dental Tedarik';
SELECT @T4 = TedarikciID FROM dbo.MalzemeTedarikcileri WHERE FirmaAdi = N'Anadolu Medikal';
SELECT @T5 = TedarikciID FROM dbo.MalzemeTedarikcileri WHERE FirmaAdi = N'GlobalDent İthalat';


INSERT INTO dbo.TedaviHizmetleri
    (KategoriID, AnaTedarikciID, HizmetAdi, Aciklama, BirimFiyat, TahminiSureDk)
VALUES
    (@K1, @T1, N'Diş Taşı Temizliği',          N'Ultrasonik diş taşı temizliği ve polisaj',        1200.00,  30),
    (@K1, @T2, N'Flor Uygulaması',             N'Topikal florür uygulaması',                        600.00,  20),
    (@K1, @T3, N'Fissür Örtücü',               N'Çürük önleyici fissür örtücü uygulaması',          750.00,  20),
    (@K2, @T1, N'Kompozit Dolgu',              N'Estetik kompozit dolgu',                          1800.00,  45),
    (@K2, @T2, N'Amalgam Dolgu',               N'Geleneksel amalgam dolgu',                        1200.00,  40),
    (@K2, @T5, N'İnley/Onley',                 N'Seramik inley / onley restorasyon',               4500.00,  60),
    (@K3, @T3, N'Kanal Tedavisi (Tek Kanal)',  N'Tek kök kanallı dişte kanal tedavisi',            3500.00,  60),
    (@K3, @T3, N'Kanal Tedavisi (Çok Kanal)',  N'Çok kök kanallı dişte kanal tedavisi',            5000.00,  90),
    (@K4, @T4, N'Diş Eti Tedavisi',            N'Periodontal küretaj ve diş eti bakımı',            2500.00,  60),
    (@K4, @T4, N'Periodontal Cerrahi',         N'İleri periodontal cerrahi girişim',                6000.00,  90),
    (@K5, @T2, N'Metal Braket',                N'Metal ortodontik braket tedavisi',                25000.00,  60),
    (@K5, @T5, N'Şeffaf Plak',                 N'Şeffaf plak ile ortodontik tedavi',               45000.00,  45),
    (@K6, @T1, N'Diş Çekimi',                  N'Basit diş çekimi',                                1500.00,  30),
    (@K6, @T4, N'Gömülü Diş Çekimi',           N'Cerrahi gömülü diş çekimi',                       4000.00,  60),
    (@K6, @T2, N'İmplant',                     N'Titanyum dental implant uygulaması',              20000.00,  90),
    (@K7, @T3, N'Zirkonyum Kaplama',           N'Zirkonyum kron kaplama',                           8000.00,  60),
    (@K7, @T5, N'Tam Protez',                  N'Üst-alt tam protez',                              15000.00,  90),
    (@K8, @T1, N'Diş Beyazlatma',              N'Ofis tipi diş beyazlatma',                         5000.00,  60),
    (@K8, @T2, N'Lamina',                      N'Porselen lamina veneer',                          12000.00,  60);


INSERT INTO dbo.Hastalar
    (TCKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Eposta, Adres, Sehir, KanGrubu, AlerjiNotu)
VALUES
    ('10000000001', N'Ayşe',  N'Yılmaz', '1988-04-12', 'K', '05321000001', N'ayse.yilmaz@example.com',  N'Atatürk Cad. No:1',   N'Ankara',   'A+',  N'Penisilin alerjisi'),
    ('10000000002', N'Mehmet',N'Demir',  '1979-11-03', 'E', '05321000002', N'mehmet.demir@example.com', N'Bağdat Cad. No:22',   N'İstanbul', '0+',  NULL),
    ('10000000003', N'Zeynep',N'Kaya',   '1995-06-21', 'K', '05321000003', N'zeynep.kaya@example.com',  N'Kordon Boyu No:5',    N'İzmir',    'B+',  NULL),
    ('10000000004', N'Ahmet', N'Şahin',  '1968-02-17', 'E', '05321000004', N'ahmet.sahin@example.com',  N'Setbaşı No:9',        N'Bursa',    'AB+', N'Lateks alerjisi'),
    ('10000000005', N'Elif',  N'Çelik',  '2001-09-30', 'K', '05321000005', N'elif.celik@example.com',   N'Lara Cad. No:14',     N'Antalya',  'A-',  NULL),
    ('10000000006', N'Murat', N'Aydın',  '1985-12-05', 'E', '05321000006', N'murat.aydin@example.com',  N'Çankaya No:33',       N'Ankara',   'B-',  NULL),
    ('10000000007', N'Selin', N'Arslan', '1992-07-14', 'K', '05321000007', N'selin.arslan@example.com', N'Nişantaşı No:7',      N'İstanbul', '0-',  NULL),
    ('10000000008', N'Emre',  N'Koç',    '1974-03-08', 'E', '05321000008', N'emre.koc@example.com',     N'Selçuklu No:18',      N'Konya',    'A+',  N'İlaç alerjisi'),
    ('10000000009', N'Deniz', N'Öztürk', '1999-10-25', 'K', '05321000009', N'deniz.ozturk@example.com', N'Alsancak No:21',      N'İzmir',    'AB-', NULL),
    ('10000000010', N'Can',   N'Yıldız', '1962-05-19', 'E', '05321000010', N'can.yildiz@example.com',   N'Seyhan No:3',         N'Adana',    'B+',  NULL);


CREATE TABLE #TedaviSeed
(
    TC          CHAR(11)      NOT NULL,
    Hizmet      NVARCHAR(100) NOT NULL,
    Doktor      NVARCHAR(80)  NOT NULL,
    GunOnce     INT           NOT NULL,
    Saat        INT           NOT NULL,
    Adet        TINYINT       NOT NULL,
    Indirim     DECIMAL(5,2)  NOT NULL,
    OdenenOran  DECIMAL(5,2)  NOT NULL,
    Notlar      NVARCHAR(300) NULL
);

INSERT INTO #TedaviSeed (TC, Hizmet, Doktor, GunOnce, Saat, Adet, Indirim, OdenenOran, Notlar)
VALUES
    ('10000000001', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy',  58, 10, 1,  0.00, 1.00, N'Rutin kontrol'),
    ('10000000001', N'Kompozit Dolgu',             N'Dr. Selin Aksoy',  30, 11, 1, 10.00, 0.50, N'Üst sağ azı dişi'),
    ('10000000001', N'Fissür Örtücü',              N'Dr. Selin Aksoy',  10, 14, 1,  0.00, 1.00, N'Koruyucu uygulama'),
    ('10000000002', N'Kanal Tedavisi (Tek Kanal)', N'Dr. Burak Yılmaz', 50, 11, 1,  0.00, 1.00, N'Alt sol molar'),
    ('10000000002', N'Zirkonyum Kaplama',          N'Dr. Burak Yılmaz', 12, 15, 2,  5.00, 0.50, N'İki adet kron'),
    ('10000000003', N'Metal Braket',               N'Dr. Ceren Demir', 120, 14, 1, 15.00, 1.00, N'Ortodonti başlangıç'),
    ('10000000003', N'Diş Taşı Temizliği',         N'Dr. Ceren Demir',  35, 10, 1,  0.00, 1.00, N'Braket öncesi temizlik'),
    ('10000000004', N'İmplant',                    N'Dr. Onur Kaya',    90,  9, 2, 10.00, 1.00, N'İki implant'),
    ('10000000004', N'Gömülü Diş Çekimi',          N'Dr. Onur Kaya',    20, 11, 1,  0.00, 0.00, N'Cerrahi çekim'),
    ('10000000005', N'Diş Beyazlatma',             N'Dr. Selin Aksoy',  28, 13, 1,  0.00, 1.00, N'Ofis tipi beyazlatma'),
    ('10000000006', N'Periodontal Cerrahi',        N'Dr. Burak Yılmaz', 45, 15, 1,  0.00, 0.50, N'Alt çene cerrahi'),
    ('10000000006', N'Kompozit Dolgu',             N'Dr. Burak Yılmaz',  7, 16, 2,  0.00, 0.00, N'İki yüzey dolgu'),
    ('10000000007', N'Şeffaf Plak',                N'Dr. Ceren Demir',  75, 13, 1, 10.00, 1.00, N'Plak seti teslim'),
    ('10000000008', N'Tam Protez',                 N'Dr. Onur Kaya',    65, 11, 1,  5.00, 1.00, N'Üst-alt protez'),
    ('10000000008', N'Diş Eti Tedavisi',           N'Dr. Onur Kaya',    18, 14, 1,  0.00, 0.50, N'Periodontal bakım'),
    ('10000000009', N'Flor Uygulaması',            N'Dr. Selin Aksoy',  22,  9, 1,  0.00, 1.00, N'Koruyucu flor'),
    ('10000000010', N'Diş Çekimi',                 N'Dr. Burak Yılmaz', 40, 16, 1,  0.00, 1.00, N'Basit çekim'),
    ('10000000010', N'Kanal Tedavisi (Çok Kanal)', N'Dr. Burak Yılmaz',  4, 10, 1,  0.00, 0.00, N'Alt sağ molar');

INSERT INTO dbo.TedaviKayitlari
    (HastaID, HizmetID, DoktorAdSoyad, TedaviTarihi, Adet,
     BirimFiyat, IndirimOrani, OdenenTutar, OdemeDurumu, Notlar)
SELECT
    h.HastaID,
    s.HizmetID,
    x.Doktor,
    DATEADD(HOUR, x.Saat, CAST(DATEADD(DAY, -x.GunOnce, CAST(SYSDATETIME() AS DATE)) AS DATETIME2(0))),
    x.Adet,
    s.BirimFiyat,
    x.Indirim,
    CAST(s.BirimFiyat * x.Adet * (1 - x.Indirim / 100.0) * x.OdenenOran AS DECIMAL(10,2)),
    CASE
        WHEN x.OdenenOran <= 0.00 THEN 'Bekliyor'
        WHEN x.OdenenOran <  1.00 THEN 'KismiOdendi'
        ELSE 'Odendi'
    END,
    x.Notlar
FROM #TedaviSeed AS x
INNER JOIN dbo.Hastalar AS h ON h.TCKimlikNo = x.TC
INNER JOIN dbo.TedaviHizmetleri AS s ON s.HizmetAdi = x.Hizmet;


CREATE TABLE #RandevuSeed
(
    TC       CHAR(11)      NOT NULL,
    Hizmet   NVARCHAR(100) NOT NULL,
    Doktor   NVARCHAR(80)  NOT NULL,
    GunFarki INT           NOT NULL,   
    Saat     INT           NOT NULL,
    Dakika   INT           NOT NULL,
    SureDk   SMALLINT      NOT NULL,
    Durum    VARCHAR(20)   NOT NULL,
    Notlar   NVARCHAR(300) NULL
);

INSERT INTO #RandevuSeed (TC, Hizmet, Doktor, GunFarki, Saat, Dakika, SureDk, Durum, Notlar)
VALUES
    ('10000000001', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy', -60, 10,  0, 30, 'Tamamlandi', N'Rutin kontrol'),
    ('10000000002', N'Kanal Tedavisi (Tek Kanal)', N'Dr. Burak Yılmaz', -55, 11,  0, 60, 'Tamamlandi', N'Kanal tedavisi 1. seans'),
    ('10000000003', N'Metal Braket',               N'Dr. Ceren Demir',  -40, 14,  0, 60, 'Tamamlandi', N'Braket kontrol'),
    ('10000000004', N'İmplant',                    N'Dr. Onur Kaya',    -30,  9, 30, 90, 'Tamamlandi', N'İmplant kontrol'),
    ('10000000005', N'Diş Beyazlatma',             N'Dr. Selin Aksoy',  -25, 10,  0, 60, 'Gelmedi',    N'Hasta gelmedi'),
    ('10000000006', N'Periodontal Cerrahi',        N'Dr. Burak Yılmaz', -20, 15,  0, 90, 'Tamamlandi', N'Cerrahi sonrası kontrol'),
    ('10000000007', N'Şeffaf Plak',                N'Dr. Ceren Demir',  -15, 13,  0, 45, 'Tamamlandi', N'Plak kontrolü'),
    ('10000000008', N'Tam Protez',                 N'Dr. Onur Kaya',    -10, 11,  0, 90, 'Tamamlandi', N'Protez teslim'),
    ('10000000009', N'Flor Uygulaması',            N'Dr. Selin Aksoy',   -5,  9,  0, 20, 'Tamamlandi', N'Koruyucu uygulama'),
    ('10000000010', N'Diş Çekimi',                 N'Dr. Burak Yılmaz',  -3, 16,  0, 30, 'Iptal',      N'Hasta iptal etti'),
    ('10000000001', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy',    2, 10,  0, 30, 'Onaylandi',  N'Kontrol randevusu'),
    ('10000000003', N'Şeffaf Plak',                N'Dr. Ceren Demir',    4, 14,  0, 45, 'Planlandi',  N'Plak kontrolü'),
    ('10000000006', N'Kompozit Dolgu',             N'Dr. Burak Yılmaz',   7, 11,  0, 45, 'Onaylandi',  N'Dolgu yenileme'),
    ('10000000005', N'Kanal Tedavisi (Çok Kanal)', N'Dr. Onur Kaya',      9,  9, 30, 90, 'Planlandi',  N'Kanal tedavisi planı');

;WITH SeedGun AS
(
    SELECT
        x.*,
        DATEADD(DAY,
                CASE WHEN DATEDIFF(DAY, 0, DATEADD(DAY, x.GunFarki, CAST(SYSDATETIME() AS DATE))) % 7 = 6
                     THEN 1 ELSE 0 END,
                DATEADD(DAY, x.GunFarki, CAST(SYSDATETIME() AS DATE))) AS Gun
    FROM #RandevuSeed AS x
)
INSERT INTO dbo.Randevular
    (HastaID, HizmetID, DoktorAdSoyad, RandevuTarihi, SureDk, Durum, Notlar)
SELECT
    h.HastaID,
    s.HizmetID,
    x.Doktor,
    DATEADD(MINUTE, x.Saat * 60 + x.Dakika, CAST(x.Gun AS DATETIME2(0))),
    x.SureDk,
    x.Durum,
    x.Notlar
FROM SeedGun AS x
INNER JOIN dbo.Hastalar AS h ON h.TCKimlikNo = x.TC
INNER JOIN dbo.TedaviHizmetleri AS s ON s.HizmetAdi = x.Hizmet;

DROP TABLE #TedaviSeed;
DROP TABLE #RandevuSeed;

PRINT N'Örnek veri başarıyla yüklendi.';
PRINT N'  - 8 kategori, 5 tedarikçi, 19 hizmet';
PRINT N'  - 10 çekirdek hasta, 18 tedavi kaydı, 14 randevu';
END
GO


INSERT INTO dbo.Hastalar
    (TCKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Eposta, Adres, Sehir, KanGrubu, AlerjiNotu)
SELECT
    v.TCKimlikNo, v.Ad, v.Soyad, v.DogumTarihi, v.Cinsiyet, v.Telefon,
    v.Eposta, v.Adres, v.Sehir, v.KanGrubu, v.AlerjiNotu
FROM (VALUES
    ('10000000011', N'Fatma',   N'Şimşek',    '1990-01-15', 'K', '05321000011', N'fatma.simsek@example.com',      N'Cumhuriyet Cad. No:8',  N'Eskişehir',  'A+',  NULL),
    ('10000000012', N'Hakan',   N'Doğan',     '1983-07-22', 'E', '05321000012', N'hakan.dogan@example.com',       N'Kızılay Mah. No:19',    N'Ankara',     '0+',  NULL),
    ('10000000013', N'Merve',   N'Yalçın',    '1997-03-09', 'K', '05321000013', N'merve.yalcin@example.com',      N'Bornova No:11',         N'İzmir',      'B+',  N'Lidokain alerjisi'),
    ('10000000014', N'Serkan',  N'Polat',     '1976-12-01', 'E', '05321000014', N'serkan.polat@example.com',      N'Nilüfer No:27',         N'Bursa',      'A-',  NULL),
    ('10000000015', N'Gizem',   N'Kılıç',     '2000-05-18', 'K', '05321000015', N'gizem.kilic@example.com',       N'Konyaaltı No:6',        N'Antalya',    'AB+', NULL),
    ('10000000016', N'Tolga',   N'Aslan',     '1989-09-27', 'E', '05321000016', N'tolga.aslan@example.com',       N'Meram No:31',           N'Konya',      'B-',  NULL),
    ('10000000017', N'Büşra',   N'Taş',       '1994-02-11', 'K', '05321000017', N'busra.tas@example.com',         N'Çukurova No:15',        N'Adana',      '0-',  NULL),
    ('10000000018', N'Onur',    N'Karaca',    '1971-06-30', 'E', '05321000018', N'onur.karaca@example.com',       N'Tepebaşı No:4',         N'Eskişehir',  'A+',  NULL),
    ('10000000019', N'Seda',    N'Güneş',     '1998-11-08', 'K', '05321000019', N'seda.gunes@example.com',        N'Melikgazi No:23',       N'Kayseri',    'B+',  NULL),
    ('10000000020', N'Kaan',    N'Erdoğan',   '1986-04-03', 'E', '05321000020', N'kaan.erdogan@example.com',      N'İlkadım No:12',         N'Samsun',     'AB-', NULL),
    ('10000000021', N'Ayşe',    N'Yıldırım',  '1993-08-22', 'K', '05321000021', N'ayse.yildirim@example.com',     N'Ortahisar No:9',        N'Trabzon',    'A+',  NULL),
    ('10000000022', N'Baran',   N'Tekin',     '1991-10-14', 'E', '05321000022', N'baran.tekin@example.com',       N'Şahinbey No:17',        N'Gaziantep',  '0+',  NULL),
    ('10000000023', N'İrem',    N'Bulut',     '2002-01-05', 'K', '05321000023', N'irem.bulut@example.com',        N'Yenişehir No:20',       N'Diyarbakır', 'A-',  NULL),
    ('10000000024', N'Volkan',  N'Ateş',      '1978-08-19', 'E', '05321000024', N'volkan.ates@example.com',       N'Yenişehir No:8',        N'Mersin',     'B+',  NULL),
    ('10000000025', N'Ceyda',   N'Kurt',      '1996-06-12', 'K', '05321000025', N'ceyda.kurt@example.com',        N'Pamukkale No:13',       N'Denizli',    'AB+', NULL),
    ('10000000026', N'Burak',   N'Özdemir',   '1987-02-14', 'E', '05321000026', N'burak.ozdemir@example.com',     N'Işıklar Cad. No:5',     N'Bursa',      '0+',  NULL),
    ('10000000027', N'Derya',   N'Çetin',     '1991-09-02', 'K', '05321000027', N'derya.cetin@example.com',       N'Bağcılar No:28',        N'İstanbul',   'A+',  NULL),
    ('10000000028', N'Kerem',   N'Uzun',      '1980-05-27', 'E', '05321000028', N'kerem.uzun@example.com',        N'Konak No:16',           N'İzmir',      'B+',  NULL),
    ('10000000029', N'Selma',   N'Ergin',     '1995-12-19', 'K', '05321000029', N'selma.ergin@example.com',       N'Çankaya No:41',         N'Ankara',     'AB+', NULL),
    ('10000000030', N'Hüseyin', N'Aydemir',   '1973-07-06', 'E', '05321000030', N'huseyin.aydemir@example.com',   N'Odunpazarı No:3',       N'Eskişehir',  '0-',  NULL),
    ('10000000031', N'Pınar',   N'Çakır',     '1999-04-23', 'K', '05321000031', N'pinar.cakir@example.com',       N'Muratpaşa No:19',       N'Antalya',    'A-',  NULL),
    ('10000000032', N'Yusuf',   N'Sarı',      '1984-10-30', 'E', '05321000032', N'yusuf.sari@example.com',        N'Selçuklu No:24',        N'Konya',      'B-',  NULL),
    ('10000000033', N'Melike',  N'Bozkurt',   '1992-06-08', 'K', '05321000033', N'melike.bozkurt@example.com',    N'Kocasinan No:12',       N'Kayseri',    '0+',  NULL),
    ('10000000034', N'Oğuz',    N'Kocaman',   '1977-01-17', 'E', '05321000034', N'oguz.kocaman@example.com',      N'Atakum No:7',           N'Samsun',     'A+',  NULL),
    ('10000000035', N'Esra',    N'Özkan',     '2003-03-11', 'K', '05321000035', N'esra.ozkan@example.com',        N'Şehitkamil No:30',      N'Gaziantep',  'AB-', NULL),
    ('10000000036', N'Gökhan',  N'Güngör',    '1988-08-25', 'E', '05321000036', N'gokhan.gungor@example.com',     N'Kayapınar No:14',       N'Diyarbakır', 'B+',  NULL),
    ('10000000037', N'Damla',   N'Yavuz',     '1996-11-04', 'K', '05321000037', N'damla.yavuz@example.com',       N'Akdeniz No:9',          N'Mersin',     '0+',  NULL),
    ('10000000038', N'Cem',     N'Duman',     '1990-09-13', 'E', '05321000038', N'cem.duman@example.com',         N'Merkezefendi No:22',    N'Denizli',    'A+',  NULL),
    ('10000000039', N'Nur',     N'Şen',       '1994-07-21', 'K', '05321000039', N'nur.sen@example.com',           N'Tepebaşı No:18',        N'Eskişehir',  'A-',  NULL),
    ('10000000040', N'Emirhan', N'Acar',      '1982-12-09', 'E', '05321000040', N'emirhan.acar@example.com',      N'Kızılay No:26',         N'Ankara',     'B+',  NULL),
    ('10000000041', N'Tuğçe',   N'Türk',      '1998-05-16', 'K', '05321000041', N'tugce.turk@example.com',        N'Alsancak No:11',        N'İzmir',      '0-',  NULL),
    ('10000000042', N'Serdar',  N'Balcı',     '1975-04-28', 'E', '05321000042', N'serdar.balci@example.com',      N'Lara No:31',            N'Antalya',    'AB+', NULL),
    ('10000000043', N'Hande',   N'Korkmaz',   '1993-01-31', 'K', '05321000043', N'hande.korkmaz@example.com',     N'Nilüfer No:6',          N'Bursa',      'A+',  NULL),
    ('10000000044', N'Arda',    N'Erdem',     '2001-08-07', 'E', '05321000044', N'arda.erdem@example.com',        N'Bornova No:15',         N'İzmir',      'B+',  NULL),
    ('10000000045', N'Yasemin', N'Yüksel',    '1986-03-20', 'K', '05321000045', N'yasemin.yuksel@example.com',    N'Üsküdar No:20',         N'İstanbul',   '0+',  NULL),
    ('10000000046', N'Barış',   N'Kaplan',    '1979-10-12', 'E', '05321000046', N'baris.kaplan@example.com',      N'Konyaaltı No:4',        N'Antalya',    'A-',  NULL),
    ('10000000047', N'Hilal',   N'Demirtaş',  '1997-02-02', 'K', '05321000047', N'hilal.demirtas@example.com',    N'Çankaya No:8',          N'Ankara',     'B-',  NULL),
    ('10000000048', N'İbrahim', N'Karabulut', '1970-06-14', 'E', '05321000048', N'ibrahim.karabulut@example.com', N'Melikgazi No:19',       N'Kayseri',    'AB+', NULL),
    ('10000000049', N'Zuhal',   N'Tunç',      '1989-11-26', 'K', '05321000049', N'zuhal.tunc@example.com',        N'İlkadım No:14',         N'Samsun',     '0+',  NULL),
    ('10000000050', N'Mustafa', N'Akgün',     '1966-09-05', 'E', '05321000050', N'mustafa.akgun@example.com',     N'Meram No:27',           N'Konya',      'A+',  NULL)
) AS v (TCKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Eposta, Adres, Sehir, KanGrubu, AlerjiNotu)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Hastalar AS h WHERE h.TCKimlikNo = v.TCKimlikNo);


UPDATE dbo.Hastalar
SET Ad = N'Ayşe', Soyad = N'Yıldırım', Eposta = N'ayse.yildirim@example.com'
WHERE TCKimlikNo = '10000000021'
  AND Soyad = N'Yılmaz';

PRINT N'50 seed hastası hazır (10 çekirdek + 40 ek).';
GO


   
CREATE TABLE #EkRandevuSeed
(
    TC       CHAR(11)      NOT NULL,
    Hizmet   NVARCHAR(100) NOT NULL,
    Doktor   NVARCHAR(80)  NOT NULL,
    GunNo    INT           NOT NULL,   
    Saat     INT           NOT NULL,
    Dakika   INT           NOT NULL,
    Durum    VARCHAR(20)   NOT NULL,
    Notlar   NVARCHAR(300) NULL
);

INSERT INTO #EkRandevuSeed (TC, Hizmet, Doktor, GunNo, Saat, Dakika, Durum, Notlar)
VALUES
    ('10000000011', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy',  1,  8, 30, 'Onaylandi', N'Rutin kontrol'),
    ('10000000012', N'Diş Çekimi',                 N'Dr. Burak Yılmaz', 1, 10,  0, 'Planlandi', N'Basit çekim'),
    ('10000000013', N'Kompozit Dolgu',             N'Dr. Ceren Demir',  1, 13, 30, 'Onaylandi', N'Ön diş dolgusu'),
    ('10000000014', N'İmplant',                    N'Dr. Onur Kaya',    2,  8, 30, 'Planlandi', N'İmplant planlaması'),
    ('10000000015', N'Diş Beyazlatma',             N'Dr. Selin Aksoy',  2, 13,  0, 'Onaylandi', N'Ofis tipi beyazlatma'),
    ('10000000016', N'Kanal Tedavisi (Tek Kanal)', N'Dr. Ceren Demir',  2, 15, 30, 'Planlandi', N'Kanal tedavisi 1. seans'),
    ('10000000017', N'Kanal Tedavisi (Tek Kanal)', N'Dr. Burak Yılmaz', 3,  9,  0, 'Onaylandi', N'Kanal tedavisi 1. seans'),
    ('10000000018', N'Zirkonyum Kaplama',          N'Dr. Onur Kaya',    3, 13,  0, 'Planlandi', N'Ön diş kaplama'),
    ('10000000019', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy',  4,  9, 30, 'Onaylandi', N'Rutin kontrol'),
    ('10000000020', N'Gömülü Diş Çekimi',          N'Dr. Burak Yılmaz', 4, 15,  0, 'Planlandi', N'Cerrahi çekim'),
    ('10000000021', N'Şeffaf Plak',                N'Dr. Ceren Demir',  4, 16, 30, 'Onaylandi', N'Plak kontrolü'),
    ('10000000022', N'Tam Protez',                 N'Dr. Onur Kaya',    5, 10,  0, 'Planlandi', N'Protez ölçü'),
    ('10000000023', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy',  5, 13,  0, 'Onaylandi', N'Rutin kontrol'),
    ('10000000024', N'Kompozit Dolgu',             N'Dr. Selin Aksoy',  6,  8, 30, 'Onaylandi', N'Arka diş dolgusu'),
    ('10000000025', N'Flor Uygulaması',            N'Dr. Ceren Demir',  6, 11,  0, 'Planlandi', N'Koruyucu uygulama'),
    ('10000000026', N'Kanal Tedavisi (Tek Kanal)', N'Dr. Onur Kaya',    7, 10, 30, 'Onaylandi', N'Kanal tedavisi 1. seans'),
    ('10000000027', N'Amalgam Dolgu',              N'Dr. Burak Yılmaz', 7, 13, 30, 'Planlandi', N'Arka diş dolgusu'),
    ('10000000028', N'Fissür Örtücü',              N'Dr. Selin Aksoy',  7, 15, 30, 'Planlandi', N'Koruyucu uygulama'),
    ('10000000029', N'Diş Eti Tedavisi',           N'Dr. Selin Aksoy',  8, 11,  0, 'Planlandi', N'Diş eti bakımı'),
    ('10000000030', N'Diş Beyazlatma',             N'Dr. Ceren Demir',  8, 13,  0, 'Onaylandi', N'Ofis tipi beyazlatma'),
    ('10000000031', N'Gömülü Diş Çekimi',          N'Dr. Onur Kaya',    9,  8, 30, 'Onaylandi', N'Cerrahi çekim'),
    ('10000000032', N'Diş Eti Tedavisi',           N'Dr. Burak Yılmaz', 9, 14, 30, 'Planlandi', N'Periodontal bakım'),
    ('10000000033', N'Lamina',                     N'Dr. Selin Aksoy', 10, 10,  0, 'Planlandi', N'Ön diş lamina'),
    ('10000000034', N'Metal Braket',               N'Dr. Ceren Demir', 10, 15,  0, 'Onaylandi', N'Ortodonti başlangıç'),
    ('10000000035', N'Diş Çekimi',                 N'Dr. Onur Kaya',   11, 11, 30, 'Planlandi', N'Basit çekim'),
    ('10000000010', N'Diş Taşı Temizliği',         N'Dr. Selin Aksoy',  3, 13, 30, 'Onaylandi', N'Kontrol randevusu');

CREATE TABLE #EkRandevu
(
    TC           CHAR(11)      NOT NULL,
    Hizmet       NVARCHAR(100) NOT NULL,
    Doktor       NVARCHAR(80)  NOT NULL,
    RandevuTarihi DATETIME2(0) NOT NULL,
    Durum        VARCHAR(20)   NOT NULL,
    Notlar       NVARCHAR(300) NULL
);

;WITH Gunler AS
(
    SELECT DATEADD(DAY, n, CAST(SYSDATETIME() AS DATE)) AS Gun
    FROM (SELECT TOP (90) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
          FROM sys.all_objects) AS q
),
AcikGunler AS
(
    SELECT Gun, ROW_NUMBER() OVER (ORDER BY Gun) AS GunNo
    FROM Gunler
    WHERE DATEDIFF(DAY, 0, Gun) % 7 <> 6  
)
INSERT INTO #EkRandevu (TC, Hizmet, Doktor, RandevuTarihi, Durum, Notlar)
SELECT
    x.TC,
    x.Hizmet,
    x.Doktor,
    DATEADD(MINUTE, x.Saat * 60 + x.Dakika, CAST(g.Gun AS DATETIME2(0))),
    x.Durum,
    x.Notlar
FROM #EkRandevuSeed AS x
INNER JOIN AcikGunler AS g ON g.GunNo = x.GunNo;

IF COL_LENGTH(N'dbo.Randevular', N'DoktorID') IS NOT NULL
BEGIN
    
    EXEC sp_executesql N'
        INSERT INTO dbo.Randevular
            (HastaID, HizmetID, DoktorID, DoktorAdSoyad, RandevuTarihi, SureDk, Durum, Notlar)
        SELECT h.HastaID, s.HizmetID, d.DoktorID, d.AdSoyad, x.RandevuTarihi, 30, x.Durum, x.Notlar
        FROM #EkRandevu AS x
        INNER JOIN dbo.Hastalar AS h ON h.TCKimlikNo = x.TC
        INNER JOIN dbo.TedaviHizmetleri AS s ON s.HizmetAdi = x.Hizmet
        INNER JOIN dbo.Doktorlar AS d ON d.AdSoyad = x.Doktor
        WHERE NOT EXISTS
              (
                  SELECT 1 FROM dbo.Randevular AS r
                  WHERE r.HastaID = h.HastaID
                    AND r.SilindiMi = 0
                    AND r.Durum NOT IN (''Iptal'', ''Gelmedi'')
              )
          AND NOT EXISTS
              (
                  SELECT 1 FROM dbo.Randevular AS r
                  WHERE r.DoktorAdSoyad = x.Doktor
                    AND r.SilindiMi = 0
                    AND r.Durum NOT IN (''Iptal'', ''Gelmedi'')
                    AND r.RandevuTarihi < DATEADD(MINUTE, 30, x.RandevuTarihi)
                    AND x.RandevuTarihi < DATEADD(MINUTE, r.SureDk, r.RandevuTarihi)
              );';
END
ELSE
BEGIN
    
    INSERT INTO dbo.Randevular
        (HastaID, HizmetID, DoktorAdSoyad, RandevuTarihi, SureDk, Durum, Notlar)
    SELECT h.HastaID, s.HizmetID, x.Doktor, x.RandevuTarihi, 30, x.Durum, x.Notlar
    FROM #EkRandevu AS x
    INNER JOIN dbo.Hastalar AS h ON h.TCKimlikNo = x.TC
    INNER JOIN dbo.TedaviHizmetleri AS s ON s.HizmetAdi = x.Hizmet
    WHERE NOT EXISTS
          (
              SELECT 1 FROM dbo.Randevular AS r
              WHERE r.HastaID = h.HastaID
                AND r.SilindiMi = 0
                AND r.Durum NOT IN ('Iptal', 'Gelmedi')
          )
      AND NOT EXISTS
          (
              SELECT 1 FROM dbo.Randevular AS r
              WHERE r.DoktorAdSoyad = x.Doktor
                AND r.SilindiMi = 0
                AND r.Durum NOT IN ('Iptal', 'Gelmedi')
                AND r.RandevuTarihi < DATEADD(MINUTE, 30, x.RandevuTarihi)
                AND x.RandevuTarihi < DATEADD(MINUTE, r.SureDk, r.RandevuTarihi)
          );
END

DROP TABLE #EkRandevu;
DROP TABLE #EkRandevuSeed;

PRINT N'Ek randevular kontrol edildi (50 hastanın 35''inde randevu olacak şekilde).';
GO
