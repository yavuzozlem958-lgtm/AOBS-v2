using System;

namespace AOBS.Models
{

    public class Kullanici
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public string SifreHash { get; set; }
        public string SifreSalt { get; set; }
        public string Rol { get; set; }
        public int? OgrenciId { get; set; }
        public bool AktifMi { get; set; } = true;
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}
