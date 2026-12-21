USE DisKlinigiDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
GO


DROP TABLE IF EXISTS dbo.Randevular;
DROP TABLE IF EXISTS dbo.TedaviKayitlari;
DROP TABLE IF EXISTS dbo.TedaviHizmetleri;
DROP TABLE IF EXISTS dbo.MalzemeTedarikcileri;
DROP TABLE IF EXISTS dbo.TedaviKategorileri;
DROP TABLE IF EXISTS dbo.Hastalar;
DROP TABLE IF EXISTS dbo.DenetimKayitlari;
GO


CREATE TABLE dbo.Hastalar
(
    HastaID       INT IDENTITY(1,1) NOT NULL,
    TCKimlikNo    CHAR(11)          NOT NULL,
    Ad            NVARCHAR(50)      NOT NULL,
    Soyad         NVARCHAR(50)      NOT NULL,
    DogumTarihi   DATE              NULL,
    Cinsiyet      CHAR(1)           NULL,
    Telefon       VARCHAR(15)       NULL,
    Eposta        NVARCHAR(100)     NULL,
    Adres         NVARCHAR(250)     NULL,
    Sehir         NVARCHAR(50)      NULL,
    KanGrubu      VARCHAR(5)        NULL,
    AlerjiNotu    NVARCHAR(250)     NULL,
    KayitTarihi   DATETIME2(0)      NOT NULL CONSTRAINT DF_Hastalar_KayitTarihi DEFAULT SYSDATETIME(),
    AktifMi       BIT               NOT NULL CONSTRAINT DF_Hastalar_AktifMi      DEFAULT (1),

    CONSTRAINT PK_Hastalar
        PRIMARY KEY CLUSTERED (HastaID),
    CONSTRAINT UQ_Hastalar_TCKimlikNo
        UNIQUE (TCKimlikNo),
    CONSTRAINT CK_Hastalar_Cinsiyet
        CHECK (Cinsiyet IS NULL OR Cinsiyet IN ('E', 'K')),
    CONSTRAINT CK_Hastalar_TCKimlikNo
        CHECK (LEN(TCKimlikNo) = 11 AND TCKimlikNo NOT LIKE '%[^0-9]%')
);
GO

CREATE TABLE dbo.TedaviKategorileri
(
    KategoriID       INT IDENTITY(1,1) NOT NULL,
    KategoriAdi      NVARCHAR(80)      NOT NULL,
    Aciklama         NVARCHAR(250)     NULL,
    AktifMi          BIT               NOT NULL CONSTRAINT DF_TedaviKategorileri_AktifMi DEFAULT (1),
    OlusturmaTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_TedaviKategorileri_Tarih   DEFAULT SYSDATETIME(),

    CONSTRAINT PK_TedaviKategorileri
        PRIMARY KEY CLUSTERED (KategoriID),
    CONSTRAINT UQ_TedaviKategorileri_KategoriAdi
        UNIQUE (KategoriAdi)
);
GO


CREATE TABLE dbo.MalzemeTedarikcileri
(
    TedarikciID     INT IDENTITY(1,1) NOT NULL,
    FirmaAdi        NVARCHAR(120)     NOT NULL,
    VergiNo         VARCHAR(10)       NOT NULL,
    YetkiliKisi     NVARCHAR(80)      NULL,
    Telefon         VARCHAR(15)       NULL,
    Eposta          NVARCHAR(100)     NULL,
    Adres           NVARCHAR(250)     NULL,
    Sehir           NVARCHAR(50)      NULL,
    VergiDairesi    NVARCHAR(50)      NULL,
    SozlesmeTarihi  DATE              NULL,
    AktifMi         BIT               NOT NULL CONSTRAINT DF_MalzemeTedarikcileri_AktifMi DEFAULT (1),
    OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_MalzemeTedarikcileri_Tarih   DEFAULT SYSDATETIME(),

    CONSTRAINT PK_MalzemeTedarikcileri
        PRIMARY KEY CLUSTERED (TedarikciID),
    CONSTRAINT UQ_MalzemeTedarikcileri_FirmaAdi
        UNIQUE (FirmaAdi),
    CONSTRAINT UQ_MalzemeTedarikcileri_VergiNo
        UNIQUE (VergiNo),
    CONSTRAINT CK_MalzemeTedarikcileri_VergiNo
        CHECK (LEN(VergiNo) = 10 AND VergiNo NOT LIKE '%[^0-9]%')
);
GO


CREATE TABLE dbo.TedaviHizmetleri
(
    HizmetID        INT IDENTITY(1,1) NOT NULL,
    KategoriID      INT               NOT NULL,
    AnaTedarikciID  INT               NULL,
    HizmetAdi       NVARCHAR(100)     NOT NULL,
    Aciklama        NVARCHAR(300)     NULL,
    BirimFiyat      DECIMAL(10,2)     NOT NULL,
    TahminiSureDk   SMALLINT          NOT NULL CONSTRAINT DF_TedaviHizmetleri_Sure DEFAULT (30),
    AktifMi         BIT               NOT NULL CONSTRAINT DF_TedaviHizmetleri_AktifMi DEFAULT (1),
    OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_TedaviHizmetleri_Tarih   DEFAULT SYSDATETIME(),

    CONSTRAINT PK_TedaviHizmetleri
        PRIMARY KEY CLUSTERED (HizmetID),
    CONSTRAINT UQ_TedaviHizmetleri_Kategori_Hizmet
        UNIQUE (KategoriID, HizmetAdi),
    CONSTRAINT CK_TedaviHizmetleri_BirimFiyat
        CHECK (BirimFiyat >= 0),
    CONSTRAINT CK_TedaviHizmetleri_Sure
        CHECK (TahminiSureDk > 0),
    CONSTRAINT FK_TedaviHizmetleri_Kategori
        FOREIGN KEY (KategoriID) REFERENCES dbo.TedaviKategorileri (KategoriID),
    CONSTRAINT FK_TedaviHizmetleri_Tedarikci
        FOREIGN KEY (AnaTedarikciID) REFERENCES dbo.MalzemeTedarikcileri (TedarikciID)
);
GO


CREATE TABLE dbo.TedaviKayitlari
(
    TedaviID        INT IDENTITY(1,1) NOT NULL,
    HastaID         INT               NOT NULL,
    HizmetID        INT               NOT NULL,
    DoktorAdSoyad   NVARCHAR(80)      NOT NULL,
    TedaviTarihi    DATETIME2(0)      NOT NULL CONSTRAINT DF_TedaviKayitlari_Tarih DEFAULT SYSDATETIME(),
    Adet            TINYINT           NOT NULL CONSTRAINT DF_TedaviKayitlari_Adet  DEFAULT (1),
    BirimFiyat      DECIMAL(10,2)     NOT NULL,
    IndirimOrani    DECIMAL(5,2)      NOT NULL CONSTRAINT DF_TedaviKayitlari_Indirim DEFAULT (0),
    ToplamTutar     AS (CAST((Adet * BirimFiyat) * (1 - IndirimOrani / 100.0) AS DECIMAL(10,2))) PERSISTED,
    OdenenTutar     DECIMAL(10,2)     NOT NULL CONSTRAINT DF_TedaviKayitlari_Odenen DEFAULT (0),
    OdemeDurumu     VARCHAR(20)       NOT NULL CONSTRAINT DF_TedaviKayitlari_Durum  DEFAULT ('Bekliyor'),
    Notlar          NVARCHAR(300)     NULL,
    OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_TedaviKayitlari_Olusturma DEFAULT SYSDATETIME(),

    CONSTRAINT PK_TedaviKayitlari
        PRIMARY KEY CLUSTERED (TedaviID),
    CONSTRAINT CK_TedaviKayitlari_Adet
        CHECK (Adet BETWEEN 1 AND 20),
    CONSTRAINT CK_TedaviKayitlari_BirimFiyat
        CHECK (BirimFiyat >= 0),
    CONSTRAINT CK_TedaviKayitlari_Indirim
        CHECK (IndirimOrani BETWEEN 0 AND 100),
    CONSTRAINT CK_TedaviKayitlari_Odenen
        CHECK (OdenenTutar >= 0),
    CONSTRAINT CK_TedaviKayitlari_Durum
        CHECK (OdemeDurumu IN ('Bekliyor', 'KismiOdendi', 'Odendi', 'Iptal')),
    CONSTRAINT FK_TedaviKayitlari_Hasta
        FOREIGN KEY (HastaID) REFERENCES dbo.Hastalar (HastaID),
    CONSTRAINT FK_TedaviKayitlari_Hizmet
        FOREIGN KEY (HizmetID) REFERENCES dbo.TedaviHizmetleri (HizmetID)
);
GO


CREATE TABLE dbo.Randevular
(
    RandevuID       INT IDENTITY(1,1) NOT NULL,
    HastaID         INT               NOT NULL,
    HizmetID        INT               NULL,
    DoktorAdSoyad   NVARCHAR(80)      NOT NULL,
    RandevuTarihi   DATETIME2(0)      NOT NULL,
    SureDk          SMALLINT          NOT NULL CONSTRAINT DF_Randevular_Sure  DEFAULT (30),
    Durum           VARCHAR(20)       NOT NULL CONSTRAINT DF_Randevular_Durum DEFAULT ('Planlandi'),
    Notlar          NVARCHAR(300)     NULL,
    SilindiMi       BIT               NOT NULL CONSTRAINT DF_Randevular_Silindi DEFAULT (0),
    OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_Randevular_Olusturma DEFAULT SYSDATETIME(),
    GuncellemeTarihi DATETIME2(0)     NULL,

    CONSTRAINT PK_Randevular
        PRIMARY KEY CLUSTERED (RandevuID),
    CONSTRAINT CK_Randevular_Sure
        CHECK (SureDk > 0),
    CONSTRAINT CK_Randevular_Durum
        CHECK (Durum IN ('Planlandi', 'Onaylandi', 'Tamamlandi', 'Iptal', 'Gelmedi')),
    CONSTRAINT FK_Randevular_Hasta
        FOREIGN KEY (HastaID) REFERENCES dbo.Hastalar (HastaID),
    CONSTRAINT FK_Randevular_Hizmet
        FOREIGN KEY (HizmetID) REFERENCES dbo.TedaviHizmetleri (HizmetID)
);
GO


CREATE TABLE dbo.DenetimKayitlari
(
    DenetimID    BIGINT IDENTITY(1,1) NOT NULL,
    TabloAdi     NVARCHAR(60)         NOT NULL,
    IslemTipi    VARCHAR(10)          NOT NULL,
    KayitID      INT                  NULL,
    Aciklama     NVARCHAR(400)        NULL,
    KullaniciAdi NVARCHAR(128)        NOT NULL CONSTRAINT DF_DenetimKayitlari_Kullanici DEFAULT SUSER_SNAME(),
    IslemTarihi  DATETIME2(0)         NOT NULL CONSTRAINT DF_DenetimKayitlari_Tarih     DEFAULT SYSDATETIME(),

    CONSTRAINT PK_DenetimKayitlari
        PRIMARY KEY CLUSTERED (DenetimID),
    CONSTRAINT CK_DenetimKayitlari_IslemTipi
        CHECK (IslemTipi IN ('INSERT', 'UPDATE', 'DELETE'))
);
GO

PRINT N'Tablolar ve kısıtlar başarıyla oluşturuldu.';
GO
