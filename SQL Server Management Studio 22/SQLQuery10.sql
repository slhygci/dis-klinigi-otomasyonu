USE FutbolOtomasyonDB;
GO

SELECT name AS TriggerAdi, parent_class_desc, is_disabled
FROM sys.triggers
WHERE is_ms_shipped = 0
ORDER BY name;

SELECT 'Ulkeler' AS Tablo, COUNT(*) AS Adet FROM dbo.Ulkeler
UNION ALL SELECT 'Ligler', COUNT(*) FROM dbo.Ligler
UNION ALL SELECT 'Kulupler', COUNT(*) FROM dbo.Kulupler
UNION ALL SELECT 'Oyuncular', COUNT(*) FROM dbo.Oyuncular
UNION ALL SELECT 'Transferler', COUNT(*) FROM dbo.Transferler
UNION ALL SELECT 'IslemLoglari', COUNT(*) FROM dbo.IslemLoglari;