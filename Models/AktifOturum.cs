namespace AOBS.Models
{

    public static class AktifOturum
    {
        public static Kullanici Kullanici { get; private set; }
        public static Ogrenci Ogrenci { get; private set; }

        public static bool GirisYapildiMi => Kullanici != null;
        public static bool YoneticiMi => Kullanici != null && Kullanici.Rol == "Yonetici";
        public static bool OgrenciMi => Kullanici != null && Kullanici.Rol == "Ogrenci";

        public static void Baslat(Kullanici kullanici, Ogrenci ogrenci = null)
        {
            Kullanici = kullanici;
            Ogrenci = ogrenci;
        }

        public static void Kapat()
        {
            Kullanici = null;
            Ogrenci = null;
        }
    }
}
