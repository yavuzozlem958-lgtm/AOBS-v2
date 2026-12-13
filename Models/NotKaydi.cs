using System;

namespace AOBS.Models
{

    public class NotKaydi
    {
        private decimal? _vizeNotu;
        private decimal? _finalNotu;
        private decimal? _butunlemeNotu;

        public int NotId { get; set; }
        public int KayitId { get; set; }
        public int OgrenciId { get; set; }
        public int DersId { get; set; }
        public int DonemId { get; set; }

        public string OgrenciNo { get; set; }
        public string OgrenciAdSoyad { get; set; }
        public string DersKodu { get; set; }
        public string DersAdi { get; set; }
        public decimal YerelKredi { get; set; }
        public int AKTS { get; set; }
        public int VizeOrani { get; set; }
        public int FinalOrani { get; set; }
        public string DegerlendirmeTuru { get; set; }
        public string DonemGorunumu { get; set; }

        public decimal? VizeNotu
        {
            get => _vizeNotu;
            set => _vizeNotu = NotAraliginiDogrula(value, "Vize notu");
        }

        public decimal? FinalNotu
        {
            get => _finalNotu;
            set => _finalNotu = NotAraliginiDogrula(value, "Final notu");
        }

        public decimal? ButunlemeNotu
        {
            get => _butunlemeNotu;
            set => _butunlemeNotu = NotAraliginiDogrula(value, "Bütünleme notu");
        }

        public decimal? AgirlikliBasariNotu { get; set; }
        public decimal? TSkoru { get; set; }
        public string HarfNotu { get; set; }
        public decimal? Katsayi { get; set; }
        public string Durum { get; set; }
        public DateTime GuncellemeTarihi { get; set; } = DateTime.Now;

        public decimal? GecerliFinalNotu => ButunlemeNotu ?? FinalNotu;

        private static decimal? NotAraliginiDogrula(decimal? notDegeri, string alanAdi)
        {
            if (notDegeri.HasValue && (notDegeri.Value < 0 || notDegeri.Value > 100))
            {
                throw new ArgumentException($"{alanAdi} 0 ile 100 arasında olmalıdır.");
            }
            return notDegeri;
        }
    }
}
