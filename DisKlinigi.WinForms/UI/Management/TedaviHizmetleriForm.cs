using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class TedaviHizmetleriForm : ManagementForm
    {
        protected override string ModuleTitle
        {
            get { return "Tedavi Hizmetleri"; }
        }

        protected override string ModuleDescription
        {
            get { return "Hizmet kataloğu, fiyatlandırma, süre ve tedarikçi eşleştirmesi"; }
        }

        protected override string ProcedurePrefix
        {
            get { return "sp_TedaviHizmetleri"; }
        }

        protected override string KeyFieldName
        {
            get { return "HizmetID"; }
        }

        protected override string InsertOutputName
        {
            get { return "@YeniHizmetID"; }
        }

        protected override string DeleteConfirmNote
        {
            get
            {
                return "Hizmete bağlı tedavi veya randevu kaydı varsa silme engellenir; " +
                       "bu durumda hizmeti pasife alabilirsiniz.";
            }
        }

        protected override string[] MoneyColumns
        {
            get { return new[] { "BirimFiyat" }; }
        }

        protected override FieldSpec[] CreateFields()
        {
            FieldSpec sure = FieldSpec.Integer("TahminiSureDk", "Tahmini Süre (dk)", true);
            sure.DefaultText = "30";

            return new FieldSpec[]
            {
                FieldSpec.Key("HizmetID", "Hizmet ID"),
                FieldSpec.Lookup(
                    "KategoriID", "Kategori",
                    "sp_TedaviKategorileri_Select", "KategoriAdi", "KategoriID"),
                FieldSpec.Text("HizmetAdi", "Hizmet Adı", true, 100),
                FieldSpec.Decimal("BirimFiyat", "Birim Fiyat (₺)", true),
                sure,
                FieldSpec.Lookup(
                    "AnaTedarikciID", "Ana Tedarikçi",
                    "sp_MalzemeTedarikcileri_Select", "FirmaAdi", "TedarikciID", false),
                FieldSpec.Multiline("Aciklama", "Açıklama", 300),
                FieldSpec.Bool("AktifMi", "Aktif Mi")
            };
        }
    }
}
