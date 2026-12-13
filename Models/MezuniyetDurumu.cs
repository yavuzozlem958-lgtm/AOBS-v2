using System.Collections.Generic;

namespace AOBS.Models
{

    public class MezuniyetDurumu
    {
        public int GerekenAKTS { get; set; }
        public int TamamlananAKTS { get; set; }
        public decimal TamamlananYerelKredi { get; set; }
        public decimal GerekenMinGNO { get; set; }
        public decimal MevcutGNO { get; set; }
        public int BasarisizDersSayisi { get; set; }
        public int NotuGirilmemisDersSayisi { get; set; }
        public int EksikZorunluDersSayisi { get; set; }
        public bool MezunOlabilirMi { get; set; }
        public List<string> DenetimMaddeleri { get; set; } = new List<string>();
    }
}
