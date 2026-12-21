USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO



IF OBJECT_ID(N'dbo.Kullanicilar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kullanicilar
    (
        KullaniciID      INT IDENTITY(1,1) NOT NULL,
        KullaniciAdi     NVARCHAR(50)      NOT NULL,
        SifreHash        VARBINARY(32)     NOT NULL,
        Rol              VARCHAR(20)       NOT NULL,
        AktifMi          BIT               NOT NULL CONSTRAINT DF_Kullanicilar_AktifMi DEFAULT (1),
        OlusturmaTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_Kullanicilar_Tarih DEFAULT SYSDATETIME(),

        CONSTRAINT PK_Kullanicilar
            PRIMARY KEY CLUSTERED (KullaniciID),
        CONSTRAINT UQ_Kullanicilar_KullaniciAdi
            UNIQUE (KullaniciAdi),
        CONSTRAINT CK_Kullanicilar_Rol
            CHECK (Rol IN ('Yonetici', 'Doktor', 'Resepsiyon'))
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanici_Giris
    @KullaniciAdi NVARCHAR(50),
    @Sifre        NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @KullaniciAdi IS NULL OR LTRIM(RTRIM(@KullaniciAdi)) = N''
           OR @Sifre IS NULL OR LEN(@Sifre) = 0
            THROW 50601, N'Kullanıcı adı ve şifre zorunludur.', 1;

        SELECT
            KullaniciID,
            KullaniciAdi,
            Rol
        FROM dbo.Kullanicilar
        WHERE KullaniciAdi = LTRIM(RTRIM(@KullaniciAdi))
          AND SifreHash = HASHBYTES('SHA2_256', @Sifre)
          AND AktifMi = 1;

        IF @@ROWCOUNT = 0
            THROW 50602, N'Kullanıcı adı veya şifre hatalı ya da hesap pasif.', 1;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanicilar_Insert
    @KullaniciAdi    NVARCHAR(50),
    @Sifre           NVARCHAR(100),
    @Rol             VARCHAR(20),
    @AktifMi         BIT = 1,
    @YeniKullaniciID INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SET @KullaniciAdi = LTRIM(RTRIM(@KullaniciAdi));
        SET @Rol = LTRIM(RTRIM(@Rol));

        IF @KullaniciAdi IS NULL OR @KullaniciAdi = N''
            THROW 50603, N'Kullanıcı adı zorunludur.', 1;

        IF @Sifre IS NULL OR LEN(@Sifre) < 4
            THROW 50604, N'Şifre en az 4 karakter olmalıdır.', 1;

        IF @Rol NOT IN ('Yonetici', 'Doktor', 'Resepsiyon')
            THROW 50605, N'Geçersiz rol. Roller: Yonetici, Doktor, Resepsiyon.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = @KullaniciAdi)
            THROW 50606, N'Bu kullanıcı adı zaten kayıtlı.', 1;

        INSERT INTO dbo.Kullanicilar (KullaniciAdi, SifreHash, Rol, AktifMi)
        VALUES (@KullaniciAdi, HASHBYTES('SHA2_256', @Sifre), @Rol, @AktifMi);

        SET @YeniKullaniciID = CAST(SCOPE_IDENTITY() AS INT);

        SELECT @YeniKullaniciID AS KullaniciID, N'Kullanıcı eklendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanicilar_Select
    @KullaniciID  INT = NULL,
    @Arama        NVARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        KullaniciID,
        KullaniciAdi,
        Rol,
        AktifMi,
        OlusturmaTarihi
    FROM dbo.Kullanicilar
    WHERE (@KullaniciID IS NULL OR KullaniciID = @KullaniciID)
      AND (@Arama IS NULL
           OR KullaniciAdi LIKE N'%' + @Arama + N'%'
           OR Rol LIKE N'%' + @Arama + N'%')
    ORDER BY KullaniciAdi;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanicilar_Update
    @KullaniciID  INT,
    @KullaniciAdi NVARCHAR(50) = NULL,
    @Sifre        NVARCHAR(100) = NULL,
    @Rol          VARCHAR(20) = NULL,
    @AktifMi      BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciID = @KullaniciID)
            THROW 50607, N'Güncellenecek kullanıcı bulunamadı.', 1;

        IF @KullaniciAdi IS NOT NULL
        BEGIN
            SET @KullaniciAdi = LTRIM(RTRIM(@KullaniciAdi));

            IF @KullaniciAdi = N''
                THROW 50603, N'Kullanıcı adı zorunludur.', 1;

            IF EXISTS (SELECT 1 FROM dbo.Kullanicilar
                        WHERE KullaniciAdi = @KullaniciAdi AND KullaniciID <> @KullaniciID)
                THROW 50606, N'Bu kullanıcı adı zaten kayıtlı.', 1;
        END;

        IF @Sifre IS NOT NULL AND LEN(@Sifre) < 4
            THROW 50604, N'Şifre en az 4 karakter olmalıdır.', 1;

        IF @Rol IS NOT NULL AND @Rol NOT IN ('Yonetici', 'Doktor', 'Resepsiyon')
            THROW 50605, N'Geçersiz rol. Roller: Yonetici, Doktor, Resepsiyon.', 1;

        UPDATE dbo.Kullanicilar
        SET KullaniciAdi = COALESCE(@KullaniciAdi, KullaniciAdi),
            SifreHash    = CASE WHEN @Sifre IS NULL THEN SifreHash
                                ELSE HASHBYTES('SHA2_256', @Sifre) END,
            Rol          = COALESCE(@Rol, Rol),
            AktifMi      = COALESCE(@AktifMi, AktifMi)
        WHERE KullaniciID = @KullaniciID;

        SELECT @KullaniciID AS KullaniciID, N'Kullanıcı güncellendi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Kullanicilar_Delete
    @KullaniciID INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciID = @KullaniciID)
            THROW 50608, N'Silinecek kullanıcı bulunamadı.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Kullanicilar
                    WHERE KullaniciID = @KullaniciID AND Rol = 'Yonetici' AND AktifMi = 1)
           AND (SELECT COUNT(*) FROM dbo.Kullanicilar
                 WHERE Rol = 'Yonetici' AND AktifMi = 1) <= 1
            THROW 50609, N'Son aktif yönetici hesabı silinemez.', 1;

        DELETE FROM dbo.Kullanicilar WHERE KullaniciID = @KullaniciID;

        SELECT @KullaniciID AS KullaniciID, N'Kullanıcı silindi.' AS Mesaj;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END;
GO


IF EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'admin')
    UPDATE dbo.Kullanicilar
       SET SifreHash = HASHBYTES('SHA2_256', N'admin123'),
           Rol       = 'Yonetici',
           AktifMi   = 1
     WHERE KullaniciAdi = N'admin';
ELSE
    INSERT INTO dbo.Kullanicilar (KullaniciAdi, SifreHash, Rol)
    VALUES (N'admin', HASHBYTES('SHA2_256', N'admin123'), 'Yonetici');


DELETE FROM dbo.Kullanicilar WHERE KullaniciAdi IN (N'doktor', N'resepsiyon');

PRINT N'Kullanicilar tablosu hazır. Tek hesap: admin / admin123 (Yönetici).';
GO
