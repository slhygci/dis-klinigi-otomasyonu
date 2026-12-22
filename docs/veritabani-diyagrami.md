# 🗃️ DisKlinigiDB — Veritabanı Diyagramı

Bu doküman, `DisKlinigiDB` veritabanının varlık-ilişki (ER) modelini, ilişki matrisini
ve SSMS üzerinde diyagram oluşturma adımlarını içerir.

> Ana diyagram **Mermaid** formatındadır ve GitHub / VS Code tarafından doğrudan
> görüntülenir. Aynı diyagram `README.md` içinde de yer alır.

## 0. ER Diyagramı (Görsel)

![DisKlinigiDB ER Diyagramı](veritabani-diyagrami.png)

> Görsel, canlı `DisKlinigiDB` şemasından (9 tablo, 8 FK) üretilmiştir.

---

## 1. ER Diyagramı (Mermaid)

```mermaid
erDiagram
    HASTALAR {
        int HastaID PK "IDENTITY"
        char TCKimlikNo UK "11 hane"
        nvarchar Ad
        nvarchar Soyad
        date DogumTarihi
        char Cinsiyet "E/K"
        varchar Telefon
        nvarchar Eposta
        nvarchar Adres
        nvarchar Sehir
        varchar KanGrubu
        nvarchar AlerjiNotu
        datetime2 KayitTarihi
        bit AktifMi
    }

    TEDAVIKATEGORILERI {
        int KategoriID PK "IDENTITY"
        nvarchar KategoriAdi UK
        nvarchar Aciklama
        bit AktifMi
        datetime2 OlusturmaTarihi
    }

    MALZEMETEDARIKCILERI {
        int TedarikciID PK "IDENTITY"
        nvarchar FirmaAdi UK
        varchar VergiNo UK
        nvarchar YetkiliKisi
        varchar Telefon
        nvarchar Eposta
        nvarchar Adres
        nvarchar Sehir
        nvarchar VergiDairesi
        date SozlesmeTarihi
        bit AktifMi
    }

    TEDAVIHIZMETLERI {
        int HizmetID PK "IDENTITY"
        int KategoriID FK
        int AnaTedarikciID FK "NULL"
        nvarchar HizmetAdi
        nvarchar Aciklama
        decimal BirimFiyat
        smallint TahminiSureDk
        bit AktifMi
        datetime2 OlusturmaTarihi
    }

    TEDAVIKAYITLARI {
        int TedaviID PK "IDENTITY"
        int HastaID FK
        int HizmetID FK
        int DoktorID FK
        nvarchar DoktorAdSoyad "tarihsel"
        datetime2 TedaviTarihi
        tinyint Adet
        decimal BirimFiyat "islem anindaki fiyat"
        decimal IndirimOrani
        decimal ToplamTutar "COMPUTED PERSISTED"
        decimal OdenenTutar
        varchar OdemeDurumu
        nvarchar Notlar
        datetime2 OlusturmaTarihi
    }

    RANDEVULAR {
        int RandevuID PK "IDENTITY"
        int HastaID FK
        int HizmetID FK "NULL"
        int DoktorID FK
        nvarchar DoktorAdSoyad "tarihsel"
        datetime2 RandevuTarihi
        smallint SureDk
        varchar Durum
        nvarchar Notlar
        bit SilindiMi "soft delete"
        datetime2 OlusturmaTarihi
        datetime2 GuncellemeTarihi
    }

    DOKTORLAR {
        int DoktorID PK "IDENTITY"
        nvarchar AdSoyad UK
        bit AktifMi
    }

    KULLANICILAR {
        int KullaniciID PK "IDENTITY"
        nvarchar KullaniciAdi UK
        varbinary SifreHash "SHA2_256"
        varchar Rol "Yonetici/Doktor/Resepsiyon"
        bit AktifMi
        datetime2 OlusturmaTarihi
    }

    DENETIMKAYITLARI {
        bigint DenetimID PK "IDENTITY"
        nvarchar TabloAdi
        varchar IslemTipi "INSERT/UPDATE/DELETE"
        int KayitID
        nvarchar Aciklama
        nvarchar KullaniciAdi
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

> `KULLANICILAR` ve `DENETIMKAYITLARI` iş ilişkisi taşımayan yardımcı/teknik tablolardır
> (toplam 9 tablo, 7 iş tablosu ve 8 FK). `TedaviKayitlari` ile `Randevular` üzerindeki
> `DoktorAdSoyad` kolonu `DoktorID` ile senkron tutulan tarihsel/uyumluluk kolonudur.

---

## 2. İlişki Matrisi

| # | Üst Tablo (1) | Alt Tablo (N) | FK Sütunu | Zorunlu | Silme Davranışı |
|:-:|---|---|---|---|---|
| 1 | `Hastalar` | `TedaviKayitlari` | `HastaID` | Evet | `NO ACTION` (bağlı kayıt varsa silinemez) |
| 2 | `Hastalar` | `Randevular` | `HastaID` | Evet | `NO ACTION` (randevular soft delete) |
| 3 | `TedaviKategorileri` | `TedaviHizmetleri` | `KategoriID` | Evet | `NO ACTION` |
| 4 | `MalzemeTedarikcileri` | `TedaviHizmetleri` | `AnaTedarikciID` | Hayır | `NO ACTION` |
| 5 | `TedaviHizmetleri` | `TedaviKayitlari` | `HizmetID` | Evet | `NO ACTION` |
| 6 | `TedaviHizmetleri` | `Randevular` | `HizmetID` | Hayır | `NO ACTION` |
| 7 | `Doktorlar` | `TedaviKayitlari` | `DoktorID` | Evet | `NO ACTION` |
| 8 | `Doktorlar` | `Randevular` | `DoktorID` | Evet | `NO ACTION` |

### Neden `NO ACTION`?

Klinik verilerde yanlışlıkla veri kaybını önlemek için fiziksel silme yerine kontrollü
silme tercih edilmiştir. Bağlı kaydı olan bir hasta/hizmet/kategori/tedarikçi silinmek
istenirse stored procedure anlamlı bir hata döndürür. Randevularda ise `INSTEAD OF DELETE`
trigger'ı fiziksel silmeyi **soft delete**'e çevirir.

---

## 3. Anahtar ve Kısıt Özeti

| Tablo | Primary Key | Unique | Foreign Key | CHECK |
|---|---|---|---|---|
| `Hastalar` | `HastaID` | `TCKimlikNo` | — | `Cinsiyet IN ('E','K')`, TC 11 hane rakam |
| `TedaviKategorileri` | `KategoriID` | `KategoriAdi` | — | — |
| `MalzemeTedarikcileri` | `TedarikciID` | `FirmaAdi`, `VergiNo` | — | — |
| `TedaviHizmetleri` | `HizmetID` | `(KategoriID, HizmetAdi)` | `KategoriID`, `AnaTedarikciID` | `BirimFiyat >= 0`, `TahminiSureDk > 0` |
| `TedaviKayitlari` | `TedaviID` | — | `HastaID`, `HizmetID`, `DoktorID` | `Adet 1–20`, `BirimFiyat >= 0`, `IndirimOrani 0–100`, `OdenenTutar >= 0`, ödeme durumu listesi |
| `Randevular` | `RandevuID` | — | `HastaID`, `HizmetID`, `DoktorID` | `SureDk > 0`, durum listesi |
| `Doktorlar` | `DoktorID` | `AdSoyad` | — | — |
| `Kullanicilar` | `KullaniciID` | `KullaniciAdi` | — | `Rol IN ('Yonetici','Doktor','Resepsiyon')` |
| `DenetimKayitlari` | `DenetimID` | — | — | `IslemTipi IN ('INSERT','UPDATE','DELETE')` |

---

## 4. Normalizasyon Kontrolü

| Normal Form | Kontrol | Sonuç |
|---|---|---|
| 1NF | Her sütun atomik; tekrarlayan grup yok | ✅ |
| 2NF | Tüm non-key sütunlar tam PK'ya bağımlı | ✅ |
| 3NF | Kategori, tedarikçi ve hasta bilgileri yalnızca kendi tablolarında; geçişli bağımlılık yok | ✅ |

`TedaviKayitlari.ToplamTutar` türetilmiş bir alandır; persisted computed column olarak
tutulması 3NF'i bozmaz çünkü aynı satırdaki `Adet`, `BirimFiyat` ve `IndirimOrani`
değerlerinden deterministik olarak hesaplanır.

---

## 5. SSMS'te Görsel Diyagram Oluşturma

> Bazı yeni SSMS sürümlerinde **Database Diagrams** özelliği kaldırılmıştır. Sürümünüz
> destekliyorsa aşağıdaki adımları izleyin; desteklemiyorsa bu dokümandaki Mermaid
> diyagramı ve `README.md` ana referanstır.

1. SSMS'te `DisKlinigiDB` veritabanına bağlanın.
2. **Object Explorer** → `Databases` → `DisKlinigiDB` → **Database Diagrams** üzerine sağ tıklayın.
3. **New Database Diagram** seçin.
4. İlk kullanımda "diagram support objects" oluşturulmasını onaylayın.
5. Açılan pencerede tüm tabloları seçip **Add** → **Close** yapın.
6. Tabloları yerleştirin, ilişkileri kontrol edin ve **Ctrl + S** ile kaydedin.

Alternatif olarak diyagramı VS Code'da **Markdown Preview Mermaid Support** eklentisiyle
veya GitHub üzerinde doğrudan görüntüleyebilirsiniz.

---

## 6. Hızlı Doğrulama Sorguları

```sql
USE DisKlinigiDB;
GO

SELECT fk.name AS FK,
       OBJECT_NAME(fk.parent_object_id) AS AltTablo,
       OBJECT_NAME(fk.referenced_object_id) AS UstTablo
FROM sys.foreign_keys AS fk
ORDER BY AltTablo, FK;

SELECT t.name AS Tablo, SUM(p.rows) AS KayitSayisi
FROM sys.tables AS t
JOIN sys.partitions AS p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
GROUP BY t.name
ORDER BY t.name;
```
