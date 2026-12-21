using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class HastalarForm : ManagementForm
    {
        protected override string ModuleTitle
        {
            get { return "Hastalar"; }
        }

        protected override string ModuleDescription
        {
            get { return "Hasta kartları, iletişim bilgileri, CRUD işlemleri ve trigger test merkezi"; }
        }

        protected override string ProcedurePrefix
        {
            get { return "sp_Hastalar"; }
        }

        protected override string KeyFieldName
        {
            get { return "HastaID"; }
        }

        protected override string InsertOutputName
        {
            get { return "@YeniHastaID"; }
        }

        protected override string[] HiddenColumns
        {
            get { return new[] { "HastaAdSoyad" }; }
        }

        protected override string DeleteConfirmNote
        {
            get
            {
                return "Hastaya ait tedavi veya randevu kaydı varsa silme engellenir; " +
                       "bu durumda hastayı pasife alabilirsiniz.";
            }
        }

        protected override FieldSpec[] CreateFields()
        {
            FieldSpec tc = FieldSpec.Text(
                "TCKimlikNo", "T.C. Kimlik No", true, 11, SqlDbType.Char, 11);
            tc.ExactLength = 11;

            FieldSpec telefon = FieldSpec.Text(
                "Telefon", "Telefon", false, 15, SqlDbType.VarChar, 15);

            FieldSpec kanGrubu = FieldSpec.Text(
                "KanGrubu", "Kan Grubu", false, 5, SqlDbType.VarChar, 5);

            FieldSpec aktif = FieldSpec.Bool("AktifMi", "Aktif Mi");
            aktif.IncludeInInsert = false;

            return new FieldSpec[]
            {
                FieldSpec.Key("HastaID", "Hasta ID"),
                tc,
                FieldSpec.Text("Ad", "Ad", true, 50),
                FieldSpec.Text("Soyad", "Soyad", true, 50),
                FieldSpec.Date("DogumTarihi", "Doğum Tarihi"),
                FieldSpec.Choice("Cinsiyet", "Cinsiyet", new[] { "E", "K" }, false),
                telefon,
                FieldSpec.Text("Eposta", "E-posta", false, 100),
                FieldSpec.Multiline("Adres", "Adres", 250),
                FieldSpec.Text("Sehir", "Şehir", false, 50),
                kanGrubu,
                FieldSpec.Multiline("AlerjiNotu", "Alerji Notu", 250),
                aktif
            };
        }

        protected override Control CreateTriggerArea()
        {
            return new HastalarTriggerPanel(delegate { return CurrentRow; });
        }
    }
}
