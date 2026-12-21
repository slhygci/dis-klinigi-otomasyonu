USE FutbolOtomasyonDB;
GO

SET NOCOUNT ON;
GO

SELECT 'Ulkeler'      AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Ulkeler
UNION ALL SELECT 'Ligler',       COUNT(*) FROM dbo.Ligler
UNION ALL SELECT 'Kulupler',     COUNT(*) FROM dbo.Kulupler
UNION ALL SELECT 'Oyuncular',    COUNT(*) FROM dbo.Oyuncular
UNION ALL SELECT 'Transferler',  COUNT(*) FROM dbo.Transferler
UNION ALL SELECT 'IslemLoglari', COUNT(*) FROM dbo.IslemLoglari;

SELECT 'Tablolar'          AS NesneTuru, COUNT(*) AS Adet FROM sys.tables
UNION ALL SELECT 'Stored Procedures', COUNT(*) FROM sys.procedures
UNION ALL SELECT 'Triggers',          COUNT(*) FROM sys.triggers;

SELECT TOP (20) *
FROM dbo.IslemLoglari
ORDER BY LogID DESC;
GO