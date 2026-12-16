USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO


DROP INDEX IF EXISTS IX_Hastalar_Soyad_Ad ON dbo.Hastalar;
GO
CREATE NONCLUSTERED INDEX IX_Hastalar_Soyad_Ad
    ON dbo.Hastalar (Soyad ASC, Ad ASC)
    INCLUDE (TCKimlikNo, Telefon, Eposta, Sehir, AktifMi)
    WITH (FILLFACTOR = 90);
GO


DROP INDEX IF EXISTS IX_Hastalar_Telefon ON dbo.Hastalar;
GO
CREATE NONCLUSTERED INDEX IX_Hastalar_Telefon
    ON dbo.Hastalar (Telefon ASC)
    WHERE Telefon IS NOT NULL
    WITH (FILLFACTOR = 90);
GO




DROP INDEX IF EXISTS IX_TedaviKayitlari_Hasta_Tarih ON dbo.TedaviKayitlari;
GO
CREATE NONCLUSTERED INDEX IX_TedaviKayitlari_Hasta_Tarih
    ON dbo.TedaviKayitlari (HastaID ASC, TedaviTarihi DESC)
    INCLUDE (HizmetID, Adet, ToplamTutar, OdenenTutar, OdemeDurumu)
    WITH (FILLFACTOR = 90);
GO


DROP INDEX IF EXISTS IX_TedaviKayitlari_Tarih ON dbo.TedaviKayitlari;
GO
CREATE NONCLUSTERED INDEX IX_TedaviKayitlari_Tarih
    ON dbo.TedaviKayitlari (TedaviTarihi ASC)
    INCLUDE (HastaID, HizmetID, ToplamTutar, OdenenTutar)
    WITH (FILLFACTOR = 90);
GO


DROP INDEX IF EXISTS IX_Randevular_RandevuTarihi ON dbo.Randevular;
GO
CREATE NONCLUSTERED INDEX IX_Randevular_RandevuTarihi
    ON dbo.Randevular (RandevuTarihi ASC)
    INCLUDE (HastaID, HizmetID, DoktorAdSoyad, Durum, SureDk)
    WHERE SilindiMi = 0
    WITH (FILLFACTOR = 90);
GO


DROP INDEX IF EXISTS IX_Randevular_Hasta_Durum ON dbo.Randevular;
GO
CREATE NONCLUSTERED INDEX IX_Randevular_Hasta_Durum
    ON dbo.Randevular (HastaID ASC, Durum ASC)
    INCLUDE (RandevuTarihi, DoktorAdSoyad, SilindiMi)
    WITH (FILLFACTOR = 90);
GO

PRINT N'6 non-clustered index başarıyla oluşturuldu (Hastalar, TedaviKayitlari, Randevular).';
GO
