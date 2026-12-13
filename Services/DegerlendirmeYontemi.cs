using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Services
{

    public abstract class DegerlendirmeYontemi
    {
        public abstract string YontemAdi { get; }

        public abstract void Degerlendir(
            List<NotKaydi> sinifNotlari,
            List<HarfNotuTanimi> skala,
            List<BagilEsikSatiri> bagilTablo,
            Dictionary<string, string> kurallar);

        protected static decimal AgirlikliNotHesapla(NotKaydi not)
        {
            if (!not.VizeNotu.HasValue || !not.GecerliFinalNotu.HasValue)
            {
                throw new InvalidOperationException(
                    $"{not.OgrenciNo} numaralı öğrencinin vize veya final/bütünleme notu eksik.");
            }

            decimal ham = (not.VizeNotu.Value * not.VizeOrani / 100m) +
                          (not.GecerliFinalNotu.Value * not.FinalOrani / 100m);
            return Math.Round(ham, 2, MidpointRounding.AwayFromZero);
        }

        protected static bool FinalBarajiniGectiMi(NotKaydi not, decimal finalBarajNotu, List<HarfNotuTanimi> skala)
        {
            if (not.GecerliFinalNotu.Value < finalBarajNotu)
            {
                HarfNotuTanimi ffTanimi = skala.FirstOrDefault(s => s.HarfNotu == "FF");
                not.HarfNotu = "FF";
                not.Katsayi = ffTanimi?.Katsayi ?? 0.00m;
                not.Durum = $"Kaldı (Final < {finalBarajNotu:0})";
                return false;
            }
            return true;
        }

        protected static void HarfVeDurumAta(NotKaydi not, HarfNotuTanimi tanim, decimal mevcutGno = 0m, decimal sartliGecisGno = 2.00m)
        {
            not.HarfNotu = tanim.HarfNotu;
            not.Katsayi = tanim.Katsayi;
            if (tanim.BasariliMi)
            {
                not.Durum = "Geçti";
            }
            else if (tanim.SartliMi)
            {
                not.Durum = mevcutGno >= sartliGecisGno ? "Koşullu Geçti" : "Kaldı (Koşullu)";
            }
            else
            {
                not.Durum = "Kaldı";
            }
        }
    }

    public class MutlakDegerlendirme : DegerlendirmeYontemi
    {
        public override string YontemAdi => "Mutlak Değerlendirme";

        public override void Degerlendir(
            List<NotKaydi> sinifNotlari,
            List<HarfNotuTanimi> skala,
            List<BagilEsikSatiri> bagilTablo,
            Dictionary<string, string> kurallar)
        {
            decimal finalBaraj = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "FinalBarajNotu");

            foreach (NotKaydi not in sinifNotlari)
            {
                if (!not.VizeNotu.HasValue || !not.GecerliFinalNotu.HasValue)
                {
                    not.AgirlikliBasariNotu = null;
                    not.TSkoru = null;
                    not.HarfNotu = null;
                    not.Katsayi = null;
                    not.Durum = "Not Eksik";
                    continue;
                }

                not.AgirlikliBasariNotu = AgirlikliNotHesapla(not);
                not.TSkoru = null;

                if (!FinalBarajiniGectiMi(not, finalBaraj, skala))
                {
                    continue;
                }

                HarfNotuTanimi eslesen = skala.FirstOrDefault(s =>
                    not.AgirlikliBasariNotu.Value >= s.MinPuan &&
                    not.AgirlikliBasariNotu.Value <= s.MaxPuan)
                    ?? skala.OrderBy(s => s.MinPuan).First();

                HarfVeDurumAta(not, eslesen);
            }
        }
    }

    public class BagilDegerlendirme : DegerlendirmeYontemi
    {
        public string UygulananDetay { get; private set; }

        public override string YontemAdi => "Bağıl Değerlendirme (T-Skoru)";

        public override void Degerlendir(
            List<NotKaydi> sinifNotlari,
            List<HarfNotuTanimi> skala,
            List<BagilEsikSatiri> bagilTablo,
            Dictionary<string, string> kurallar)
        {
            decimal finalBaraj = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "FinalBarajNotu");
            int minOgrenci = YonetmelikVeriErisim.KuralIntOku(kurallar, "BagilMinOgrenciSayisi");
            decimal mutlakGecisOrt = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "BagilMutlakGecisOrtalamasi");

            var degerlendirilebilir = new List<NotKaydi>();
            foreach (NotKaydi not in sinifNotlari)
            {
                if (!not.VizeNotu.HasValue || !not.GecerliFinalNotu.HasValue)
                {
                    not.AgirlikliBasariNotu = null;
                    not.TSkoru = null;
                    not.HarfNotu = null;
                    not.Katsayi = null;
                    not.Durum = "Not Eksik";
                    continue;
                }

                not.AgirlikliBasariNotu = AgirlikliNotHesapla(not);
                degerlendirilebilir.Add(not);
            }

            if (degerlendirilebilir.Count == 0)
            {
                UygulananDetay = "Değerlendirilebilir öğrenci notu bulunamadı.";
                return;
            }

            decimal sinifOrtalamasi = Math.Round(
                degerlendirilebilir.Average(n => n.AgirlikliBasariNotu.Value),
                2,
                MidpointRounding.AwayFromZero);

            if (degerlendirilebilir.Count < minOgrenci || sinifOrtalamasi > mutlakGecisOrt)
            {
                UygulananDetay = degerlendirilebilir.Count < minOgrenci
                    ? $"Öğrenci sayısı ({degerlendirilebilir.Count}) alt sınırın ({minOgrenci}) altında olduğu için Mutlak Değerlendirme uygulandı."
                    : $"Sınıf ortalaması ({sinifOrtalamasi:0.00}) {mutlakGecisOrt:0} üstünde olduğu için Mutlak Değerlendirme uygulandı.";

                new MutlakDegerlendirme().Degerlendir(sinifNotlari, skala, bagilTablo, kurallar);
                return;
            }

            double ortDouble = (double)sinifOrtalamasi;
            double kareToplam = degerlendirilebilir.Sum(n => Math.Pow((double)n.AgirlikliBasariNotu.Value - ortDouble, 2));
            double standartSapma = Math.Sqrt(kareToplam / (degerlendirilebilir.Count - 1));

            if (standartSapma < 0.0001)
            {
                UygulananDetay = "Sınıf standart sapması 0 olduğu için Mutlak Değerlendirme uygulandı.";
                new MutlakDegerlendirme().Degerlendir(sinifNotlari, skala, bagilTablo, kurallar);
                return;
            }

            BagilEsikSatiri esik = bagilTablo.FirstOrDefault(e => sinifOrtalamasi >= e.OrtMin && sinifOrtalamasi <= e.OrtMax)
                                  ?? bagilTablo.OrderByDescending(e => e.OrtMax).First();

            UygulananDetay = $"Sınıf Ortalaması: {sinifOrtalamasi:0.00} | Std. Sapma: {standartSapma:0.00} | Düzey: {esik.SinifDuzeyi}";

            foreach (NotKaydi not in degerlendirilebilir)
            {
                double tSkoruHam = 50.0 + 10.0 * (((double)not.AgirlikliBasariNotu.Value - ortDouble) / standartSapma);
                not.TSkoru = Math.Round((decimal)tSkoruHam, 2, MidpointRounding.AwayFromZero);

                if (!FinalBarajiniGectiMi(not, finalBaraj, skala))
                {
                    continue;
                }

                string harf = TSkorundanHarfBul(not.TSkoru.Value, esik);
                HarfNotuTanimi tanim = skala.FirstOrDefault(s => s.HarfNotu == harf)
                                       ?? skala.OrderBy(s => s.MinPuan).First();

                HarfVeDurumAta(not, tanim);
            }
        }

        private static string TSkorundanHarfBul(decimal tSkoru, BagilEsikSatiri esik)
        {
            if (tSkoru >= esik.TSkoruAA) return "AA";
            if (tSkoru >= esik.TSkoruBA) return "BA";
            if (tSkoru >= esik.TSkoruBB) return "BB";
            if (tSkoru >= esik.TSkoruCB) return "CB";
            if (tSkoru >= esik.TSkoruCC) return "CC";
            if (tSkoru >= esik.TSkoruDC) return "DC";
            if (tSkoru >= esik.TSkoruDD) return "DD";
            return "FF";
        }
    }
}
