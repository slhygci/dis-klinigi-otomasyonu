<div align="center">

# 🦷 DisKlinigiDB

### Diş Kliniği Hasta Takip ve Tedavi Otomasyonu

**MSSQL · T-SQL · 3. Normal Form (3NF) · Stored Procedure · Trigger · Index · View**

[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019%2B-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![T-SQL](https://img.shields.io/badge/T--SQL-100%25-0078D4)](https://learn.microsoft.com/sql/t-sql)
[![Normalization](https://img.shields.io/badge/Normalization-3NF-2ea44f)](docs/veritabani-diyagrami.md)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

</div>

---

## 📌 Proje Hakkında

**DisKlinigiDB**, bir diş kliniğinin hasta, randevu, tedavi ve malzeme tedarik süreçlerini tek bir
MSSQL veritabanında yöneten örnek bir otomasyon projesidir. Proje; **.NET Framework 4.8 Windows
Forms** masaüstü uygulaması, **3. Normal Form (3NF)** uyumlu yedi iş tablosu (`Hastalar`,
`TedaviKategorileri`, `MalzemeTedarikcileri`, `TedaviHizmetleri`, `TedaviKayitlari`, `Randevular`,
`Doktorlar`) ile yardımcı `Kullanicilar` ve teknik `DenetimKayitlari` tablosu, **35 CRUD/yardımcı
stored procedure** (24 çekirdek CRUD + 4 kullanıcı CRUD + 4 doktor CRUD + 1 giriş prosedürü + 1 randevu saat ızgarası + 1 otomatik tedavi kaydı),
**11 rapor/yardımcı stored procedure** (9 analiz raporu + 1 denetim + 1 dashboard), **10 trigger** (biri
`INSTEAD OF DELETE`), **6 non-clustered index** ve **9 raporlama view'ı** içerir. Uygulama
tamamlanmıştır: rol tabanlı giriş ekranı, dashboard, 6 tablo yönetim formu, trigger test merkezleri
ve rapor ekranı çalışır durumdadır; doktor bilgisi serbest metinden `Doktorlar` tablosuna ve
`DoktorID` foreign key'ine taşınmıştır.

> 🎯 **Amaç:** Diş kliniği işleyişini veritabanı seviyesinde modellemek; CRUD, iş kuralları,
> denetim (audit), performans ve raporlama katmanlarını tek bir tekrar çalıştırılabilir projede göstermek.

---

## 🗺️ İlerleme Takibi

> Bu tablo **canlı takip** için kullanılır. Her aşama tamamlandığında durum sütunu
> **✅ YAPILDI** olarak güncellenir. En güncel durum her zaman bu tablodadır.

| # | Aşama | Çıktı | Durum |
|:-:|---|---|:--:|
| 1 | Proje iskeleti, README, lisans ve diyagram dokümanı | `README.md`, `LICENSE`, `docs/` | ✅ YAPILDI |
| 2 | Veritabanı oluşturma scripti | `database/01_create_database.sql` | ✅ YAPILDI |
| 3 | 3NF uyumlu 6 tablo, kısıtlar ve ilişkiler | `database/02_tables.sql` | ✅ YAPILDI |
| 4 | ER / veritabanı diyagramı ve ilişki matrisi | `docs/veritabani-diyagrami.md` | ✅ YAPILDI |
| 5 | 3 tablo için non-clustered index'ler | `database/03_indexes.sql` | ✅ YAPILDI |
| 6 | 6 tablo × 4 işlem = 24 stored procedure | `database/04_stored_procedures.sql` | ✅ YAPILDI |
| 7 | 3 tablo için trigger'lar + `INSTEAD OF DELETE` | `database/05_triggers.sql` | ✅ YAPILDI |
| 8 | 9 raporlama / analiz view'ı | `database/06_views.sql` | ✅ YAPILDI |
| 9 | Gerçekçi örnek veri (seed) | `database/07_seed_data.sql` | ✅ YAPILDI |
| 10 | Kurulum, CRUD ve nesne doğrulama testleri | `database/08_verification.sql` | ✅ YAPILDI |
| 11 | Dokümantasyon son kontrolü ve sonuç tabloları | `README.md` | ✅ YAPILDI |
| 12 | Kullanıcı tablosu, SHA2_256 şifre hash'i, rol CHECK kısıtı ve giriş prosedürü | `database/10_auth.sql` | ✅ YAPILDI |
| 13 | `Doktorlar` tablosu, `DoktorID` FK geçişi ve doktor CRUD prosedürleri | `database/11_doctors.sql` | ✅ YAPILDI |

**Genel ilerleme:** `13 / 13` aşama tamamlandı.

### 🖥️ Arayüz Geliştirmeleri (Windows Forms)

| # | Aşama | Çıktı | Durum |
|:-:|---|---|:--:|
| U1 | Rapor / yardımcı stored procedure'ler ve DB hazırlığı | `database/09_report_procedures.sql` | ✅ YAPILDI |
| U2 | WinForms çözümü, veri erişim katmanı ve klinik tema | `DisKlinigi.WinForms.sln`, `Data/Db.cs`, `UI/Theme.cs` | ✅ YAPILDI |
| U3 | Ana form ve 6 tablo yönetim formu iskeleti | `UI/MainForm.cs`, `UI/Management/*` | ✅ YAPILDI |
| U4 | 6 formda tam CRUD (yalnızca stored procedure) | `UI/Management/*` | ✅ YAPILDI |
| U5 | 3 tablo için trigger test merkezi | `UI/Controls/TriggerTestPanel.cs` | ✅ YAPILDI |
| U6 | Raporlar / İstatistikler formu (9 view) | `UI/ReportsForm.cs` | ✅ YAPILDI |
| U7 | İkonlar, kurumsal görsel tema ve navigasyon | `UI/Theme.cs`, `UI/IconFactory.cs` | ✅ YAPILDI |
| U8 | Derleme, çalıştırma, ekran görüntüleri ve README | `README.md`, `docs/ekranlar/*` | ✅ YAPILDI |
| U9 | Giriş ekranı, oturum bilgisi ve resepsiyon rolünde silme kısıtı | `UI/LoginForm.cs`, `UI/AuthSession.cs`, `Program.cs`, `UI/MainForm.cs`, `UI/Management/ManagementForm.cs` | ✅ YAPILDI |
| U10 | Tedavi/Randevu formlarında doktor açılır listesi (`sp_Doktorlar_Select`) | `UI/Management/TedaviKayitlariForm.cs`, `UI/Management/RandevularForm.cs` | ✅ YAPILDI |
| U11 | 30 dk'lık randevu saat ızgarası (dolu/boş, Pazar kapalı), 50 hasta + 35 randevulu hasta, ad-soyad lookup | `database/04_stored_procedures.sql`, `database/07_seed_data.sql`, `UI/Controls/SlotPicker.cs`, `UI/Management/RandevularForm.cs`, `UI/Controls/EditorField.cs` | ✅ YAPILDI |
| U12 | Hasta Detay Ekranı: profil, özet KPI'lar, randevu ve tedavi sekmeleri | `UI/Management/HastaDetayForm.cs`, `UI/Management/HastalarForm.cs`, `UI/Management/ManagementForm.cs` | ✅ YAPILDI |

> Arayüz ilerlemesi de bu tablodan canlı olarak takip edilir. Tüm maddeler tamamlandı:
> **12 / 12** arayüz aşaması ve **13 / 13** veritabanı aşaması **✅ YAPILDI**.

---

## 🧱 Proje Mimarisi

```text
dis-klinigi-proje/
├── README.md                        # Proje tanıtımı, kurulum ve canlı ilerleme takibi
├── LICENSE                          # MIT lisansı
├── .gitignore                       # SQL Server / Visual Studio geçici dosyaları
├── DisKlinigi.WinForms.sln          # Windows Forms çözüm dosyası
├── database/
│   ├── 00_run_all.sql               # Tüm scriptleri sırayla çalıştırır (sqlcmd)
│   ├── 01_create_database.sql       # DisKlinigiDB veritabanını oluşturur
│   ├── 02_tables.sql                # 6 tablo + denetim tablosu, PK/FK/CHECK/UNIQUE
│   ├── 03_indexes.sql               # 3 tablo için non-clustered index'ler
│   ├── 04_stored_procedures.sql     # 24 CRUD stored procedure
│   ├── 05_triggers.sql              # 10 trigger (audit, iş kuralları, soft delete)
│   ├── 06_views.sql                 # 9 raporlama / analiz view'ı
│   ├── 07_seed_data.sql             # Örnek hasta, hizmet, tedavi ve randevu verisi
│   ├── 08_verification.sql          # Nesne envanteri + CRUD / trigger doğrulama
│   ├── 09_report_procedures.sql     # 9 rapor + audit + dashboard stored procedure'leri
│   ├── 10_auth.sql                  # Kullanicilar tablosu, SHA2_256 hash, giriş ve kullanıcı CRUD SP'leri
│   └── 11_doctors.sql               # Doktorlar tablosu, DoktorID FK geçişi ve doktor CRUD SP'leri
├── DisKlinigi.WinForms/
│   ├── App.config                   # Bağlantı dizesi (.\SQLEXPRESS / DisKlinigiDB)
│   ├── Program.cs                   # Giriş noktası: önce LoginForm, sonra MainForm + hata günlüğü
│   ├── Data/Db.cs                   # Yalnızca stored procedure kullanan veri katmanı
│   └── UI/
│       ├── LoginForm.cs             # Kullanıcı adı / şifre giriş ekranı (sp_Kullanici_Giris)
│       ├── AuthSession.cs           # Oturum açan kullanıcı, rol ve silme yetkisi
│       ├── MainForm.cs              # Dashboard + 6 modül kartı + rapor girişi + oturum bilgisi
│       ├── ReportsForm.cs           # 9 analiz view'ı, CSV dışa aktarma
│       ├── Theme.cs                 # Renk paleti, buton/kart/grid stilleri, ikonlar
│       ├── IconFactory.cs           # GDI+ ile üretilen vektörel ikonlar
│       ├── Controls/                # EditorField, ModuleCard, TriggerTestPanel
│       └── Management/              # 6 tablo yönetim formu, ortak CRUD motoru + HastaDetayForm
└── docs/
    ├── veritabani-diyagrami.md      # Mermaid ER diyagramı + ilişki matrisi
    └── ekranlar/                    # Uygulama ekran görüntüleri (01–09)
```

> `00_run_all.sql` çalışma sırası: `01 → 02 → 03 → 05 → 06 → 07 → 09 → 10 → 11 → 04 → 08`.
> `10_auth.sql` ve `11_doctors.sql` çalışma listesinin sonuna eklenmiştir; `04_stored_procedures.sql`
> içindeki tedavi/randevu prosedürleri `DoktorID` ve `Doktorlar` tablosuna başvurduğu için pratikte
> `04` ve doğrulama scripti `08`, `11`'den sonra çalıştırılır. Bu sıra, temiz kurulumda derleme
> hatası oluşmasını engeller.

### Katmanlar

| Katman | Bileşen | Görev |
|---|---|---|
| Veri | 7 iş tablosu + `Kullanicilar` + `DenetimKayitlari` | 3NF uyumlu kalıcı veri, kullanıcı/rol ve denetim izi |
| Erişim | 35 CRUD/yardımcı + 11 rapor/yardımcı stored procedure (toplam 46) | Parametreli, hatasız CRUD, giriş ve raporlama işlemleri |
| İş kuralları | 10 trigger | Bütünlük, çakışma kontrolü, otomatik denetim, soft delete |
| Performans | 6 non-clustered index | PK dışındaki arama/filtreleme senaryoları |
| Raporlama | 9 view | Gelir, randevu, tedarikçi ve doktor analizleri |

---

## 🗃️ Veritabanı Diyagramı

> Ayrıntılı sürüm, ilişki matrisi ve SSMS'te diyagram oluşturma adımları:
> [`docs/veritabani-diyagrami.md`](docs/veritabani-diyagrami.md)

![DisKlinigiDB ER Diyagramı](docs/veritabani-diyagrami.png)

```mermaid
erDiagram
    HASTALAR {
        int HastaID PK
        char TCKimlikNo UK
        nvarchar Ad
        nvarchar Soyad
        date DogumTarihi
        char Cinsiyet
        varchar Telefon
        bit AktifMi
    }
    TEDAVIKATEGORILERI {
        int KategoriID PK
        nvarchar KategoriAdi UK
        bit AktifMi
    }
    MALZEMETEDARIKCILERI {
        int TedarikciID PK
        nvarchar FirmaAdi UK
        varchar VergiNo UK
        nvarchar Sehir
        bit AktifMi
    }
    TEDAVIHIZMETLERI {
        int HizmetID PK
        int KategoriID FK
        int AnaTedarikciID FK
        nvarchar HizmetAdi
        decimal BirimFiyat
        smallint TahminiSureDk
    }
    TEDAVIKAYITLARI {
        int TedaviID PK
        int HastaID FK
        int HizmetID FK
        int DoktorID FK
        nvarchar DoktorAdSoyad
        datetime2 TedaviTarihi
        tinyint Adet
        decimal BirimFiyat
        decimal ToplamTutar
        varchar OdemeDurumu
    }
    RANDEVULAR {
        int RandevuID PK
        int HastaID FK
        int HizmetID FK
        int DoktorID FK
        nvarchar DoktorAdSoyad
        datetime2 RandevuTarihi
        smallint SureDk
        varchar Durum
        bit SilindiMi
    }
    DOKTORLAR {
        int DoktorID PK
        nvarchar AdSoyad UK
        bit AktifMi
    }
    KULLANICILAR {
        int KullaniciID PK
        nvarchar KullaniciAdi UK
        varbinary SifreHash
        varchar Rol
        bit AktifMi
        datetime2 OlusturmaTarihi
    }
    DENETIMKAYITLARI {
        bigint DenetimID PK
        nvarchar TabloAdi
        varchar IslemTipi
        int KayitID
        datetime2 IslemTarihi
    }

    HASTALAR ||--o{ TEDAVIKAYITLARI : "tedavi görür"
    HASTALAR ||--o{ RANDEVULAR : "randevu alır"
    TEDAVIKATEGORILERI ||--o{ TEDAVIHIZMETLERI : "sınıflandırır"
    MALZEMETEDARIKCILERI ||--o{ TEDAVIHIZMETLERI : "ana tedarikçidir"
    TEDAVIHIZMETLERI ||--o{ TEDAVIKAYITLARI : "uygulanır"
    TEDAVIHIZMETLERI ||--o{ RANDEVULAR : "planlanır"
    DOKTORLAR ||--o{ TEDAVIKAYITLARI : "işlemi yapar"
    DOKTORLAR ||--o{ RANDEVULAR : "randevu verir"
```

> `TedaviKayitlari` ve `Randevular` üzerindeki `DoktorAdSoyad` kolonu **kaldırılmamıştır**;
> eski kayıtların geçmişini korumak ve mevcut view/trigger/raporları bozmamak için `DoktorID` ile
> senkron tutulan tarihsel/uyumluluk kolonu olarak kalmıştır. Yeni kayıtlarda asıl ilişki `DoktorID`
> foreign key'i üzerinden kurulur.

### İlişkilerin özeti

| İlişki | Tür | Anahtar | Açıklama |
|---|---|---|---|
| `Hastalar` → `TedaviKayitlari` | 1 : N | `HastaID` | Bir hastanın birden çok tedavi kaydı olur |
| `Hastalar` → `Randevular` | 1 : N | `HastaID` | Bir hastanın birden çok randevusu olur |
| `TedaviKategorileri` → `TedaviHizmetleri` | 1 : N | `KategoriID` | Her hizmet tek bir kategoriye bağlıdır |
| `MalzemeTedarikcileri` → `TedaviHizmetleri` | 1 : N | `AnaTedarikciID` | Hizmetin temel malzeme tedarikçisi |
| `TedaviHizmetleri` → `TedaviKayitlari` | 1 : N | `HizmetID` | Hizmet, tedavi kaydında uygulanır |
| `TedaviHizmetleri` → `Randevular` | 1 : N | `HizmetID` | Randevu belirli bir hizmet için planlanır |
| `Doktorlar` → `TedaviKayitlari` | 1 : N | `DoktorID` | Tedavi kaydını yapan doktor |
| `Doktorlar` → `Randevular` | 1 : N | `DoktorID` | Randevuyu veren doktor |

> **Not:** `DenetimKayitlari`, trigger'ların ürettiği teknik bir denetim (audit) tablosudur.
> `Kullanicilar` uygulama oturum açma ve rol yetkilendirmesi için eklenen bağımsız tablodur.
> Bu iki tablo iş modelindeki yedi iş tablosuna ek olarak yalnızca izleme/güvenlik amacıyla eklenmiştir;
> tüm iş ilişkileri yukarıdaki yedi iş tablosu üzerinden kuruludur (toplam 9 tablo, 8 FK).

---

## 📚 Tablo Sözlüğü

### 1. `Hastalar`
Kliniğe kayıtlı hastaların kimlik ve iletişim bilgilerini tutar.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `HastaID` | INT | PK, IDENTITY | Hasta kimliği |
| `TCKimlikNo` | CHAR(11) | UNIQUE, CHECK (11 hane, sadece rakam) | T.C. kimlik numarası |
| `Ad`, `Soyad` | NVARCHAR(50) | NOT NULL | Hasta adı ve soyadı |
| `DogumTarihi` | DATE | NULL | Doğum tarihi |
| `Cinsiyet` | CHAR(1) | CHECK (`E` / `K`) | Cinsiyet |
| `Telefon`, `Eposta`, `Adres`, `Sehir` | — | NULL | İletişim bilgileri |
| `KanGrubu`, `AlerjiNotu` | — | NULL | Sağlık notları |
| `KayitTarihi` | DATETIME2 | DEFAULT `SYSDATETIME()` | Kayıt zamanı |
| `AktifMi` | BIT | DEFAULT 1 | Pasif hastalar arşivlenir |

### 2. `TedaviKategorileri`
Tedavi hizmetlerinin sınıflandırıldığı ana kategoriler.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `KategoriID` | INT | PK, IDENTITY | Kategori kimliği |
| `KategoriAdi` | NVARCHAR(80) | UNIQUE, NOT NULL | Kategori adı |
| `Aciklama` | NVARCHAR(250) | NULL | Kategori açıklaması |
| `AktifMi` | BIT | DEFAULT 1 | Kategori aktiflik durumu |

### 3. `MalzemeTedarikcileri`
Tedavi hizmetlerine malzeme sağlayan tedarikçi firmalar.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `TedarikciID` | INT | PK, IDENTITY | Tedarikçi kimliği |
| `FirmaAdi` | NVARCHAR(120) | UNIQUE, NOT NULL | Firma adı |
| `VergiNo` | VARCHAR(10) | UNIQUE, NOT NULL | Vergi numarası |
| `YetkiliKisi`, `Telefon`, `Eposta` | — | NULL | İletişim bilgileri |
| `Adres`, `Sehir`, `VergiDairesi` | — | NULL | Adres bilgileri |
| `SozlesmeTarihi` | DATE | NULL | Sözleşme başlangıcı |
| `AktifMi` | BIT | DEFAULT 1 | Aktiflik durumu |

### 4. `TedaviHizmetleri`
Klinikte sunulan tedavi hizmetlerinin fiyat ve süre bilgileri.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `HizmetID` | INT | PK, IDENTITY | Hizmet kimliği |
| `KategoriID` | INT | FK → `TedaviKategorileri` | Hizmet kategorisi |
| `AnaTedarikciID` | INT | FK → `MalzemeTedarikcileri`, NULL | Temel malzeme tedarikçisi |
| `HizmetAdi` | NVARCHAR(100) | NOT NULL, UNIQUE (`KategoriID`, `HizmetAdi`) | Hizmet adı |
| `BirimFiyat` | DECIMAL(10,2) | CHECK ≥ 0 | Güncel birim fiyat |
| `TahminiSureDk` | SMALLINT | CHECK > 0 | Tahmini işlem süresi |
| `Aciklama`, `AktifMi` | — | — | Açıklama ve durum |

### 5. `TedaviKayitlari`
Gerçekleştirilen tedavi işlemlerini, tutarları ve ödeme durumunu tutar.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `TedaviID` | INT | PK, IDENTITY | Tedavi kaydı kimliği |
| `HastaID` | INT | FK → `Hastalar` | Tedavi edilen hasta |
| `HizmetID` | INT | FK → `TedaviHizmetleri` | Uygulanan hizmet |
| `DoktorID` | INT | FK → `Doktorlar`, NOT NULL | İşlemi yapan doktor (asıl ilişki) |
| `DoktorAdSoyad` | NVARCHAR(80) | NOT NULL (tarihsel) | Doktor adı; `DoktorID` ile senkron tutulan eski/uyumluluk kolonu |
| `TedaviTarihi` | DATETIME2 | DEFAULT `SYSDATETIME()` | İşlem tarihi |
| `Adet` | TINYINT | CHECK 1–20 | Uygulanan adet |
| `BirimFiyat` | DECIMAL(10,2) | CHECK ≥ 0 | İşlem anındaki fiyat (tarihsel kayıt) |
| `IndirimOrani` | DECIMAL(5,2) | CHECK 0–100 | İndirim yüzdesi |
| `ToplamTutar` | DECIMAL(10,2) | COMPUTED PERSISTED | `Adet × BirimFiyat × (1 − İndirim/100)` |
| `OdenenTutar` | DECIMAL(10,2) | CHECK ≥ 0 | Tahsil edilen tutar |
| `OdemeDurumu` | VARCHAR(20) | CHECK | `Bekliyor` / `KismiOdendi` / `Odendi` / `Iptal` |
| `Notlar` | NVARCHAR(300) | NULL | Serbest not |

### 6. `Randevular`
Hasta randevularını, doktor ve durum bilgilerini tutar. Fiziksel silme yerine
`INSTEAD OF DELETE` trigger'ı ile **soft delete** uygulanır.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `RandevuID` | INT | PK, IDENTITY | Randevu kimliği |
| `HastaID` | INT | FK → `Hastalar` | Randevu sahibi hasta |
| `HizmetID` | INT | FK → `TedaviHizmetleri`, NULL | Planlanan hizmet |
| `DoktorID` | INT | FK → `Doktorlar`, NOT NULL | Randevuyu veren doktor (asıl ilişki) |
| `DoktorAdSoyad` | NVARCHAR(80) | NOT NULL (tarihsel) | Doktor adı; `DoktorID` ile senkron tutulan eski/uyumluluk kolonu |
| `RandevuTarihi` | DATETIME2 | NOT NULL | Randevu başlangıcı |
| `SureDk` | SMALLINT | CHECK > 0 | Randevu süresi |
| `Durum` | VARCHAR(20) | CHECK | `Onaylandi` / `Tamamlandi` / `Iptal` / `Gelmedi` |
| `Notlar` | NVARCHAR(300) | NULL | Serbest not |
| `SilindiMi` | BIT | DEFAULT 0 | Soft delete işareti |
| `GuncellemeTarihi` | DATETIME2 | NULL | Son güncelleme zamanı |

### 7. `Doktorlar`
Klinikte çalışan doktorların tekil kayıtları. `TedaviKayitlari` ve `Randevular` bu tabloya
`DoktorID` foreign key'i ile bağlanır.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `DoktorID` | INT | PK, IDENTITY | Doktor kimliği |
| `AdSoyad` | NVARCHAR(80) | UNIQUE, NOT NULL | Doktor adı soyadı |
| `AktifMi` | BIT | DEFAULT 1 | Aktiflik durumu |

### 8. `Kullanicilar`
DisKlinigiDB uygulamasına giriş yapan kullanıcı hesapları. Şifreler **düz metin olarak tutulmaz**.

| Sütun | Tip | Kısıt | Açıklama |
|---|---|---|---|
| `KullaniciID` | INT | PK, IDENTITY | Kullanıcı kimliği |
| `KullaniciAdi` | NVARCHAR(50) | UNIQUE, NOT NULL | Giriş kullanıcı adı |
| `SifreHash` | VARBINARY(32) | NOT NULL | `HASHBYTES('SHA2_256', @Sifre)` ile üretilen özet |
| `Rol` | VARCHAR(20) | CHECK (`Yonetici`, `Doktor`, `Resepsiyon`) | Yetki rolü |
| `AktifMi` | BIT | DEFAULT 1 | Pasif hesaplar giriş yapamaz |
| `OlusturmaTarihi` | DATETIME2(0) | DEFAULT `SYSDATETIME()` | Hesap oluşturma zamanı |

### 9. `DenetimKayitlari` (teknik tablo)
Trigger'ların otomatik yazdığı denetim izi.

| Sütun | Tip | Açıklama |
|---|---|---|
| `DenetimID` | BIGINT PK | Log kimliği |
| `TabloAdi` | NVARCHAR(60) | İşlem gören tablo |
| `IslemTipi` | VARCHAR(10) | `INSERT` / `UPDATE` / `DELETE` |
| `KayitID` | INT | İlgili kaydın PK değeri |
| `Aciklama` | NVARCHAR(400) | İnsan okunur işlem özeti |
| `KullaniciAdi` | NVARCHAR(128) | İşlemi yapan veritabanı kullanıcısı |
| `IslemTarihi` | DATETIME2 | İşlem zamanı |

---

## 🔗 Normalizasyon (3NF) Notları

| Kural | Uygulama |
|---|---|
| **1NF** | Tüm sütunlar atomiktir; tekrarlayan grup veya virgülle ayrılmış liste yoktur. Telefon/adres gibi alanlar tek değer tutar. |
| **2NF** | Her tablonun tek sütunlu surrogate PK'sı vardır; tüm non-key sütunlar tamamen PK'ya bağlıdır. Bileşik anahtar kullanılan yerlerde (`UNIQUE (KategoriID, HizmetAdi)`) yalnızca bütünlük kuralı vardır. |
| **3NF** | Geçişli bağımlılıklar kaldırılmıştır: kategori bilgisi yalnızca `TedaviKategorileri`, tedarikçi bilgisi yalnızca `MalzemeTedarikcileri`, hasta bilgisi yalnızca `Hastalar`, doktor bilgisi yalnızca `Doktorlar` tablosundadır. Tedavi ve randevu kayıtları yalnızca FK taşır. |
| **Doktor normalizasyonu** | `DoktorAdSoyad` serbest metni `Doktorlar.AdSoyad` üzerinden tekilleştirilmiştir; eski kayıtlar `UPDATE ... JOIN` ile `DoktorID`'ye bağlanmış, kolon veri kaybı olmaması için silinmemiştir. |
| **Kullanıcı / rol** | Rol bilgisi yalnızca `Kullanicilar.Rol` sütununda tutulur; CHECK kısıtı `Yonetici`, `Doktor`, `Resepsiyon` değerlerine izin verir. Şifre özeti tek yönlü SHA2_256 hash'idir. |
| **Tarihsel fiyat** | `TedaviKayitlari.BirimFiyat`, işlem anındaki fiyatı saklar. Bu bilinçli bir tasarım tercihidir; hizmet fiyatı sonradan değişse de geçmiş gelir bozulmaz. |
| **Hesaplanan alan** | `ToplamTutar` persisted computed column'dur; uygulama tarafında tutarsız toplam oluşması engellenir. |

### Neden `MalzemeTedarikcileri` → `TedaviHizmetleri`?

Tedarikçi tablosunun iş akışına bağlanması için her hizmete bir **ana malzeme tedarikçisi**
(`AnaTedarikciID`) atanmıştır. Böylece tedarikçi bazlı hizmet/gelir dağılımı raporlanabilir.
İleride çoktan-çoğa malzeme yönetimi gerekirse `Malzemeler` ve `HizmetMalzemeleri` ara
tabloları eklenebilir; mevcut şema bu genişlemeye açıktır.

---

## ⚙️ Kurulum

### Gereksinimler

| Bileşen | Sürüm / Not |
|---|---|
| SQL Server | 2019 veya üzeri (Express sürümü yeterlidir) |
| SSMS / Azure Data Studio | Scriptleri çalıştırmak için (opsiyonel) |
| `sqlcmd` | Komut satırından kurulum için (opsiyonel) |
| .NET Framework | **4.8** (Windows 10/11 ile birlikte gelir) |
| Visual Studio / MSBuild | WinForms uygulamasını derlemek için (VS 2019+ veya Build Tools) |

### Yöntem 1 — `sqlcmd` ile tek komutta kurulum (önerilen)

```powershell
# 1) Depoyu klonlayın veya proje klasörünü açın
# 2) database klasörüne girin
cd database

# Windows kimlik doğrulaması + yerel sertifikaya güven
sqlcmd -S .\SQLEXPRESS -E -C -I -f 65001 -i 00_run_all.sql
```

> `-C`, yerel SQL Server'ın self-signed sertifikasına güvenmek için gereklidir.
> `-f 65001`, Türkçe karakterlerin doğru okunmasını sağlar.

### Yöntem 2 — SSMS ile adım adım

Scriptleri **aşağıdaki sırayla** açıp çalıştırın (`00_run_all.sql` ile aynı sıra):

1. `01_create_database.sql` — veritabanını oluşturur.
2. `02_tables.sql` — tabloları ve kısıtları oluşturur.
3. `03_indexes.sql` — non-clustered index'leri ekler.
4. `05_triggers.sql` — 10 trigger'ı oluşturur.
5. `06_views.sql` — 9 rapor view'ını oluşturur.
6. `07_seed_data.sql` — örnek verileri yükler.
7. `09_report_procedures.sql` — rapor, audit ve dashboard prosedürlerini oluşturur.
8. `10_auth.sql` — `Kullanicilar` tablosunu, giriş prosedürünü ve tek yönetici hesabını (`admin / admin123`) ekler.
9. `11_doctors.sql` — `Doktorlar` tablosunu ekler, mevcut doktor adlarını taşır, `DoktorID` FK'lerini kurar.
10. `04_stored_procedures.sql` — 24 CRUD prosedürünü (doktor alanları dahil) oluşturur.
11. `08_verification.sql` — nesne envanterini ve testleri çalıştırır.

> Sıralama notu: `04_stored_procedures.sql` içindeki tedavi/randevu prosedürleri `DoktorID` ve
> `Doktorlar` nesnelerine başvurduğundan `11_doctors.sql`'den sonra çalıştırılmalıdır.
> `10_auth.sql` ve `11_doctors.sql`, `00_run_all.sql` çalışma listesinin sonuna eklenmiştir.

### Yöntem 3 — Docker (opsiyonel)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=Guclu!Sifre123" \
  -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest

sqlcmd -S localhost,1433 -U sa -P "Guclu!Sifre123" -C -I -f 65001 -i 00_run_all.sql
```

### Yöntem 4 — Windows Forms uygulamasını derleme ve çalıştırma

Uygulama **.NET Framework 4.8** hedefler ve **NuGet bağımlılığı içermez**.
Visual Studio ile `DisKlinigi.WinForms.sln` dosyasını açıp `F5` ile çalıştırabilir veya
komut satırından derleyebilirsiniz:

```powershell
# Visual Studio geliştirici komut istemi (veya MSBuild tam yolu) ile
msbuild .\DisKlinigi.WinForms.sln /p:Configuration=Release

# derlenen uygulamayı başlat
.\DisKlinigi.WinForms\bin\Release\DisKlinigi.WinForms.exe
```

Bağlantı dizesi `DisKlinigi.WinForms\App.config` içindedir; farklı bir sunucu/örnek
kullanıyorsanız yalnızca bu dosyayı düzenlemeniz yeterlidir:

```xml
<connectionStrings>
  <add name="DisKlinigiDB"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=DisKlinigiDB;Integrated Security=True;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

> 🔒 **Kural:** C# tarafında **hiçbir yerde ham SQL metni yoktur** (`SELECT/INSERT/UPDATE/DELETE`
> yazılmaz). Tüm okuma/yazma işlemleri `CommandType.StoredProcedure` ile stored procedure
> çağırır. Raporlar da dahil olmak üzere her ekran `sp_*` prosedürleri üzerinden beslenir.

### Kurulum sonrası kontrol

```sql
USE DisKlinigiDB;
GO

SELECT 'Hastalar' AS Tablo, COUNT(*) AS KayitSayisi FROM dbo.Hastalar
UNION ALL SELECT 'TedaviKategorileri', COUNT(*) FROM dbo.TedaviKategorileri
UNION ALL SELECT 'MalzemeTedarikcileri', COUNT(*) FROM dbo.MalzemeTedarikcileri
UNION ALL SELECT 'TedaviHizmetleri', COUNT(*) FROM dbo.TedaviHizmetleri
UNION ALL SELECT 'TedaviKayitlari', COUNT(*) FROM dbo.TedaviKayitlari
UNION ALL SELECT 'Randevular', COUNT(*) FROM dbo.Randevular
UNION ALL SELECT 'Doktorlar', COUNT(*) FROM dbo.Doktorlar
UNION ALL SELECT 'Kullanicilar', COUNT(*) FROM dbo.Kullanicilar;
```

> Scriptler **tekrar çalıştırılabilir**: `02_tables.sql` mevcut tabloları düşürüp yeniden
> oluşturur, `07_seed_data.sql` dolu veritabanında tekrar veri eklemez; `10_auth.sql` tek
> yönetici hesabını (`admin / admin123`) oluşturur/günceller ve eski çoklu demo hesapları kaldırır;
> `11_doctors.sql` ise mevcut `DoktorID` eşleşmelerini korur.

### Giriş bilgisi (tek hesap)

`10_auth.sql` aşağıdaki tek hesabı SHA2_256 hash'li olarak oluşturur:

| Kullanıcı adı | Şifre | Rol | Yetki |
|---|---|---|---|
| `admin` | `admin123` | `Yonetici` | Tüm ekranlar ve silme dahil tüm CRUD |

> Rol altyapısı (`Yonetici`, `Doktor`, `Resepsiyon`) ve Resepsiyon rolünde silme kısıtı kodda
> korunmaktadır; varsayılan kurulumda yalnızca `admin` hesabı bulunur. Yeni kullanıcılar
> `dbo.sp_Kullanicilar_Insert` ile eklenir; şifre C# tarafında değil, veritabanında
> `HASHBYTES('SHA2_256', @Sifre)` ile hash'lenir.

### Sorun Giderme

| Hata / Durum | Çözüm |
|---|---|
| `SSL Sağlayıcısı: Sertifika zinciri güvenilmeyen bir yetkili tarafından verildi` | `sqlcmd` komutuna `-C` ekleyin |
| `CREATE TABLE failed ... QUOTED_IDENTIFIER` | `sqlcmd` komutuna `-I` ekleyin (computed column için zorunlu) |
| Türkçe karakterler bozuk görünüyor | `-f 65001` kullanın veya scriptleri SSMS ile çalıştırın |
| `:r` ile dosya bulunamadı | Komutu `database` klasöründen çalıştırın |
| `Invalid object name 'dbo.Doktorlar'` veya `Invalid column name 'DoktorID'` | `11_doctors.sql`'i `04_stored_procedures.sql`'den önce çalıştırın |
| Girişte "Kullanıcı adı veya şifre hatalı" | `10_auth.sql`'in çalıştığını ve `admin / admin123` bilgilerinin doğru yazıldığını kontrol edin |
| SSMS'te **Database Diagrams** görünmüyor | Yeni SSMS sürümlerinde kaldırıldı; Mermaid diyagramını kullanın |

---

## 🧩 Nesne Envanteri

### Stored Procedure'ler (24 çekirdek CRUD + 4 kullanıcı CRUD + 4 doktor CRUD + 1 giriş + 1 saat ızgarası + 1 otomatik tedavi + 11 rapor/yardımcı = 46)

| Tablo | Insert | Select | Update | Delete |
|---|---|---|---|---|
| `Hastalar` | `sp_Hastalar_Insert` | `sp_Hastalar_Select` | `sp_Hastalar_Update` | `sp_Hastalar_Delete` |
| `TedaviKategorileri` | `sp_TedaviKategorileri_Insert` | `sp_TedaviKategorileri_Select` | `sp_TedaviKategorileri_Update` | `sp_TedaviKategorileri_Delete` |
| `MalzemeTedarikcileri` | `sp_MalzemeTedarikcileri_Insert` | `sp_MalzemeTedarikcileri_Select` | `sp_MalzemeTedarikcileri_Update` | `sp_MalzemeTedarikcileri_Delete` |
| `TedaviHizmetleri` | `sp_TedaviHizmetleri_Insert` | `sp_TedaviHizmetleri_Select` | `sp_TedaviHizmetleri_Update` | `sp_TedaviHizmetleri_Delete` |
| `TedaviKayitlari` | `sp_TedaviKayitlari_Insert` | `sp_TedaviKayitlari_Select` | `sp_TedaviKayitlari_Update` | `sp_TedaviKayitlari_Delete` |
| `Randevular` | `sp_Randevular_Insert` | `sp_Randevular_Select` | `sp_Randevular_Update` | `sp_Randevular_Delete` |
| `Kullanicilar` (10_auth) | `sp_Kullanicilar_Insert` | `sp_Kullanicilar_Select` | `sp_Kullanicilar_Update` | `sp_Kullanicilar_Delete` |
| `Doktorlar` (11_doctors) | `sp_Doktorlar_Insert` | `sp_Doktorlar_Select` | `sp_Doktorlar_Update` | `sp_Doktorlar_Delete` |

Ek olarak **`sp_Kullanici_Giris`** (`10_auth.sql`) kullanıcı adı + şifre doğrulamasını yapar;
başarıda `KullaniciID`, `KullaniciAdi`, `Rol` döndürür, başarısızlıkta `THROW` ile Türkçe hata verir.
**`sp_Randevular_TedaviKaydiOlustur`** `Tamamlandi` durumundaki randevu için hizmetin birim
fiyatıyla tek seferlik tedavi kaydı oluşturur; **`sp_Randevular_UygunSaatler`** randevu saat
ızgarasını, **`sp_DenetimKayitlari_Select`** denetim kayıtlarını, **`sp_Dashboard_Ozet`** dashboard
özetini döndürür.

> `sp_TedaviKayitlari_Insert/_Update` ve `sp_Randevular_Insert/_Update` yeni `@DoktorID INT = NULL`
> parametresini kabul eder. Eski çağrıların bozulmaması için mevcut `@DoktorAdSoyad` parametresi
> korunmuştur; yalnızca ad gönderilirse prosedür `Doktorlar` tablosunda eşleştirir, yoksa oluşturur
> ve her iki kolonu senkron yazar. `Select` prosedürleri hem `DoktorID` hem `DoktorAdSoyad` döndürür.
>
> **Randevu saat ızgarası:** `sp_Randevular_UygunSaatler @Tarih DATE, @DoktorID INT = NULL,
> @SureDk SMALLINT = 30, @RandevuID INT = NULL` 15 dilim (`08:30`–`11:30`, `13:00`–`16:30`,
> 30 dk arayla) ve her biri için `Dolu` bilgisini döndürür. Pazar günleri 0 satır döner (klinik
> kapalı). Bir dilim; süre öğle arasına (12:00–13:00) veya kapanışa (17:00) taşıyorsa ya da aynı
> doktorun aktif randevusuyla (`SilindiMi = 0`, `Durum NOT IN ('Iptal','Gelmedi')`) çakışıyorsa
> doludur. `@RandevuID` güncellemede kaydın kendisini hariç tutar.
> `sp_Randevular_Insert/_Update` grid dışı saati (50512), Pazar gününü (50511), süre sığmıyorsa
> (50513) ve süre ≤ 0 ise (50514) reddeder; doktor çakışmasını trigger (`50021`/`50022`) engeller.
> `sp_Hastalar_Select` artık `HastaEtiket` (TC'li etiket) döndürmez; hasta seçim listeleri
> yalnızca `HastaAdSoyad` gösterir.

Tüm prosedürler `TRY...CATCH` ve `THROW` ile hata yönetimi yapar; anlamlı Türkçe hata
mesajları döndürür. Insert prosedürleri yeni kaydın PK değerini `OUTPUT` parametresiyle verir.
Update prosedürlerinde `NULL` geçilen alanlar mevcut değeri korur.

### Trigger'lar (10)

| # | Trigger | Tablo | Tür | Görev |
|:-:|---|---|---|---|
| 1 | `TR_Hastalar_AfterInsert` | `Hastalar` | AFTER INSERT | Yeni hasta kaydını denetime yazar |
| 2 | `TR_Hastalar_AfterUpdate` | `Hastalar` | AFTER UPDATE | Gelecek randevusu olan hastanın pasife alınmasını engeller + denetim |
| 3 | `TR_Hastalar_AfterDelete` | `Hastalar` | AFTER DELETE | Silinen hastayı denetime yazar |
| 4 | `TR_TedaviKayitlari_AfterInsert` | `TedaviKayitlari` | AFTER INSERT | Ödenen tutar > toplam tutar kontrolü + denetim |
| 5 | `TR_TedaviKayitlari_AfterUpdate` | `TedaviKayitlari` | AFTER UPDATE | Tutar tutarlılığı + eski/yeni değer denetimi |
| 6 | `TR_TedaviKayitlari_AfterDelete` | `TedaviKayitlari` | AFTER DELETE | Silinen tedavi kaydını denetime yazar |
| 7 | `TR_Randevular_AfterInsert` | `Randevular` | AFTER INSERT | Doktor saat çakışması ve pasif hasta kontrolü + denetim |
| 8 | `TR_Randevular_AfterUpdate` | `Randevular` | AFTER UPDATE | Çakışma kontrolü (kendisi hariç) + durum değişimi denetimi |
| 9 | `TR_Randevular_InsteadOfDelete` | `Randevular` | **INSTEAD OF DELETE** | Fiziksel silme yerine `SilindiMi = 1` soft delete + denetim |
| 10 | `TR_TedaviHizmetleri_AfterUpdate` | `TedaviHizmetleri` | AFTER UPDATE | Hizmet fiyatı / süresi değişimini denetime yazar (bonus) |

> Not: 9 numaralı `INSTEAD OF DELETE` trigger'ı, silme isteğini `Durum = 'Iptal'` ve
> `SilindiMi = 1` güncellemesine dönüştürür. Bu güncelleme 8 numaralı AFTER UPDATE
> trigger'ını tetiklediği için hem `UPDATE` hem `DELETE` denetim kaydı oluşur.

### Non-Clustered Index'ler (6 — 3 tablo)

| Tablo | Index | Sütunlar | Amaç |
|---|---|---|---|
| `Hastalar` | `IX_Hastalar_Soyad_Ad` | `(Soyad, Ad) INCLUDE (...)` | Ada göre arama / sıralama |
| `Hastalar` | `IX_Hastalar_Telefon` | `(Telefon) WHERE Telefon IS NOT NULL` | Telefonla hasta bulma |
| `TedaviKayitlari` | `IX_TedaviKayitlari_Hasta_Tarih` | `(HastaID, TedaviTarihi DESC) INCLUDE (...)` | Hasta tedavi geçmişi |
| `TedaviKayitlari` | `IX_TedaviKayitlari_Tarih` | `(TedaviTarihi) INCLUDE (...)` | Tarih aralığı raporları |
| `Randevular` | `IX_Randevular_RandevuTarihi` | `(RandevuTarihi) INCLUDE (...)` | Günlük randevu listesi |
| `Randevular` | `IX_Randevular_Hasta_Durum` | `(HastaID, Durum) INCLUDE (...)` | Hasta bazlı randevu durumu |

### View'lar (9)

| View | Rapor / Analiz |
|---|---|
| `vw_EnPahaliTedaviHizmetleri` | En pahalı 10 tedavi hizmeti ve tedarikçisi |
| `vw_EnCokRandevuAlanHastalar` | Randevusu olan tüm hastalar; randevu sayısına göre sıralı |
| `vw_EnCokTedaviAlanHastalar` | Tedavi kaydı olan tüm hastalar; tedavi sayısına göre sıralı |
| `vw_KategoriBazliGelir` | Kategori bazlı brüt gelir, indirim, net gelir, tahsilat |
| `vw_TedarikciBazliHizmetDagilimi` | Tedarikçi bazlı hizmet ve gelir dağılımı |
| `vw_AylikGelirTrendi` | Aylık gelir / tahsilat / kalan bakiye trendi |
| `vw_RandevuDurumOzeti` | Randevu durumlarının adet ve yüzde dağılımı |
| `vw_DoktorPerformansi` | Doktor bazlı tedavi, hasta, gelir ve randevu sayısı |
| `vw_HastaTedaviOzeti` | Hasta bazlı 360° tedavi ve bakiye özeti |

---

## 🚀 Örnek Kullanım

### Hasta ekleme ve arama

```sql
DECLARE @YeniHastaID INT;

EXEC dbo.sp_Hastalar_Insert
     @TCKimlikNo = '12345678901',
     @Ad         = N'Ayşe',
     @Soyad      = N'Yılmaz',
     @DogumTarihi= '1990-05-14',
     @Cinsiyet   = 'K',
     @Telefon    = '05321234567',
     @Eposta     = N'ayse@example.com',
     @Sehir      = N'Ankara',
     @YeniHastaID= @YeniHastaID OUTPUT;

EXEC dbo.sp_Hastalar_Select @HastaID = @YeniHastaID;
EXEC dbo.sp_Hastalar_Select @Arama   = N'Ayşe';
```

### Tedavi kaydı oluşturma

```sql
DECLARE @TedaviID INT;

EXEC dbo.sp_TedaviKayitlari_Insert
     @HastaID      = 1,
     @HizmetID     = 4,
     @DoktorID     = 2,
     @Adet         = 1,
     @IndirimOrani = 10,
     @OdenenTutar  = 500,
     @Notlar       = N'Kontrol randevusu sonrası',
     @YeniTedaviID = @TedaviID OUTPUT;
```

### Randevu oluşturma ve soft delete

```sql
EXEC dbo.sp_Randevular_UygunSaatler
     @Tarih    = '2027-01-15',
     @DoktorID = 4,
     @SureDk   = 30;

DECLARE @RandevuID INT;

EXEC dbo.sp_Randevular_Insert
     @HastaID      = 1,
     @HizmetID     = 1,
     @DoktorID     = 4,
     @RandevuTarihi= '2027-01-15 10:00:00',
     @SureDk       = 30,
     @Durum        = 'Onaylandi',
     @YeniRandevuID= @RandevuID OUTPUT;

EXEC dbo.sp_Randevular_Delete @RandevuID = @RandevuID;
```

> Geriye dönük uyumluluk: `@DoktorID` yerine yalnızca `@DoktorAdSoyad = N'Dr. Selin Aksoy'`
> gönderen eski çağrılar da çalışmaya devam eder; prosedür doktoru `Doktorlar` tablosunda bulur
> (yoksa ekler) ve `DoktorID` ile `DoktorAdSoyad` alanlarını birlikte yazar.

### Doktor ve kullanıcı işlemleri

```sql
EXEC dbo.sp_Doktorlar_Select;

DECLARE @YeniDoktorID INT;
EXEC dbo.sp_Doktorlar_Insert
     @AdSoyad      = N'Dr. Ayşe Kaya',
     @YeniDoktorID = @YeniDoktorID OUTPUT;

EXEC dbo.sp_Kullanici_Giris
     @KullaniciAdi = N'admin',
     @Sifre        = N'admin123';
```

### Rapor view'ları

```sql
SELECT * FROM dbo.vw_EnPahaliTedaviHizmetleri;
SELECT * FROM dbo.vw_EnCokRandevuAlanHastalar;
SELECT * FROM dbo.vw_EnCokTedaviAlanHastalar;
SELECT * FROM dbo.vw_KategoriBazliGelir ORDER BY NetGelir DESC;
SELECT * FROM dbo.vw_TedarikciBazliHizmetDagilimi;
SELECT * FROM dbo.vw_AylikGelirTrendi ORDER BY DonemBaslangic DESC;
SELECT * FROM dbo.vw_RandevuDurumOzeti;
SELECT * FROM dbo.vw_DoktorPerformansi;
SELECT * FROM dbo.vw_HastaTedaviOzeti ORDER BY KalanBakiye DESC;
```

---

## 🖥️ Windows Forms Arayüzü

Kurumsal klinik temasına sahip masaüstü uygulama, açılışta giriş ekranı ile başlar; oturum açtıktan
sonra veritabanındaki **6 çekirdek iş tablosunu** yönetir. Tüm ekranlar `sp_*` stored procedure'leri
ile çalışır; C# içinde ham SQL yoktur. Arayüz, satış otomasyonu hissi veren lacivert–turkuaz palet,
kart tabanlı dashboard, ikonlu butonlar ve yüksek DPI uyumlu ölçekleme ile tasarlanmıştır.

### Giriş ekranı ve roller

Uygulama başlatıldığında ilk olarak `LoginForm` açılır (`Program.cs` → `ShowDialog`). Kullanıcı adı
ve şifre `sp_Kullanici_Giris` prosedürüne iletilir; prosedür şifreyi `HASHBYTES('SHA2_256', ...)`
ile karşılaştırır. Giriş başarılıysa `AuthSession` (`KullaniciID`, `KullaniciAdi`, `Rol`) doldurulur
ve ana ekran açılır. Yanlış bilgide form içinde Türkçe hata mesajı gösterilir, pencere kapatılırsa
uygulama hiçbir ekran açmadan sonlanır.

| Öğe | Davranış |
|---|---|
| Kullanıcı adı / şifre | Zorunlu alanlar; şifre girişi maskelenir (`UseSystemPasswordChar`) |
| **Giriş Yap** | `sp_Kullanici_Giris` çağrısı; başarıda `Rol` + `KullaniciID` döner |
| Hatalı giriş | "Kullanıcı adı veya şifre hatalı ya da hesap pasif." mesajı `Theme.Danger` renginde gösterilir |
| İptal / pencereyi kapatma | `ShowDialog` sonucu `OK` değilse uygulama kapanır |
| Ana ekran başlığı | Sağ altta `Oturum: <kullanıcı> • Rol: <rol>` bilgisi gösterilir |
| `Resepsiyon` rolü | Yönetim formlarındaki **Sil** butonu devre dışı bırakılır; `OnDelete` ayrıca yetki kontrolü yapar (silme kodu korunur) |
| `Yonetici` / `Doktor` | Tüm ekranlarda tam CRUD (silme dahil) kullanılabilir |

Varsayılan giriş bilgisi: `admin / admin123` (Yönetici). Rol altyapısı (`Yonetici`, `Doktor`,
`Resepsiyon`) ve Resepsiyon rolünde silme kısıtı kodda korunmaktadır; kurulumda tek hesap bulunur.

![Giriş ekranı](docs/ekranlar/10-giris.png)

### Ana ekran — Dashboard

![Ana ekran](docs/ekranlar/01-ana-ekran.png)

| Bölüm | İçerik |
|---|---|
| Üst başlık | Diş logosu, sistem adı, **Yenile** ve **Raporlar / İstatistikler** butonları; sağ altta oturum kullanıcısı ve rolü |
| KPI kartları | Aktif hasta, bugünkü randevu, gelecek randevu, toplam tedavi, aylık gelir, kalan bakiye (`sp_Dashboard_Ozet`) |
| Modül kartları | 3 × 2 düzende 6 iş tablosu; ikon, açıklama, hover efekti ve **Yönet →** bağlantısı |
| Rapor bandı | 9 analiz view'ına giriş (**Raporları Aç**) |
| Alt bilgi | Canlı bağlantı durumu (`.\SQLEXPRESS / DisKlinigiDB`) ve nesne sayıları |

### Modül yönetim formları

Her modül kendi formunda açılır ve **ayrı butonlarla** dört CRUD işlemini sunar:

| Form | Tablo | Butonlar | Ek Özellik |
|---|---|---|---|
| **Hastalar** | `Hastalar` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Trigger test merkezi (3 test) + **Hasta Detayı** |
| **Hasta Detayı** | `Hastalar` + `Randevular` + `TedaviKayitlari` | 🔄 Yenile · ✖️ Kapat | Profil, özet KPI'lar, randevu ve tedavi sekmeleri |
| **Tedavi Hizmetleri** | `TedaviHizmetleri` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Kategori + tedarikçi açılır listeleri |
| **Malzeme Tedarikçileri** | `MalzemeTedarikcileri` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Vergi / sözleşme alanları |
| **Tedavi Kayıtları** | `TedaviKayitlari` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Doktor açılır listesi (`sp_Doktorlar_Select`), trigger test merkezi (3 test) |
| **Randevular** | `Randevular` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | 30 dk'lık dolu/boş saat ızgarası, doktor açılır listesi, trigger test merkezi + "Silinenleri göster" |
| **Tedavi Kategorileri** | `TedaviKategorileri` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Hizmet sayısı / gelir özeti kolonları |

> **Doktor alanı:** Tedavi Kayıtları ve Randevular formlarında eski serbest metin kutusu yerine
> `Doktorlar` tablosundan beslenen bir **ComboBox** kullanılır. Seçilen `DoktorID` Insert/Update
> prosedürlerine gönderilir; eski kayıtlar `DoktorID` üzerinden eşleşerek açılır listede seçili gelir
> ve grid'de tarihsel `DoktorAdSoyad` görünmeye devam eder. `sp_Doktorlar_Select` varsayılan olarak
> yalnızca **aktif** doktorları döndürür; trigger testlerinin oluşturduğu `Dr. Trigger Test ...`
> kayıtları açılır listelerde görünmez (tümü için `@TumDoktorlar = 1`). `Resepsiyon` rolünde **Sil**
> butonu tüm yönetim formlarında pasif (gri) görünür.
>
> **Hasta seçimi ve arama:** Hasta alanları (Randevular, Tedavi Kayıtları) yazdıkça filtrelenen bir
> **Lookup ComboBox**'tır; listede TC kimlik numarası yerine yalnızca **Ad Soyad** görünür. Hastalar
> listesinde TC kolonu durur; yalnızca `HastaEtiket` ve `HastaAdSoyad` yardımcı kolonları grid'de
> gösterilmez. Randevular grid'inde `HastaID` kolonu gizlenir; hasta bilgisi yalnızca `HastaAdSoyad`
> kolonunda ad soyad olarak görünür.
>
> **Randevu saati seçimi:** Randevular formunda tarih ve doktor seçildiğinde **Randevu Saati**
> ızgarası `sp_Randevular_UygunSaatler` ile dolar: 5 sütun × 3 satır, 30 dk'lık dilimler
> (08:30–11:30, 13:00–16:30; öğle arası 12:00–13:00, kapanış 17:00). Boş dilimler beyaz ve
> tıklanabilir, **Dolu** dilimler gri ve devre dışıdır (seçilemez). Pazar günleri "klinik kapalıdır"
> mesajı gösterilir. Süre değişince doluluk yeniden hesaplanır; seçili saat hâlâ boşsa korunur.
> Seçilen gün + saat kayıt sırasında `DATETIME2` olarak birleştirilir.
>
> **Randevu durumu ve otomatik tedavi kaydı:** Randevu formundaki Durum listesi `Onaylandi`,
> `Tamamlandi`, `Iptal` ve `Gelmedi` seçeneklerinden oluşur; `Planlandi` listeden kaldırılmıştır
> (eski kayıtlar `Onaylandi` olarak güncellenmiştir). Bir randevu `Tamamlandi` olarak
> kaydedildiğinde `sp_Randevular_TedaviKaydiOlustur` çalışır ve hizmetin birim fiyatıyla,
> `Adet = 1`, `OdemeDurumu = 'Bekliyor'` olarak Tedavi Kayıtları'na otomatik kayıt ekler; aynı
> randevu için ikinci kez kayıt oluşturulmaz.

Ortak form yapısı:

1. **Başlık** — modül adı, açıklama ve sağda işlem durumu ("Hazır", "Kayıt eklendi (ID: 12)"…).
2. **Araç çubuğu** — `Ara` kutusu, **Ara**, **Yenile**, kayıt sayacı, **Yeni Kayıt**.
3. **Veri tablosu** — `DataGridView`, seçili satır editöre taşınır, arama vurgulanır.
4. **Kayıt bilgileri** — alan bazlı doğrulama (`*` zorunlu), açılır listeler, tarih seçiciler.
5. **CRUD butonları** — ➕ **Ekle**, ✏️ **Güncelle**, 🗑️ **Sil** (silme kırmızı ton).
6. **Trigger test merkezi** — yalnızca `Hastalar`, `TedaviKayitlari` ve `Randevular` formlarında.

Tutar kolonları listede `1.234,56 TL` biçiminde gösterilir: `BirimFiyat` (Tedavi Hizmetleri,
Tedavi Kayıtları), `IndirimOrani`, `ToplamTutar`, `OdenenTutar`, `KalanTutar` (Tedavi Kayıtları)
ve `ToplamGelir` (Malzeme Tedarikçileri, Tedavi Kategorileri).

![Hastalar formu](docs/ekranlar/02-hastalar.png)

![Tedavi Hizmetleri formu](docs/ekranlar/04-tedavi-hizmetleri.png)

![Malzeme Tedarikçileri formu](docs/ekranlar/05-malzeme-tedarikcileri.png)

![Tedavi Kayıtları formu](docs/ekranlar/06-tedavi-kayitlari.png)

![Randevular formu](docs/ekranlar/07-randevular.png)

![Tedavi Kategorileri formu](docs/ekranlar/08-tedavi-kategorileri.png)

### Hasta Detay Ekranı

Hastalar formunda bir hasta seçilip **Hasta Detayı** butonuna basıldığında veya satıra
**çift tıklandığında** salt okunur detay ekranı açılır. Ekran `sp_Hastalar_Select`,
`sp_Randevular_Select` ve `sp_TedaviKayitlari_Select` prosedürlerini kullanır; yeni SQL nesnesi
gerektirmez.

| Bölüm | İçerik |
|---|---|
| Başlık | Hasta adı, **AKTİF / PASİF** durum rozeti, hasta numarası ve TC kimlik numarası; sağda **Yenile** ve **Kapat** butonları |
| Profil kartı | Telefon, e-posta, doğum tarihi + yaş, cinsiyet, kan grubu, şehir, kayıt tarihi, adres ve alerji notu |
| Özet kartları | Aktif randevu sayısı, gelecek randevu sayısı (`Planlandi` / `Onaylandi`), tedavi kaydı sayısı, toplam tahsilat ve kalan bakiye (TL) |
| Randevular sekmesi | Tarih/saat, bitiş, hizmet, doktor, süre, durum ve notlar; **Silinenleri göster** seçeneğiyle soft delete kayıtları |
| Tedavi Kayıtları sekmesi | Tarih/saat, kategori, hizmet, doktor, adet, birim fiyat, indirim, toplam, ödenen, kalan, ödeme durumu ve notlar; tüm tutarlar `1.234,56 TL` biçiminde |

Durum ve ödeme etiketleri renkle vurgulanır; uzun adres ve alerji notları için tam metin ipucu
gösterilir. **Esc** tuşu ekranı kapatır. Detay ekranı veri değiştirmediği için Hastalar listesindeki
arama, seçim ve CRUD davranışları korunur.

### Trigger test merkezi

Trigger bulunan üç tablo için formlara **ek butonlar, açıklama etiketi, renkli günlük
(`RichTextBox`) ve denetim kayıtları tablosu (`DataGridView`)** eklenmiştir. Testler
listede seçili satırı kullanır ve sonucu hem günlüğe hem `DenetimKayitlari` tablosuna yazar.

![Trigger test merkezi](docs/ekranlar/03-hastalar-trigger.png)

| Tablo | Test butonu | Ne yapar? | Beklenen sonuç |
|---|---|---|---|
| `Hastalar` | **Insert → Update → Delete Döngüsü** | Benzersiz TC ile hasta ekler, telefonunu günceller, siler | 3 ayrı denetim kaydı: INSERT, UPDATE, DELETE |
| `Hastalar` | **Pasife Alma Kuralı Testi** | Seçili hastayı pasife alır; gelecek randevusu varsa trigger engeller | Kural devreye girer veya hasta pasife alınır; ardından yeniden aktifleştirilir |
| `TedaviKayitlari` | **Ödenen > Toplam Testi** | Toplam tutarı aşan ödeme ile kayıt eklemeyi dener | Trigger hatası (beklenen hata) günlüğe yeşil ✔ olarak yazılır |
| `TedaviKayitlari` | **Geçerli Ekle → Sil Döngüsü** | Geçerli bir tedavi ekler, sonra siler | INSERT + DELETE denetim kayıtları |
| `Randevular` | **Çakışan Randevu Testi** | Seçili satırdaki hastayla, hafta içi bir güne 10:00'da benzersiz doktor adına 30 dk'lık randevu açar; aynı doktor + saati tekrar eklemeyi dener; test kaydını soft delete ile kapatır | Çakışma trigger'ı hatası (`50021`/`50022`) yakalanır |
| `Randevular` | **Soft Delete Testi (INSTEAD OF DELETE)** | Hafta içi bir güne (14:00) benzersiz doktorla randevu açar ve siler | Kayıt fiziksel silinmez: `SilindiMi = 1`, `Durum = 'Iptal'` doğrulanır |

> Her panelde ayrıca **Denetim Kayıtlarını Yenile** butonu ve son 30 denetim kaydını
> gösteren tablo bulunur; `DenetimID`, `TabloAdi`, `IslemTipi`, `KayitID` ve `Aciklama`
> kolonları canlı güncellenir.

### Raporlar / İstatistikler

![Raporlar ekranı](docs/ekranlar/09-raporlar.png)

Sol taraftaki numaralı listeden 9 rapor seçilir; sağdaki `DataGridView` ilgili
stored procedure'ün çıktısını gösterir. Üstteki araç çubuğunda **Yenile**, **CSV Dışa Aktar**
ve satır sayısı / prosedür adı bilgisi yer alır.

Tutar içeren kolonlar raporda `1.234,56 TL` biçiminde gösterilir: `BirimFiyat`,
`ToplamHarcama`, `OdenenTutar`, `KalanBakiye`, `BrutGelir`, `IndirimTutari`, `NetGelir`,
`TahsilEdilen`, `Tahsilat`, `OrtalamaHizmetFiyati`, `EnDusukFiyat`, `EnYuksekFiyat`,
`TedaviGeliri`, `ToplamGelir`, `OrtalamaTedaviTutari` ve `ToplamTedaviTutari`. Adet, gün ve
yüzde (`Yuzde`) kolonlarına `TL` eklenmez.

| # | Rapor | Stored Procedure |
|:-:|---|---|
| 01 | En Pahalı Tedavi Hizmetleri | `sp_Rapor_EnPahaliHizmetler` |
| 02 | En Çok Randevu Alan Hastalar | `sp_Rapor_EnCokRandevuAlanHastalar` |
| 03 | En Çok Tedavi Alan Hastalar | `sp_Rapor_EnCokTedaviAlanHastalar` |
| 04 | Kategori Bazlı Gelir | `sp_Rapor_KategoriBazliGelir` |
| 05 | Tedarikçi Bazlı Hizmet Dağılımı | `sp_Rapor_TedarikciDagilimi` |
| 06 | Aylık Gelir Trendi | `sp_Rapor_AylikGelirTrendi` |
| 07 | Randevu Durum Özeti | `sp_Rapor_RandevuDurumOzeti` |
| 08 | Doktor Performansı | `sp_Rapor_DoktorPerformansi` |
| 09 | Hasta Tedavi Özeti (360°) | `sp_Rapor_HastaTedaviOzeti` |

**En Çok Tedavi Alan Hastalar** raporu `TedaviKayitlari` tablosundaki tüm kayıtları hasta
bazlı tedavi sayısına göre çoktan aza sıralı listeler ve yalnızca `HastaID`, `HastaAdSoyad`,
`HizmetAdi`, `TedaviSayisi` kolonlarını gösterir; **En Çok Randevu Alan Hastalar** raporu ise
randevusu olan tüm hastaları 10 kayıt sınırı olmadan getirir. Hasta Detayı ekranı yalnızca
**Hastalar** formundaki **Hasta Detayı** butonu veya satıra çift tıklama ile açılır.

### İkon rehberi

Tüm butonlar aksiyonunu anlatan bir ikon taşır. İkonlar harici dosya gerektirmeden
`IconFactory` içinde GDI+ ile vektörel olarak üretilir.

| İkon | Kullanıldığı yer | Anlamı |
|---|---|---|
| 👤 `patient` | Hastalar modülü, doktor performansı | Hasta / kişi |
| 🦷 `service` / `tooth` | Tedavi Hizmetleri, logo | Diş / hizmet |
| 🚚 `supplier` | Malzeme Tedarikçileri | Tedarikçi |
| 📋 `treatment` | Tedavi Kayıtları | Tedavi kaydı |
| 📅 `appointment` | Randevular | Randevu |
| 🏷️ `category` | Tedavi Kategorileri | Kategori |
| 📊 `report` / `dashboard` | Raporlar, KPI | Rapor / gösterge paneli |
| ➕ `add` | Ekle | Yeni kayıt |
| ✏️ `edit` | Güncelle | Düzenle |
| 🗑️ `delete` | Sil | Sil |
| 🔄 `refresh` | Yenile | Yeniden yükle |
| 🔍 `search` | Ara | Arama |
| ⚡ `trigger` | Trigger testleri | Trigger / test |
| 💰 `money` | Gelir raporları | Tutar |
| ⏱️ `clock` | Süre / trend | Zaman |
| ⚠️ `warning` | Kural testleri | Uyarı / beklenen hata |
| ✖️ `close` | Kapat | Ekranı kapat |
| 🔑 `login` | Giriş Yap | Oturum açma |
| 💾 `save` / 📤 `export` / ☰ `list` | Kaydet, CSV, liste | Dosya işlemleri |

### Arayüz teknik yapısı

| Bileşen | Görev |
|---|---|
| `ManagementForm` | 6 formun ortak CRUD motoru: arama, grid, seçim, doğrulama, hata yönetimi; `HiddenColumns`, `CreateEditorExtra`, `OnEditorsSynced`, `RowDoubleClick`, `ValidateExtra`, `AdjustParameters` genişleme noktaları |
| `HastaDetayForm` | Hasta profili, özet KPI kartları, randevu ve tedavi sekmeleri; silinen randevu filtresi ve renkli durum etiketleri |
| `FieldSpec` / `EditorField` | Alan tanımı + uygun editör (metin, sayı, tarih, onay kutusu, açılır liste, yazdıkça filtreleyen `Lookup` ComboBox) |
| `SlotPicker` | Randevular formundaki 15 dilimli (3×5) saat ızgarası; dolu dilimler devre dışı, boş dilimler seçilebilir |
| `TriggerTestPanel` | Trigger test merkezi iskeleti; günlük, aksiyon akışı ve denetim tablosu |
| `AuthSession` | Oturum açan kullanıcının kimliği, adı, rolü ve `CanDelete` yetki kararı |
| `LoginForm` | Tema stillerini kullanan giriş ekranı; `sp_Kullanici_Giris` ile doğrulama |
| `Theme` | Renk paleti, gradyan, yuvarlatılmış kartlar, buton tonları, grid stili |
| `IconFactory` | Harici görsel olmadan üretilen ikonlar (16–150 px ölçeklenebilir) |
| `Db` | `CommandType.StoredProcedure` tabanlı veri erişimi, tipli parametre yardımcıları |
| `Program` | Giriş noktası: önce `LoginForm`, sonra `MainForm`; global hata yakalama ve `%TEMP%\disklinigi-crash.log` günlüğü |

---

## ✅ Doğrulama

`08_verification.sql` aşağıdaki kontrolleri otomatik yapar:

- Tablo satır sayıları ve nesne envanteri (35 CRUD/yardımcı + 11 rapor/yardımcı SP = 46, 10 trigger, 6 index, 9 view)
- `INSERT → UPDATE → DELETE` CRUD döngüsü (transaction içinde, geri alınır)
- `INSTEAD OF DELETE` soft delete davranışı
- Doktor randevu çakışma trigger'ının hata üretmesi (10:00'da 60 dk + 10:30'da 30 dk, grid uyumlu saatlerle)
- Saat ızgarası testi: 15 dilim, Pazar günü 0 satır, ızgara dışı saat (10:15) ve öğle arasına taşan süre (11:30 + 60 dk) reddi
- Tüm rapor view'larından örnek çıktı

### Kurulum test sonuçları

| Kontrol | Beklenen | Sonuç |
|---|---|---|
| Veritabanı oluşturma | `DisKlinigiDB` mevcut | ✅ Oluşturuldu (SQL Server 2025 Express) |
| Tablo sayısı | 7 iş + 1 kullanıcı + 1 denetim tablosu | ✅ 9 |
| Stored procedure | 35 CRUD/yardımcı + 11 rapor/yardımcı | ✅ 46 (24 çekirdek + 4 kullanıcı + 4 doktor CRUD, 1 giriş, 1 saat ızgarası, 1 otomatik tedavi, 9 rapor, 1 audit, 1 dashboard) |
| Trigger | 10 | ✅ 10 (1 `INSTEAD OF DELETE`) |
| Non-clustered index | 6 | ✅ 6 (3 tablo) |
| View | 9 | ✅ 9 |
| Seed verisi | Hasta, hizmet, tedavi, randevu dolu | ✅ 50 hasta (10 çekirdek + 40 ek) / 8 kategori / 5 tedarikçi / 19 hizmet / 18 tedavi / 40 randevu (35 farklı hastada) |
| Randevu saat ızgarası | 30 dk'lık dilimler, dolu/boş, Pazar kapalı | ✅ `sp_Randevular_UygunSaatler` 15 dilim döndürdü; Pazar 0 satır; dolu dilimler grid'de seçilemiyor |
| Izgara doğrulaması | Grid dışı saat / öğle arasına taşan süre reddi | ✅ 50512 ve 50513 hataları alındı; geçerli çakışma 50021/50022 ile trigger'da engellendi |
| CRUD testi | Ekle / oku / güncelle / sil başarılı | ✅ Tüm adımlar başarılı |
| Soft delete testi | `SilindiMi = 1` | ✅ Randevu fiziksel silinmedi |
| Çakışma testi | Beklenen hata mesajı | ✅ "Doktorun bu saat aralığında başka bir randevusu bulunuyor..." |
| `10_auth.sql` | Tablo + giriş + tek yönetici hesabı | ✅ `admin / admin123` SHA2_256 hash'li; `Kullanicilar` satır sayısı 1 |
| Raporlar TL biçimi | Tutar kolonlarında `TL` | ✅ 9 raporda tutar kolonları `1.234,56 TL`; `Yuzde` ve adetler biçimsiz |
| `11_doctors.sql` geçişi | Eski doktor adları `Doktorlar`'a taşınır, `DoktorID` eşleşir | ✅ 4 doktor; 18 tedavi + 14 randevu kaydında `NULL DoktorID = 0` |
| Temiz kurulum (`00_run_all.sql`) | Hatasız tamamlanma | ✅ Yeni test veritabanında `EXIT=0`, doğrulama tamamlandı |
| WinForms derleme | 0 hata | ✅ MSBuild Debug + Release başarılı |
| Giriş ekranı | Uygulama açılışında görünür | ✅ `LoginForm` açıldı, tema/ikon düzeni doğrulandı |
| Hatalı giriş | Türkçe hata mesajı | ✅ "Kullanıcı adı veya şifre hatalı." kırmızı metinle gösterildi |
| Doğru giriş (`admin / admin123`) | Ana ekran + oturum bilgisi | ✅ "Oturum: admin • Rol: Yönetici"; KPI ve modüller yüklendi |
| Giriş iptali | Uygulama kapanır | ✅ Giriş penceresi kapatılınca süreç sonlandı |
| Resepsiyon rolü | Sil butonu pasif | ✅ Kod korunuyor; `Resepsiyon` rolüyle girişte "Sil" gri/pasif ve `OnDelete` engelli (varsayılan kurulumda tek hesap `admin`) |
| Doktor ComboBox | `sp_Doktorlar_Select` ile dolar | ✅ Tedavi Kayıtları ve Randevular formlarında 4 doktor listelendi, mevcut kayıt seçili geldi |
| Doktorlu kayıt | `DoktorID` + `DoktorAdSoyad` birlikte yazılır | ✅ Insert/Update sonrası iki kolon senkron; eski kayıtlar ve `vw_DoktorPerformansi` çalışıyor |
| WinForms arayüzü | KPI + 6 modül kartı + raporlar | ✅ Bağlı; 10 hasta, 4 gelecek randevu, 27.050,00 ₺ aylık gelir |
| 6 yönetim formu | CRUD butonları ve grid | ✅ Açıldı, kayıtlar stored procedure ile listelendi |
| Trigger test merkezi | Günlük + denetim tablosu | ✅ Insert/Update/Delete döngüsü 3 audit kaydı üretti |
| Raporlar ekranı | 9 rapor | ✅ `sp_Rapor_EnPahaliHizmetler` dahil tüm raporlar DataGridView'de dolu |

> Bu tablo, `database/08_verification.sql` çalıştırıldıktan sonra gerçek sonuçlarla
> güncellenmiştir.

---

## 🧠 Tasarım Kararları

| Karar | Gerekçe |
|---|---|
| `Doktorlar` tablosu + `DoktorID` FK'sı; `DoktorAdSoyad` tarihsel kolon | Doktor adları serbest metinden normalize edildi. Veri kaybı ve mevcut trigger/view/rapor kırılmasını önlemek için eski kolon silinmedi; yeni kayıtlarda ve güncellemelerde `DoktorID` ile senkron tutulur. Eski çağrılar `@DoktorAdSoyad` ile geriye dönük uyumludur. |
| `Kullanicilar` + rol tabanlı yetki | Şifreler SHA2_256 hash ile saklanır; roller CHECK kısıtıyla sınırlandırılır. Resepsiyon rolünde silme butonu pasif yapılır, ayrıca sunucu tarafı prosedürler iş kurallarını doğrular. |
| `BirimFiyat` snapshot | Geçmiş gelir raporlarının fiyat değişiminden etkilenmemesi için. |
| Soft delete (`Randevular`) | Randevu geçmişinin ve denetim izinin kaybolmaması için `INSTEAD OF DELETE` kullanıldı. |
| Randevu saat ızgarası | Randevular 30 dk'lık sabit dilimlerle (08:30–12:00, 13:00–17:00; öğle arası 12:00–13:00; Pazar kapalı) planlanır. Doluluk `sp_Randevular_UygunSaatler` ile hesaplanır; kural hem UI'da (dolu dilim tıklanamaz) hem DB'de (SP 50511–50514 + trigger 50021/50022) uygulanır. Pazar kapalı varsayımı klinik takvimine göre değiştirilebilir. |
| `DenetimKayitlari` | Trigger tabanlı otomatik audit; iş modelini kirletmeyen teknik tablo. |
| Persisted computed column | `ToplamTutar` tek kaynaktan hesaplanır, uygulama hatası riski azalır. |
| `THROW` + `TRY...CATCH` | Hatasız, okunabilir ve çağırana anlamlı mesaj döndüren hata yönetimi. |

---

## 🛣️ Yol Haritası (opsiyonel geliştirmeler)

- [x] `Doktorlar` tablosu ve `DoktorID` FK'sı (tamamlandı — `database/11_doctors.sql`)
- [ ] `KlinikSubeleri` tablosu ile çok şubeli yapı
- [ ] `Malzemeler` + `HizmetMalzemeleri` ile çoktan-çoğa malzeme takibi
- [ ] Ödeme hareketleri tablosu ve taksit yönetimi
- [ ] E-posta / SMS randevu hatırlatma entegrasyonu
- [ ] Power BI / Grafana panosu için ek view'lar
- [ ] Row-Level Security ile şube bazlı veri izolasyonu

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.

<div align="center">

**🦷 DisKlinigiDB** — Diş kliniği veri yönetimini tek bir tekrar üretilebilir projede toplar.

</div>


