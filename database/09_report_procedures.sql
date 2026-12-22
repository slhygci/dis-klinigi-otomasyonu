USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO



CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnPahaliHizmetler
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_EnPahaliTedaviHizmetleri;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokRandevuAlanHastalar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_EnCokRandevuAlanHastalar
    ORDER BY ToplamRandevu DESC, SonRandevuTarihi DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_EnCokTedaviAlanHastalar
AS
BEGIN
    SET NOCOUNT ON;

    WITH Kayitlar AS
    (
        SELECT
            tk.TedaviID,
            tk.HastaID,
            h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
            h.Telefon,
            tk.HizmetID,
            s.HizmetAdi,
            tk.DoktorAdSoyad,
            tk.TedaviTarihi,
            tk.Adet,
            tk.BirimFiyat,
            tk.ToplamTutar,
            tk.OdenenTutar,
            tk.ToplamTutar - tk.OdenenTutar AS KalanTutar,
            tk.OdemeDurumu,
            COUNT(*) OVER (PARTITION BY tk.HastaID) AS TedaviSayisi,
            CAST(SUM(tk.ToplamTutar) OVER (PARTITION BY tk.HastaID) AS DECIMAL(14,2)) AS HastaToplamHarcama
        FROM dbo.TedaviKayitlari AS tk
        INNER JOIN dbo.Hastalar AS h ON h.HastaID = tk.HastaID
        INNER JOIN dbo.TedaviHizmetleri AS s ON s.HizmetID = tk.HizmetID
    )
    SELECT
        TedaviID,
        HastaID,
        HastaAdSoyad,
        Telefon,
        TedaviSayisi,
        HizmetID,
        HizmetAdi,
        DoktorAdSoyad,
        TedaviTarihi,
        Adet,
        BirimFiyat,
        ToplamTutar,
        OdenenTutar,
        KalanTutar,
        OdemeDurumu
    FROM Kayitlar
    ORDER BY TedaviSayisi DESC, HastaToplamHarcama DESC, TedaviTarihi DESC, TedaviID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_KategoriBazliGelir
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_KategoriBazliGelir ORDER BY NetGelir DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_TedarikciDagilimi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_TedarikciBazliHizmetDagilimi ORDER BY TedaviGeliri DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_AylikGelirTrendi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_AylikGelirTrendi ORDER BY DonemBaslangic DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_RandevuDurumOzeti
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_RandevuDurumOzeti ORDER BY RandevuSayisi DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_DoktorPerformansi
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_DoktorPerformansi ORDER BY ToplamGelir DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Rapor_HastaTedaviOzeti
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_HastaTedaviOzeti ORDER BY ToplamTedaviTutari DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DenetimKayitlari_Select
    @TabloAdi NVARCHAR(60) = NULL,
    @Top      INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @Top IS NULL OR @Top < 1 SET @Top = 50;
    IF @Top > 500 SET @Top = 500;

    SELECT TOP (@Top)
           DenetimID,
           TabloAdi,
           IslemTipi,
           KayitID,
           Aciklama,
           KullaniciAdi,
           IslemTarihi
    FROM dbo.DenetimKayitlari
    WHERE (@TabloAdi IS NULL OR TabloAdi = @TabloAdi)
    ORDER BY DenetimID DESC;
END;
GO



CREATE OR ALTER PROCEDURE dbo.sp_Dashboard_Ozet
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Hastalar WHERE AktifMi = 1) AS AktifHasta,
        (SELECT COUNT(*) FROM dbo.Randevular
          WHERE SilindiMi = 0
            AND CAST(RandevuTarihi AS DATE) = CAST(SYSDATETIME() AS DATE)) AS BugunRandevu,
        (SELECT COUNT(*) FROM dbo.Randevular
          WHERE SilindiMi = 0
            AND Durum IN ('Planlandi', 'Onaylandi')
            AND RandevuTarihi >= SYSDATETIME()) AS GelecekRandevu,
        (SELECT COUNT(*) FROM dbo.TedaviKayitlari) AS ToplamTedavi,
        (SELECT CAST(ISNULL(SUM(ToplamTutar), 0) AS DECIMAL(14,2))
           FROM dbo.TedaviKayitlari
          WHERE YEAR(TedaviTarihi) = YEAR(SYSDATETIME())
            AND MONTH(TedaviTarihi) = MONTH(SYSDATETIME())) AS AylikGelir,
        (SELECT CAST(ISNULL(SUM(ToplamTutar - OdenenTutar), 0) AS DECIMAL(14,2))
           FROM dbo.TedaviKayitlari) AS KalanBakiye;
END;
GO

PRINT N'11 rapor / yardımcı stored procedure başarıyla oluşturuldu.';
GO
