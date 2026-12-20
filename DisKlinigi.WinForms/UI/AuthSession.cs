namespace DisKlinigi.WinForms.UI
{
    internal static class AuthSession
    {
        public static int KullaniciID { get; set; }
        public static string KullaniciAdi { get; set; }
        public static string Rol { get; set; }

        public static bool IsResepsiyon
        {
            get { return string.Equals(Rol, "Resepsiyon", System.StringComparison.OrdinalIgnoreCase); }
        }

        public static bool CanDelete
        {
            get { return !IsResepsiyon; }
        }

        public static string RolGorunenAd
        {
            get
            {
                if (string.Equals(Rol, "Yonetici", System.StringComparison.OrdinalIgnoreCase))
                {
                    return "Yönetici";
                }

                return string.IsNullOrEmpty(Rol) ? "Bilinmiyor" : Rol;
            }
        }

        public static void Clear()
        {
            KullaniciID = 0;
            KullaniciAdi = null;
            Rol = null;
        }
    }
}
