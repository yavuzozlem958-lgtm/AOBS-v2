using System;

namespace AOBS.Models
{

    public class DersKaydi
    {
        public int KayitId { get; set; }
        public int OgrenciId { get; set; }
        public int DersId { get; set; }
        public int DonemId { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool TekrarMi { get; set; }

        public string OgrenciNo { get; set; }
        public string OgrenciAdSoyad { get; set; }
        public string DersKodu { get; set; }
        public string DersAdi { get; set; }
        public decimal YerelKredi { get; set; }
        public int AKTS { get; set; }
        public string DonemGorunumu { get; set; }
    }
}
