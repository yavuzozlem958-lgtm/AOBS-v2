namespace AOBS.Models
{

    public class HarfNotuTanimi
    {
        public int SkalaId { get; set; }
        public string HarfNotu { get; set; }
        public decimal Katsayi { get; set; }
        public decimal MinPuan { get; set; }
        public decimal MaxPuan { get; set; }
        public bool BasariliMi { get; set; }
        public bool SartliMi { get; set; }
    }
}
