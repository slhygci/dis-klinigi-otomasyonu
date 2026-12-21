USE master;
GO

IF DB_ID('FutbolYonetimDB') IS NOT NULL
BEGIN
    ALTER DATABASE FutbolYonetimDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FutbolYonetimDB;
END
GO

CREATE DATABASE FutbolYonetimDB;
GO

USE FutbolYonetimDB;
GO

CREATE TABLE Ulkeler (
    UlkeId INT IDENTITY(1,1) PRIMARY KEY,
    UlkeAdi NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Ligler (
    LigId INT IDENTITY(1,1) PRIMARY KEY,
    LigAdi NVARCHAR(100) NOT NULL,
    UlkeId INT NOT NULL,
    CONSTRAINT FK_Ligler_Ulkeler FOREIGN KEY (UlkeId) REFERENCES Ulkeler(UlkeId) ON DELETE CASCADE
);

CREATE TABLE Kulupler (
    KulupId INT IDENTITY(1,1) PRIMARY KEY,
    KulupAdi NVARCHAR(120) NOT NULL,
    LigId INT NOT NULL,
    KurulusYili INT NULL,
    OyuncuSayisi INT NOT NULL DEFAULT 0,
    ToplamKadroDegeri DECIMAL(18,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_Kulupler_Ligler FOREIGN KEY (LigId) REFERENCES Ligler(LigId) ON DELETE CASCADE
);

CREATE TABLE Oyuncular (
    OyuncuId INT IDENTITY(1,1) PRIMARY KEY,
    AdSoyad NVARCHAR(120) NOT NULL,
    KulupId INT NOT NULL,
    Mevki NVARCHAR(50) NOT NULL,
    Yas INT NOT NULL,
    PiyasaDegeri DECIMAL(18,2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_Oyuncular_Kulupler FOREIGN KEY (KulupId) REFERENCES Kulupler(KulupId) ON DELETE CASCADE
);

CREATE TABLE IslemLog (
    LogId INT IDENTITY(1,1) PRIMARY KEY,
    TabloAdi NVARCHAR(50) NOT NULL,
    IslemTipi NVARCHAR(30) NOT NULL,
    Aciklama NVARCHAR(250) NOT NULL,
    IslemTarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE NONCLUSTERED INDEX IX_Oyuncular_AdSoyad ON Oyuncular(AdSoyad);
CREATE NONCLUSTERED INDEX IX_Oyuncular_KulupId ON Oyuncular(KulupId);
CREATE NONCLUSTERED INDEX IX_Kulupler_LigId ON Kulupler(LigId);
GO

CREATE TRIGGER trg_Oyuncular_KadroVeLog
ON Oyuncular
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH EtkilenenKulupler AS (
        SELECT KulupId FROM inserted
        UNION
        SELECT KulupId FROM deleted
    )
    UPDATE k
    SET 
        k.OyuncuSayisi = (SELECT COUNT(*) FROM Oyuncular o WHERE o.KulupId = k.KulupId),
        k.ToplamKadroDegeri = ISNULL((SELECT SUM(o.PiyasaDegeri) FROM Oyuncular o WHERE o.KulupId = k.KulupId), 0)
    FROM Kulupler k
    INNER JOIN EtkilenenKulupler ek ON k.KulupId = ek.KulupId;

    IF EXISTS (SELECT 1 FROM inserted) AND NOT EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO IslemLog (TabloAdi, IslemTipi, Aciklama)
        SELECT 'Oyuncular', 'EKLEME', AdSoyad + ' kadroya eklendi. Değer: ' + CAST(PiyasaDegeri AS NVARCHAR(30)) + ' M €'
        FROM inserted;
    END
    ELSE IF EXISTS (SELECT 1 FROM deleted) AND NOT EXISTS (SELECT 1 FROM inserted)
    BEGIN
        INSERT INTO IslemLog (TabloAdi, IslemTipi, Aciklama)
        SELECT 'Oyuncular', 'SİLME', AdSoyad + ' kadrodan silindi.'
        FROM deleted;
    END
    ELSE IF EXISTS (SELECT 1 FROM inserted) AND EXISTS (SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO IslemLog (TabloAdi, IslemTipi, Aciklama)
        SELECT 'Oyuncular', 'GÜNCELLEME', i.AdSoyad + ' güncellendi. Yeni Değer: ' + CAST(i.PiyasaDegeri AS NVARCHAR(30)) + ' M €'
        FROM inserted i;
    END
END
GO

CREATE VIEW vw_EnDegerliOyuncular AS
SELECT TOP 15
    o.OyuncuId,
    o.AdSoyad AS [Futbolcu],
    o.Mevki,
    o.Yas,
    o.PiyasaDegeri AS [PiyasaDeğeri (M €)],
    k.KulupAdi AS [Kulüp],
    l.LigAdi AS [Lig],
    u.UlkeAdi AS [Ülke]
FROM Oyuncular o
INNER JOIN Kulupler k ON o.KulupId = k.KulupId
INNER JOIN Ligler l ON k.LigId = l.LigId
INNER JOIN Ulkeler u ON l.UlkeId = u.UlkeId
ORDER BY o.PiyasaDegeri DESC;
GO

CREATE VIEW vw_KulupKadroOzet AS
SELECT 
    k.KulupId,
    k.KulupAdi AS [Kulüp],
    l.LigAdi AS [Lig],
    u.UlkeAdi AS [Ülke],
    k.OyuncuSayisi AS [Oyuncu Sayısı],
    k.ToplamKadroDegeri AS [Kadro Değeri (M €)]
FROM Kulupler k
INNER JOIN Ligler l ON k.LigId = l.LigId
INNER JOIN Ulkeler u ON l.UlkeId = u.UlkeId;
GO

CREATE VIEW vw_LigIstatistikleri AS
SELECT 
    l.LigId,
    l.LigAdi AS [Lig],
    u.UlkeAdi AS [Ülke],
    COUNT(DISTINCT k.KulupId) AS [Kulüp Sayısı],
    COUNT(o.OyuncuId) AS [Toplam Oyuncu],
    ISNULL(AVG(CAST(o.Yas AS DECIMAL(5,1))), 0) AS [Yaş Ortalaması],
    ISNULL(SUM(o.PiyasaDegeri), 0) AS [Toplam Lig Değeri (M €)]
FROM Ligler l
INNER JOIN Ulkeler u ON l.UlkeId = u.UlkeId
LEFT JOIN Kulupler k ON l.LigId = k.LigId
LEFT JOIN Oyuncular o ON k.KulupId = o.KulupId
GROUP BY l.LigId, l.LigAdi, u.UlkeAdi;
GO

CREATE VIEW vw_GencYetenekler AS
SELECT 
    o.OyuncuId,
    o.AdSoyad AS [Genç Yetenek],
    o.Yas AS [Yaş],
    o.Mevki,
    o.PiyasaDegeri AS [Piyasa Değeri (M €)],
    k.KulupAdi AS [Kulüp],
    l.LigAdi AS [Lig]
FROM Oyuncular o
INNER JOIN Kulupler k ON o.KulupId = k.KulupId
INNER JOIN Ligler l ON k.LigId = l.LigId
WHERE o.Yas <= 23;
GO


CREATE PROCEDURE sp_Ulke_Listele
AS
BEGIN
    SELECT UlkeId, UlkeAdi FROM Ulkeler ORDER BY UlkeAdi;
END
GO

CREATE PROCEDURE sp_Ulke_Ekle
    @UlkeAdi NVARCHAR(100)
AS
BEGIN
    INSERT INTO Ulkeler (UlkeAdi) VALUES (@UlkeAdi);
END
GO

CREATE PROCEDURE sp_Ulke_Guncelle
    @UlkeId INT,
    @UlkeAdi NVARCHAR(100)
AS
BEGIN
    UPDATE Ulkeler SET UlkeAdi = @UlkeAdi WHERE UlkeId = @UlkeId;
END
GO

CREATE PROCEDURE sp_Ulke_Sil
    @UlkeId INT
AS
BEGIN
    DELETE FROM Ulkeler WHERE UlkeId = @UlkeId;
END
GO

CREATE PROCEDURE sp_Lig_Listele
    @UlkeId INT = NULL
AS
BEGIN
    SELECT l.LigId, l.LigAdi, l.UlkeId, u.UlkeAdi
    FROM Ligler l
    INNER JOIN Ulkeler u ON l.UlkeId = u.UlkeId
    WHERE (@UlkeId IS NULL OR l.UlkeId = @UlkeId)
    ORDER BY u.UlkeAdi, l.LigAdi;
END
GO

CREATE PROCEDURE sp_Lig_Ekle
    @LigAdi NVARCHAR(100),
    @UlkeId INT
AS
BEGIN
    INSERT INTO Ligler (LigAdi, UlkeId) VALUES (@LigAdi, @UlkeId);
END
GO

CREATE PROCEDURE sp_Lig_Guncelle
    @LigId INT,
    @LigAdi NVARCHAR(100),
    @UlkeId INT
AS
BEGIN
    UPDATE Ligler SET LigAdi = @LigAdi, UlkeId = @UlkeId WHERE LigId = @LigId;
END
GO

CREATE PROCEDURE sp_Lig_Sil
    @LigId INT
AS
BEGIN
    DELETE FROM Ligler WHERE LigId = @LigId;
END
GO

CREATE PROCEDURE sp_Kulup_Listele
    @LigId INT = NULL
AS
BEGIN
    SELECT k.KulupId, k.KulupAdi, k.LigId, l.LigAdi, u.UlkeAdi, k.KurulusYili, k.OyuncuSayisi, k.ToplamKadroDegeri
    FROM Kulupler k
    INNER JOIN Ligler l ON k.LigId = l.LigId
    INNER JOIN Ulkeler u ON l.UlkeId = u.UlkeId
    WHERE (@LigId IS NULL OR k.LigId = @LigId)
    ORDER BY k.KulupAdi;
END
GO

CREATE PROCEDURE sp_Kulup_Ekle
    @KulupAdi NVARCHAR(120),
    @LigId INT,
    @KurulusYili INT
AS
BEGIN
    INSERT INTO Kulupler (KulupAdi, LigId, KurulusYili) VALUES (@KulupAdi, @LigId, @KurulusYili);
END
GO

CREATE PROCEDURE sp_Kulup_Guncelle
    @KulupId INT,
    @KulupAdi NVARCHAR(120),
    @LigId INT,
    @KurulusYili INT
AS
BEGIN
    UPDATE Kulupler SET KulupAdi = @KulupAdi, LigId = @LigId, KurulusYili = @KurulusYili WHERE KulupId = @KulupId;
END
GO

CREATE PROCEDURE sp_Kulup_Sil
    @KulupId INT
AS
BEGIN
    DELETE FROM Kulupler WHERE KulupId = @KulupId;
END
GO

CREATE PROCEDURE sp_Oyuncu_Listele
    @KulupId INT = NULL
AS
BEGIN
    SELECT o.OyuncuId, o.AdSoyad, o.KulupId, k.KulupAdi, l.LigAdi, u.UlkeAdi, o.Mevki, o.Yas, o.PiyasaDegeri
    FROM Oyuncular o
    INNER JOIN Kulupler k ON o.KulupId = k.KulupId
    INNER JOIN Ligler l ON k.LigId = l.LigId
    INNER JOIN Ulkeler u ON l.UlkeId = u.UlkeId
    WHERE (@KulupId IS NULL OR o.KulupId = @KulupId)
    ORDER BY o.PiyasaDegeri DESC;
END
GO

CREATE PROCEDURE sp_Oyuncu_Ekle
    @AdSoyad NVARCHAR(120),
    @KulupId INT,
    @Mevki NVARCHAR(50),
    @Yas INT,
    @PiyasaDegeri DECIMAL(18,2)
AS
BEGIN
    INSERT INTO Oyuncular (AdSoyad, KulupId, Mevki, Yas, PiyasaDegeri)
    VALUES (@AdSoyad, @KulupId, @Mevki, @Yas, @PiyasaDegeri);
END
GO

CREATE PROCEDURE sp_Oyuncu_Guncelle
    @OyuncuId INT,
    @AdSoyad NVARCHAR(120),
    @KulupId INT,
    @Mevki NVARCHAR(50),
    @Yas INT,
    @PiyasaDegeri DECIMAL(18,2)
AS
BEGIN
    UPDATE Oyuncular
    SET AdSoyad = @AdSoyad, KulupId = @KulupId, Mevki = @Mevki, Yas = @Yas, PiyasaDegeri = @PiyasaDegeri
    WHERE OyuncuId = @OyuncuId;
END
GO

CREATE PROCEDURE sp_Oyuncu_Sil
    @OyuncuId INT
AS
BEGIN
    DELETE FROM Oyuncular WHERE OyuncuId = @OyuncuId;
END
GO

CREATE PROCEDURE sp_Rapor_Getir
    @RaporTipi INT
AS
BEGIN
    IF @RaporTipi = 1
        SELECT * FROM vw_EnDegerliOyuncular;
    ELSE IF @RaporTipi = 2
        SELECT * FROM vw_KulupKadroOzet ORDER BY [Kadro Değeri (M €)] DESC;
    ELSE IF @RaporTipi = 3
        SELECT * FROM vw_LigIstatistikleri ORDER BY [Toplam Lig Değeri (M €)] DESC;
    ELSE IF @RaporTipi = 4
        SELECT * FROM vw_GencYetenekler ORDER BY [Piyasa Değeri (M €)] DESC;
    ELSE
        SELECT TOP 50 LogId, TabloAdi, IslemTipi, Aciklama, IslemTarihi FROM IslemLog ORDER BY LogId DESC;
END
GO

INSERT INTO Ulkeler (UlkeAdi) VALUES (N'Almanya'), (N'Fransa'), (N'İspanya'), (N'İtalya'), (N'Türkiye');

INSERT INTO Ligler (LigAdi, UlkeId) VALUES
(N'Bundesliga', 1),
(N'Ligue 1', 2),
(N'LaLiga', 3),
(N'Serie A', 4),
(N'Süper Lig', 5);

INSERT INTO Kulupler (KulupAdi, LigId, KurulusYili) VALUES
(N'FC Bayern München', 1, 1900),
(N'Bayer Leverkusen', 1, 1904),
(N'Borussia Dortmund', 1, 1909),
(N'RB Leipzig', 1, 2009),
(N'Paris Saint-Germain', 2, 1970),
(N'AS Monaco', 2, 1924),
(N'Olympique de Marseille', 2, 1899),
(N'Real Madrid', 3, 1902),
(N'Barcelona', 3, 1899),
(N'Atlético Madrid', 3, 1903),
(N'Inter', 4, 1908),
(N'AC Milan', 4, 1899),
(N'Juventus', 4, 1897),
(N'Napoli', 4, 1926),
(N'Galatasaray', 5, 1905),
(N'Fenerbahçe', 5, 1907),
(N'Beşiktaş', 5, 1903);

INSERT INTO Oyuncular (AdSoyad, KulupId, Mevki, Yas, PiyasaDegeri) VALUES
(N'Jamal Musiala', 1, N'On Numara', 22, 140.00),
(N'Harry Kane', 1, N'Santrafor', 32, 90.00),
(N'Florian Wirtz', 2, N'On Numara', 22, 140.00),
(N'Ousmane Dembélé', 5, N'Sağ Kanat', 28, 75.00),
(N'Kylian Mbappé', 8, N'Santrafor', 27, 180.00),
(N'Jude Bellingham', 8, N'Merkez Orta Saha', 22, 180.00),
(N'Vinícius Júnior', 8, N'Sol Kanat', 25, 200.00),
(N'Lamine Yamal', 9, N'Sağ Kanat', 18, 180.00),
(N'Pedri', 9, N'Merkez Orta Saha', 23, 100.00),
(N'Lautaro Martínez', 11, N'Santrafor', 28, 100.00),
(N'Kenan Yıldız', 13, N'Sol Kanat', 20, 45.00),
(N'Victor Osimhen', 15, N'Santrafor', 27, 75.00),
(N'Barış Alper Yılmaz', 15, N'Sağ Kanat', 25, 20.00),
(N'Ferdi Kadıoğlu', 16, N'Sol Bek', 26, 30.00),
(N'Semih Kılıçsoy', 17, N'Santrafor', 20, 15.00);
GO