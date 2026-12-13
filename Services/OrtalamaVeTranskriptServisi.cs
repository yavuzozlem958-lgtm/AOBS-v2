using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Services
{
    public class DonemOrtalamasi
    {
        public int DonemId { get; set; }
        public string DonemGorunumu { get; set; }
        public decimal DonemYerelKredi { get; set; }
        public int DonemAKTS { get; set; }
        public decimal DNO { get; set; }
    }

    public class TranskriptRaporu
    {
        public List<TranskriptSatiri> Satirlar { get; set; } = new List<TranskriptSatiri>();
        public List<DonemOrtalamasi> DonemOzetleri { get; set; } = new List<DonemOrtalamasi>();
        public decimal GenelNotOrtalamasi { get; set; }
        public decimal ToplamBasariliYerelKredi { get; set; }
        public int ToplamBasariliAKTS { get; set; }
    }

    public class OrtalamaVeTranskriptServisi
    {
        private readonly NotVeriErisim _notVeri = new NotVeriErisim();
        private readonly YonetmelikVeriErisim _yonetmelikVeri = new YonetmelikVeriErisim();

        public TranskriptRaporu TranskriptOlustur(int ogrenciId)
        {
            List<NotKaydi> tumNotlar = _notVeri.OgrenciTumNotlariniGetir(ogrenciId);
            List<HarfNotuTanimi> skala = _yonetmelikVeri.HarfNotuSkalasiniGetir();
            var basariliHarfler = new HashSet<string>(
                skala.Where(s => s.BasariliMi).Select(s => s.HarfNotu),
                StringComparer.OrdinalIgnoreCase);

            var rapor = new TranskriptRaporu();

            foreach (NotKaydi n in tumNotlar)
            {
                bool ayniDersDahaOnce = tumNotlar.Any(x => x.DersId == n.DersId && x.DonemId < n.DonemId);
                rapor.Satirlar.Add(new TranskriptSatiri
                {
                    DonemId = n.DonemId,
                    DonemGorunumu = n.DonemGorunumu,
                    DersKodu = n.DersKodu,
                    DersAdi = n.DersAdi,
                    YerelKredi = n.YerelKredi,
                    AKTS = n.AKTS,
                    VizeNotu = n.VizeNotu,
                    FinalNotu = n.FinalNotu,
                    ButunlemeNotu = n.ButunlemeNotu,
                    AgirlikliBasariNotu = n.AgirlikliBasariNotu,
                    HarfNotu = n.HarfNotu ?? "-",
                    Katsayi = n.Katsayi,
                    Durum = n.Durum ?? "Not Girilmedi",
                    TekrarMi = ayniDersDahaOnce
                });
            }

            foreach (var grup in tumNotlar.GroupBy(n => new { n.DonemId, n.DonemGorunumu }))
            {
                var notluDersler = grup.Where(n => n.Katsayi.HasValue).ToList();
                decimal dno = OrtalamaHesapla(notluDersler);

                rapor.DonemOzetleri.Add(new DonemOrtalamasi
                {
                    DonemId = grup.Key.DonemId,
                    DonemGorunumu = grup.Key.DonemGorunumu,
                    DonemYerelKredi = grup.Sum(n => n.YerelKredi),
                    DonemAKTS = grup.Sum(n => n.AKTS),
                    DNO = dno
                });
            }

            var guncelDersNotlari = tumNotlar
                .Where(n => n.Katsayi.HasValue)
                .GroupBy(n => n.DersId)
                .Select(g => g.OrderByDescending(x => x.DonemId).ThenByDescending(x => x.KayitId).First())
                .ToList();

            rapor.GenelNotOrtalamasi = OrtalamaHesapla(guncelDersNotlari);

            var basarilanDersler = guncelDersNotlari
                .Where(n => !string.IsNullOrEmpty(n.HarfNotu) && basariliHarfler.Contains(n.HarfNotu))
                .ToList();

            rapor.ToplamBasariliYerelKredi = basarilanDersler.Sum(n => n.YerelKredi);
            rapor.ToplamBasariliAKTS = basarilanDersler.Sum(n => n.AKTS);

            return rapor;
        }

        private static decimal OrtalamaHesapla(List<NotKaydi> dersler)
        {
            if (dersler.Count == 0)
            {
                return 0.00m;
            }

            decimal toplamKredi = dersler.Sum(d => d.YerelKredi);
            if (toplamKredi > 0)
            {
                decimal agirlikliToplam = dersler.Sum(d => d.YerelKredi * d.Katsayi.Value);
                return Math.Round(agirlikliToplam / toplamKredi, 2, MidpointRounding.AwayFromZero);
            }

            int toplamAkts = dersler.Sum(d => d.AKTS);
            if (toplamAkts <= 0)
            {
                return 0.00m;
            }
            decimal aktsAgirlikli = dersler.Sum(d => d.AKTS * d.Katsayi.Value);
            return Math.Round(aktsAgirlikli / toplamAkts, 2, MidpointRounding.AwayFromZero);
        }
    }
}
