USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO



IF OBJECT_ID(N'dbo.Doktorlar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doktorlar
    (
        DoktorID  INT IDENTITY(1,1) NOT NULL,
        AdSoyad   NVARCHAR(80)      NOT NULL,
        AktifMi   BIT               NOT NULL CONSTRAINT DF_Doktorlar_AktifMi DEFAULT (1),

        CONSTRAINT PK_Doktorlar
            PRIMARY KEY CLUSTERED (DoktorID),
        CONSTRAINT UQ_Doktorlar_AdSoyad
            UNIQUE (AdSoyad)
    );
END;
GO


IF COL_LENGTH(N'dbo.TedaviKayitlari', N'DoktorID') IS NULL
    ALTER TABLE dbo.TedaviKayitlari ADD DoktorID INT NULL;

IF COL_LENGTH(N'dbo.Randevular', N'DoktorID') IS NULL
    ALTER TABLE dbo.Randevular ADD DoktorID INT NULL;
GO


INSERT INTO dbo.Doktorlar (AdSoyad)
SELECT DISTINCT LTRIM(RTRIM(d.AdSoyad))
FROM (
    SELECT DoktorAdSoyad AS AdSoyad FROM dbo.TedaviKayitlari
    UNION
    SELECT DoktorAdSoyad FROM dbo.Randevular
) AS d
WHERE d.AdSoyad IS NOT NULL
  AND LTRIM(RTRIM(d.AdSoyad)) <> N''
  AND NOT EXISTS (
        SELECT 1 FROM dbo.Doktorlar AS x
         WHERE x.AdSoyad = LTRIM(RTRIM(d.AdSoyad))
  );
GO


UPDATE tk
SET tk.DoktorID = d.DoktorID
FROM dbo.TedaviKayitlari AS tk
INNER JOIN dbo.Doktorlar AS d
    ON d.AdSoyad = LTRIM(RTRIM(tk.DoktorAdSoyad))
WHERE tk.DoktorID IS NULL;

UPDATE r
SET r.DoktorID = d.DoktorID
FROM dbo.Randevular AS r
INNER JOIN dbo.Doktorlar AS d
    ON d.AdSoyad = LTRIM(RTRIM(r.DoktorAdSoyad))
WHERE r.DoktorID IS NULL;
GO


IF EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE DoktorID IS NULL)
   OR EXISTS (SELECT 1 FROM dbo.Randevular WHERE DoktorID IS NULL)
    THROW 50701, N'DoktorID eşleştirmesi tamamlanamadı; NULL DoktorID kaldı.', 1;
GO


IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.TedaviKayitlari')
      AND name = N'DoktorID'
      AND is_nullable = 1
)
    ALTER TABLE dbo.TedaviKayitlari ALTER COLUMN DoktorID INT NOT NULL;

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.Randevular')
      AND name = N'DoktorID'
      AND is_nullable = 1
)
    ALTER TABLE dbo.Randevular ALTER COLUMN DoktorID INT NOT NULL;
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_TedaviKayitlari_Doktor')
    ALTER TABLE dbo.TedaviKayitlari
        ADD CONSTRAINT FK_TedaviKayitlari_Doktor
            FOREIGN KEY (DoktorID) REFERENCES dbo.Doktorlar (DoktorID);

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Randevular_Doktor')
    ALTER TABLE dbo.Randevular
        ADD CONSTRAINT FK_Randevular_Doktor
            FOREIGN KEY (DoktorID) REFERENCES dbo.Doktorlar (DoktorID);
GO


CREATE OR ALTER PROCEDURE dbo.sp_Doktorlar_Insert
    @AdSoyad       NVARCHAR(80),
    @AktifMi       BIT = 1,
    @YeniDoktorID  INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SET @AdSoyad = LTRIM(RTRIM(@AdSoyad));

        IF @AdSoyad IS NULL OR @AdSoyad = N''
            THROW 50711, N'Doktor adı zorunludur.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Doktorlar WHERE AdSoyad = @AdSoyad)
            THROW 50712, N'Bu doktor zaten kayıtlı.', 1;

        INSERT INTO dbo.Doktorlar (AdSoyad, AktifMi)
        VALUES (@AdSoyad, @AktifMi);

        SET @YeniDoktorID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniDoktorID AS DoktorID, N'Doktor eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Doktorlar_Select
    @DoktorID      INT = NULL,
    @Arama         NVARCHAR(80) = NULL,
    @TumDoktorlar  BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

   
    SELECT
        d.DoktorID,
        d.AdSoyad,
        d.AktifMi,
        (SELECT COUNT(*) FROM dbo.TedaviKayitlari AS tk WHERE tk.DoktorID = d.DoktorID) AS TedaviSayisi,
        (SELECT COUNT(*) FROM dbo.Randevular AS r WHERE r.DoktorID = d.DoktorID) AS RandevuSayisi
    FROM dbo.Doktorlar AS d
    WHERE (@DoktorID IS NULL OR d.DoktorID = @DoktorID)
      AND (@TumDoktorlar = 1 OR (d.AktifMi = 1 AND d.AdSoyad NOT LIKE N'Dr. Trigger Test%'))
      AND (@Arama IS NULL OR d.AdSoyad LIKE N'%' + @Arama + N'%')
    ORDER BY d.AdSoyad;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Doktorlar_Update
    @DoktorID INT,
    @AdSoyad  NVARCHAR(80) = NULL,
    @AktifMi  BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Doktorlar WHERE DoktorID = @DoktorID)
            THROW 50713, N'Güncellenecek doktor bulunamadı.', 1;

        IF @AdSoyad IS NOT NULL
        BEGIN
            SET @AdSoyad = LTRIM(RTRIM(@AdSoyad));

            IF @AdSoyad = N''
                THROW 50711, N'Doktor adı zorunludur.', 1;

            IF EXISTS (SELECT 1 FROM dbo.Doktorlar
                        WHERE AdSoyad = @AdSoyad AND DoktorID <> @DoktorID)
                THROW 50712, N'Bu doktor zaten kayıtlı.', 1;
        END;

        UPDATE dbo.Doktorlar
        SET AdSoyad = COALESCE(@AdSoyad, AdSoyad),
            AktifMi = COALESCE(@AktifMi, AktifMi)
        WHERE DoktorID = @DoktorID;

        
        IF @AdSoyad IS NOT NULL
        BEGIN
            UPDATE dbo.TedaviKayitlari
            SET DoktorAdSoyad = @AdSoyad
            WHERE DoktorID = @DoktorID AND DoktorAdSoyad <> @AdSoyad;

            UPDATE dbo.Randevular
            SET DoktorAdSoyad = @AdSoyad
            WHERE DoktorID = @DoktorID AND DoktorAdSoyad <> @AdSoyad;
        END;

        SELECT @DoktorID AS DoktorID, N'Doktor güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Doktorlar_Delete
    @DoktorID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Doktorlar WHERE DoktorID = @DoktorID)
            THROW 50713, N'Silinecek doktor bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE DoktorID = @DoktorID)
           OR EXISTS (SELECT 1 FROM dbo.Randevular WHERE DoktorID = @DoktorID)
            THROW 50714, N'Doktora bağlı tedavi veya randevu kaydı olduğu için silinemez. Doktoru pasife almayı deneyin.', 1;

        DELETE FROM dbo.Doktorlar WHERE DoktorID = @DoktorID;

        SELECT @DoktorID AS DoktorID, N'Doktor silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

PRINT N'Doktorlar tablosu ve DoktorID geçişi tamamlandı.';
GO
