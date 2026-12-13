using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class NotGirisForm : Form
    {
        private readonly DersVeriErisim _dersVeri = new DersVeriErisim();
        private readonly NotVeriErisim _notVeri = new NotVeriErisim();
        private readonly NotHesaplamaServisi _hesaplamaServisi = new NotHesaplamaServisi();
        private List<NotKaydi> _sinifNotlari = new List<NotKaydi>();
        private NotKaydi _seciliNot;

        public NotGirisForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvSinifNotlari);
        }

        private void NotGirisForm_Load(object sender, EventArgs e)
        {
            try
            {
                cmbDonem.DataSource = _dersVeri.DonemleriListele();
                cmbDonem.DisplayMember = "GorunenAd";
                cmbDers.DataSource = _dersVeri.Listele().Where(d => d.AktifMi).ToList();
                SinifiYukle();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Not giriş ekranı yüklenirken");
            }
        }

        private void SinifiYukle()
        {
            if (!(cmbDonem.SelectedItem is Donem donem) || !(cmbDers.SelectedItem is Ders ders))
            {
                return;
            }

            try
            {
                _sinifNotlari = _notVeri.DersSinifNotlariniGetir(ders.DersId, donem.DonemId);
                GridiYenile();
                lblDegerlendirmeOzeti.Text =
                    $"Ders: {ders.DersKodu} | Vize %{ders.VizeOrani} - Final %{ders.FinalOrani} | Yöntem: {ders.DegerlendirmeTuru} | Öğrenci: {_sinifNotlari.Count}";
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Sınıf notları getirilirken");
            }
        }

        private void GridiYenile()
        {
            dgvSinifNotlari.DataSource = null;
            dgvSinifNotlari.DataSource = _sinifNotlari;

            string[] gizli =
            {
                "NotId", "KayitId", "OgrenciId", "DersId", "DonemId",
                "DersKodu", "DersAdi", "YerelKredi", "AKTS",
                "VizeOrani", "FinalOrani", "DegerlendirmeTuru", "DonemGorunumu",
                "GuncellemeTarihi", "GecerliFinalNotu"
            };
            foreach (string kolon in gizli)
            {
                if (dgvSinifNotlari.Columns.Contains(kolon))
                    dgvSinifNotlari.Columns[kolon].Visible = false;
            }

            foreach (DataGridViewColumn col in dgvSinifNotlari.Columns)
            {
                col.ReadOnly = col.Name != "VizeNotu" && col.Name != "FinalNotu" && col.Name != "ButunlemeNotu";
            }

            if (dgvSinifNotlari.Columns.Contains("OgrenciNo"))
                dgvSinifNotlari.Columns["OgrenciNo"].HeaderText = "Öğrenci No";
            if (dgvSinifNotlari.Columns.Contains("OgrenciAdSoyad"))
                dgvSinifNotlari.Columns["OgrenciAdSoyad"].HeaderText = "Ad Soyad";
            if (dgvSinifNotlari.Columns.Contains("VizeNotu"))
                dgvSinifNotlari.Columns["VizeNotu"].HeaderText = "Vize";
            if (dgvSinifNotlari.Columns.Contains("FinalNotu"))
                dgvSinifNotlari.Columns["FinalNotu"].HeaderText = "Final";
            if (dgvSinifNotlari.Columns.Contains("ButunlemeNotu"))
                dgvSinifNotlari.Columns["ButunlemeNotu"].HeaderText = "Bütünleme";
            if (dgvSinifNotlari.Columns.Contains("AgirlikliBasariNotu"))
                dgvSinifNotlari.Columns["AgirlikliBasariNotu"].HeaderText = "Başarı Notu";
            if (dgvSinifNotlari.Columns.Contains("TSkoru"))
                dgvSinifNotlari.Columns["TSkoru"].HeaderText = "T-Skoru";
            if (dgvSinifNotlari.Columns.Contains("HarfNotu"))
                dgvSinifNotlari.Columns["HarfNotu"].HeaderText = "Harf";
        }

        private void btnSinifiGetir_Click(object sender, EventArgs e)
        {
            SinifiYukle();
        }

        private void dgvSinifNotlari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvSinifNotlari.Rows[e.RowIndex].DataBoundItem is NotKaydi secili)
            {
                _seciliNot = secili;
                lblSeciliOgrenci.Text = $"Seçili: {secili.OgrenciNo} - {secili.OgrenciAdSoyad}";
                txtVize.Text = secili.VizeNotu?.ToString("0.##") ?? string.Empty;
                txtFinal.Text = secili.FinalNotu?.ToString("0.##") ?? string.Empty;
                txtButunleme.Text = secili.ButunlemeNotu?.ToString("0.##") ?? string.Empty;
            }
        }

        private void btnSatirUygula_Click(object sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan bir öğrenci satırı seçin.");
                return;
            }

            try
            {
                _seciliNot.VizeNotu = MetindenNullableNotOku(txtVize.Text, "Vize");
                _seciliNot.FinalNotu = MetindenNullableNotOku(txtFinal.Text, "Final");
                _seciliNot.ButunlemeNotu = MetindenNullableNotOku(txtButunleme.Text, "Bütünleme");
                GridiYenile();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Not satıra uygulanırken");
            }
        }

        private void btnHesaplaVeKaydet_Click(object sender, EventArgs e)
        {
            if (!(cmbDers.SelectedItem is Ders ders))
            {
                TemaYardimcisi.UyariGoster("Lütfen bir ders seçin.");
                return;
            }

            try
            {
                dgvSinifNotlari.EndEdit();
                SinifDegerlendirmeSonucu sonuc = _hesaplamaServisi.SinifiDegerlendirVeKaydet(ders, _sinifNotlari);
                GridiYenile();

                lblDegerlendirmeOzeti.Text =
                    $"{sonuc.KullanilanYontem}\n{sonuc.Aciklama}\nGeçen: {sonuc.GecenOgrenci} | Kalan: {sonuc.KalanOgrenci}";

                TemaYardimcisi.BilgiGoster(
                    $"Değerlendirme tamamlandı ve veritabanına kaydedildi.\n\n" +
                    $"Yöntem: {sonuc.KullanilanYontem}\n" +
                    $"Sınıf Ortalaması: {(sonuc.SinifOrtalamasi.HasValue ? sonuc.SinifOrtalamasi.Value.ToString("0.00") : "-")}\n" +
                    $"Geçen: {sonuc.GecenOgrenci} | Kalan: {sonuc.KalanOgrenci}\n" +
                    $"Detay: {sonuc.Aciklama}");
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Not değerlendirme ve kaydetme");
            }
        }

        private static decimal? MetindenNullableNotOku(string metin, string alanAdi)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return null;
            }

            string duzeltilmis = metin.Trim().Replace(',', '.');
            if (!decimal.TryParse(duzeltilmis, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal sonuc))
            {
                throw new FormatException($"{alanAdi} alanı geçerli bir sayı olmalıdır.");
            }
            return sonuc;
        }
    }
}
