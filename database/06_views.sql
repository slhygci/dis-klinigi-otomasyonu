USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO


CREATE OR ALTER VIEW dbo.vw_EnPahaliTedaviHizmetleri
AS
SELECT TOP (10)
       h.HizmetID,
       h.HizmetAdi,
       k.KategoriAdi,
       ISNULL(t.FirmaAdi, N'Tedarikçi atanmamış') AS AnaTedarikci,
       h.BirimFiyat,
       h.TahminiSureDk,
       h.AktifMi
FROM dbo.TedaviHizmetleri AS h
INNER JOIN dbo.TedaviKategorileri AS k ON k.KategoriID = h.KategoriID
LEFT  JOIN dbo.MalzemeTedarikcileri AS t ON t.TedarikciID = h.AnaTedarikciID
WHERE h.AktifMi = 1
ORDER BY h.BirimFiyat DESC, h.HizmetAdi;
GO


CREATE OR ALTER VIEW dbo.vw_EnCokRandevuAlanHastalar
AS
SELECT TOP (10)
       h.HastaID,
       h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
       h.Telefon,
       COUNT(r.RandevuID) AS ToplamRandevu,
       SUM(CASE WHEN r.Durum = 'Tamamlandi' THEN 1 ELSE 0 END) AS Tamamlanan,
       SUM(CASE WHEN r.Durum = 'Iptal'      THEN 1 ELSE 0 END) AS Iptal,
       SUM(CASE WHEN r.Durum = 'Gelmedi'    THEN 1 ELSE 0 END) AS Gelmedi,
       MAX(r.RandevuTarihi) AS SonRandevuTarihi
FROM dbo.Hastalar AS h
INNER JOIN dbo.Randevular AS r
        ON r.HastaID = h.HastaID
       AND r.SilindiMi = 0
GROUP BY h.HastaID, h.Ad, h.Soyad, h.Telefon
ORDER BY COUNT(r.RandevuID) DESC, MAX(r.RandevuTarihi) DESC;
GO


CREATE OR ALTER VIEW dbo.vw_EnCokTedaviAlanHastalar
AS
SELECT TOP (10)
       h.HastaID,
       h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
       h.Telefon,
       COUNT(tk.TedaviID) AS TedaviSayisi,
       SUM(tk.Adet) AS ToplamIslemAdedi,
       CAST(SUM(tk.ToplamTutar) AS DECIMAL(14,2)) AS ToplamHarcama,
       CAST(SUM(tk.OdenenTutar) AS DECIMAL(14,2)) AS OdenenTutar,
       CAST(SUM(tk.ToplamTutar - tk.OdenenTutar) AS DECIMAL(14,2)) AS KalanBakiye,
       MAX(tk.TedaviTarihi) AS SonTedaviTarihi
FROM dbo.Hastalar AS h
INNER JOIN dbo.TedaviKayitlari AS tk ON tk.HastaID = h.HastaID
GROUP BY h.HastaID, h.Ad, h.Soyad, h.Telefon
ORDER BY SUM(tk.ToplamTutar) DESC, COUNT(tk.TedaviID) DESC;
GO


CREATE OR ALTER VIEW dbo.vw_KategoriBazliGelir
AS
SELECT
    k.KategoriID,
    k.KategoriAdi,
    COUNT(tk.TedaviID) AS TedaviAdedi,
    ISNULL(SUM(tk.Adet), 0) AS IslemAdedi,
    CAST(ISNULL(SUM(tk.Adet * tk.BirimFiyat), 0) AS DECIMAL(14,2)) AS BrutGelir,
    CAST(ISNULL(SUM(tk.Adet * tk.BirimFiyat * tk.IndirimOrani / 100.0), 0) AS DECIMAL(14,2)) AS IndirimTutari,
    CAST(ISNULL(SUM(tk.ToplamTutar), 0) AS DECIMAL(14,2)) AS NetGelir,
    CAST(ISNULL(SUM(tk.OdenenTutar), 0) AS DECIMAL(14,2)) AS TahsilEdilen,
    CAST(ISNULL(SUM(tk.ToplamTutar - tk.OdenenTutar), 0) AS DECIMAL(14,2)) AS KalanBakiye
FROM dbo.TedaviKategorileri AS k
LEFT JOIN dbo.TedaviHizmetleri AS h ON h.KategoriID = k.KategoriID
LEFT JOIN dbo.TedaviKayitlari  AS tk ON tk.HizmetID = h.HizmetID
GROUP BY k.KategoriID, k.KategoriAdi;
GO


CREATE OR ALTER VIEW dbo.vw_TedarikciBazliHizmetDagilimi
AS
SELECT
    t.TedarikciID,
    t.FirmaAdi,
    t.Sehir,
    t.AktifMi,
    COUNT(DISTINCT h.HizmetID) AS HizmetSayisi,
    COUNT(DISTINCT h.KategoriID) AS KategoriSayisi,
    CAST(ISNULL(AVG(h.BirimFiyat), 0) AS DECIMAL(10,2)) AS OrtalamaHizmetFiyati,
    CAST(ISNULL(MIN(h.BirimFiyat), 0) AS DECIMAL(10,2)) AS EnDusukFiyat,
    CAST(ISNULL(MAX(h.BirimFiyat), 0) AS DECIMAL(10,2)) AS EnYuksekFiyat,
    CAST(ISNULL(SUM(tk.ToplamTutar), 0) AS DECIMAL(14,2)) AS TedaviGeliri
FROM dbo.MalzemeTedarikcileri AS t
LEFT JOIN dbo.TedaviHizmetleri AS h ON h.AnaTedarikciID = t.TedarikciID
LEFT JOIN dbo.TedaviKayitlari  AS tk ON tk.HizmetID = h.HizmetID
GROUP BY t.TedarikciID, t.FirmaAdi, t.Sehir, t.AktifMi;
GO


CREATE OR ALTER VIEW dbo.vw_AylikGelirTrendi
AS
SELECT
    YEAR(tk.TedaviTarihi) AS Yil,
    MONTH(tk.TedaviTarihi) AS Ay,
    DATEFROMPARTS(YEAR(tk.TedaviTarihi), MONTH(tk.TedaviTarihi), 1) AS DonemBaslangic,
    COUNT(*) AS TedaviAdedi,
    CAST(SUM(tk.ToplamTutar) AS DECIMAL(14,2)) AS NetGelir,
    CAST(SUM(tk.OdenenTutar) AS DECIMAL(14,2)) AS Tahsilat,
    CAST(SUM(tk.ToplamTutar - tk.OdenenTutar) AS DECIMAL(14,2)) AS KalanBakiye
FROM dbo.TedaviKayitlari AS tk
GROUP BY YEAR(tk.TedaviTarihi), MONTH(tk.TedaviTarihi);
GO


CREATE OR ALTER VIEW dbo.vw_RandevuDurumOzeti
AS
SELECT
    r.Durum,
    COUNT(*) AS RandevuSayisi,
    CAST(100.0 * COUNT(*) / SUM(COUNT(*)) OVER () AS DECIMAL(5,2)) AS Yuzde
FROM dbo.Randevular AS r
WHERE r.SilindiMi = 0
GROUP BY r.Durum;
GO


CREATE OR ALTER VIEW dbo.vw_DoktorPerformansi
AS
SELECT
    tk.DoktorAdSoyad,
    COUNT(*) AS TedaviAdedi,
    COUNT(DISTINCT tk.HastaID) AS HastaSayisi,
    CAST(SUM(tk.ToplamTutar) AS DECIMAL(14,2)) AS ToplamGelir,
    CAST(SUM(tk.OdenenTutar) AS DECIMAL(14,2)) AS TahsilEdilen,
    CAST(AVG(tk.ToplamTutar) AS DECIMAL(10,2)) AS OrtalamaTedaviTutari,
    (SELECT COUNT(*)
       FROM dbo.Randevular AS r
      WHERE r.DoktorAdSoyad = tk.DoktorAdSoyad
        AND r.SilindiMi = 0) AS RandevuSayisi
FROM dbo.TedaviKayitlari AS tk
GROUP BY tk.DoktorAdSoyad;
GO


CREATE OR ALTER VIEW dbo.vw_HastaTedaviOzeti
AS
SELECT
    h.HastaID,
    h.Ad + N' ' + h.Soyad AS HastaAdSoyad,
    h.Telefon,
    h.Sehir,
    h.AktifMi,
    COUNT(tk.TedaviID) AS TedaviSayisi,
    CAST(ISNULL(SUM(tk.ToplamTutar), 0) AS DECIMAL(14,2)) AS ToplamTedaviTutari,
    CAST(ISNULL(SUM(tk.OdenenTutar), 0) AS DECIMAL(14,2)) AS OdenenTutar,
    CAST(ISNULL(SUM(tk.ToplamTutar - tk.OdenenTutar), 0) AS DECIMAL(14,2)) AS KalanBakiye,
    MAX(tk.TedaviTarihi) AS SonTedaviTarihi,
    (SELECT COUNT(*)
       FROM dbo.Randevular AS r
      WHERE r.HastaID = h.HastaID
        AND r.SilindiMi = 0) AS RandevuSayisi
FROM dbo.Hastalar AS h
LEFT JOIN dbo.TedaviKayitlari AS tk ON tk.HastaID = h.HastaID
GROUP BY h.HastaID, h.Ad, h.Soyad, h.Telefon, h.Sehir, h.AktifMi;
GO

PRINT N'9 raporlama view''ı başarıyla oluşturuldu.';
GO
