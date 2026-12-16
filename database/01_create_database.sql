USE master;
GO

IF DB_ID(N'DisKlinigiDB') IS NULL
BEGIN
    PRINT N'DisKlinigiDB veritabanı oluşturuluyor...';
    CREATE DATABASE DisKlinigiDB;
END
ELSE
BEGIN
    PRINT N'DisKlinigiDB veritabanı zaten mevcut, oluşturma atlandı.';
END
GO

ALTER DATABASE DisKlinigiDB SET RECOVERY SIMPLE;
GO

USE DisKlinigiDB;
GO

PRINT N'DisKlinigiDB kullanıma hazır.';
GO
