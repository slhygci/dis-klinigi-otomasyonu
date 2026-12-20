using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class TedaviKategorileriForm : ManagementForm
    {
        protected override string ModuleTitle
        {
            get { return "Tedavi Kategorileri"; }
        }

        protected override string ModuleDescription
        {
            get { return "Kategori tanımları, hizmet sayısı ve kategori bazlı gelir özeti"; }
        }

        protected override string ProcedurePrefix
        {
            get { return "sp_TedaviKategorileri"; }
        }

        protected override string KeyFieldName
        {
            get { return "KategoriID"; }
        }

        protected override string InsertOutputName
        {
            get { return "@YeniKategoriID"; }
        }

        protected override string DeleteConfirmNote
        {
            get { return "Kategoriye bağlı tedavi hizmeti varsa silme engellenir."; }
        }

        protected override string[] MoneyColumns
        {
            get { return new[] { "ToplamGelir" }; }
        }

        protected override FieldSpec[] CreateFields()
        {
            return new FieldSpec[]
            {
                FieldSpec.Key("KategoriID", "Kategori ID"),
                FieldSpec.Text("KategoriAdi", "Kategori Adı", true, 80),
                FieldSpec.Multiline("Aciklama", "Açıklama", 250),
                FieldSpec.Bool("AktifMi", "Aktif Mi")
            };
        }
    }
}
