using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class DersKayitForm : Form
    {
        private readonly OgrenciVeriErisim _ogrenciVeri = new OgrenciVeriErisim();
        private readonly DersVeriErisim _dersVeri = new DersVeriErisim();
        private readonly DersKayitVeriErisim _kayitVeri = new DersKayitVeriErisim();
        private readonly KrediKontrolServisi _krediKontrol = new KrediKontrolServisi();
        private bool _yukleniyor;

        public DersKayitForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvDonemKayitlari);
        }

        private void DersKayitForm_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                _yukleniyor = true;

                List<Ogrenci> ogrenciler = _ogrenciVeri.Listele().Where(o => o.AktifMi).ToList();
                cmbOgrenci.DataSource = ogrenciler;
                cmbOgrenci.DisplayMember = "OgrenciNo";

                List<Donem> donemler = _dersVeri.DonemleriListele();
                cmbDonem.DataSource = donemler;
                cmbDonem.DisplayMember = "GorunenAd";

                List<Ders> dersler = _dersVeri.Listele().Where(d => d.AktifMi).ToList();
                cmbDers.DataSource = dersler;

                _yukleniyor = false;
                KayitlariVeKrediDurumunuYenile();
            }
            catch (Exception ex)
            {
                _yukleniyor = false;
                TemaYardimcisi.HataGoster(ex, "Ders kayıt ekranı yüklenirken");
            }
        }

        private void KayitlariVeKrediDurumunuYenile()
        {
            if (_yukleniyor) return;
            if (!(cmbOgrenci.SelectedItem is Ogrenci ogrenci) || !(cmbDonem.SelectedItem is Donem donem))
            {
                dgvDonemKayitlari.DataSource = null;
                return;
            }

            try
            {
                List<DersKaydi> kayitlar = _kayitVeri.OgrenciDonemKayitlariniGetir(ogrenci.OgrenciId, donem.DonemId);
                dgvDonemKayitlari.DataSource = kayitlar;

                string[] gizliKolonlar = { "OgrenciId", "DersId", "DonemId", "OgrenciNo", "OgrenciAdSoyad", "DonemGorunumu" };
                foreach (string kolon in gizliKolonlar)
                {
                    if (dgvDonemKayitlari.Columns.Contains(kolon))
                        dgvDonemKayitlari.Columns[kolon].Visible = false;
                }

                if (dgvDonemKayitlari.Columns.Contains("KayitId"))
                    dgvDonemKayitlari.Columns["KayitId"].HeaderText = "Kayıt ID";
                if (dgvDonemKayitlari.Columns.Contains("DersKodu"))
                    dgvDonemKayitlari.Columns["DersKodu"].HeaderText = "Ders Kodu";
                if (dgvDonemKayitlari.Columns.Contains("DersAdi"))
                    dgvDonemKayitlari.Columns["DersAdi"].HeaderText = "Ders Adı";
                if (dgvDonemKayitlari.Columns.Contains("YerelKredi"))
                    dgvDonemKayitlari.Columns["YerelKredi"].HeaderText = "Yerel Kredi";
                if (dgvDonemKayitlari.Columns.Contains("TekrarMi"))
                    dgvDonemKayitlari.Columns["TekrarMi"].HeaderText = "Tekrar";
                if (dgvDonemKayitlari.Columns.Contains("KayitTarihi"))
                    dgvDonemKayitlari.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";

                KrediKontrolSonucu durum = _krediKontrol.DonemKrediDurumunuGetir(ogrenci.OgrenciId, donem.DonemId);
                lblAktsDurum.Text = durum.Mesaj;
                lblGnoBilgi.Text = $"Öğrenci: {ogrenci.AdSoyad} | GNO: {durum.OgrenciGNO:0.00} | Maks. AKTS: {durum.IzinVerilenMaxAKTS}";
                prgAkts.Maximum = Math.Max(1, durum.IzinVerilenMaxAKTS);
                prgAkts.Value = Math.Min(durum.MevcutDonemAKTS, prgAkts.Maximum);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Kayıtlar yüklenirken");
            }
        }

        private void SecimDegisti(object sender, EventArgs e)
        {
            KayitlariVeKrediDurumunuYenile();
        }

        private void btnKayitEkle_Click(object sender, EventArgs e)
        {
            if (!(cmbOgrenci.SelectedItem is Ogrenci ogrenci) ||
                !(cmbDonem.SelectedItem is Donem donem) ||
                !(cmbDers.SelectedItem is Ders ders))
            {
                TemaYardimcisi.UyariGoster("Lütfen öğrenci, dönem ve ders seçimi yapın.");
                return;
            }

            try
            {
                KrediKontrolSonucu kontrol = _krediKontrol.DonemKrediDurumunuGetir(ogrenci.OgrenciId, donem.DonemId, ders);
                if (!kontrol.UygunMu)
                {
                    TemaYardimcisi.UyariGoster(kontrol.Mesaj, "AKTS / Kayıt Kısıtı");
                    return;
                }

                bool tekrarMi = _kayitVeri.DersDahaOnceAlindiMi(ogrenci.OgrenciId, ders.DersId, donem.DonemId);
                _kayitVeri.KayitEkle(ogrenci.OgrenciId, ders.DersId, donem.DonemId, tekrarMi);
                TemaYardimcisi.BilgiGoster(tekrarMi
                    ? $"{ders.DersKodu} dersi TEKRAR dersi olarak kaydedildi."
                    : $"{ders.DersKodu} dersi başarıyla eklendi.");

                KayitlariVeKrediDurumunuYenile();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Ders kaydı ekleme");
            }
        }

        private void btnKayitSil_Click(object sender, EventArgs e)
        {
            if (dgvDonemKayitlari.CurrentRow == null || !(dgvDonemKayitlari.CurrentRow.DataBoundItem is DersKaydi secili))
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan silmek istediğiniz ders kaydını seçin.");
                return;
            }

            if (!TemaYardimcisi.OnayIste($"{secili.DersKodu} - {secili.DersAdi} kaydını (varsa notuyla birlikte) silmek istiyor musunuz?"))
            {
                return;
            }

            try
            {
                _kayitVeri.KayitSil(secili.KayitId);
                TemaYardimcisi.BilgiGoster("Ders kaydı silindi.");
                KayitlariVeKrediDurumunuYenile();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Ders kaydı silme");
            }
        }
    }
}
