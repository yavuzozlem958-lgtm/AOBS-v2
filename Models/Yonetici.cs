using System;

namespace AOBS.Models
{

    public class Yonetici : Kisi
    {
        public string KullaniciAdi { get; set; }
        public string Unvan { get; set; } = "Sistem Yöneticisi";

        public override string RolAdi => "Yönetici";

        public override string BilgileriOzetle()
        {
            return $"[{KullaniciAdi}] {AdSoyad} - {Unvan}";
        }
    }
}
