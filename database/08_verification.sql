USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO

PRINT N'============================================================';
PRINT N' 1) NESNE ENVANTERI';
PRINT N'============================================================';

SELECT N'Tablolar (7 iş + 1 kullanıcı + 1 denetim)' AS Bilesen,
       COUNT(*) AS Adet
FROM sys.tables
WHERE is_ms_shipped = 0
UNION ALL
SELECT N'CRUD Stored Procedure', COUNT(*)
FROM sys.procedures
WHERE name LIKE 'sp[_]%'
  AND name NOT LIKE 'sp[_]Rapor[_]%'
  AND name NOT LIKE 'sp[_]Denetim%'
  AND name NOT LIKE 'sp[_]Dashboard%'
UNION ALL
SELECT N'Rapor / Yardımcı Stored Procedure', COUNT(*)
FROM sys.procedures
WHERE name LIKE 'sp[_]Rapor[_]%'
   OR name LIKE 'sp[_]Denetim%'
   OR name LIKE 'sp[_]Dashboard%'
UNION ALL
SELECT N'Trigger', COUNT(*) FROM sys.triggers WHERE is_ms_shipped = 0
UNION ALL
SELECT N'View', COUNT(*) FROM sys.views WHERE is_ms_shipped = 0
UNION ALL
SELECT N'Non-Clustered Index (PK/UNIQUE hariç)',
       COUNT(*)
FROM sys.indexes AS i
INNER JOIN sys.tables AS t ON t.object_id = i.object_id
WHERE i.type = 2
  AND i.is_primary_key = 0
  AND i.is_unique_constraint = 0
  AND t.name IN ('Hastalar', 'TedaviKayitlari', 'Randevular');

PRINT N'';
PRINT N'--- Rapor / yardımcı prosedür listesi ---';
SELECT name AS Prosedur
FROM sys.procedures
WHERE name LIKE 'sp[_]Rapor[_]%'
   OR name LIKE 'sp[_]Denetim%'
   OR name LIKE 'sp[_]Dashboard%'
ORDER BY name;

PRINT N'';
PRINT N'--- Trigger listesi ---';
SELECT name AS TriggerAdi,
       OBJECT_NAME(parent_id) AS Tablo,
       CASE WHEN is_instead_of_trigger = 1 THEN N'INSTEAD OF' ELSE N'AFTER' END AS Tur
FROM sys.triggers
WHERE is_ms_shipped = 0
ORDER BY Tablo, TriggerAdi;

PRINT N'';
PRINT N'--- Non-Clustered Index listesi ---';
SELECT OBJECT_NAME(i.object_id) AS Tablo,
       i.name AS IndexAdi,
       i.is_unique AS TekilMi,
       i.has_filter AS FiltreliMi
FROM sys.indexes AS i
INNER JOIN sys.tables AS t ON t.object_id = i.object_id
WHERE i.type = 2
  AND i.is_primary_key = 0
  AND i.is_unique_constraint = 0
  AND t.name IN ('Hastalar', 'TedaviKayitlari', 'Randevular')
ORDER BY Tablo, IndexAdi;

PRINT N'';
PRINT N'============================================================';
PRINT N' 2) TABLO SATIR SAYILARI';
PRINT N'============================================================';

SELECT 'Hastalar' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Hastalar
UNION ALL SELECT 'TedaviKategorileri', COUNT(*) FROM dbo.TedaviKategorileri
UNION ALL SELECT 'MalzemeTedarikcileri', COUNT(*) FROM dbo.MalzemeTedarikcileri
UNION ALL SELECT 'TedaviHizmetleri', COUNT(*) FROM dbo.TedaviHizmetleri
UNION ALL SELECT 'TedaviKayitlari', COUNT(*) FROM dbo.TedaviKayitlari
UNION ALL SELECT 'Randevular', COUNT(*) FROM dbo.Randevular
UNION ALL SELECT 'DenetimKayitlari', COUNT(*) FROM dbo.DenetimKayitlari;

PRINT N'';
PRINT N'============================================================';
PRINT N' 3) CRUD TESTI (transaction içinde, sonunda geri alınır)';
PRINT N'============================================================';

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @TestHasta1 INT,
            @TestHasta2 INT,
            @TestRandevu INT,
            @TestTedavi INT,
            @TestHizmet INT;

    SELECT @TestHizmet = MIN(HizmetID) FROM dbo.TedaviHizmetleri;

    EXEC dbo.sp_Hastalar_Insert
         @TCKimlikNo = '99999999991',
         @Ad = N'Test', @Soyad = N'Hasta',
         @Telefon = '05000000000', @Sehir = N'Test',
         @YeniHastaID = @TestHasta1 OUTPUT;

    EXEC dbo.sp_Hastalar_Select @HastaID = @TestHasta1;

    EXEC dbo.sp_Hastalar_Update
         @HastaID = @TestHasta1,
         @Ad = N'Test Güncel',
         @Telefon = '05000000001';

    EXEC dbo.sp_Hastalar_Delete @HastaID = @TestHasta1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Hastalar WHERE HastaID = @TestHasta1)
        PRINT N'[OK] Hasta CRUD döngüsü tamamlandı (insert/select/update/delete).';
    ELSE
        PRINT N'[HATA] Hasta silinemedi.';

    EXEC dbo.sp_Hastalar_Insert
         @TCKimlikNo = '99999999992',
         @Ad = N'Soft', @Soyad = N'Delete',
         @Telefon = '05000000002',
         @YeniHastaID = @TestHasta2 OUTPUT;

    EXEC dbo.sp_Randevular_Insert
         @HastaID = @TestHasta2,
         @HizmetID = @TestHizmet,
         @DoktorAdSoyad = N'Dr. Test',
         @RandevuTarihi = '2030-01-15 09:00:00',
         @SureDk = 30,
         @Durum = 'Planlandi',
         @YeniRandevuID = @TestRandevu OUTPUT;

    EXEC dbo.sp_Randevular_Delete @RandevuID = @TestRandevu;

    IF EXISTS (SELECT 1 FROM dbo.Randevular
                WHERE RandevuID = @TestRandevu
                  AND SilindiMi = 1
                  AND Durum = 'Iptal')
        PRINT N'[OK] INSTEAD OF DELETE: randevu fiziksel silinmedi, soft delete uygulandı.';
    ELSE
        PRINT N'[HATA] Soft delete beklenen durumu üretmedi.';

    EXEC dbo.sp_TedaviKayitlari_Insert
         @HastaID = @TestHasta2,
         @HizmetID = @TestHizmet,
         @DoktorAdSoyad = N'Dr. Test',
         @Adet = 1,
         @OdenenTutar = 0,
         @YeniTedaviID = @TestTedavi OUTPUT;

    EXEC dbo.sp_TedaviKayitlari_Update
         @TedaviID = @TestTedavi,
         @OdenenTutar = 100;

    EXEC dbo.sp_TedaviKayitlari_Delete @TedaviID = @TestTedavi;

    IF NOT EXISTS (SELECT 1 FROM dbo.TedaviKayitlari WHERE TedaviID = @TestTedavi)
        PRINT N'[OK] Tedavi kaydı CRUD döngüsü tamamlandı.';

    ROLLBACK TRANSACTION;
    PRINT N'[OK] Test verileri geri alındı (ROLLBACK).';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'[HATA] CRUD testi: ' + ERROR_MESSAGE();
END CATCH;

PRINT N'';
PRINT N'============================================================';
PRINT N' 4) RANDEVU CAKISMA TRIGGER TESTI';
PRINT N'============================================================';

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @CakismaHasta INT,
            @CakismaHizmet INT,
            @CakismaRandevu INT;

    SELECT @CakismaHizmet = MIN(HizmetID) FROM dbo.TedaviHizmetleri;

    EXEC dbo.sp_Hastalar_Insert
         @TCKimlikNo = '99999999993',
         @Ad = N'Çakışma', @Soyad = N'Testi',
         @YeniHastaID = @CakismaHasta OUTPUT;

    EXEC dbo.sp_Randevular_Insert
         @HastaID = @CakismaHasta,
         @HizmetID = @CakismaHizmet,
         @DoktorAdSoyad = N'Dr. Çakışma',
         @RandevuTarihi = '2030-02-01 10:00:00',
         @SureDk = 60,
         @Durum = 'Planlandi',
         @YeniRandevuID = @CakismaRandevu OUTPUT;

    
    EXEC dbo.sp_Randevular_Insert
         @HastaID = @CakismaHasta,
         @HizmetID = @CakismaHizmet,
         @DoktorAdSoyad = N'Dr. Çakışma',
         @RandevuTarihi = '2030-02-01 10:30:00',
         @SureDk = 30,
         @Durum = 'Planlandi';

    PRINT N'[HATA] Çakışan randevu engellenmedi!';
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 50021 OR ERROR_NUMBER() = 50022
        PRINT N'[OK] Beklenen çakışma hatası alındı: ' + ERROR_MESSAGE();
    ELSE
        PRINT N'[HATA] Beklenmeyen hata: ' + ERROR_MESSAGE();
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
END CATCH;

PRINT N'';
PRINT N'============================================================';
PRINT N' 4b) RANDEVU SAAT IZGARASI TESTI (sp_Randevular_UygunSaatler)';
PRINT N'============================================================';

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @SlotSayisi INT, @PazarSayisi INT, @DoluSayisi INT;
    DECLARE @IzgaraHasta INT, @IzgaraHizmet INT;
    DECLARE @SlotTable TABLE (Saat CHAR(5), Dolu BIT);

    SELECT @IzgaraHizmet = MIN(HizmetID) FROM dbo.TedaviHizmetleri;

    EXEC dbo.sp_Hastalar_Insert
         @TCKimlikNo = '99999999994',
         @Ad = N'Izgara', @Soyad = N'Testi',
         @YeniHastaID = @IzgaraHasta OUTPUT;

    
    INSERT INTO @SlotTable (Saat, Dolu)
    EXEC dbo.sp_Randevular_UygunSaatler @Tarih = '2030-02-04', @DoktorID = 1, @SureDk = 30;

    SELECT @SlotSayisi = COUNT(*),
           @DoluSayisi = SUM(CASE WHEN Dolu = 1 THEN 1 ELSE 0 END)
    FROM @SlotTable;

    DELETE FROM @SlotTable;
    EXEC dbo.sp_Randevular_UygunSaatler @Tarih = '2030-02-03', @DoktorID = 1, @SureDk = 30;
    SELECT @PazarSayisi = COUNT(*) FROM @SlotTable;

    IF @SlotSayisi = 15 AND @PazarSayisi = 0
        PRINT N'[OK] Saat ızgarası 15 dilim döndürdü; Pazar günü kapalı (0 satır).';
    ELSE
        PRINT N'[HATA] Saat ızgarası beklenen dilim sayısını döndürmedi.';

    
    BEGIN TRY
        EXEC dbo.sp_Randevular_Insert
             @HastaID = @IzgaraHasta,
             @HizmetID = @IzgaraHizmet,
             @DoktorAdSoyad = N'Dr. Izgara Test',
             @RandevuTarihi = '2030-02-05 10:15:00',
             @SureDk = 30;
        PRINT N'[HATA] Izgara dışı saat kabul edildi!';
    END TRY
    BEGIN CATCH
        PRINT N'[OK] Izgara dışı saat reddedildi: ' + ERROR_MESSAGE();
    END CATCH;

    BEGIN TRY
        EXEC dbo.sp_Randevular_Insert
             @HastaID = @IzgaraHasta,
             @HizmetID = @IzgaraHizmet,
             @DoktorAdSoyad = N'Dr. Izgara Test',
             @RandevuTarihi = '2030-02-05 11:30:00',
             @SureDk = 60;
        PRINT N'[HATA] Öğle arasına taşan randevu kabul edildi!';
    END TRY
    BEGIN CATCH
        PRINT N'[OK] Öğle arasına taşan süre reddedildi: ' + ERROR_MESSAGE();
    END CATCH;

    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT N'[HATA] Izgara testi: ' + ERROR_MESSAGE();
END CATCH;

PRINT N'';
PRINT N'============================================================';
PRINT N' 5) ORNEK RAPOR CIKTILARI';
PRINT N'============================================================';

PRINT N'--- En pahalı 5 hizmet ---';
SELECT TOP (5) HizmetAdi, KategoriAdi, BirimFiyat
FROM dbo.vw_EnPahaliTedaviHizmetleri
ORDER BY BirimFiyat DESC;

PRINT N'--- En çok randevu alan 5 hasta ---';
SELECT TOP (5) HastaAdSoyad, ToplamRandevu, Tamamlanan, Iptal
FROM dbo.vw_EnCokRandevuAlanHastalar;

PRINT N'--- Kategori bazlı gelir ---';
SELECT KategoriAdi, TedaviAdedi, NetGelir, TahsilEdilen, KalanBakiye
FROM dbo.vw_KategoriBazliGelir
ORDER BY NetGelir DESC;

PRINT N'--- Randevu durum özeti ---';
SELECT * FROM dbo.vw_RandevuDurumOzeti;

PRINT N'--- Doktor performansı ---';
SELECT DoktorAdSoyad, TedaviAdedi, HastaSayisi, ToplamGelir, RandevuSayisi
FROM dbo.vw_DoktorPerformansi
ORDER BY ToplamGelir DESC;

PRINT N'--- Aylık gelir trendi (son 6 ay) ---';
SELECT TOP (6) Yil, Ay, TedaviAdedi, NetGelir, Tahsilat, KalanBakiye
FROM dbo.vw_AylikGelirTrendi
ORDER BY DonemBaslangic DESC;

PRINT N'--- Hasta tedavi özeti (ilk 5) ---';
SELECT TOP (5) HastaAdSoyad, TedaviSayisi, ToplamTedaviTutari, KalanBakiye, RandevuSayisi
FROM dbo.vw_HastaTedaviOzeti
ORDER BY ToplamTedaviTutari DESC;

PRINT N'--- Tedarikçi bazlı dağılım ---';
SELECT FirmaAdi, HizmetSayisi, OrtalamaHizmetFiyati, TedaviGeliri
FROM dbo.vw_TedarikciBazliHizmetDagilimi
ORDER BY TedaviGeliri DESC;

PRINT N'';
PRINT N'============================================================';
PRINT N' DOGRULAMA TAMAMLANDI';
PRINT N'============================================================';
GO
