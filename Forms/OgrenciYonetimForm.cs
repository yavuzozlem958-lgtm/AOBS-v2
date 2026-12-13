using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class OgrenciYonetimForm : Form
    {
        private readonly OgrenciVeriErisim _ogrenciVeri = new OgrenciVeriErisim();
        private readonly KullaniciVeriErisim _kullaniciVeri = new KullaniciVeriErisim();
        private readonly GirisServisi _girisServisi = new GirisServisi();
        private int? _seciliOgrenciId;

        public OgrenciYonetimForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvOgrenciler);
            cmbProgramTuru.SelectedIndex = 0;
        }

        private void OgrenciYonetimForm_Load(object sender, EventArgs e)
        {
            OgrencileriYukle();
        }

        private void OgrencileriYukle(string arama = "")
        {
            try
            {
                List<Ogrenci> liste = _ogrenciVeri.Listele(arama);
                dgvOgrenciler.DataSource = liste;

                if (dgvOgrenciler.Columns.Contains("RolAdi"))
                    dgvOgrenciler.Columns["RolAdi"].Visible = false;
                if (dgvOgrenciler.Columns.Contains("OgrenciId"))
                    dgvOgrenciler.Columns["OgrenciId"].HeaderText = "ID";
                if (dgvOgrenciler.Columns.Contains("OgrenciNo"))
                    dgvOgrenciler.Columns["OgrenciNo"].HeaderText = "Öğrenci No";
                if (dgvOgrenciler.Columns.Contains("TcKimlikNo"))
                    dgvOgrenciler.Columns["TcKimlikNo"].HeaderText = "TC Kimlik";
                if (dgvOgrenciler.Columns.Contains("AdSoyad"))
                    dgvOgrenciler.Columns["AdSoyad"].Visible = false;
                if (dgvOgrenciler.Columns.Contains("ProgramTuru"))
                    dgvOgrenciler.Columns["ProgramTuru"].HeaderText = "Program";
                if (dgvOgrenciler.Columns.Contains("KayitTarihi"))
                    dgvOgrenciler.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
                if (dgvOgrenciler.Columns.Contains("AktifMi"))
                    dgvOgrenciler.Columns["AktifMi"].HeaderText = "Aktif";
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Öğrenci listesi yüklenirken");
            }
        }

        private Ogrenci FormdanOgrenciOlustur()
        {
            return new Ogrenci
            {
                OgrenciId = _seciliOgrenciId ?? 0,
                OgrenciNo = txtOgrenciNo.Text,
                TcKimlikNo = txtTcKimlikNo.Text,
                Ad = txtAd.Text,
                Soyad = txtSoyad.Text,
                Eposta = txtEposta.Text,
                Telefon = txtTelefon.Text,
                Bolum = txtBolum.Text,
                ProgramTuru = cmbProgramTuru.SelectedItem?.ToString() ?? "Lisans",
                AktifMi = chkAktifMi.Checked
            };
        }

        private void FormuTemizle()
        {
            _seciliOgrenciId = null;
            txtOgrenciNo.Clear();
            txtTcKimlikNo.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtEposta.Clear();
            txtTelefon.Clear();
            txtBolum.Clear();
            cmbProgramTuru.SelectedIndex = 0;
            chkAktifMi.Checked = true;
            txtSifre.Clear();
            txtOgrenciNo.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtSifre.Text.Trim().Length < 4)
            {
                TemaYardimcisi.UyariGoster("Yeni öğrenci eklerken en az 4 karakterli bir giriş şifresi belirleyin.");
                txtSifre.Focus();
                return;
            }

            try
            {
                Ogrenci ogrenci = FormdanOgrenciOlustur();
                int yeniId = _ogrenciVeri.Ekle(ogrenci);
                _girisServisi.OgrenciHesabiOlustur(yeniId, ogrenci.OgrenciNo, txtSifre.Text, ogrenci.AktifMi);
                TemaYardimcisi.BilgiGoster("Öğrenci ve giriş hesabı başarıyla eklendi:\n" + ogrenci.BilgileriOzetle());
                FormuTemizle();
                OgrencileriYukle(txtAra.Text);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Öğrenci ekleme");
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliOgrenciId.HasValue)
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan güncellemek istediğiniz öğrenciyi seçin.");
                return;
            }

            try
            {
                Ogrenci ogrenci = FormdanOgrenciOlustur();
                _ogrenciVeri.Guncelle(ogrenci);
                _kullaniciVeri.OgrenciHesabiniSenkronizeEt(ogrenci.OgrenciId, ogrenci.OgrenciNo, ogrenci.AktifMi);
                if (!string.IsNullOrWhiteSpace(txtSifre.Text))
                {
                    _girisServisi.OgrenciSifresiGuncelle(ogrenci.OgrenciId, ogrenci.OgrenciNo, txtSifre.Text, ogrenci.AktifMi);
                }
                TemaYardimcisi.BilgiGoster("Öğrenci bilgileri güncellendi.");
                FormuTemizle();
                OgrencileriYukle(txtAra.Text);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Öğrenci güncelleme");
            }
        }

        private void btnSifreGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliOgrenciId.HasValue)
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan şifresini güncellemek istediğiniz öğrenciyi seçin.");
                return;
            }

            try
            {
                _girisServisi.OgrenciSifresiGuncelle(
                    _seciliOgrenciId.Value,
                    txtOgrenciNo.Text.Trim(),
                    txtSifre.Text,
                    chkAktifMi.Checked);
                txtSifre.Clear();
                TemaYardimcisi.BilgiGoster("Seçili öğrencinin giriş şifresi güncellendi.");
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Öğrenci şifre güncelleme");
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (!_seciliOgrenciId.HasValue)
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan silmek istediğiniz öğrenciyi seçin.");
                return;
            }

            if (!TemaYardimcisi.OnayIste("Seçili öğrenciyi silmek istediğinize emin misiniz?"))
            {
                return;
            }

            try
            {
                _ogrenciVeri.Sil(_seciliOgrenciId.Value);
                TemaYardimcisi.BilgiGoster("Öğrenci kaydı silindi.");
                FormuTemizle();
                OgrencileriYukle(txtAra.Text);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Öğrenci silme");
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            OgrencileriYukle(txtAra.Text);
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            OgrencileriYukle();
        }

        private void dgvOgrenciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvOgrenciler.Rows[e.RowIndex].DataBoundItem is Ogrenci secili)
            {
                _seciliOgrenciId = secili.OgrenciId;
                txtOgrenciNo.Text = secili.OgrenciNo;
                txtTcKimlikNo.Text = secili.TcKimlikNo;
                txtAd.Text = secili.Ad;
                txtSoyad.Text = secili.Soyad;
                txtEposta.Text = secili.Eposta;
                txtTelefon.Text = secili.Telefon;
                txtBolum.Text = secili.Bolum;
                cmbProgramTuru.SelectedItem = secili.ProgramTuru;
                chkAktifMi.Checked = secili.AktifMi;
            }
        }
    }
}
