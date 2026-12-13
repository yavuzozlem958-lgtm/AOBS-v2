using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Services
{
    public class KrediKontrolSonucu
    {
        public bool UygunMu { get; set; }
        public int MevcutDonemAKTS { get; set; }
        public decimal MevcutDonemYerelKredi { get; set; }
        public int IzinVerilenMaxAKTS { get; set; }
        public decimal OgrenciGNO { get; set; }
        public string Mesaj { get; set; }
    }

    public class KrediKontrolServisi
    {
        private readonly DersKayitVeriErisim _kayitVeri = new DersKayitVeriErisim();
        private readonly YonetmelikVeriErisim _yonetmelikVeri = new YonetmelikVeriErisim();
        private readonly OrtalamaVeTranskriptServisi _transkriptServisi = new OrtalamaVeTranskriptServisi();

        public KrediKontrolSonucu DonemKrediDurumunuGetir(int ogrenciId, int donemId, Ders eklenecekDers = null)
        {
            Dictionary<string, string> kurallar = _yonetmelikVeri.KurallariGetir();
            List<DersKaydi> mevcutKayitlar = _kayitVeri.OgrenciDonemKayitlariniGetir(ogrenciId, donemId);
            TranskriptRaporu transkript = _transkriptServisi.TranskriptOlustur(ogrenciId);

            int mevcutAkts = mevcutKayitlar.Sum(k => k.AKTS);
            decimal mevcutKredi = mevcutKayitlar.Sum(k => k.YerelKredi);
            int maxAkts = IzinVerilenAktsHesapla(transkript.GenelNotOrtalamasi, transkript.Satirlar.Any(s => s.Katsayi.HasValue), kurallar);

            if (eklenecekDers == null)
            {
                return new KrediKontrolSonucu
                {
                    UygunMu = mevcutAkts <= maxAkts,
                    MevcutDonemAKTS = mevcutAkts,
                    MevcutDonemYerelKredi = mevcutKredi,
                    IzinVerilenMaxAKTS = maxAkts,
                    OgrenciGNO = transkript.GenelNotOrtalamasi,
                    Mesaj = $"Dönem Yükü: {mevcutAkts} / {maxAkts} AKTS | Yerel Kredi: {mevcutKredi:0.##}"
                };
            }

            if (mevcutKayitlar.Any(k => k.DersId == eklenecekDers.DersId))
            {
                return new KrediKontrolSonucu
                {
                    UygunMu = false,
                    MevcutDonemAKTS = mevcutAkts,
                    MevcutDonemYerelKredi = mevcutKredi,
                    IzinVerilenMaxAKTS = maxAkts,
                    OgrenciGNO = transkript.GenelNotOrtalamasi,
                    Mesaj = $"{eklenecekDers.DersKodu} dersi bu dönem zaten kayıtlı."
                };
            }

            int yeniToplamAkts = mevcutAkts + eklenecekDers.AKTS;
            if (yeniToplamAkts > maxAkts)
            {
                return new KrediKontrolSonucu
                {
                    UygunMu = false,
                    MevcutDonemAKTS = mevcutAkts,
                    MevcutDonemYerelKredi = mevcutKredi,
                    IzinVerilenMaxAKTS = maxAkts,
                    OgrenciGNO = transkript.GenelNotOrtalamasi,
                    Mesaj = $"AKTS sınırı aşılıyor! Mevcut: {mevcutAkts}, Eklenecek: {eklenecekDers.AKTS}, " +
                            $"Toplam: {yeniToplamAkts}, İzin Verilen Üst Sınır: {maxAkts} AKTS (GNO: {transkript.GenelNotOrtalamasi:0.00})."
                };
            }

            return new KrediKontrolSonucu
            {
                UygunMu = true,
                MevcutDonemAKTS = mevcutAkts,
                MevcutDonemYerelKredi = mevcutKredi,
                IzinVerilenMaxAKTS = maxAkts,
                OgrenciGNO = transkript.GenelNotOrtalamasi,
                Mesaj = "Ders kaydı AKTS ve yerel kredi kurallarına uygundur."
            };
        }

        private static int IzinVerilenAktsHesapla(decimal gno, bool notGecmisiVarMi, Dictionary<string, string> kurallar)
        {
            int normalAkts = YonetmelikVeriErisim.KuralIntOku(kurallar, "DonemNormalAKTS");
            int azamiAkts = YonetmelikVeriErisim.KuralIntOku(kurallar, "DonemAzamiAKTS");

            if (!notGecmisiVarMi)
            {
                return normalAkts;
            }

            decimal esik1 = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "GanoEkAktsEsik1");
            decimal esik2 = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "GanoEkAktsEsik2");
            decimal esik3 = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "GanoEkAktsEsik3");
            decimal esik4 = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "GanoEkAktsEsik4");

            int hesaplanan = normalAkts;
            if (gno >= esik4) hesaplanan = normalAkts + 15;
            else if (gno >= esik3) hesaplanan = normalAkts + 12;
            else if (gno >= esik2) hesaplanan = normalAkts + 10;
            else if (gno >= esik1) hesaplanan = normalAkts + 6;

            return Math.Min(hesaplanan, azamiAkts);
        }
    }
}
