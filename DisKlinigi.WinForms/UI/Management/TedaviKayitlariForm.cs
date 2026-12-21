using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class TedaviKayitlariForm : ManagementForm
    {
        protected override string ModuleTitle
        {
            get { return "Tedavi Kayıtları"; }
        }

        protected override string ModuleDescription
        {
            get { return "Tedavi, ödeme ve tutar kayıtları; ödenen > toplam trigger testi"; }
        }

        protected override string ProcedurePrefix
        {
            get { return "sp_TedaviKayitlari"; }
        }

        protected override string KeyFieldName
        {
            get { return "TedaviID"; }
        }

        protected override string InsertOutputName
        {
            get { return "@YeniTedaviID"; }
        }

        protected override bool UsesServerSearch
        {
            get { return false; }
        }

        protected override string[] ClientSearchColumns
        {
            get { return new[] { "HastaAdSoyad", "HizmetAdi", "DoktorAdSoyad", "OdemeDurumu" }; }
        }

        protected override string[] MoneyColumns
        {
            get { return new[] { "BirimFiyat", "IndirimOrani", "ToplamTutar", "OdenenTutar", "KalanTutar" }; }
        }

        protected override string DeleteConfirmNote
        {
            get
            {
                return "Silme işlemi trigger tarafından denetim kaydına yazılır. " +
                       "Bu işlem geri alınamaz.";
            }
        }

        protected override FieldSpec[] CreateFields()
        {
            FieldSpec adet = FieldSpec.Integer("Adet", "Adet", true);
            adet.DefaultText = "1";

            FieldSpec indirim = FieldSpec.Decimal("IndirimOrani", "İndirim Oranı (%)");
            indirim.DefaultText = "0";

            FieldSpec odenen = FieldSpec.Decimal("OdenenTutar", "Ödenen Tutar (₺)");
            odenen.DefaultText = "0";

            FieldSpec durum = FieldSpec.Choice(
                "OdemeDurumu", "Ödeme Durumu",
                new[] { "Bekliyor", "KismiOdendi", "Odendi", "Iptal" },
                false);

            return new FieldSpec[]
            {
                FieldSpec.Key("TedaviID", "Tedavi ID"),
                FieldSpec.Lookup(
                    "HastaID", "Hasta (ad/soyad ile arayın)",
                    "sp_Hastalar_Select", "HastaAdSoyad", "HastaID"),
                FieldSpec.Lookup(
                    "HizmetID", "Tedavi Hizmeti",
                    "sp_TedaviHizmetleri_Select", "HizmetAdi", "HizmetID"),
                FieldSpec.Lookup(
                    "DoktorID", "Doktor",
                    "sp_Doktorlar_Select", "AdSoyad", "DoktorID"),
                FieldSpec.DateTime("TedaviTarihi", "Tedavi Tarihi", true),
                adet,
                FieldSpec.Decimal("BirimFiyat", "Birim Fiyat (boş = hizmet fiyatı)"),
                indirim,
                odenen,
                durum,
                FieldSpec.Multiline("Notlar", "Notlar", 300)
            };
        }

        protected override Control CreateTriggerArea()
        {
            return new TedaviKayitlariTriggerPanel(delegate { return CurrentRow; });
        }
    }
}
