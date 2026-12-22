USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO



CREATE OR ALTER PROCEDURE dbo.sp_Hastalar_Insert
    @TCKimlikNo CHAR(11),
    @Ad         NVARCHAR(50),
    @Soyad      NVARCHAR(50),
    @DogumTarihi DATE = NULL,
    @Cinsiyet   CHAR(1) = NULL,
    @Telefon    VARCHAR(15) = NULL,
    @Eposta     NVARCHAR(100) = NULL,
    @Adres      NVARCHAR(250) = NULL,
    @Sehir      NVARCHAR(50) = NULL,
    @KanGrubu   VARCHAR(5) = NULL,
    @AlerjiNotu NVARCHAR(250) = NULL,
    @YeniHastaID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.Hastalar WHERE TCKimlikNo = @TCKimlikNo)
            THROW 50001, N'Bu TC Kimlik Numarası ile kayıtlı bir hasta zaten mevcut.', 1;

        INSERT INTO dbo.Hastalar
            (TCKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon,
             Eposta, Adres, Sehir, KanGrubu, AlerjiNotu)
        VALUES
            (@TCKimlikNo, @Ad, @Soyad, @DogumTarihi, @Cinsiyet, @Telefon,
             @Eposta, @Adres, @Sehir, @KanGrubu, @AlerjiNotu);

        SET @YeniHastaID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniHastaID AS HastaID, N'Hasta başarıyla eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Hastalar_Select
    @HastaID INT = NULL,
    @Arama   NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.HastaID,
        h.TCKimlikNo,
        h.Ad,
        h.Soyad,
        h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
        h.DogumTarihi,
        DATEDIFF(YEAR, h.DogumTarihi, CAST(SYSDATETIME() AS DATE)) AS Yas,
        h.Cinsiyet,
        h.Telefon,
        h.Eposta,
        h.Adres,
        h.Sehir,
        h.KanGrubu,
        h.AlerjiNotu,
        h.KayitTarihi,
        h.AktifMi,
        (SELECT COUNT(*) FROM dbo.Randevular r
          WHERE r.HastaID = h.HastaID AND r.SilindiMi = 0) AS RandevuSayisi,
        (SELECT COUNT(*) FROM dbo.TedaviKayitlari tk
          WHERE tk.HastaID = h.HastaID) AS TedaviSayisi
    FROM dbo.Hastalar h
    WHERE (@HastaID IS NULL OR h.HastaID = @HastaID)
      AND (@Arama IS NULL
           OR h.Ad LIKE N'%' + @Arama + N'%'
           OR h.Soyad LIKE N'%' + @Arama + N'%'
           OR h.TCKimlikNo LIKE N'%' + @Arama + N'%'
           OR ISNULL(h.Telefon, '') LIKE N'%' + @Arama + N'%')
    ORDER BY h.Soyad, h.Ad;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Hastalar_Update
    @HastaID     INT,
    @TCKimlikNo  CHAR(11) = NULL,
    @Ad          NVARCHAR(50) = NULL,
    @Soyad       NVARCHAR(50) = NULL,
    @DogumTarihi DATE = NULL,
    @Cinsiyet    CHAR(1) = NULL,
    @Telefon     VARCHAR(15) = NULL,
    @Eposta      NVARCHAR(100) = NULL,
    @Adres       NVARCHAR(250) = NULL,
    @Sehir       NVARCHAR(50) = NULL,
    @KanGrubu    VARCHAR(5) = NULL,
    @AlerjiNotu  NVARCHAR(250) = NULL,
    @AktifMi     BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @HastaID)
            THROW 50002, N'Güncellenecek hasta bulunamadı.', 1;

        IF @TCKimlikNo IS NOT NULL
           AND EXISTS (SELECT 1 FROM dbo.Hastalar
                        WHERE TCKimlikNo = @TCKimlikNo AND HastaID <> @HastaID)
            THROW 50003, N'Bu TC Kimlik Numarası başka bir hastaya ait.', 1;

        UPDATE dbo.Hastalar
        SET TCKimlikNo  = COALESCE(@TCKimlikNo, TCKimlikNo),
            Ad          = COALESCE(@Ad, Ad),
            Soyad       = COALESCE(@Soyad, Soyad),
            DogumTarihi = COALESCE(@DogumTarihi, DogumTarihi),
            Cinsiyet    = COALESCE(@Cinsiyet, Cinsiyet),
            Telefon     = COALESCE(@Telefon, Telefon),
            Eposta      = COALESCE(@Eposta, Eposta),
            Adres       = COALESCE(@Adres, Adres),
            Sehir       = COALESCE(@Sehir, Sehir),
            KanGrubu    = COALESCE(@KanGrubu, KanGrubu),
            AlerjiNotu  = COALESCE(@AlerjiNotu, AlerjiNotu),
            AktifMi     = COALESCE(@AktifMi, AktifMi)
        WHERE HastaID = @HastaID;

        SELECT @HastaID AS HastaID, N'Hasta başarıyla güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Hastalar_Delete
    @HastaID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @HastaID)
            THROW 50004, N'Silinecek hasta bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE HastaID = @HastaID)
           OR EXISTS (SELECT 1 FROM dbo.Randevular WHERE HastaID = @HastaID)
            THROW 50005, N'Hastaya ait tedavi veya randevu kaydı olduğu için silinemez. Önce bağlı kayıtları silin ya da hastayı pasife alın.', 1;

        DELETE FROM dbo.Hastalar WHERE HastaID = @HastaID;

        SELECT @HastaID AS HastaID, N'Hasta silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO



CREATE OR ALTER PROCEDURE dbo.sp_TedaviKategorileri_Insert
    @KategoriAdi NVARCHAR(80),
    @Aciklama    NVARCHAR(250) = NULL,
    @AktifMi     BIT = 1,
    @YeniKategoriID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.TedaviKategorileri WHERE KategoriAdi = @KategoriAdi)
            THROW 50101, N'Bu kategori adı zaten kullanılıyor.', 1;

        INSERT INTO dbo.TedaviKategorileri (KategoriAdi, Aciklama, AktifMi)
        VALUES (@KategoriAdi, @Aciklama, @AktifMi);

        SET @YeniKategoriID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniKategoriID AS KategoriID, N'Tedavi kategorisi başarıyla eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviKategorileri_Select
    @KategoriID INT = NULL,
    @Arama      NVARCHAR(80) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        k.KategoriID,
        k.KategoriAdi,
        k.Aciklama,
        k.AktifMi,
        k.OlusturmaTarihi,
        COUNT(DISTINCT h.HizmetID) AS HizmetSayisi,
        CAST(ISNULL(SUM(tk.ToplamTutar), 0) AS DECIMAL(14,2)) AS ToplamGelir
    FROM dbo.TedaviKategorileri k
    LEFT JOIN dbo.TedaviHizmetleri h ON h.KategoriID = k.KategoriID
    LEFT JOIN dbo.TedaviKayitlari tk ON tk.HizmetID = h.HizmetID
    WHERE (@KategoriID IS NULL OR k.KategoriID = @KategoriID)
      AND (@Arama IS NULL OR k.KategoriAdi LIKE N'%' + @Arama + N'%')
    GROUP BY k.KategoriID, k.KategoriAdi, k.Aciklama, k.AktifMi, k.OlusturmaTarihi
    ORDER BY k.KategoriAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviKategorileri_Update
    @KategoriID  INT,
    @KategoriAdi NVARCHAR(80) = NULL,
    @Aciklama    NVARCHAR(250) = NULL,
    @AktifMi     BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKategorileri WHERE KategoriID = @KategoriID)
            THROW 50102, N'Güncellenecek tedavi kategorisi bulunamadı.', 1;

        IF @KategoriAdi IS NOT NULL
           AND EXISTS (SELECT 1 FROM dbo.TedaviKategorileri
                        WHERE KategoriAdi = @KategoriAdi AND KategoriID <> @KategoriID)
            THROW 50103, N'Bu kategori adı başka bir kategoriye ait.', 1;

        UPDATE dbo.TedaviKategorileri
        SET KategoriAdi = COALESCE(@KategoriAdi, KategoriAdi),
            Aciklama    = COALESCE(@Aciklama, Aciklama),
            AktifMi     = COALESCE(@AktifMi, AktifMi)
        WHERE KategoriID = @KategoriID;

        SELECT @KategoriID AS KategoriID, N'Tedavi kategorisi başarıyla güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviKategorileri_Delete
    @KategoriID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKategorileri WHERE KategoriID = @KategoriID)
            THROW 50104, N'Silinecek tedavi kategorisi bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE KategoriID = @KategoriID)
            THROW 50105, N'Kategoriye bağlı tedavi hizmetleri olduğu için silinemez. Önce hizmetleri başka kategoriye taşıyın veya silin.', 1;

        DELETE FROM dbo.TedaviKategorileri WHERE KategoriID = @KategoriID;

        SELECT @KategoriID AS KategoriID, N'Tedavi kategorisi silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO



CREATE OR ALTER PROCEDURE dbo.sp_MalzemeTedarikcileri_Insert
    @FirmaAdi       NVARCHAR(120),
    @VergiNo        VARCHAR(10),
    @YetkiliKisi    NVARCHAR(80) = NULL,
    @Telefon        VARCHAR(15) = NULL,
    @Eposta         NVARCHAR(100) = NULL,
    @Adres          NVARCHAR(250) = NULL,
    @Sehir          NVARCHAR(50) = NULL,
    @VergiDairesi   NVARCHAR(50) = NULL,
    @SozlesmeTarihi DATE = NULL,
    @AktifMi        BIT = 1,
    @YeniTedarikciID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri WHERE FirmaAdi = @FirmaAdi)
            THROW 50201, N'Bu firma adı zaten kayıtlı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri WHERE VergiNo = @VergiNo)
            THROW 50202, N'Bu vergi numarası zaten kayıtlı.', 1;

        INSERT INTO dbo.MalzemeTedarikcileri
            (FirmaAdi, VergiNo, YetkiliKisi, Telefon, Eposta,
             Adres, Sehir, VergiDairesi, SozlesmeTarihi, AktifMi)
        VALUES
            (@FirmaAdi, @VergiNo, @YetkiliKisi, @Telefon, @Eposta,
             @Adres, @Sehir, @VergiDairesi, @SozlesmeTarihi, @AktifMi);

        SET @YeniTedarikciID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniTedarikciID AS TedarikciID, N'Malzeme tedarikçisi başarıyla eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MalzemeTedarikcileri_Select
    @TedarikciID INT = NULL,
    @Arama       NVARCHAR(120) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        t.TedarikciID,
        t.FirmaAdi,
        t.VergiNo,
        t.YetkiliKisi,
        t.Telefon,
        t.Eposta,
        t.Adres,
        t.Sehir,
        t.VergiDairesi,
        t.SozlesmeTarihi,
        t.AktifMi,
        t.OlusturmaTarihi,
        (SELECT COUNT(*) FROM dbo.TedaviHizmetleri h
          WHERE h.AnaTedarikciID = t.TedarikciID) AS HizmetSayisi,
        (SELECT CAST(ISNULL(SUM(tk.ToplamTutar), 0) AS DECIMAL(14,2))
           FROM dbo.TedaviHizmetleri h
           JOIN dbo.TedaviKayitlari tk ON tk.HizmetID = h.HizmetID
          WHERE h.AnaTedarikciID = t.TedarikciID) AS ToplamGelir
    FROM dbo.MalzemeTedarikcileri t
    WHERE (@TedarikciID IS NULL OR t.TedarikciID = @TedarikciID)
      AND (@Arama IS NULL
           OR t.FirmaAdi LIKE N'%' + @Arama + N'%'
           OR t.VergiNo LIKE N'%' + @Arama + N'%'
           OR ISNULL(t.Sehir, '') LIKE N'%' + @Arama + N'%')
    ORDER BY t.FirmaAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MalzemeTedarikcileri_Update
    @TedarikciID    INT,
    @FirmaAdi       NVARCHAR(120) = NULL,
    @VergiNo        VARCHAR(10) = NULL,
    @YetkiliKisi    NVARCHAR(80) = NULL,
    @Telefon        VARCHAR(15) = NULL,
    @Eposta         NVARCHAR(100) = NULL,
    @Adres          NVARCHAR(250) = NULL,
    @Sehir          NVARCHAR(50) = NULL,
    @VergiDairesi   NVARCHAR(50) = NULL,
    @SozlesmeTarihi DATE = NULL,
    @AktifMi        BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri WHERE TedarikciID = @TedarikciID)
            THROW 50203, N'Güncellenecek malzeme tedarikçisi bulunamadı.', 1;

        IF @FirmaAdi IS NOT NULL
           AND EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri
                        WHERE FirmaAdi = @FirmaAdi AND TedarikciID <> @TedarikciID)
            THROW 50204, N'Bu firma adı başka bir tedarikçiye ait.', 1;

        IF @VergiNo IS NOT NULL
           AND EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri
                        WHERE VergiNo = @VergiNo AND TedarikciID <> @TedarikciID)
            THROW 50205, N'Bu vergi numarası başka bir tedarikçiye ait.', 1;

        UPDATE dbo.MalzemeTedarikcileri
        SET FirmaAdi       = COALESCE(@FirmaAdi, FirmaAdi),
            VergiNo        = COALESCE(@VergiNo, VergiNo),
            YetkiliKisi    = COALESCE(@YetkiliKisi, YetkiliKisi),
            Telefon        = COALESCE(@Telefon, Telefon),
            Eposta         = COALESCE(@Eposta, Eposta),
            Adres          = COALESCE(@Adres, Adres),
            Sehir          = COALESCE(@Sehir, Sehir),
            VergiDairesi   = COALESCE(@VergiDairesi, VergiDairesi),
            SozlesmeTarihi = COALESCE(@SozlesmeTarihi, SozlesmeTarihi),
            AktifMi        = COALESCE(@AktifMi, AktifMi)
        WHERE TedarikciID = @TedarikciID;

        SELECT @TedarikciID AS TedarikciID, N'Malzeme tedarikçisi başarıyla güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MalzemeTedarikcileri_Delete
    @TedarikciID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri WHERE TedarikciID = @TedarikciID)
            THROW 50206, N'Silinecek malzeme tedarikçisi bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE AnaTedarikciID = @TedarikciID)
            THROW 50207, N'Tedarikçiye bağlı tedavi hizmetleri olduğu için silinemez. Önce hizmetlerin tedarikçisini değiştirin.', 1;

        DELETE FROM dbo.MalzemeTedarikcileri WHERE TedarikciID = @TedarikciID;

        SELECT @TedarikciID AS TedarikciID, N'Malzeme tedarikçisi silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO



CREATE OR ALTER PROCEDURE dbo.sp_TedaviHizmetleri_Insert
    @KategoriID     INT,
    @HizmetAdi      NVARCHAR(100),
    @BirimFiyat     DECIMAL(10,2),
    @TahminiSureDk  SMALLINT = 30,
    @AnaTedarikciID INT = NULL,
    @Aciklama       NVARCHAR(300) = NULL,
    @AktifMi        BIT = 1,
    @YeniHizmetID   INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKategorileri WHERE KategoriID = @KategoriID)
            THROW 50301, N'Geçerli bir tedavi kategorisi seçilmelidir.', 1;

        IF @AnaTedarikciID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri WHERE TedarikciID = @AnaTedarikciID)
            THROW 50302, N'Geçerli bir malzeme tedarikçisi seçilmelidir.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri
                    WHERE KategoriID = @KategoriID AND HizmetAdi = @HizmetAdi)
            THROW 50303, N'Bu kategoride aynı adlı bir hizmet zaten mevcut.', 1;

        INSERT INTO dbo.TedaviHizmetleri
            (KategoriID, AnaTedarikciID, HizmetAdi, Aciklama,
             BirimFiyat, TahminiSureDk, AktifMi)
        VALUES
            (@KategoriID, @AnaTedarikciID, @HizmetAdi, @Aciklama,
             @BirimFiyat, @TahminiSureDk, @AktifMi);

        SET @YeniHizmetID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniHizmetID AS HizmetID, N'Tedavi hizmeti başarıyla eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviHizmetleri_Select
    @HizmetID   INT = NULL,
    @KategoriID INT = NULL,
    @Arama      NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        h.HizmetID,
        h.KategoriID,
        k.KategoriAdi,
        h.HizmetAdi,
        h.Aciklama,
        h.BirimFiyat,
        h.TahminiSureDk,
        h.AnaTedarikciID,
        t.FirmaAdi AS AnaTedarikci,
        h.AktifMi,
        h.OlusturmaTarihi,
        (SELECT COUNT(*) FROM dbo.TedaviKayitlari tk
          WHERE tk.HizmetID = h.HizmetID) AS UygulanmaSayisi
    FROM dbo.TedaviHizmetleri h
    INNER JOIN dbo.TedaviKategorileri k ON k.KategoriID = h.KategoriID
    LEFT JOIN dbo.MalzemeTedarikcileri t ON t.TedarikciID = h.AnaTedarikciID
    WHERE (@HizmetID IS NULL OR h.HizmetID = @HizmetID)
      AND (@KategoriID IS NULL OR h.KategoriID = @KategoriID)
      AND (@Arama IS NULL
           OR h.HizmetAdi LIKE N'%' + @Arama + N'%'
           OR k.KategoriAdi LIKE N'%' + @Arama + N'%')
    ORDER BY k.KategoriAdi, h.HizmetAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviHizmetleri_Update
    @HizmetID       INT,
    @KategoriID     INT = NULL,
    @HizmetAdi      NVARCHAR(100) = NULL,
    @BirimFiyat     DECIMAL(10,2) = NULL,
    @TahminiSureDk  SMALLINT = NULL,
    @AnaTedarikciID INT = NULL,
    @Aciklama       NVARCHAR(300) = NULL,
    @AktifMi        BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID)
            THROW 50304, N'Güncellenecek tedavi hizmeti bulunamadı.', 1;

        IF @KategoriID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.TedaviKategorileri WHERE KategoriID = @KategoriID)
            THROW 50305, N'Geçerli bir tedavi kategorisi seçilmelidir.', 1;

        IF @AnaTedarikciID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.MalzemeTedarikcileri WHERE TedarikciID = @AnaTedarikciID)
            THROW 50306, N'Geçerli bir malzeme tedarikçisi seçilmelidir.', 1;

        IF @HizmetAdi IS NOT NULL
           AND EXISTS (SELECT 1
                         FROM dbo.TedaviHizmetleri
                        WHERE KategoriID = COALESCE(@KategoriID, KategoriID)
                          AND HizmetAdi = @HizmetAdi
                          AND HizmetID <> @HizmetID)
            THROW 50307, N'Bu kategoride aynı adlı başka bir hizmet mevcut.', 1;

        UPDATE dbo.TedaviHizmetleri
        SET KategoriID     = COALESCE(@KategoriID, KategoriID),
            AnaTedarikciID = COALESCE(@AnaTedarikciID, AnaTedarikciID),
            HizmetAdi      = COALESCE(@HizmetAdi, HizmetAdi),
            Aciklama       = COALESCE(@Aciklama, Aciklama),
            BirimFiyat     = COALESCE(@BirimFiyat, BirimFiyat),
            TahminiSureDk  = COALESCE(@TahminiSureDk, TahminiSureDk),
            AktifMi        = COALESCE(@AktifMi, AktifMi)
        WHERE HizmetID = @HizmetID;

        SELECT @HizmetID AS HizmetID, N'Tedavi hizmeti başarıyla güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviHizmetleri_Delete
    @HizmetID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID)
            THROW 50308, N'Silinecek tedavi hizmeti bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE HizmetID = @HizmetID)
           OR EXISTS (SELECT 1 FROM dbo.Randevular WHERE HizmetID = @HizmetID)
            THROW 50309, N'Hizmete bağlı tedavi veya randevu kaydı olduğu için silinemez. Hizmeti pasife almayı deneyin.', 1;

        DELETE FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID;

        SELECT @HizmetID AS HizmetID, N'Tedavi hizmeti silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO



CREATE OR ALTER PROCEDURE dbo.sp_TedaviKayitlari_Insert
    @HastaID       INT,
    @HizmetID      INT,
    @DoktorAdSoyad NVARCHAR(80) = NULL,
    @TedaviTarihi  DATETIME2(0) = NULL,
    @Adet          TINYINT = 1,
    @BirimFiyat    DECIMAL(10,2) = NULL,
    @IndirimOrani  DECIMAL(5,2) = 0,
    @OdenenTutar   DECIMAL(10,2) = 0,
    @OdemeDurumu   VARCHAR(20) = NULL,
    @Notlar        NVARCHAR(300) = NULL,
    @DoktorID      INT = NULL,
    @YeniTedaviID  INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @HastaID)
            THROW 50401, N'Geçerli bir hasta seçilmelidir.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID)
            THROW 50402, N'Geçerli bir tedavi hizmeti seçilmelidir.', 1;

       
        IF @DoktorID IS NULL AND NULLIF(LTRIM(RTRIM(@DoktorAdSoyad)), N'') IS NOT NULL
        BEGIN
            SET @DoktorAdSoyad = LTRIM(RTRIM(@DoktorAdSoyad));

            SELECT @DoktorID = DoktorID
              FROM dbo.Doktorlar
             WHERE AdSoyad = @DoktorAdSoyad;

            IF @DoktorID IS NULL
            BEGIN
                INSERT INTO dbo.Doktorlar (AdSoyad) VALUES (@DoktorAdSoyad);
                SET @DoktorID = CAST(SCOPE_IDENTITY() AS INT);
            END
        END

        IF @DoktorID IS NULL
            THROW 50403, N'Geçerli bir doktor seçilmelidir.', 1;

        SELECT @DoktorAdSoyad = AdSoyad
          FROM dbo.Doktorlar
         WHERE DoktorID = @DoktorID;

        IF @DoktorAdSoyad IS NULL
            THROW 50409, N'Seçilen doktor bulunamadı.', 1;

        IF @BirimFiyat IS NULL
            SELECT @BirimFiyat = BirimFiyat
              FROM dbo.TedaviHizmetleri
             WHERE HizmetID = @HizmetID;

        DECLARE @Toplam DECIMAL(10,2) =
            CAST(@Adet * @BirimFiyat * (1 - @IndirimOrani / 100.0) AS DECIMAL(10,2));

        IF @OdemeDurumu IS NULL
            SET @OdemeDurumu = CASE
                WHEN @OdenenTutar <= 0 THEN 'Bekliyor'
                WHEN @OdenenTutar < @Toplam THEN 'KismiOdendi'
                ELSE 'Odendi'
            END;

        INSERT INTO dbo.TedaviKayitlari
            (HastaID, HizmetID, DoktorID, DoktorAdSoyad, TedaviTarihi, Adet,
             BirimFiyat, IndirimOrani, OdenenTutar, OdemeDurumu, Notlar)
        VALUES
            (@HastaID, @HizmetID, @DoktorID, @DoktorAdSoyad, COALESCE(@TedaviTarihi, SYSDATETIME()), @Adet,
             @BirimFiyat, @IndirimOrani, @OdenenTutar, @OdemeDurumu, @Notlar);

        SET @YeniTedaviID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniTedaviID AS TedaviID, @Toplam AS ToplamTutar,
               N'Tedavi kaydı başarıyla eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviKayitlari_Select
    @TedaviID  INT = NULL,
    @HastaID   INT = NULL,
    @Baslangic DATE = NULL,
    @Bitis     DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        tk.TedaviID,
        tk.HastaID,
        h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
        tk.HizmetID,
        s.HizmetAdi,
        k.KategoriAdi,
        tk.DoktorID,
        tk.DoktorAdSoyad,
        tk.TedaviTarihi,
        tk.Adet,
        tk.BirimFiyat,
        tk.IndirimOrani,
        tk.ToplamTutar,
        tk.OdenenTutar,
        tk.ToplamTutar - tk.OdenenTutar AS KalanTutar,
        tk.OdemeDurumu,
        tk.Notlar,
        tk.OlusturmaTarihi
    FROM dbo.TedaviKayitlari tk
    INNER JOIN dbo.Hastalar h ON h.HastaID = tk.HastaID
    INNER JOIN dbo.TedaviHizmetleri s ON s.HizmetID = tk.HizmetID
    INNER JOIN dbo.TedaviKategorileri k ON k.KategoriID = s.KategoriID
    WHERE (@TedaviID IS NULL OR tk.TedaviID = @TedaviID)
      AND (@HastaID IS NULL OR tk.HastaID = @HastaID)
      AND (@Baslangic IS NULL OR tk.TedaviTarihi >= @Baslangic)
      AND (@Bitis IS NULL OR tk.TedaviTarihi < DATEADD(DAY, 1, @Bitis))
    ORDER BY tk.TedaviTarihi DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviKayitlari_Update
    @TedaviID      INT,
    @HastaID       INT = NULL,
    @HizmetID      INT = NULL,
    @DoktorAdSoyad NVARCHAR(80) = NULL,
    @TedaviTarihi  DATETIME2(0) = NULL,
    @Adet          TINYINT = NULL,
    @BirimFiyat    DECIMAL(10,2) = NULL,
    @IndirimOrani  DECIMAL(5,2) = NULL,
    @OdenenTutar   DECIMAL(10,2) = NULL,
    @OdemeDurumu   VARCHAR(20) = NULL,
    @Notlar        NVARCHAR(300) = NULL,
    @DoktorID      INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE TedaviID = @TedaviID)
            THROW 50404, N'Güncellenecek tedavi kaydı bulunamadı.', 1;

        IF @HastaID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @HastaID)
            THROW 50405, N'Geçerli bir hasta seçilmelidir.', 1;

        IF @HizmetID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID)
            THROW 50406, N'Geçerli bir tedavi hizmeti seçilmelidir.', 1;

        IF @DoktorID IS NOT NULL
        BEGIN
            SELECT @DoktorAdSoyad = AdSoyad
              FROM dbo.Doktorlar
             WHERE DoktorID = @DoktorID;

            IF @DoktorAdSoyad IS NULL
                THROW 50410, N'Seçilen doktor bulunamadı.', 1;
        END
        ELSE IF NULLIF(LTRIM(RTRIM(@DoktorAdSoyad)), N'') IS NOT NULL
        BEGIN
            SET @DoktorAdSoyad = LTRIM(RTRIM(@DoktorAdSoyad));

            SELECT @DoktorID = DoktorID
              FROM dbo.Doktorlar
             WHERE AdSoyad = @DoktorAdSoyad;

            IF @DoktorID IS NULL
            BEGIN
                INSERT INTO dbo.Doktorlar (AdSoyad) VALUES (@DoktorAdSoyad);
                SET @DoktorID = CAST(SCOPE_IDENTITY() AS INT);
            END
        END

        DECLARE @MevcutAdet TINYINT,
                @MevcutBirimFiyat DECIMAL(10,2),
                @MevcutIndirim DECIMAL(5,2),
                @MevcutOdenen DECIMAL(10,2),
                @MevcutDurum VARCHAR(20);

        SELECT @MevcutAdet = Adet,
               @MevcutBirimFiyat = BirimFiyat,
               @MevcutIndirim = IndirimOrani,
               @MevcutOdenen = OdenenTutar,
               @MevcutDurum = OdemeDurumu
          FROM dbo.TedaviKayitlari
         WHERE TedaviID = @TedaviID;

        IF @HizmetID IS NOT NULL AND @BirimFiyat IS NULL
            SELECT @BirimFiyat = BirimFiyat
              FROM dbo.TedaviHizmetleri
             WHERE HizmetID = @HizmetID;

        DECLARE @YeniAdet TINYINT = COALESCE(@Adet, @MevcutAdet);
        DECLARE @YeniBirimFiyat DECIMAL(10,2) = COALESCE(@BirimFiyat, @MevcutBirimFiyat);
        DECLARE @YeniIndirim DECIMAL(5,2) = COALESCE(@IndirimOrani, @MevcutIndirim);
        DECLARE @YeniOdenen DECIMAL(10,2) = COALESCE(@OdenenTutar, @MevcutOdenen);

        DECLARE @Toplam DECIMAL(10,2) =
            CAST(@YeniAdet * @YeniBirimFiyat * (1 - @YeniIndirim / 100.0) AS DECIMAL(10,2));

        IF @OdemeDurumu IS NULL
            SET @OdemeDurumu = CASE
                WHEN @MevcutDurum = 'Iptal' THEN 'Iptal'
                WHEN @YeniOdenen <= 0 THEN 'Bekliyor'
                WHEN @YeniOdenen < @Toplam THEN 'KismiOdendi'
                ELSE 'Odendi'
            END;

        UPDATE dbo.TedaviKayitlari
        SET HastaID       = COALESCE(@HastaID, HastaID),
            HizmetID      = COALESCE(@HizmetID, HizmetID),
            DoktorID      = COALESCE(@DoktorID, DoktorID),
            DoktorAdSoyad = COALESCE(@DoktorAdSoyad, DoktorAdSoyad),
            TedaviTarihi  = COALESCE(@TedaviTarihi, TedaviTarihi),
            Adet          = COALESCE(@Adet, Adet),
            BirimFiyat    = COALESCE(@BirimFiyat, BirimFiyat),
            IndirimOrani  = COALESCE(@IndirimOrani, IndirimOrani),
            OdenenTutar   = COALESCE(@OdenenTutar, OdenenTutar),
            OdemeDurumu   = @OdemeDurumu,
            Notlar        = COALESCE(@Notlar, Notlar)
        WHERE TedaviID = @TedaviID;

        SELECT @TedaviID AS TedaviID, @Toplam AS ToplamTutar,
               N'Tedavi kaydı başarıyla güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_TedaviKayitlari_Delete
    @TedaviID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE TedaviID = @TedaviID)
            THROW 50408, N'Silinecek tedavi kaydı bulunamadı.', 1;

        DELETE FROM dbo.TedaviKayitlari WHERE TedaviID = @TedaviID;

        SELECT @TedaviID AS TedaviID, N'Tedavi kaydı silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO



CREATE OR ALTER PROCEDURE dbo.sp_Randevular_Insert
    @HastaID       INT,
    @DoktorAdSoyad NVARCHAR(80) = NULL,
    @RandevuTarihi DATETIME2(0) = NULL,
    @HizmetID      INT = NULL,
    @SureDk        SMALLINT = 30,
    @Durum         VARCHAR(20) = 'Onaylandi',
    @Notlar        NVARCHAR(300) = NULL,
    @DoktorID      INT = NULL,
    @YeniRandevuID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @RandevuTarihi IS NULL
            THROW 50507, N'Randevu tarihi zorunludur.', 1;

        IF @SureDk IS NULL
            SET @SureDk = 30;

        IF @SureDk <= 0
            THROW 50514, N'Randevu süresi 0''dan büyük olmalıdır.', 1;

        
        DECLARE @GunDk  INT = DATEDIFF(DAY, 0, CAST(@RandevuTarihi AS DATE));
        DECLARE @Saniye INT = DATEPART(SECOND, @RandevuTarihi);
        DECLARE @Dk    INT = DATEDIFF(MINUTE, CAST('00:00' AS time(0)), CAST(@RandevuTarihi AS time(0)));

        IF @GunDk % 7 = 6
            THROW 50511, N'Pazar günleri klinik kapalıdır. Lütfen hafta içi bir gün seçin.', 1;

        IF @Saniye <> 0
           OR @Dk % 30 <> 0
           OR NOT ((@Dk BETWEEN 510 AND 690) OR (@Dk BETWEEN 780 AND 990))
            THROW 50512, N'Randevu saati 08:30-12:00 veya 13:00-17:00 aralığındaki 30 dakikalık dilimlerden biri olmalıdır.', 1;

        IF (@Dk < 720 AND @Dk + @SureDk > 720)
           OR @Dk + @SureDk > 1020
            THROW 50513, N'Seçilen randevu süresi bu saat dilimine sığmıyor (öğle arası 12:00-13:00, kapanış 17:00).', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @HastaID)
            THROW 50501, N'Geçerli bir hasta seçilmelidir.', 1;

        IF @HizmetID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID)
            THROW 50502, N'Geçerli bir tedavi hizmeti seçilmelidir.', 1;

        IF @DoktorID IS NULL AND NULLIF(LTRIM(RTRIM(@DoktorAdSoyad)), N'') IS NOT NULL
        BEGIN
            SET @DoktorAdSoyad = LTRIM(RTRIM(@DoktorAdSoyad));

            SELECT @DoktorID = DoktorID
              FROM dbo.Doktorlar
             WHERE AdSoyad = @DoktorAdSoyad;

            IF @DoktorID IS NULL
            BEGIN
                INSERT INTO dbo.Doktorlar (AdSoyad) VALUES (@DoktorAdSoyad);
                SET @DoktorID = CAST(SCOPE_IDENTITY() AS INT);
            END
        END

        IF @DoktorID IS NULL
            THROW 50508, N'Geçerli bir doktor seçilmelidir.', 1;

        SELECT @DoktorAdSoyad = AdSoyad
          FROM dbo.Doktorlar
         WHERE DoktorID = @DoktorID;

        IF @DoktorAdSoyad IS NULL
            THROW 50509, N'Seçilen doktor bulunamadı.', 1;

        INSERT INTO dbo.Randevular
            (HastaID, HizmetID, DoktorID, DoktorAdSoyad, RandevuTarihi, SureDk, Durum, Notlar)
        VALUES
            (@HastaID, @HizmetID, @DoktorID, @DoktorAdSoyad, @RandevuTarihi, @SureDk, @Durum, @Notlar);

        SET @YeniRandevuID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniRandevuID AS RandevuID, N'Randevu başarıyla oluşturuldu.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Randevular_Select
    @RandevuID     INT = NULL,
    @HastaID       INT = NULL,
    @DoktorAdSoyad NVARCHAR(80) = NULL,
    @Baslangic     DATE = NULL,
    @Bitis         DATE = NULL,
    @Durum         VARCHAR(20) = NULL,
    @SilindiMi     BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.RandevuID,
        r.HastaID,
        h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
        h.Telefon AS HastaTelefon,
        r.HizmetID,
        s.HizmetAdi,
        r.DoktorID,
        r.DoktorAdSoyad,
        r.RandevuTarihi,
        r.SureDk,
        DATEADD(MINUTE, r.SureDk, r.RandevuTarihi) AS RandevuBitisTarihi,
        r.Durum,
        r.Notlar,
        r.SilindiMi,
        r.OlusturmaTarihi,
        r.GuncellemeTarihi
    FROM dbo.Randevular r
    INNER JOIN dbo.Hastalar h ON h.HastaID = r.HastaID
    LEFT JOIN dbo.TedaviHizmetleri s ON s.HizmetID = r.HizmetID
    WHERE (@RandevuID IS NULL OR r.RandevuID = @RandevuID)
      AND (@HastaID IS NULL OR r.HastaID = @HastaID)
      AND (@DoktorAdSoyad IS NULL OR r.DoktorAdSoyad = @DoktorAdSoyad)
      AND (@Baslangic IS NULL OR r.RandevuTarihi >= @Baslangic)
      AND (@Bitis IS NULL OR r.RandevuTarihi < DATEADD(DAY, 1, @Bitis))
      AND (@Durum IS NULL OR r.Durum = @Durum)
      AND r.SilindiMi = @SilindiMi
    ORDER BY r.RandevuTarihi;
END;
GO


CREATE OR ALTER PROCEDURE dbo.sp_Randevular_UygunSaatler
    @Tarih     DATE,
    @DoktorID  INT = NULL,
    @SureDk    SMALLINT = 30,
    @RandevuID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF @Tarih IS NULL
        RETURN;

    
    IF DATEDIFF(DAY, 0, @Tarih) % 7 = 6
        RETURN;

    DECLARE @Gun       DATETIME2(0) = CAST(@Tarih AS DATETIME2(0));
    DECLARE @Sure      SMALLINT     = CASE WHEN @SureDk IS NULL OR @SureDk <= 0 THEN 30 ELSE @SureDk END;
    DECLARE @Ogle      DATETIME2(0) = DATEADD(HOUR, 12, @Gun);
    DECLARE @Kapanis    DATETIME2(0) = DATEADD(HOUR, 17, @Gun);

    ;WITH Saatler AS
    (
        SELECT 0 AS Sira, '08:30' AS Saat
        UNION ALL SELECT 1,  '09:00'
        UNION ALL SELECT 2,  '09:30'
        UNION ALL SELECT 3,  '10:00'
        UNION ALL SELECT 4,  '10:30'
        UNION ALL SELECT 5,  '11:00'
        UNION ALL SELECT 6,  '11:30'
        UNION ALL SELECT 7,  '13:00'
        UNION ALL SELECT 8,  '13:30'
        UNION ALL SELECT 9,  '14:00'
        UNION ALL SELECT 10, '14:30'
        UNION ALL SELECT 11, '15:00'
        UNION ALL SELECT 12, '15:30'
        UNION ALL SELECT 13, '16:00'
        UNION ALL SELECT 14, '16:30'
    ),
    Slotlar AS
    (
        SELECT
            s.Sira,
            s.Saat,
            DATEADD(MINUTE, DATEDIFF(MINUTE, CAST('00:00' AS time(0)), CAST(s.Saat AS time(0))), @Gun) AS Baslar,
            CASE WHEN CAST(s.Saat AS time(0)) < CAST('12:00' AS time(0)) THEN @Ogle ELSE @Kapanis END AS AralikBitis
        FROM Saatler AS s
    )
    SELECT
        x.Saat,
        CAST(CASE
                WHEN DATEADD(MINUTE, @Sure, x.Baslar) > x.AralikBitis THEN 1
                WHEN @DoktorID IS NOT NULL AND EXISTS
                     (
                         SELECT 1
                         FROM dbo.Randevular AS r
                         WHERE r.DoktorID = @DoktorID
                           AND r.RandevuID <> ISNULL(@RandevuID, 0)
                           AND r.SilindiMi = 0
                           AND r.Durum NOT IN ('Iptal', 'Gelmedi')
                           AND r.RandevuTarihi < DATEADD(MINUTE, @Sure, x.Baslar)
                           AND x.Baslar < DATEADD(MINUTE, r.SureDk, r.RandevuTarihi)
                     ) THEN 1
                ELSE 0
             END AS bit) AS Dolu
    FROM Slotlar AS x
    ORDER BY x.Sira;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Randevular_Update
    @RandevuID     INT,
    @HastaID       INT = NULL,
    @HizmetID      INT = NULL,
    @DoktorAdSoyad NVARCHAR(80) = NULL,
    @RandevuTarihi DATETIME2(0) = NULL,
    @SureDk        SMALLINT = NULL,
    @Durum         VARCHAR(20) = NULL,
    @Notlar        NVARCHAR(300) = NULL,
    @DoktorID      INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Randevular WHERE RandevuID = @RandevuID AND SilindiMi = 0)
            THROW 50503, N'Güncellenecek aktif randevu bulunamadı.', 1;

        IF @SureDk IS NOT NULL AND @SureDk <= 0
            THROW 50514, N'Randevu süresi 0''dan büyük olmalıdır.', 1;

        DECLARE @EfTarih DATETIME2(0), @EfSure SMALLINT;

        SELECT @EfTarih = COALESCE(@RandevuTarihi, RandevuTarihi),
               @EfSure  = COALESCE(@SureDk, SureDk)
        FROM dbo.Randevular
        WHERE RandevuID = @RandevuID;

        DECLARE @EfGunDk  INT = DATEDIFF(DAY, 0, CAST(@EfTarih AS DATE));
        DECLARE @EfSaniye INT = DATEPART(SECOND, @EfTarih);
        DECLARE @EfDk     INT = DATEDIFF(MINUTE, CAST('00:00' AS time(0)), CAST(@EfTarih AS time(0)));

        IF @EfGunDk % 7 = 6
            THROW 50511, N'Pazar günleri klinik kapalıdır. Lütfen hafta içi bir gün seçin.', 1;

        IF @EfSaniye <> 0
           OR @EfDk % 30 <> 0
           OR NOT ((@EfDk BETWEEN 510 AND 690) OR (@EfDk BETWEEN 780 AND 990))
            THROW 50512, N'Randevu saati 08:30-12:00 veya 13:00-17:00 aralığındaki 30 dakikalık dilimlerden biri olmalıdır.', 1;

        IF (@EfDk < 720 AND @EfDk + @EfSure > 720)
           OR @EfDk + @EfSure > 1020
            THROW 50513, N'Seçilen randevu süresi bu saat dilimine sığmıyor (öğle arası 12:00-13:00, kapanış 17:00).', 1;

        IF @HastaID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @HastaID)
            THROW 50504, N'Geçerli bir hasta seçilmelidir.', 1;

        IF @HizmetID IS NOT NULL
           AND NOT EXISTS (SELECT 1 FROM dbo.TedaviHizmetleri WHERE HizmetID = @HizmetID)
            THROW 50505, N'Geçerli bir tedavi hizmeti seçilmelidir.', 1;

        IF @DoktorID IS NOT NULL
        BEGIN
            SELECT @DoktorAdSoyad = AdSoyad
              FROM dbo.Doktorlar
             WHERE DoktorID = @DoktorID;

            IF @DoktorAdSoyad IS NULL
                THROW 50510, N'Seçilen doktor bulunamadı.', 1;
        END
        ELSE IF NULLIF(LTRIM(RTRIM(@DoktorAdSoyad)), N'') IS NOT NULL
        BEGIN
            SET @DoktorAdSoyad = LTRIM(RTRIM(@DoktorAdSoyad));

            SELECT @DoktorID = DoktorID
              FROM dbo.Doktorlar
             WHERE AdSoyad = @DoktorAdSoyad;

            IF @DoktorID IS NULL
            BEGIN
                INSERT INTO dbo.Doktorlar (AdSoyad) VALUES (@DoktorAdSoyad);
                SET @DoktorID = CAST(SCOPE_IDENTITY() AS INT);
            END
        END

        UPDATE dbo.Randevular
        SET HastaID         = COALESCE(@HastaID, HastaID),
            HizmetID        = COALESCE(@HizmetID, HizmetID),
            DoktorID        = COALESCE(@DoktorID, DoktorID),
            DoktorAdSoyad   = COALESCE(@DoktorAdSoyad, DoktorAdSoyad),
            RandevuTarihi   = COALESCE(@RandevuTarihi, RandevuTarihi),
            SureDk          = COALESCE(@SureDk, SureDk),
            Durum           = COALESCE(@Durum, Durum),
            Notlar          = COALESCE(@Notlar, Notlar),
            GuncellemeTarihi = SYSDATETIME()
        WHERE RandevuID = @RandevuID;

        SELECT @RandevuID AS RandevuID, N'Randevu başarıyla güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Randevular_Delete
    @RandevuID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Randevular WHERE RandevuID = @RandevuID AND SilindiMi = 0)
            THROW 50506, N'Silinecek aktif randevu bulunamadı.', 1;

        DELETE FROM dbo.Randevular WHERE RandevuID = @RandevuID;

        SELECT @RandevuID AS RandevuID,
               N'Randevu iptal edildi (soft delete: SilindiMi = 1).' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Randevular_TedaviKaydiOlustur
    @RandevuID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        DECLARE
            @HastaID INT,
            @HizmetID INT,
            @DoktorID INT,
            @TedaviTarihi DATETIME2(0),
            @Durum VARCHAR(20),
            @SilindiMi BIT,
            @Notlar NVARCHAR(300);

        SELECT
            @HastaID = HastaID,
            @HizmetID = HizmetID,
            @DoktorID = DoktorID,
            @TedaviTarihi = RandevuTarihi,
            @Durum = Durum,
            @SilindiMi = SilindiMi,
            @Notlar = Notlar
        FROM dbo.Randevular
        WHERE RandevuID = @RandevuID;

        IF @HastaID IS NULL
            THROW 50515, N'Tedavi kaydı oluşturulacak randevu bulunamadı.', 1;

        IF @SilindiMi = 1 OR @Durum <> 'Tamamlandi' OR @HizmetID IS NULL
        BEGIN
            SELECT CAST(NULL AS INT) AS TedaviID, 0 AS Olusturuldu,
                   N'Randevu tamamlanmadığı veya hizmet seçilmediği için tedavi kaydı oluşturulmadı.' AS Mesaj;
            RETURN;
        END

        IF EXISTS (
            SELECT 1
            FROM dbo.TedaviKayitlari
            WHERE HastaID = @HastaID
              AND HizmetID = @HizmetID
              AND DoktorID = @DoktorID
              AND TedaviTarihi = @TedaviTarihi
        )
        BEGIN
            SELECT CAST(NULL AS INT) AS TedaviID, 0 AS Olusturuldu,
                   N'Bu randevu için tedavi kaydı zaten mevcut.' AS Mesaj;
            RETURN;
        END

        DECLARE @BirimFiyat DECIMAL(10,2);

        SELECT @BirimFiyat = BirimFiyat
        FROM dbo.TedaviHizmetleri
        WHERE HizmetID = @HizmetID;

        IF @BirimFiyat IS NULL
            THROW 50516, N'Randevudaki tedavi hizmeti bulunamadı.', 1;

        DECLARE @DoktorAdSoyad NVARCHAR(80);

        SELECT @DoktorAdSoyad = AdSoyad
        FROM dbo.Doktorlar
        WHERE DoktorID = @DoktorID;

        IF @DoktorAdSoyad IS NULL
            THROW 50517, N'Randevudaki doktor bulunamadı.', 1;

        INSERT INTO dbo.TedaviKayitlari
            (HastaID, HizmetID, DoktorID, DoktorAdSoyad, TedaviTarihi, Adet, BirimFiyat, IndirimOrani, OdenenTutar, OdemeDurumu, Notlar)
        VALUES
            (@HastaID, @HizmetID, @DoktorID, @DoktorAdSoyad, @TedaviTarihi, 1, @BirimFiyat, 0, 0, 'Bekliyor', @Notlar);

        DECLARE @YeniTedaviID INT = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniTedaviID AS TedaviID, 1 AS Olusturuldu,
               N'Randevu tamamlandığı için tedavi kaydı otomatik oluşturuldu.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

PRINT N'26 stored procedure başarıyla oluşturuldu (24 CRUD + 2 yardımcı).';
GO


