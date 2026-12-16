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
Forms** masaüstü uygulaması, **3. Normal Form (3NF)** uyumlu altı ilişkili tablo, **24 CRUD stored
procedure**, **11 rapor/yardımcı stored procedure**, **10 trigger** (biri `INSTEAD OF DELETE`),
**6 non-clustered index** ve **9 raporlama view'ı** içerir. Uygulama tamamlanmıştır: dashboard,
6 tablo yönetim formu, trigger test merkezleri ve rapor ekranı çalışır durumdadır.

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

**Genel ilerleme:** `11 / 11` aşama tamamlandı.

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

> Arayüz ilerlemesi de bu tablodan canlı olarak takip edilir. Tüm maddeler tamamlandı:
> **8 / 8** arayüz aşaması ve **11 / 11** veritabanı aşaması **✅ YAPILDI**.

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
│   └── 09_report_procedures.sql     # 9 rapor + audit + dashboard stored procedure'leri
├── DisKlinigi.WinForms/
│   ├── App.config                   # Bağlantı dizesi (.\SQLEXPRESS / DisKlinigiDB)
│   ├── Program.cs                   # Uygulama giriş noktası + hata günlüğü
│   ├── Data/Db.cs                   # Yalnızca stored procedure kullanan veri katmanı
│   └── UI/
│       ├── MainForm.cs              # Dashboard + 6 modül kartı + rapor girişi
│       ├── ReportsForm.cs           # 9 analiz view'ı, CSV dışa aktarma
│       ├── Theme.cs                 # Renk paleti, buton/kart/grid stilleri, ikonlar
│       ├── IconFactory.cs           # GDI+ ile üretilen vektörel ikonlar
│       ├── Controls/                # EditorField, ModuleCard, TriggerTestPanel
│       └── Management/              # 6 tablo yönetim formu + ortak CRUD motoru
└── docs/
    ├── veritabani-diyagrami.md      # Mermaid ER diyagramı + ilişki matrisi
    └── ekranlar/                    # Uygulama ekran görüntüleri (01–09)
```

### Katmanlar

| Katman | Bileşen | Görev |
|---|---|---|
| Veri | 6 iş tablosu + `DenetimKayitlari` | 3NF uyumlu kalıcı veri ve denetim izi |
| Erişim | 24 stored procedure | Parametreli, hatasız CRUD işlemleri |
| İş kuralları | 10 trigger | Bütünlük, çakışma kontrolü, otomatik denetim, soft delete |
| Performans | 6 non-clustered index | PK dışındaki arama/filtreleme senaryoları |
| Raporlama | 9 view | Gelir, randevu, tedarikçi ve doktor analizleri |

---

## 🗃️ Veritabanı Diyagramı

> Ayrıntılı sürüm, ilişki matrisi ve SSMS'te diyagram oluşturma adımları:
> [`docs/veritabani-diyagrami.md`](docs/veritabani-diyagrami.md)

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
        nvarchar DoktorAdSoyad
        datetime2 RandevuTarihi
        smallint SureDk
        varchar Durum
        bit SilindiMi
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
```

### İlişkilerin özeti

| İlişki | Tür | Anahtar | Açıklama |
|---|---|---|---|
| `Hastalar` → `TedaviKayitlari` | 1 : N | `HastaID` | Bir hastanın birden çok tedavi kaydı olur |
| `Hastalar` → `Randevular` | 1 : N | `HastaID` | Bir hastanın birden çok randevusu olur |
| `TedaviKategorileri` → `TedaviHizmetleri` | 1 : N | `KategoriID` | Her hizmet tek bir kategoriye bağlıdır |
| `MalzemeTedarikcileri` → `TedaviHizmetleri` | 1 : N | `AnaTedarikciID` | Hizmetin temel malzeme tedarikçisi |
| `TedaviHizmetleri` → `TedaviKayitlari` | 1 : N | `HizmetID` | Hizmet, tedavi kaydında uygulanır |
| `TedaviHizmetleri` → `Randevular` | 1 : N | `HizmetID` | Randevu belirli bir hizmet için planlanır |

> **Not:** `DenetimKayitlari`, trigger'ların ürettiği teknik bir denetim (audit) tablosudur.
> İş modelindeki altı tabloya ek olarak yalnızca izleme amacıyla eklenmiştir; tüm iş
> ilişkileri yukarıdaki altı tablo üzerinden kuruludur.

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
| `DoktorAdSoyad` | NVARCHAR(80) | NOT NULL | İşlemi yapan doktor |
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
| `DoktorAdSoyad` | NVARCHAR(80) | NOT NULL | Randevulu doktor |
| `RandevuTarihi` | DATETIME2 | NOT NULL | Randevu başlangıcı |
| `SureDk` | SMALLINT | CHECK > 0 | Randevu süresi |
| `Durum` | VARCHAR(20) | CHECK | `Planlandi` / `Onaylandi` / `Tamamlandi` / `Iptal` / `Gelmedi` |
| `Notlar` | NVARCHAR(300) | NULL | Serbest not |
| `SilindiMi` | BIT | DEFAULT 0 | Soft delete işareti |
| `GuncellemeTarihi` | DATETIME2 | NULL | Son güncelleme zamanı |

### 7. `DenetimKayitlari` (teknik tablo)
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
| **3NF** | Geçişli bağımlılıklar kaldırılmıştır: kategori bilgisi yalnızca `TedaviKategorileri`, tedarikçi bilgisi yalnızca `MalzemeTedarikcileri`, hasta bilgisi yalnızca `Hastalar` tablosundadır. Tedavi ve randevu kayıtları yalnızca FK taşır. |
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

Scriptleri **aşağıdaki sırayla** açıp çalıştırın:

1. `01_create_database.sql` — veritabanını oluşturur.
2. `02_tables.sql` — tabloları ve kısıtları oluşturur.
3. `03_indexes.sql` — non-clustered index'leri ekler.
4. `04_stored_procedures.sql` — 24 CRUD prosedürünü oluşturur.
5. `05_triggers.sql` — 10 trigger'ı oluşturur.
6. `06_views.sql` — 9 rapor view'ını oluşturur.
7. `07_seed_data.sql` — örnek verileri yükler.
8. `08_verification.sql` — nesne envanterini ve testleri çalıştırır.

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
UNION ALL SELECT 'Randevular', COUNT(*) FROM dbo.Randevular;
```

> Scriptler **tekrar çalıştırılabilir**: `02_tables.sql` mevcut tabloları düşürüp yeniden
> oluşturur, `07_seed_data.sql` ise dolu veritabanında tekrar veri eklemez.

### Sorun Giderme

| Hata / Durum | Çözüm |
|---|---|
| `SSL Sağlayıcısı: Sertifika zinciri güvenilmeyen bir yetkili tarafından verildi` | `sqlcmd` komutuna `-C` ekleyin |
| `CREATE TABLE failed ... QUOTED_IDENTIFIER` | `sqlcmd` komutuna `-I` ekleyin (computed column için zorunlu) |
| Türkçe karakterler bozuk görünüyor | `-f 65001` kullanın veya scriptleri SSMS ile çalıştırın |
| `:r` ile dosya bulunamadı | Komutu `database` klasöründen çalıştırın |
| SSMS'te **Database Diagrams** görünmüyor | Yeni SSMS sürümlerinde kaldırıldı; Mermaid diyagramını kullanın |

---

## 🧩 Nesne Envanteri

### Stored Procedure'ler (24)

| Tablo | Insert | Select | Update | Delete |
|---|---|---|---|---|
| `Hastalar` | `sp_Hastalar_Insert` | `sp_Hastalar_Select` | `sp_Hastalar_Update` | `sp_Hastalar_Delete` |
| `TedaviKategorileri` | `sp_TedaviKategorileri_Insert` | `sp_TedaviKategorileri_Select` | `sp_TedaviKategorileri_Update` | `sp_TedaviKategorileri_Delete` |
| `MalzemeTedarikcileri` | `sp_MalzemeTedarikcileri_Insert` | `sp_MalzemeTedarikcileri_Select` | `sp_MalzemeTedarikcileri_Update` | `sp_MalzemeTedarikcileri_Delete` |
| `TedaviHizmetleri` | `sp_TedaviHizmetleri_Insert` | `sp_TedaviHizmetleri_Select` | `sp_TedaviHizmetleri_Update` | `sp_TedaviHizmetleri_Delete` |
| `TedaviKayitlari` | `sp_TedaviKayitlari_Insert` | `sp_TedaviKayitlari_Select` | `sp_TedaviKayitlari_Update` | `sp_TedaviKayitlari_Delete` |
| `Randevular` | `sp_Randevular_Insert` | `sp_Randevular_Select` | `sp_Randevular_Update` | `sp_Randevular_Delete` |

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
| `vw_EnCokRandevuAlanHastalar` | En çok randevu alan ilk 10 hasta |
| `vw_EnCokTedaviAlanHastalar` | En çok tedavi alan / en yüksek harcama yapan hastalar |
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
     @DoktorAdSoyad= N'Dr. Selin Aksoy',
     @Adet         = 1,
     @IndirimOrani = 10,
     @OdenenTutar  = 500,
     @Notlar       = N'Kontrol randevusu sonrası',
     @YeniTedaviID = @TedaviID OUTPUT;
```

### Randevu oluşturma ve soft delete

```sql
DECLARE @RandevuID INT;

EXEC dbo.sp_Randevular_Insert
     @HastaID      = 1,
     @HizmetID     = 1,
     @DoktorAdSoyad= N'Dr. Selin Aksoy',
     @RandevuTarihi= '2027-01-15 10:00:00',
     @SureDk       = 30,
     @Durum        = 'Planlandi',
     @YeniRandevuID= @RandevuID OUTPUT;

EXEC dbo.sp_Randevular_Delete @RandevuID = @RandevuID;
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

Kurumsal klinik temasına sahip masaüstü uygulama, veritabanındaki **6 iş tablosunun tamamını**
yönetir. Tüm ekranlar `sp_*` stored procedure'leri ile çalışır; C# içinde ham SQL yoktur.
Arayüz, satış otomasyonu hissi veren lacivert–turkuaz palet, kart tabanlı dashboard,
ikonlu butonlar ve yüksek DPI uyumlu ölçekleme ile tasarlanmıştır.

### Ana ekran — Dashboard

![Ana ekran](docs/ekranlar/01-ana-ekran.png)

| Bölüm | İçerik |
|---|---|
| Üst başlık | Diş logosu, sistem adı, **Yenile** ve **Raporlar / İstatistikler** butonları |
| KPI kartları | Aktif hasta, bugünkü randevu, gelecek randevu, toplam tedavi, aylık gelir, kalan bakiye (`sp_Dashboard_Ozet`) |
| Modül kartları | 3 × 2 düzende 6 iş tablosu; ikon, açıklama, hover efekti ve **Yönet →** bağlantısı |
| Rapor bandı | 9 analiz view'ına giriş (**Raporları Aç**) |
| Alt bilgi | Canlı bağlantı durumu (`.\SQLEXPRESS / DisKlinigiDB`) ve nesne sayıları |

### Modül yönetim formları

Her modül kendi formunda açılır ve **ayrı butonlarla** dört CRUD işlemini sunar:

| Form | Tablo | Butonlar | Ek Özellik |
|---|---|---|---|
| **Hastalar** | `Hastalar` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Trigger test merkezi (3 test) |
| **Tedavi Hizmetleri** | `TedaviHizmetleri` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Kategori + tedarikçi açılır listeleri |
| **Malzeme Tedarikçileri** | `MalzemeTedarikcileri` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Vergi / sözleşme alanları |
| **Tedavi Kayıtları** | `TedaviKayitlari` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Trigger test merkezi (3 test) |
| **Randevular** | `Randevular` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Trigger test merkezi + "Silinenleri göster" |
| **Tedavi Kategorileri** | `TedaviKategorileri` | ➕ Ekle · ✏️ Güncelle · 🗑️ Sil | Hizmet sayısı / gelir özeti kolonları |

Ortak form yapısı:

1. **Başlık** — modül adı, açıklama ve sağda işlem durumu ("Hazır", "Kayıt eklendi (ID: 12)"…).
2. **Araç çubuğu** — `Ara` kutusu, **Ara**, **Yenile**, kayıt sayacı, **Yeni Kayıt**.
3. **Veri tablosu** — `DataGridView`, seçili satır editöre taşınır, arama vurgulanır.
4. **Kayıt bilgileri** — alan bazlı doğrulama (`*` zorunlu), açılır listeler, tarih seçiciler.
5. **CRUD butonları** — ➕ **Ekle**, ✏️ **Güncelle**, 🗑️ **Sil** (silme kırmızı ton).
6. **Trigger test merkezi** — yalnızca `Hastalar`, `TedaviKayitlari` ve `Randevular` formlarında.

![Hastalar formu](docs/ekranlar/02-hastalar.png)

![Tedavi Hizmetleri formu](docs/ekranlar/04-tedavi-hizmetleri.png)

![Malzeme Tedarikçileri formu](docs/ekranlar/05-malzeme-tedarikcileri.png)

![Tedavi Kayıtları formu](docs/ekranlar/06-tedavi-kayitlari.png)

![Randevular formu](docs/ekranlar/07-randevular.png)

![Tedavi Kategorileri formu](docs/ekranlar/08-tedavi-kategorileri.png)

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
| `Randevular` | **Çakışan Randevu Testi** | Seçili randevunun doktor + saatiyle ikinci randevu açar | Çakışma trigger'ı hatası yakalanır |
| `Randevular` | **Soft Delete Testi (INSTEAD OF DELETE)** | Benzersiz doktorla randevu açar ve siler | Kayıt fiziksel silinmez: `SilindiMi = 1`, `Durum = 'Iptal'` doğrulanır |

> Her panelde ayrıca **Denetim Kayıtlarını Yenile** butonu ve son 30 denetim kaydını
> gösteren tablo bulunur; `DenetimID`, `TabloAdi`, `IslemTipi`, `KayitID` ve `Aciklama`
> kolonları canlı güncellenir.

### Raporlar / İstatistikler

![Raporlar ekranı](docs/ekranlar/09-raporlar.png)

Sol taraftaki numaralı listeden 9 rapor seçilir; sağdaki `DataGridView` ilgili
stored procedure'ün çıktısını gösterir. Üstteki araç çubuğunda **Yenile**, **CSV Dışa Aktar**
ve satır sayısı / prosedür adı bilgisi yer alır.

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
| 💾 `save` / 📤 `export` / ☰ `list` | Kaydet, CSV, liste | Dosya işlemleri |

### Arayüz teknik yapısı

| Bileşen | Görev |
|---|---|
| `ManagementForm` | 6 formun ortak CRUD motoru: arama, grid, seçim, doğrulama, hata yönetimi |
| `FieldSpec` / `EditorField` | Alan tanımı + uygun editör (metin, sayı, tarih, onay kutusu, açılır liste) |
| `TriggerTestPanel` | Trigger test merkezi iskeleti; günlük, aksiyon akışı ve denetim tablosu |
| `Theme` | Renk paleti, gradyan, yuvarlatılmış kartlar, buton tonları, grid stili |
| `IconFactory` | Harici görsel olmadan üretilen ikonlar (16–150 px ölçeklenebilir) |
| `Db` | `CommandType.StoredProcedure` tabanlı veri erişimi, tipli parametre yardımcıları |
| `Program` | Giriş noktası, global hata yakalama ve `%TEMP%\disklinigi-crash.log` günlüğü |

---

## ✅ Doğrulama

`08_verification.sql` aşağıdaki kontrolleri otomatik yapar:

- Tablo satır sayıları ve nesne envanteri (24 SP, 10 trigger, 6 index, 9 view)
- `INSERT → UPDATE → DELETE` CRUD döngüsü (transaction içinde, geri alınır)
- `INSTEAD OF DELETE` soft delete davranışı
- Doktor randevu çakışma trigger'ının hata üretmesi
- Tüm rapor view'larından örnek çıktı

### Kurulum test sonuçları

| Kontrol | Beklenen | Sonuç |
|---|---|---|
| Veritabanı oluşturma | `DisKlinigiDB` mevcut | ✅ Oluşturuldu (SQL Server 2025 Express) |
| Tablo sayısı | 6 iş tablosu + 1 denetim tablosu | ✅ 7 |
| Stored procedure | 24 CRUD + 11 rapor/yardımcı | ✅ 35 (24 CRUD, 9 rapor, 1 audit, 1 dashboard) |
| Trigger | 10 | ✅ 10 (1 `INSTEAD OF DELETE`) |
| Non-clustered index | 6 | ✅ 6 (3 tablo) |
| View | 9 | ✅ 9 |
| Seed verisi | Hasta, hizmet, tedavi, randevu dolu | ✅ 10 hasta / 8 kategori / 5 tedarikçi / 19 hizmet / 18 tedavi / 14 randevu |
| CRUD testi | Ekle / oku / güncelle / sil başarılı | ✅ Tüm adımlar başarılı |
| Soft delete testi | `SilindiMi = 1` | ✅ Randevu fiziksel silinmedi |
| Çakışma testi | Beklenen hata mesajı | ✅ "Doktorun bu saat aralığında başka bir randevusu bulunuyor..." |
| WinForms derleme | 0 hata | ✅ MSBuild Debug + Release başarılı |
| Ana ekran | KPI + 6 modül kartı | ✅ Bağlı; 10 hasta, 4 gelecek randevu, 24.550,00 ₺ aylık gelir |
| 6 yönetim formu | CRUD butonları ve grid | ✅ Açıldı, kayıtlar stored procedure ile listelendi |
| Trigger test merkezi | Günlük + denetim tablosu | ✅ Insert/Update/Delete döngüsü 3 audit kaydı üretti |
| Raporlar ekranı | 9 rapor | ✅ `sp_Rapor_EnPahaliHizmetler` dahil tüm raporlar DataGridView'de dolu |

> Bu tablo, `database/08_verification.sql` çalıştırıldıktan sonra gerçek sonuçlarla
> güncellenmiştir.

---

## 🧠 Tasarım Kararları

| Karar | Gerekçe |
|---|---|
| `DoktorAdSoyad` alanı tedavi/randevu tablosunda | Kapsam altı tablo ile sınırlı tutuldu. Gerçek üretimde `Doktorlar` tablosu ve `DoktorID` FK'sı önerilir. |
| `BirimFiyat` snapshot | Geçmiş gelir raporlarının fiyat değişiminden etkilenmemesi için. |
| Soft delete (`Randevular`) | Randevu geçmişinin ve denetim izinin kaybolmaması için `INSTEAD OF DELETE` kullanıldı. |
| `DenetimKayitlari` | Trigger tabanlı otomatik audit; iş modelini kirletmeyen teknik tablo. |
| Persisted computed column | `ToplamTutar` tek kaynaktan hesaplanır, uygulama hatası riski azalır. |
| `THROW` + `TRY...CATCH` | Hatasız, okunabilir ve çağırana anlamlı mesaj döndüren hata yönetimi. |

---

## 🛣️ Yol Haritası (opsiyonel geliştirmeler)

- [ ] `Doktorlar` ve `KlinikSubeleri` tabloları ile çok şubeli yapı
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


