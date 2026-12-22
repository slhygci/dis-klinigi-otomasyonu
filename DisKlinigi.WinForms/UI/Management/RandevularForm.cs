using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;
using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class RandevularForm : ManagementForm
    {
        private CheckBox _showDeleted;
        private SlotPicker _slotPicker;
        private bool _refreshingSlots;

        protected override string ModuleTitle
        {
            get { return "Randevular"; }
        }

        protected override string ModuleDescription
        {
            get { return "30 dk'lık saat dilimleri (08:30-12:00, 13:00-17:00), doktor çakışma kontrolü ve INSTEAD OF DELETE"; }
        }

        protected override string ProcedurePrefix
        {
            get { return "sp_Randevular"; }
        }

        protected override string KeyFieldName
        {
            get { return "RandevuID"; }
        }

        protected override string InsertOutputName
        {
            get { return "@YeniRandevuID"; }
        }

        protected override bool UsesServerSearch
        {
            get { return false; }
        }

        protected override string[] ClientSearchColumns
        {
            get { return new[] { "HastaAdSoyad", "HizmetAdi", "DoktorAdSoyad", "Durum" }; }
        }

        protected override string[] HiddenColumns
        {
            get { return new[] { "HastaID" }; }
        }

        protected override int ToolbarRightWidth
        {
            get { return 590; }
        }

        protected override string DeleteConfirmNote
        {
            get
            {
                return "INSTEAD OF DELETE trigger'ı devreye girer: kayıt fiziksel olarak silinmez, " +
                       "SilindiMi = 1 ve Durum = Iptal yapılır.";
            }
        }

        protected override FieldSpec[] CreateFields()
        {
            FieldSpec sure = FieldSpec.Integer("SureDk", "Süre (dk)", true);
            sure.DefaultText = "30";

            FieldSpec tarih = FieldSpec.Date("RandevuTarihi", "Randevu Tarihi", true);
            tarih.DbType = SqlDbType.DateTime2;

            return new FieldSpec[]
            {
                FieldSpec.Key("RandevuID", "Randevu ID"),
                FieldSpec.Lookup(
                    "HastaID", "Hasta (ad/soyad ile arayın)",
                    "sp_Hastalar_Select", "HastaAdSoyad", "HastaID"),
                FieldSpec.Lookup(
                    "HizmetID", "Hizmet",
                    "sp_TedaviHizmetleri_Select", "HizmetAdi", "HizmetID", false),
                FieldSpec.Lookup(
                    "DoktorID", "Doktor",
                    "sp_Doktorlar_Select", "AdSoyad", "DoktorID"),
                tarih,
                sure,
                FieldSpec.Choice(
                    "Durum", "Durum",
                    new[] { "Onaylandi", "Tamamlandi", "Iptal", "Gelmedi" }),
                FieldSpec.Multiline("Notlar", "Notlar", 300)
            };
        }

        protected override string EditorExtraAfterField
        {
            get { return "RandevuTarihi"; }
        }

        protected override Control CreateEditorExtra()
        {
            _slotPicker = new SlotPicker();

            EditorField tarih = FindEditor("RandevuTarihi");
            EditorField doktor = FindEditor("DoktorID");

            if (tarih != null)
            {
                tarih.ValueChanged += Field_ValueChanged;
            }

            if (doktor != null)
            {
                doktor.ValueChanged += Field_ValueChanged;
            }

            EditorField sure = FindEditor("SureDk");

            if (sure != null && sure.Input != null)
            {
                sure.Input.Leave += delegate { RefreshSlots(null, true); };
            }

            return _slotPicker;
        }

        private void Field_ValueChanged(object sender, EventArgs e)
        {
            RefreshSlots(null, true);
        }

        protected override void OnEditorsSynced()
        {
            if (_slotPicker == null)
            {
                return;
            }

            TimeSpan? time = null;

            if (CurrentKey.HasValue && CurrentRow != null)
            {
                object value = CurrentRow["RandevuTarihi"];

                if (value != null && value != DBNull.Value)
                {
                    time = Convert.ToDateTime(value).TimeOfDay;
                }
            }

            RefreshSlots(time, false);
        }

        private void RefreshSlots(TimeSpan? selectTime, bool preserveSelection)
        {
            if (_slotPicker == null || _refreshingSlots)
            {
                return;
            }

            _refreshingSlots = true;

            try
            {
                DateTime? date = GetDate();

                if (!date.HasValue)
                {
                    _slotPicker.SetMessage("Randevu tarihi seçin.");
                    return;
                }

                if (date.Value.DayOfWeek == DayOfWeek.Sunday)
                {
                    _slotPicker.SetMessage("Pazar günleri klinik kapalıdır. Hafta içi bir gün seçin.");
                    return;
                }

                int? doktorId = GetLookupId("DoktorID");

                if (!doktorId.HasValue)
                {
                    _slotPicker.SetMessage("Doktor seçildiğinde boş/dolu saatler listelenir.");
                    return;
                }

                int sureDk;

                if (!TryGetSure(out sureDk))
                {
                    _slotPicker.SetMessage("Geçerli bir randevu süresi (dk) girin.");
                    return;
                }

                DataTable slots = Db.Query(
                    "sp_Randevular_UygunSaatler",
                    Db.Param("@Tarih", SqlDbType.Date, date.Value),
                    Db.Int("@DoktorID", doktorId.Value),
                    Db.Param("@SureDk", SqlDbType.SmallInt, (short)sureDk),
                    Db.Int("@RandevuID", CurrentKey.HasValue ? (object)CurrentKey.Value : null));

                if (!preserveSelection)
                {
                    _slotPicker.ClearSelection();
                }

                _slotPicker.SetSlots(slots);

                if (selectTime.HasValue)
                {
                    _slotPicker.SelectTime(selectTime.Value);
                }
            }
            catch (Exception ex)
            {
                _slotPicker.SetMessage("Saatler yüklenemedi: " + ex.Message);
            }
            finally
            {
                _refreshingSlots = false;
            }
        }

        protected override Control ValidateExtra(out string error)
        {
            error = null;

            if (_slotPicker == null)
            {
                return null;
            }

            DateTime? date = GetDate();

            if (!date.HasValue)
            {
                error = "Randevu tarihi zorunludur.";
                return FindEditor("RandevuTarihi").Input;
            }

            if (date.Value.DayOfWeek == DayOfWeek.Sunday)
            {
                error = "Pazar günleri klinik kapalıdır. Lütfen hafta içi bir gün seçin.";
                return FindEditor("RandevuTarihi").Input;
            }

            RefreshSlots(_slotPicker.SelectedTime, true);

            if (!_slotPicker.HasSelection)
            {
                error = "Randevu saati seçmelisiniz. Listeden boş bir saat dilimine tıklayın (dolu saatler seçilemez).";
                return _slotPicker;
            }

            return null;
        }

        protected override void OnAfterSave(int key, bool isUpdate)
        {
            if (!string.Equals(GetDurum(), "Tamamlandi", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                DataTable result = Db.Query(
                    "sp_Randevular_TedaviKaydiOlustur",
                    Db.Int("@RandevuID", key));

                if (result.Rows.Count == 0)
                {
                    return;
                }

                object created = result.Rows[0]["Olusturuldu"];
                object tedaviId = result.Rows[0]["TedaviID"];

                if (created != null
                    && created != DBNull.Value
                    && Convert.ToInt32(created) == 1
                    && tedaviId != null
                    && tedaviId != DBNull.Value)
                {
                    SetStatus(
                        "Randevu tamamlandı; tedavi kaydı otomatik eklendi (Tedavi ID: " + tedaviId + ").",
                        Theme.Success);
                }
            }
            catch (Exception ex)
            {
                Warn("Randevu kaydedildi ancak tedavi kaydı oluşturulamadı: " + ex.Message);
            }
        }

        private string GetDurum()
        {
            EditorField field = FindEditor("Durum");
            ComboBox combo = field == null ? null : field.Input as ComboBox;

            if (combo == null || combo.SelectedItem == null)
            {
                return null;
            }

            return Convert.ToString(combo.SelectedItem);
        }

        protected override void AdjustParameters(List<SqlParameter> parameters, bool isUpdate)
        {
            DateTime? date = GetDate();
            TimeSpan? time = _slotPicker == null ? (TimeSpan?)null : _slotPicker.SelectedTime;

            if (!date.HasValue || !time.HasValue)
            {
                return;
            }

            DateTime randevuTarihi = date.Value.Date + time.Value;

            foreach (SqlParameter parameter in parameters)
            {
                if (parameter.ParameterName == "@RandevuTarihi")
                {
                    parameter.SqlDbType = SqlDbType.DateTime2;
                    parameter.Value = randevuTarihi;
                    return;
                }
            }
        }

        private DateTime? GetDate()
        {
            EditorField field = FindEditor("RandevuTarihi");
            DateTimePicker picker = field == null ? null : field.Input as DateTimePicker;

            if (picker == null || !picker.Checked)
            {
                return null;
            }

            return picker.Value.Date;
        }

        private int? GetLookupId(string name)
        {
            EditorField field = FindEditor(name);
            return field == null ? null : field.SelectedLookupId;
        }

        private bool TryGetSure(out int sureDk)
        {
            sureDk = 0;
            EditorField field = FindEditor("SureDk");
            TextBox text = field == null ? null : field.Input as TextBox;

            if (text == null)
            {
                return false;
            }

            return int.TryParse(
                       text.Text.Trim(),
                       NumberStyles.Integer,
                       CultureInfo.CurrentCulture,
                       out sureDk)
                   && sureDk > 0;
        }

        protected override Control[] CreateToolbarExtras()
        {
            _showDeleted = new CheckBox
            {
                Text = "Silinenleri göster",
                AutoSize = true,
                Font = Theme.Ui(9f),
                ForeColor = Theme.Text,
                Margin = new Padding(0, 12, 6, 0)
            };

            _showDeleted.CheckedChanged += delegate { LoadData(); };

            return new Control[] { _showDeleted };
        }

        protected override SqlParameter[] BuildSelectParameters(string search)
        {
            return new SqlParameter[]
            {
                Db.Bit("@SilindiMi", _showDeleted != null && _showDeleted.Checked)
            };
        }

        protected override Control CreateTriggerArea()
        {
            return new RandevularTriggerPanel(delegate { return CurrentRow; });
        }
    }
}
