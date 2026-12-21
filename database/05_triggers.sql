USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO



CREATE OR ALTER TRIGGER dbo.TR_Hastalar_AfterInsert
ON dbo.Hastalar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'Hastalar', 'INSERT', i.HastaID,
           CONCAT(N'Yeni hasta kaydı: ', i.Ad, N' ', i.Soyad,
                  N' | TC: ', i.TCKimlikNo,
                  N' | Telefon: ', ISNULL(i.Telefon, N'-'))
    FROM inserted AS i;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Hastalar_AfterUpdate
ON dbo.Hastalar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    
    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        JOIN deleted  AS d ON d.HastaID = i.HastaID
        WHERE i.AktifMi = 0
          AND d.AktifMi = 1
          AND EXISTS
              (
                  SELECT 1
                  FROM dbo.Randevular AS r
                  WHERE r.HastaID = i.HastaID
                    AND r.SilindiMi = 0
                    AND r.Durum IN ('Planlandi', 'Onaylandi')
                    AND r.RandevuTarihi >= SYSDATETIME()
              )
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50010, N'Gelecekte randevusu bulunan hasta pasife alınamaz. Önce randevuları iptal edin.', 1;
    END

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'Hastalar', 'UPDATE', i.HastaID,
           CONCAT(N'Hasta güncellendi: ', d.Ad, N' ', d.Soyad,
                  N' -> ', i.Ad, N' ', i.Soyad,
                  N' | Aktif: ', d.AktifMi, N' -> ', i.AktifMi,
                  N' | Telefon: ', ISNULL(d.Telefon, N'-'), N' -> ', ISNULL(i.Telefon, N'-'))
    FROM inserted AS i
    JOIN deleted  AS d ON d.HastaID = i.HastaID;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Hastalar_AfterDelete
ON dbo.Hastalar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'Hastalar', 'DELETE', d.HastaID,
           CONCAT(N'Hasta silindi: ', d.Ad, N' ', d.Soyad,
                  N' | TC: ', d.TCKimlikNo)
    FROM deleted AS d;
END;
GO



CREATE OR ALTER TRIGGER dbo.TR_TedaviKayitlari_AfterInsert
ON dbo.TedaviKayitlari
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE OdenenTutar > ToplamTutar)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50011, N'Ödenen tutar toplam tutardan büyük olamaz.', 1;
    END

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'TedaviKayitlari', 'INSERT', i.TedaviID,
           CONCAT(N'Yeni tedavi kaydı | HastaID: ', i.HastaID,
                  N' | HizmetID: ', i.HizmetID,
                  N' | Toplam: ', i.ToplamTutar,
                  N' | Ödenen: ', i.OdenenTutar,
                  N' | Durum: ', i.OdemeDurumu)
    FROM inserted AS i;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_TedaviKayitlari_AfterUpdate
ON dbo.TedaviKayitlari
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM inserted WHERE OdenenTutar > ToplamTutar)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50012, N'Ödenen tutar toplam tutardan büyük olamaz.', 1;
    END

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'TedaviKayitlari', 'UPDATE', i.TedaviID,
           CONCAT(N'Tedavi kaydı güncellendi | Toplam: ', d.ToplamTutar, N' -> ', i.ToplamTutar,
                  N' | Ödenen: ', d.OdenenTutar, N' -> ', i.OdenenTutar,
                  N' | Durum: ', d.OdemeDurumu, N' -> ', i.OdemeDurumu)
    FROM inserted AS i
    JOIN deleted  AS d ON d.TedaviID = i.TedaviID;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_TedaviKayitlari_AfterDelete
ON dbo.TedaviKayitlari
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'TedaviKayitlari', 'DELETE', d.TedaviID,
           CONCAT(N'Tedavi kaydı silindi | HastaID: ', d.HastaID,
                  N' | HizmetID: ', d.HizmetID,
                  N' | Toplam: ', d.ToplamTutar)
    FROM deleted AS d;
END;
GO



CREATE OR ALTER TRIGGER dbo.TR_Randevular_AfterInsert
ON dbo.Randevular
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

   
    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.Hastalar AS h ON h.HastaID = i.HastaID
        WHERE h.AktifMi = 0
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50020, N'Pasif durumdaki hastaya randevu oluşturulamaz.', 1;
    END

    
    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.Randevular AS r
          ON r.DoktorAdSoyad = i.DoktorAdSoyad
         AND r.RandevuID <> i.RandevuID
         AND r.SilindiMi = 0
         AND r.Durum NOT IN ('Iptal', 'Gelmedi')
        WHERE i.Durum NOT IN ('Iptal', 'Gelmedi')
          AND i.RandevuTarihi < DATEADD(MINUTE, r.SureDk, r.RandevuTarihi)
          AND r.RandevuTarihi < DATEADD(MINUTE, i.SureDk, i.RandevuTarihi)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50021, N'Doktorun bu saat aralığında başka bir randevusu bulunuyor. Lütfen farklı bir saat seçin.', 1;
    END

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'Randevular', 'INSERT', i.RandevuID,
           CONCAT(N'Yeni randevu | HastaID: ', i.HastaID,
                  N' | Doktor: ', i.DoktorAdSoyad,
                  N' | Tarih: ', FORMAT(i.RandevuTarihi, 'yyyy-MM-dd HH:mm'),
                  N' | Durum: ', i.Durum)
    FROM inserted AS i;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Randevular_AfterUpdate
ON dbo.Randevular
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    
    IF EXISTS
    (
        SELECT 1
        FROM inserted AS i
        JOIN dbo.Randevular AS r
          ON r.DoktorAdSoyad = i.DoktorAdSoyad
         AND r.RandevuID <> i.RandevuID
         AND r.SilindiMi = 0
         AND r.Durum NOT IN ('Iptal', 'Gelmedi')
        WHERE i.Durum NOT IN ('Iptal', 'Gelmedi')
          AND i.SilindiMi = 0
          AND i.RandevuTarihi < DATEADD(MINUTE, r.SureDk, r.RandevuTarihi)
          AND r.RandevuTarihi < DATEADD(MINUTE, i.SureDk, i.RandevuTarihi)
    )
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50022, N'Güncelleme sonrası doktorun randevuları çakışıyor. Lütfen farklı bir saat seçin.', 1;
    END

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'Randevular', 'UPDATE', i.RandevuID,
           CONCAT(N'Randevu güncellendi | Durum: ', d.Durum, N' -> ', i.Durum,
                  N' | Tarih: ', FORMAT(d.RandevuTarihi, 'yyyy-MM-dd HH:mm'),
                  N' -> ', FORMAT(i.RandevuTarihi, 'yyyy-MM-dd HH:mm'),
                  N' | Silindi: ', d.SilindiMi, N' -> ', i.SilindiMi)
    FROM inserted AS i
    JOIN deleted  AS d ON d.RandevuID = i.RandevuID
    WHERE i.Durum <> d.Durum
       OR i.RandevuTarihi <> d.RandevuTarihi
       OR i.DoktorAdSoyad <> d.DoktorAdSoyad
       OR i.SilindiMi <> d.SilindiMi;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Randevular_InsteadOfDelete
ON dbo.Randevular
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    
    UPDATE r
    SET SilindiMi        = 1,
        Durum            = 'Iptal',
        GuncellemeTarihi = SYSDATETIME()
    FROM dbo.Randevular AS r
    JOIN deleted AS d ON d.RandevuID = r.RandevuID
    WHERE r.SilindiMi = 0;

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'Randevular', 'DELETE', d.RandevuID,
           CONCAT(N'Randevu soft delete yapıldı | HastaID: ', d.HastaID,
                  N' | Doktor: ', d.DoktorAdSoyad,
                  N' | Tarih: ', FORMAT(d.RandevuTarihi, 'yyyy-MM-dd HH:mm'),
                  N' | Yeni durum: Iptal')
    FROM deleted AS d;
END;
GO



CREATE OR ALTER TRIGGER dbo.TR_TedaviHizmetleri_AfterUpdate
ON dbo.TedaviHizmetleri
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.DenetimKayitlari (TabloAdi, IslemTipi, KayitID, Aciklama)
    SELECT N'TedaviHizmetleri', 'UPDATE', i.HizmetID,
           CONCAT(N'Hizmet güncellendi: ', i.HizmetAdi,
                  N' | Fiyat: ', d.BirimFiyat, N' -> ', i.BirimFiyat,
                  N' | Süre: ', d.TahminiSureDk, N' -> ', i.TahminiSureDk,
                  N' | Aktif: ', d.AktifMi, N' -> ', i.AktifMi)
    FROM inserted AS i
    JOIN deleted  AS d ON d.HizmetID = i.HizmetID
    WHERE i.BirimFiyat <> d.BirimFiyat
       OR i.HizmetAdi <> d.HizmetAdi
       OR i.TahminiSureDk <> d.TahminiSureDk
       OR i.AktifMi <> d.AktifMi;
END;
GO

PRINT N'10 trigger başarıyla oluşturuldu (3 tablo CRUD + INSTEAD OF DELETE + fiyat denetimi).';
GO
