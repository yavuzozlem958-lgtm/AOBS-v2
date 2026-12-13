using System;
using System.Collections.Generic;
using System.Linq;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Services
{

    public class MezuniyetDenetimServisi
    {
        private readonly OgrenciVeriErisim _ogrenciVeri = new OgrenciVeriErisim();
        private readonly DersVeriErisim _dersVeri = new DersVeriErisim();
        private readonly NotVeriErisim _notVeri = new NotVeriErisim();
        private readonly YonetmelikVeriErisim _yonetmelikVeri = new YonetmelikVeriErisim();
        private readonly OrtalamaVeTranskriptServisi _transkriptServisi = new OrtalamaVeTranskriptServisi();

        public MezuniyetDurumu MezuniyetDenetle(int ogrenciId)
        {
            Ogrenci ogrenci = _ogrenciVeri.GetirIdIle(ogrenciId)
                ?? throw new InvalidOperationException("Öğrenci bulunamadı.");

            Dictionary<string, string> kurallar = _yonetmelikVeri.KurallariGetir();
            List<HarfNotuTanimi> skala = _yonetmelikVeri.HarfNotuSkalasiniGetir();
            var basariliHarfler = new HashSet<string>(
                skala.Where(s => s.BasariliMi).Select(s => s.HarfNotu),
                StringComparer.OrdinalIgnoreCase);

            TranskriptRaporu transkript = _transkriptServisi.TranskriptOlustur(ogrenciId);
            List<NotKaydi> tumKayitlar = _notVeri.OgrenciTumNotlariniGetir(ogrenciId);
            List<Ders> zorunluDersler = _dersVeri.AktifZorunluDersleriGetir();

            int gerekenAkts = ogrenci.ProgramTuru == "Önlisans"
                ? YonetmelikVeriErisim.KuralIntOku(kurallar, "MezuniyetOnlisansAKTS")
                : YonetmelikVeriErisim.KuralIntOku(kurallar, "MezuniyetLisansAKTS");

            decimal gerekenMinGno = YonetmelikVeriErisim.KuralDecimalOku(kurallar, "MezuniyetMinGNO");

            var sonDersKayitlari = tumKayitlar
                .GroupBy(n => n.DersId)
                .Select(g => g.OrderByDescending(x => x.DonemId).ThenByDescending(x => x.KayitId).First())
                .ToList();

            int notuGirilmemisSayi = sonDersKayitlari.Count(n => string.IsNullOrEmpty(n.HarfNotu));
            int basarisizSayi = sonDersKayitlari.Count(n => !string.IsNullOrEmpty(n.HarfNotu) && !basariliHarfler.Contains(n.HarfNotu));

            var basarilanDersIdleri = new HashSet<int>(
                sonDersKayitlari
                    .Where(n => !string.IsNullOrEmpty(n.HarfNotu) && basariliHarfler.Contains(n.HarfNotu))
                    .Select(n => n.DersId));

            int eksikZorunluSayi = zorunluDersler.Count(z => !basarilanDersIdleri.Contains(z.DersId));

            bool aktsTamam = transkript.ToplamBasariliAKTS >= gerekenAkts;
            bool gnoTamam = transkript.GenelNotOrtalamasi >= gerekenMinGno;
            bool basarisizYok = basarisizSayi == 0 && notuGirilmemisSayi == 0;
            bool zorunlularTamam = eksikZorunluSayi == 0;

            var durum = new MezuniyetDurumu
            {
                GerekenAKTS = gerekenAkts,
                TamamlananAKTS = transkript.ToplamBasariliAKTS,
                TamamlananYerelKredi = transkript.ToplamBasariliYerelKredi,
                GerekenMinGNO = gerekenMinGno,
                MevcutGNO = transkript.GenelNotOrtalamasi,
                BasarisizDersSayisi = basarisizSayi,
                NotuGirilmemisDersSayisi = notuGirilmemisSayi,
                EksikZorunluDersSayisi = eksikZorunluSayi,
                MezunOlabilirMi = aktsTamam && gnoTamam && basarisizYok && zorunlularTamam
            };

            durum.DenetimMaddeleri.Add(aktsTamam
                ? $"[UYGUN] AKTS Şartı: {durum.TamamlananAKTS} / {durum.GerekenAKTS} AKTS tamamlandı."
                : $"[EKSİK] AKTS Şartı: {durum.TamamlananAKTS} / {durum.GerekenAKTS} AKTS (Eksik: {durum.GerekenAKTS - durum.TamamlananAKTS} AKTS).");

            durum.DenetimMaddeleri.Add(gnoTamam
                ? $"[UYGUN] GNO Şartı: {durum.MevcutGNO:0.00} >= {durum.GerekenMinGNO:0.00}."
                : $"[EKSİK] GNO Şartı: {durum.MevcutGNO:0.00} < {durum.GerekenMinGNO:0.00}.");

            durum.DenetimMaddeleri.Add(basarisizSayi == 0
                ? "[UYGUN] Başarısız (kalınan) ders bulunmamaktadır."
                : $"[EKSİK] Başarısız ders sayısı: {basarisizSayi}.");

            durum.DenetimMaddeleri.Add(notuGirilmemisSayi == 0
                ? "[UYGUN] Notu girilmemiş aktif ders kaydı bulunmamaktadır."
                : $"[EKSİK] Notu girilmemiş ders sayısı: {notuGirilmemisSayi}.");

            durum.DenetimMaddeleri.Add(zorunlularTamam
                ? "[UYGUN] Müfredattaki tüm aktif zorunlu dersler başarıyla tamamlandı."
                : $"[EKSİK] Tamamlanmamış zorunlu ders sayısı: {eksikZorunluSayi}.");

            return durum;
        }
    }
}
