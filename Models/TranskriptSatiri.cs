namespace AOBS.Models
{

    public class TranskriptSatiri
    {
        public int DonemId { get; set; }
        public string DonemGorunumu { get; set; }
        public string DersKodu { get; set; }
        public string DersAdi { get; set; }
        public decimal YerelKredi { get; set; }
        public int AKTS { get; set; }
        public decimal? VizeNotu { get; set; }
        public decimal? FinalNotu { get; set; }
        public decimal? ButunlemeNotu { get; set; }
        public decimal? AgirlikliBasariNotu { get; set; }
        public string HarfNotu { get; set; }
        public decimal? Katsayi { get; set; }
        public string Durum { get; set; }
        public bool TekrarMi { get; set; }
    }
}
