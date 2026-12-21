USE FutbolOtomasyonDB;
GO

SET NOCOUNT ON;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Ulkeler WHERE UlkeKodu = 'TUR')
    EXEC dbo.sp_UlkeEkle @UlkeKodu = 'TUR', @UlkeAdi = N'Türkiye', @Konfederasyon = 'UEFA';

IF NOT EXISTS (SELECT 1 FROM dbo.Ulkeler WHERE UlkeKodu = 'ENG')
    EXEC dbo.sp_UlkeEkle @UlkeKodu = 'ENG', @UlkeAdi = N'İngiltere', @Konfederasyon = 'UEFA';

IF NOT EXISTS (SELECT 1 FROM dbo.Ulkeler WHERE UlkeKodu = 'ESP')
    EXEC dbo.sp_UlkeEkle @UlkeKodu = 'ESP', @UlkeAdi = N'İspanya', @Konfederasyon = 'UEFA';

DECLARE @TurID int = (SELECT UlkeID FROM dbo.Ulkeler WHERE UlkeKodu = 'TUR');
DECLARE @EngID int = (SELECT UlkeID FROM dbo.Ulkeler WHERE UlkeKodu = 'ENG');
DECLARE @EspID int = (SELECT UlkeID FROM dbo.Ulkeler WHERE UlkeKodu = 'ESP');

IF NOT EXISTS (SELECT 1 FROM dbo.Ligler WHERE UlkeID = @TurID AND LigAdi = N'Süper Lig')
    EXEC dbo.sp_LigEkle @LigAdi = N'Süper Lig', @UlkeID = @TurID, @Seviye = 1, @KurulusYili = 1959;

IF NOT EXISTS (SELECT 1 FROM dbo.Ligler WHERE UlkeID = @EngID AND LigAdi = N'Premier League')
    EXEC dbo.sp_LigEkle @LigAdi = N'Premier League', @UlkeID = @EngID, @Seviye = 1, @KurulusYili = 1992;

IF NOT EXISTS (SELECT 1 FROM dbo.Ligler WHERE UlkeID = @EspID AND LigAdi = N'La Liga')
    EXEC dbo.sp_LigEkle @LigAdi = N'La Liga', @UlkeID = @EspID, @Seviye = 1, @KurulusYili = 1929;

DECLARE @SuperLigID int = (SELECT LigID FROM dbo.Ligler WHERE UlkeID = @TurID AND LigAdi = N'Süper Lig');
DECLARE @PremierID  int = (SELECT LigID FROM dbo.Ligler WHERE UlkeID = @EngID AND LigAdi = N'Premier League');
DECLARE @LaLigaID   int = (SELECT LigID FROM dbo.Ligler WHERE UlkeID = @EspID AND LigAdi = N'La Liga');

IF NOT EXISTS (SELECT 1 FROM dbo.Kulupler WHERE KulupAdi = N'Galatasaray')
    EXEC dbo.sp_KulupEkle @KulupAdi = N'Galatasaray', @LigID = @SuperLigID, @Kisaltma = 'GS', @Sehir = N'İstanbul', @KurulusYili = 1905;

IF NOT EXISTS (SELECT 1 FROM dbo.Kulupler WHERE KulupAdi = N'Fenerbahçe')
    EXEC dbo.sp_KulupEkle @KulupAdi = N'Fenerbahçe', @LigID = @SuperLigID, @Kisaltma = 'FB', @Sehir = N'İstanbul', @KurulusYili = 1907;

IF NOT EXISTS (SELECT 1 FROM dbo.Kulupler WHERE KulupAdi = N'Arsenal')
    EXEC dbo.sp_KulupEkle @KulupAdi = N'Arsenal', @LigID = @PremierID, @Kisaltma = 'ARS', @Sehir = N'Londra', @KurulusYili = 1886;

IF NOT EXISTS (SELECT 1 FROM dbo.Kulupler WHERE KulupAdi = N'Real Madrid')
    EXEC dbo.sp_KulupEkle @KulupAdi = N'Real Madrid', @LigID = @LaLigaID, @Kisaltma = 'RMA', @Sehir = N'Madrid', @KurulusYili = 1902;

DECLARE @GsID      int = (SELECT KulupID FROM dbo.Kulupler WHERE KulupAdi = N'Galatasaray');
DECLARE @FbID      int = (SELECT KulupID FROM dbo.Kulupler WHERE KulupAdi = N'Fenerbahçe');
DECLARE @ArsenalID int = (SELECT KulupID FROM dbo.Kulupler WHERE KulupAdi = N'Arsenal');
DECLARE @RealID    int = (SELECT KulupID FROM dbo.Kulupler WHERE KulupAdi = N'Real Madrid');

IF NOT EXISTS (SELECT 1 FROM dbo.Oyuncular WHERE Ad = N'Arda' AND Soyad = N'Güler')
BEGIN
    EXEC dbo.sp_OyuncuEkle
        @Ad = N'Arda', @Soyad = N'Güler', @DogumTarihi = '2005-02-25',
        @UyrukUlkeID = @TurID, @Mevki = 'Orta Saha', @FormaNo = 15,
        @KulupID = @FbID, @BoyCm = 175, @PiyasaDegeri = 45000000.00;
END

IF NOT EXISTS (SELECT 1 FROM dbo.Oyuncular WHERE Ad = N'Kerem' AND Soyad = N'Aktürkoğlu')
BEGIN
    EXEC dbo.sp_OyuncuEkle
        @Ad = N'Kerem', @Soyad = N'Aktürkoğlu', @DogumTarihi = '1998-10-21',
        @UyrukUlkeID = @TurID, @Mevki = 'Forvet', @FormaNo = 7,
        @KulupID = @GsID, @BoyCm = 173, @PiyasaDegeri = 15000000.00;
END

IF NOT EXISTS (SELECT 1 FROM dbo.Oyuncular WHERE Ad = N'Bukayo' AND Soyad = N'Saka')
BEGIN
    EXEC dbo.sp_OyuncuEkle
        @Ad = N'Bukayo', @Soyad = N'Saka', @DogumTarihi = '2001-09-05',
        @UyrukUlkeID = @EngID, @Mevki = 'Forvet', @FormaNo = 7,
        @KulupID = @ArsenalID, @BoyCm = 178, @PiyasaDegeri = 140000000.00;
END

DECLARE @ArdaID int = (SELECT OyuncuID FROM dbo.Oyuncular WHERE Ad = N'Arda' AND Soyad = N'Güler');

IF @ArdaID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Transferler WHERE OyuncuID = @ArdaID AND HedefKulupID = @RealID)
BEGIN
    EXEC dbo.sp_TransferEkle
        @OyuncuID = @ArdaID,
        @KaynakKulupID = @FbID,
        @HedefKulupID = @RealID,
        @TransferTarihi = '2023-07-06',
        @Ucret = 20000000.00,
        @TransferTuru = N'Satın Alma';
END
GO

PRINT N'[14] Örnek veriler yüklendi.';
GO