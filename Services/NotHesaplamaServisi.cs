using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Services
{
    public class SinifDegerlendirmeSonucu
    {
        public string KullanilanYontem { get; set; }
        public string Aciklama { get; set; }
        public int ToplamOgrenci { get; set; }
        public int GecenOgrenci { get; set; }
        public int KalanOgrenci { get; set; }
        public decimal? SinifOrtalamasi { get; set; }
    }

    public class NotHesaplamaServisi
    {
        private readonly NotVeriErisim _notVeri = new NotVeriErisim();
        private readonly YonetmelikVeriErisim _yonetmelikVeri = new YonetmelikVeriErisim();

        public SinifDegerlendirmeSonucu SinifiDegerlendirVeKaydet(Ders ders, List<NotKaydi> sinifNotlari)
        {
            if (ders == null)
            {
                throw new ArgumentNullException(nameof(ders));
            }
            if (sinifNotlari == null || sinifNotlari.Count == 0)
            {
                throw new InvalidOperationException("Değerlendirilecek kayıtlı öğrenci bulunamadı.");
            }

            List<HarfNotuTanimi> skala = _yonetmelikVeri.HarfNotuSkalasiniGetir();
            List<BagilEsikSatiri> bagilTablo = _yonetmelikVeri.BagilTSkoruTablosunuGetir();
            Dictionary<string, string> kurallar = _yonetmelikVeri.KurallariGetir();

            DegerlendirmeYontemi yontem = ders.DegerlendirmeTuru == "Bagil"
                ? (DegerlendirmeYontemi)new BagilDegerlendirme()
                : new MutlakDegerlendirme();

            yontem.Degerlendir(sinifNotlari, skala, bagilTablo, kurallar);
            _notVeri.SinifNotlariniTopluGuncelle(sinifNotlari);

            var puanliNotlar = sinifNotlari.Where(n => n.AgirlikliBasariNotu.HasValue).ToList();
            string aciklama = yontem is BagilDegerlendirme bagil && !string.IsNullOrWhiteSpace(bagil.UygulananDetay)
                ? bagil.UygulananDetay
                : "Yönetmelik puan aralıklarına göre mutlak değerlendirme yapıldı.";

            return new SinifDegerlendirmeSonucu
            {
                KullanilanYontem = yontem.YontemAdi,
                Aciklama = aciklama,
                ToplamOgrenci = sinifNotlari.Count,
                GecenOgrenci = sinifNotlari.Count(n => n.Durum != null && n.Durum.StartsWith("Geçti", StringComparison.OrdinalIgnoreCase)
                                                    || (n.Durum != null && n.Durum.StartsWith("Koşullu Geçti", StringComparison.OrdinalIgnoreCase))),
                KalanOgrenci = sinifNotlari.Count(n => n.Durum != null && n.Durum.StartsWith("Kaldı", StringComparison.OrdinalIgnoreCase)),
                SinifOrtalamasi = puanliNotlar.Count > 0
                    ? Math.Round(puanliNotlar.Average(n => n.AgirlikliBasariNotu.Value), 2, MidpointRounding.AwayFromZero)
                    : (decimal?)null
            };
        }
    }
}
