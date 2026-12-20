:setvar SQLCMDERRORLEVEL 1

PRINT N'>>> 01_create_database.sql';
:r ./01_create_database.sql

PRINT N'>>> 02_tables.sql';
:r ./02_tables.sql

PRINT N'>>> 03_indexes.sql';
:r ./03_indexes.sql

PRINT N'>>> 05_triggers.sql';
:r ./05_triggers.sql

PRINT N'>>> 06_views.sql';
:r ./06_views.sql

PRINT N'>>> 07_seed_data.sql';
:r ./07_seed_data.sql

PRINT N'>>> 09_report_procedures.sql';
:r ./09_report_procedures.sql

PRINT N'>>> 10_auth.sql';
:r ./10_auth.sql

PRINT N'>>> 11_doctors.sql';
:r ./11_doctors.sql

PRINT N'>>> 04_stored_procedures.sql';
:r ./04_stored_procedures.sql

PRINT N'>>> 08_verification.sql';
:r ./08_verification.sql

PRINT N'>>> Tüm scriptler tamamlandı.';
GO
