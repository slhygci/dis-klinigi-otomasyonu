using System.Data;
using System.Data.SqlClient;
using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class MalzemeTedarikcileriForm : ManagementForm
    {
        protected override string ModuleTitle
        {
            get { return "Malzeme Tedarikçileri"; }
        }

        protected override string ModuleDescription
        {
            get { return "Tedarikçi kartları, vergi bilgileri, sözleşme tarihleri ve hizmet dağılımı"; }
        }

        protected override string ProcedurePrefix
        {
            get { return "sp_MalzemeTedarikcileri"; }
        }

        protected override string KeyFieldName
        {
            get { return "TedarikciID"; }
        }

        protected override string InsertOutputName
        {
            get { return "@YeniTedarikciID"; }
        }

        protected override string DeleteConfirmNote
        {
            get { return "Tedarikçiye bağlı tedavi hizmeti varsa silme engellenir."; }
        }

        protected override string[] MoneyColumns
        {
            get { return new[] { "ToplamGelir" }; }
        }

        protected override FieldSpec[] CreateFields()
        {
            FieldSpec vergiNo = FieldSpec.Text(
                "VergiNo", "Vergi No", true, 10, SqlDbType.VarChar, 10);
            vergiNo.ExactLength = 10;

            FieldSpec telefon = FieldSpec.Text(
                "Telefon", "Telefon", false, 15, SqlDbType.VarChar, 15);

            return new FieldSpec[]
            {
                FieldSpec.Key("TedarikciID", "Tedarikçi ID"),
                FieldSpec.Text("FirmaAdi", "Firma Adı", true, 120),
                vergiNo,
                FieldSpec.Text("YetkiliKisi", "Yetkili Kişi", false, 80),
                telefon,
                FieldSpec.Text("Eposta", "E-posta", false, 100),
                FieldSpec.Multiline("Adres", "Adres", 250),
                FieldSpec.Text("Sehir", "Şehir", false, 50),
                FieldSpec.Text("VergiDairesi", "Vergi Dairesi", false, 50),
                FieldSpec.Date("SozlesmeTarihi", "Sözleşme Tarihi"),
                FieldSpec.Bool("AktifMi", "Aktif Mi")
            };
        }
    }
}
