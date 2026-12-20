using System.Data.SqlClient;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;
using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class RandevularForm : ManagementForm
    {
        private CheckBox _showDeleted;

        protected override string ModuleTitle
        {
            get { return "Randevular"; }
        }

        protected override string ModuleDescription
        {
            get { return "Randevu planlama, doktor çakışma kontrolü ve INSTEAD OF DELETE soft delete"; }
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

            return new FieldSpec[]
            {
                FieldSpec.Key("RandevuID", "Randevu ID"),
                FieldSpec.Lookup(
                    "HastaID", "Hasta",
                    "sp_Hastalar_Select", "HastaAdSoyad", "HastaID"),
                FieldSpec.Lookup(
                    "HizmetID", "Hizmet",
                    "sp_TedaviHizmetleri_Select", "HizmetAdi", "HizmetID", false),
                FieldSpec.Lookup(
                    "DoktorID", "Doktor",
                    "sp_Doktorlar_Select", "AdSoyad", "DoktorID"),
                FieldSpec.DateTime("RandevuTarihi", "Randevu Tarihi", true),
                sure,
                FieldSpec.Choice(
                    "Durum", "Durum",
                    new[] { "Planlandi", "Onaylandi", "Tamamlandi", "Iptal", "Gelmedi" }),
                FieldSpec.Multiline("Notlar", "Notlar", 300)
            };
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
