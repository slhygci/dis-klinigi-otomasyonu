USE FutbolOtomasyonDB;
GO

SET NOCOUNT ON;
GO

PRINT N'[15] Testler başlıyor...';

EXEC dbo.sp_UlkeListele;
EXEC dbo.sp_LigListele;
EXEC dbo.sp_KulupListele;
EXEC dbo.sp_OyuncuListele;
EXEC dbo.sp_TransferListele;

DECLARE @TurID int = (SELECT UlkeID FROM dbo.Ulkeler WHERE UlkeKodu = 'TUR');
DECLARE @ArsenalID int = (SELECT KulupID FROM dbo.Kulupler WHERE KulupAdi = N'Arsenal');
DECLARE @IlkLigID int = (SELECT TOP 1 LigID FROM dbo.Ligler ORDER BY LigID);
DECLARE @HataMesaji nvarchar(4000);

BEGIN TRY
    EXEC dbo.sp_LigEkle
        @LigAdi = N'Test Seviye 1 Ligi',
        @UlkeID = @TurID,
        @Seviye = 1,
        @KurulusYili = 2000;
    PRINT N'HATA: Aynı seviyede lig engellenemedi.';
END TRY
BEGIN CATCH
    SET @HataMesaji = ERROR_MESSAGE();
    PRINT N'OK (51001 beklendi): ' + @HataMesaji;
END CATCH;

BEGIN TRY
    EXEC dbo.sp_OyuncuEkle
        @Ad = N'Test',
        @Soyad = N'Oyuncu',
        @DogumTarihi = '2000-01-01',
        @UyrukUlkeID = @TurID,
        @Mevki = 'Defans',
        @FormaNo = 7,
        @KulupID = @ArsenalID,
        @BoyCm = 180,
        @PiyasaDegeri = 1000000.00;
    PRINT N'HATA: Aynı forma no engellenemedi.';
END TRY
BEGIN CATCH
    SET @HataMesaji = ERROR_MESSAGE();
    PRINT N'OK (51010 beklendi): ' + @HataMesaji;
END CATCH;

BEGIN TRY
    IF NOT EXISTS (SELECT 1 FROM dbo.Kulupler WHERE KulupAdi = N'Geçici Test Kulübü')
    BEGIN
        EXEC dbo.sp_KulupEkle
            @KulupAdi = N'Geçici Test Kulübü',
            @LigID = @IlkLigID,
            @Kisaltma = 'GTK',
            @Sehir = N'Ankara',
            @KurulusYili = 1990;
    END

    DECLARE @GeciciKulupID int = (SELECT KulupID FROM dbo.Kulupler WHERE KulupAdi = N'Geçici Test Kulübü');

    IF NOT EXISTS (SELECT 1 FROM dbo.Oyuncular WHERE Ad = N'Geçici' AND Soyad = N'Sporcu')
    BEGIN
        EXEC dbo.sp_OyuncuEkle
            @Ad = N'Geçici',
            @Soyad = N'Sporcu',
            @DogumTarihi = '2002-05-05',
            @UyrukUlkeID = @TurID,
            @Mevki = 'Kaleci',
            @FormaNo = 1,
            @KulupID = @GeciciKulupID,
            @BoyCm = 188,
            @PiyasaDegeri = 500000.00;
    END

    EXEC dbo.sp_KulupSil @KulupID = @GeciciKulupID;

    SELECT KulupID, KulupAdi, IsDeleted
    FROM dbo.Kulupler
    WHERE KulupID = @GeciciKulupID;

    SELECT OyuncuID, Ad, Soyad, KulupID, FormaNo
    FROM dbo.Oyuncular
    WHERE Ad = N'Geçici' AND Soyad = N'Sporcu';

    DELETE FROM dbo.Oyuncular
    WHERE Ad = N'Geçici' AND Soyad = N'Sporcu';

    PRINT N'OK: INSTEAD OF DELETE yumuşak silme ve oyuncu serbest bırakma çalıştı.';
END TRY
BEGIN CATCH
    SET @HataMesaji = ERROR_MESSAGE();
    PRINT N'HATA (INSTEAD OF DELETE): ' + @HataMesaji;
END CATCH;

PRINT N'[15] Testler tamamlandı.';
GO