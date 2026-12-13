using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class DersYonetimForm : Form
    {
        private readonly DersVeriErisim _dersVeri = new DersVeriErisim();
        private readonly YonetmelikVeriErisim _yonetmelikVeri = new YonetmelikVeriErisim();
        private int? _seciliDersId;
        private bool _oranGuncelleniyor;

        public DersYonetimForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvDersler);
            cmbDegerlendirmeTuru.SelectedIndex = 0;
            cmbDonemAdi.SelectedIndex = 0;
        }

        private void DersYonetimForm_Load(object sender, EventArgs e)
        {
            VarsayilanOranlariYukle();
            DersleriYukle();
        }

        private void VarsayilanOranlariYukle()
        {
            try
            {
                var kurallar = _yonetmelikVeri.KurallariGetir();
                _oranGuncelleniyor = true;
                nudVizeOrani.Value = YonetmelikVeriErisim.KuralIntOku(kurallar, "VarsayilanVizeOrani");
                nudFinalOrani.Value = YonetmelikVeriErisim.KuralIntOku(kurallar, "VarsayilanFinalOrani");
            }
            catch
            {

            }
            finally
            {
                _oranGuncelleniyor = false;
            }
        }

        private void DersleriYukle(string arama = "")
        {
            try
            {
                List<Ders> liste = _dersVeri.Listele(arama);
                dgvDersler.DataSource = liste;

                if (dgvDersler.Columns.Contains("DersId"))
                    dgvDersler.Columns["DersId"].HeaderText = "ID";
                if (dgvDersler.Columns.Contains("DersKodu"))
                    dgvDersler.Columns["DersKodu"].HeaderText = "Kod";
                if (dgvDersler.Columns.Contains("DersAdi"))
                    dgvDersler.Columns["DersAdi"].HeaderText = "Ders Adı";
                if (dgvDersler.Columns.Contains("YerelKredi"))
                    dgvDersler.Columns["YerelKredi"].HeaderText = "Kredi";
                if (dgvDersler.Columns.Contains("DonemSeviyesi"))
                    dgvDersler.Columns["DonemSeviyesi"].HeaderText = "Yarıyıl";
                if (dgvDersler.Columns.Contains("ZorunluMu"))
                    dgvDersler.Columns["ZorunluMu"].HeaderText = "Zorunlu";
                if (dgvDersler.Columns.Contains("VizeOrani"))
                    dgvDersler.Columns["VizeOrani"].HeaderText = "Vize %";
                if (dgvDersler.Columns.Contains("FinalOrani"))
                    dgvDersler.Columns["FinalOrani"].HeaderText = "Final %";
                if (dgvDersler.Columns.Contains("DegerlendirmeTuru"))
                    dgvDersler.Columns["DegerlendirmeTuru"].HeaderText = "Değerlendirme";
                if (dgvDersler.Columns.Contains("AktifMi"))
                    dgvDersler.Columns["AktifMi"].HeaderText = "Aktif";
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Dersler yüklenirken");
            }
        }

        private Ders FormdanDersOlustur()
        {
            var ders = new Ders
            {
                DersId = _seciliDersId ?? 0,
                DersKodu = txtDersKodu.Text,
                DersAdi = txtDersAdi.Text,
                YerelKredi = nudYerelKredi.Value,
                AKTS = (int)nudAkts.Value,
                DonemSeviyesi = (int)nudDonemSeviyesi.Value,
                ZorunluMu = chkZorunluMu.Checked,
                VizeOrani = (int)nudVizeOrani.Value,
                FinalOrani = (int)nudFinalOrani.Value,
                DegerlendirmeTuru = cmbDegerlendirmeTuru.SelectedItem?.ToString() ?? "Mutlak",
                AktifMi = chkAktifMi.Checked
            };
            ders.OranToplaminiDogrula();
            return ders;
        }

        private void FormuTemizle()
        {
            _seciliDersId = null;
            txtDersKodu.Clear();
            txtDersAdi.Clear();
            nudYerelKredi.Value = 3;
            nudAkts.Value = 5;
            nudDonemSeviyesi.Value = 1;
            chkZorunluMu.Checked = true;
            chkAktifMi.Checked = true;
            cmbDegerlendirmeTuru.SelectedIndex = 0;
            VarsayilanOranlariYukle();
            txtDersKodu.Focus();
        }

        private void nudVizeOrani_ValueChanged(object sender, EventArgs e)
        {
            if (_oranGuncelleniyor) return;
            _oranGuncelleniyor = true;
            nudFinalOrani.Value = 100 - nudVizeOrani.Value;
            _oranGuncelleniyor = false;
        }

        private void nudFinalOrani_ValueChanged(object sender, EventArgs e)
        {
            if (_oranGuncelleniyor) return;
            _oranGuncelleniyor = true;
            nudVizeOrani.Value = 100 - nudFinalOrani.Value;
            _oranGuncelleniyor = false;
        }

        private void btnDersEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Ders ders = FormdanDersOlustur();
                _dersVeri.Ekle(ders);
                TemaYardimcisi.BilgiGoster("Ders başarıyla eklendi: " + ders.ToString());
                FormuTemizle();
                DersleriYukle(txtDersAra.Text);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Ders ekleme");
            }
        }

        private void btnDersGuncelle_Click(object sender, EventArgs e)
        {
            if (!_seciliDersId.HasValue)
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan güncellenecek dersi seçin.");
                return;
            }

            try
            {
                Ders ders = FormdanDersOlustur();
                _dersVeri.Guncelle(ders);
                TemaYardimcisi.BilgiGoster("Ders bilgileri güncellendi.");
                FormuTemizle();
                DersleriYukle(txtDersAra.Text);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Ders güncelleme");
            }
        }

        private void btnDersSil_Click(object sender, EventArgs e)
        {
            if (!_seciliDersId.HasValue)
            {
                TemaYardimcisi.UyariGoster("Lütfen tablodan silinecek dersi seçin.");
                return;
            }

            if (!TemaYardimcisi.OnayIste("Seçili dersi silmek istediğinize emin misiniz?"))
            {
                return;
            }

            try
            {
                _dersVeri.Sil(_seciliDersId.Value);
                TemaYardimcisi.BilgiGoster("Ders kaydı silindi.");
                FormuTemizle();
                DersleriYukle(txtDersAra.Text);
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Ders silme");
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnDonemEkle_Click(object sender, EventArgs e)
        {
            try
            {
                string yil = txtAkademikYil.Text.Trim();
                if (string.IsNullOrWhiteSpace(yil))
                {
                    TemaYardimcisi.UyariGoster("Akademik yıl alanı boş bırakılamaz (örn. 2026-2027).");
                    return;
                }

                var donem = new Donem
                {
                    AkademikYil = yil,
                    DonemAdi = cmbDonemAdi.SelectedItem?.ToString() ?? "Güz",
                    AktifMi = true
                };
                _dersVeri.DonemEkle(donem);
                TemaYardimcisi.BilgiGoster($"Dönem eklendi: {donem.GorunenAd}");
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Dönem ekleme");
            }
        }

        private void btnDersAra_Click(object sender, EventArgs e)
        {
            DersleriYukle(txtDersAra.Text);
        }

        private void btnDersYenile_Click(object sender, EventArgs e)
        {
            txtDersAra.Clear();
            DersleriYukle();
        }

        private void dgvDersler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvDersler.Rows[e.RowIndex].DataBoundItem is Ders secili)
            {
                _seciliDersId = secili.DersId;
                txtDersKodu.Text = secili.DersKodu;
                txtDersAdi.Text = secili.DersAdi;
                nudYerelKredi.Value = secili.YerelKredi;
                nudAkts.Value = secili.AKTS;
                nudDonemSeviyesi.Value = secili.DonemSeviyesi;
                chkZorunluMu.Checked = secili.ZorunluMu;
                chkAktifMi.Checked = secili.AktifMi;
                cmbDegerlendirmeTuru.SelectedItem = secili.DegerlendirmeTuru;

                _oranGuncelleniyor = true;
                nudVizeOrani.Value = secili.VizeOrani;
                nudFinalOrani.Value = secili.FinalOrani;
                _oranGuncelleniyor = false;
            }
        }
    }
}
