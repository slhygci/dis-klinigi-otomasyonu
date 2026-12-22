using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;

namespace DisKlinigi.WinForms.UI.Controls
{
    internal sealed class HastalarTriggerPanel : TriggerTestPanel
    {
        public HastalarTriggerPanel(Func<DataRow> rowProvider)
            : base("Hastalar", rowProvider)
        {
            AddAction("Insert → Update → Delete Döngüsü", "add", LifecycleTest);
            AddAction("Pasife Alma Kuralı Testi", "warning", DeactivateTest);
            AddAction("Denetim Kayıtlarını Yenile", "refresh", RefreshAudit);
        }

        private void LifecycleTest()
        {
            Run("Hasta trigger yaşam döngüsü (3 audit kaydı)", delegate
            {
                string tc = UniqueTc();

                SqlParameter yeniId = Db.OutputInt("@YeniHastaID");

                Db.Execute(
                    "sp_Hastalar_Insert",
                    Db.Param("@TCKimlikNo", SqlDbType.Char, tc, 11),
                    Db.NVar("@Ad", "Trigger", 50),
                    Db.NVar("@Soyad", "Testi", 50),
                    Db.Param("@Telefon", SqlDbType.VarChar, "05001112233", 15),
                    Db.NVar("@Sehir", "Test", 50),
                    yeniId);

                int id = Convert.ToInt32(yeniId.Value);
                LogSuccessLine("1/3 INSERT  ✔ Yeni hasta eklendi (ID: " + id + ", TC: " + tc + ").");

                Db.Execute(
                    "sp_Hastalar_Update",
                    Db.Int("@HastaID", id),
                    Db.Param("@Telefon", SqlDbType.VarChar, "05009998877", 15));

                LogSuccessLine("2/3 UPDATE  ✔ Telefon güncellendi; eski/yeni değer denetime yazıldı.");

                Db.Execute("sp_Hastalar_Delete", Db.Int("@HastaID", id));
                LogSuccessLine("3/3 DELETE  ✔ Test hastası silindi; audit kaydı oluştu.");
            });
        }

        private void DeactivateTest()
        {
            Run("Gelecek randevulu hastayı pasife alma kuralı", delegate
            {
                DataRow row = SelectedRow;

                if (row == null)
                {
                    LogWarningLine("⚠ Listeden bir hasta seçin (tercihen gelecek randevusu olan).");
                    return;
                }

                int id = Convert.ToInt32(row["HastaID"]);
                string name = Convert.ToString(row["Ad"]) + " " + Convert.ToString(row["Soyad"]);

                try
                {
                    Db.Execute(
                        "sp_Hastalar_Update",
                        Db.Int("@HastaID", id),
                        Db.Bit("@AktifMi", false));

                    LogSuccessLine("✔ " + name + " pasife alındı; gelecek randevusu olmadığı için trigger engellemedi.");
                    LogInfoLine("↺ Test sonrası hasta yeniden aktifleştiriliyor...");

                    Db.Execute(
                        "sp_Hastalar_Update",
                        Db.Int("@HastaID", id),
                        Db.Bit("@AktifMi", true));

                    LogInfoLine("↺ Hasta yeniden aktifleştirildi.");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50010)
                    {
                        LogSuccessLine("✔ Trigger kuralı devreye girdi (beklenen): " + SqlErrorText(ex));
                    }
                    else
                    {
                        LogErrorLine("✖ Beklenmeyen SQL hatası: " + SqlErrorText(ex));
                    }
                }
            });
        }
    }

    internal sealed class TedaviKayitlariTriggerPanel : TriggerTestPanel
    {
        public TedaviKayitlariTriggerPanel(Func<DataRow> rowProvider)
            : base("TedaviKayitlari", rowProvider)
        {
            AddAction("Ödenen > Toplam Testi (Beklenen Hata)", "warning", OverpayTest);
            AddAction("Geçerli Ekle → Sil Döngüsü", "add", InsertDeleteTest);
            AddAction("Denetim Kayıtlarını Yenile", "refresh", RefreshAudit);
        }

        private void OverpayTest()
        {
            Run("Ödenen tutar toplam tutarı aşarsa trigger engeller", delegate
            {
                DataRow row = SelectedRow;

                if (row == null)
                {
                    LogWarningLine("⚠ Listeden bir tedavi kaydı seçin (HastaID ve HizmetID kaynaktır).");
                    return;
                }

                int hastaId = Convert.ToInt32(row["HastaID"]);
                int hizmetId = Convert.ToInt32(row["HizmetID"]);

                try
                {
                    Db.Execute(
                        "sp_TedaviKayitlari_Insert",
                        Db.Int("@HastaID", hastaId),
                        Db.Int("@HizmetID", hizmetId),
                        Db.NVar("@DoktorAdSoyad", "Dr. Trigger Test", 80),
                        Db.Param("@Adet", SqlDbType.TinyInt, (byte)1),
                        Money("@BirimFiyat", 100m),
                        Money("@OdenenTutar", 500m),
                        Db.NVar("@OdemeDurumu", "Odendi", 20));

                    LogErrorLine("✖ Beklenen hata oluşmadı; trigger engellemedi!");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50011)
                    {
                        LogSuccessLine("✔ Trigger kuralı devreye girdi (beklenen): " + SqlErrorText(ex));
                    }
                    else
                    {
                        LogErrorLine("✖ Beklenmeyen SQL hatası: " + SqlErrorText(ex));
                    }
                }
            });
        }

        private void InsertDeleteTest()
        {
            Run("Tedavi kaydı insert + delete trigger döngüsü", delegate
            {
                DataRow row = SelectedRow;

                if (row == null)
                {
                    LogWarningLine("⚠ Listeden bir tedavi kaydı seçin (HastaID ve HizmetID kaynaktır).");
                    return;
                }

                int hastaId = Convert.ToInt32(row["HastaID"]);
                int hizmetId = Convert.ToInt32(row["HizmetID"]);

                SqlParameter yeniId = Db.OutputInt("@YeniTedaviID");

                Db.Execute(
                    "sp_TedaviKayitlari_Insert",
                    Db.Int("@HastaID", hastaId),
                    Db.Int("@HizmetID", hizmetId),
                    Db.NVar("@DoktorAdSoyad", "Dr. Trigger Test", 80),
                    Db.Param("@Adet", SqlDbType.TinyInt, (byte)1),
                    Money("@BirimFiyat", 250m),
                    Money("@OdenenTutar", 100m),
                    Db.NVar("@OdemeDurumu", "KismiOdendi", 20),
                    yeniId);

                int id = Convert.ToInt32(yeniId.Value);
                LogSuccessLine("1/2 INSERT  ✔ Tedavi eklendi (ID: " + id + "); audit INSERT yazıldı.");

                Db.Execute("sp_TedaviKayitlari_Delete", Db.Int("@TedaviID", id));
                LogSuccessLine("2/2 DELETE  ✔ Tedavi silindi; audit DELETE yazıldı.");
            });
        }
    }

    internal sealed class RandevularTriggerPanel : TriggerTestPanel
    {
        public RandevularTriggerPanel(Func<DataRow> rowProvider)
            : base("Randevular", rowProvider)
        {
            AddAction("Çakışan Randevu Testi", "warning", ConflictTest);
            AddAction("Soft Delete Testi (INSTEAD OF DELETE)", "delete", SoftDeleteTest);
            AddAction("Denetim Kayıtlarını Yenile", "refresh", RefreshAudit);
        }

        private void ConflictTest()
        {
            Run("Aynı doktor + aynı saat: çakışma trigger'ı", delegate
            {
                DataRow row = SelectedRow;

                if (row == null)
                {
                    LogWarningLine("⚠ Listeden bir randevu seçin; hasta bilgisi bu kayıttan alınır.");
                    return;
                }

                int hastaId = Convert.ToInt32(row["HastaID"]);
                string doktor = "Dr. Trigger Test " + DateTime.Now.ToString("HHmmssfff");

                DateTime tarih = NextOpenDay(DateTime.Today.AddDays(30)).AddHours(10);
                SqlParameter ilkId = Db.OutputInt("@YeniRandevuID");

                Db.Execute(
                    "sp_Randevular_Insert",
                    Db.Int("@HastaID", hastaId),
                    Db.NVar("@DoktorAdSoyad", doktor, 80),
                    Dt("@RandevuTarihi", tarih),
                    Db.Param("@SureDk", SqlDbType.SmallInt, (short)30),
                    Db.NVar("@Durum", "Planlandi", 20),
                    ilkId);

                int id = Convert.ToInt32(ilkId.Value);
                LogInfoLine("1/2 Uygun saatte test randevusu oluşturuldu (ID: " + id + ", " + tarih.ToString("dd.MM.yyyy HH:mm") + ").");

                try
                {
                    Db.Execute(
                        "sp_Randevular_Insert",
                        Db.Int("@HastaID", hastaId),
                        Db.NVar("@DoktorAdSoyad", doktor, 80),
                        Dt("@RandevuTarihi", tarih),
                        Db.Param("@SureDk", SqlDbType.SmallInt, (short)30),
                        Db.NVar("@Durum", "Planlandi", 20));

                    LogErrorLine("2/2 ✖ Çakışma engellenmedi (aynı doktor ve saat ikinci kez eklendi).");
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50021 || ex.Number == 50022)
                    {
                        LogSuccessLine("2/2 ✔ Trigger çakışmayı engelledi: " + SqlErrorText(ex));
                    }
                    else
                    {
                        throw;
                    }
                }
                finally
                {
                    Db.Execute("sp_Randevular_Delete", Db.Int("@RandevuID", id));
                }
            });
        }

        private static DateTime NextOpenDay(DateTime day)
        {
            while (day.DayOfWeek == DayOfWeek.Sunday)
            {
                day = day.AddDays(1);
            }

            return day.Date;
        }

        private void SoftDeleteTest()
        {
            Run("Randevu silme: fiziksel silme yerine soft delete", delegate
            {
                DataRow row = SelectedRow;

                if (row == null)
                {
                    LogWarningLine("⚠ Listeden bir randevu seçin; hasta bilgisi bu kayıttan alınır.");
                    return;
                }

                int hastaId = Convert.ToInt32(row["HastaID"]);
                string doktor = "Dr. Trigger Test " + DateTime.Now.ToString("HHmmssfff");
                DateTime tarih = NextOpenDay(DateTime.Today.AddDays(30)).AddHours(14);

                SqlParameter yeniId = Db.OutputInt("@YeniRandevuID");

                Db.Execute(
                    "sp_Randevular_Insert",
                    Db.Int("@HastaID", hastaId),
                    Db.NVar("@DoktorAdSoyad", doktor, 80),
                    Dt("@RandevuTarihi", tarih),
                    Db.Param("@SureDk", SqlDbType.SmallInt, (short)30),
                    Db.NVar("@Durum", "Planlandi", 20),
                    yeniId);

                int id = Convert.ToInt32(yeniId.Value);
                LogInfoLine("1/2 Test randevusu oluşturuldu (ID: " + id + ", " + tarih.ToString("dd.MM.yyyy HH:mm") + ").");

                Db.Execute("sp_Randevular_Delete", Db.Int("@RandevuID", id));

                DataTable check = Db.Query(
                    "sp_Randevular_Select",
                    Db.Int("@RandevuID", id),
                    Db.Bit("@SilindiMi", true));

                if (check.Rows.Count == 1
                    && Convert.ToBoolean(check.Rows[0]["SilindiMi"])
                    && Convert.ToString(check.Rows[0]["Durum"]) == "Iptal")
                {
                    LogSuccessLine("2/2 ✔ INSTEAD OF DELETE çalıştı: kayıt silinmedi, SilindiMi=1 ve Durum=Iptal oldu.");
                }
                else
                {
                    LogErrorLine("2/2 ✖ Soft delete doğrulanamadı; kayıt beklenen durumda değil.");
                }
            });
        }
    }
}
