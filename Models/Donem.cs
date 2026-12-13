namespace AOBS.Models
{

    public class Donem
    {
        public int DonemId { get; set; }
        public string AkademikYil { get; set; }
        public string DonemAdi { get; set; }
        public bool AktifMi { get; set; } = true;

        public string GorunenAd => $"{AkademikYil} - {DonemAdi}";

        public override string ToString() => GorunenAd;
    }
}
