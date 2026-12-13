using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class YonetmelikAyarlariForm : Form
    {
        private readonly YonetmelikVeriErisim _yonetmelikVeri = new YonetmelikVeriErisim();
        private DataTable _kurallarTablosu;
        private List<HarfNotuTanimi> _skalaListesi;

        public YonetmelikAyarlariForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvKurallar);
            TemaYardimcisi.GridStiliUygula(dgvSkala);
            TemaYardimcisi.GridStiliUygula(dgvBagilTablo);
        }

        private void YonetmelikAyarlariForm_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                _kurallarTablosu = _yonetmelikVeri.KurallariTabloOlarakGetir();
                dgvKurallar.DataSource = _kurallarTablosu;
                if (dgvKurallar.Columns.Contains("KuralId")) dgvKurallar.Columns["KuralId"].ReadOnly = true;
                if (dgvKurallar.Columns.Contains("KuralAdi")) dgvKurallar.Columns["KuralAdi"].ReadOnly = true;
                if (dgvKurallar.Columns.Contains("Aciklama")) dgvKurallar.Columns["Aciklama"].ReadOnly = true;

                _skalaListesi = _yonetmelikVeri.HarfNotuSkalasiniGetir();
                dgvSkala.DataSource = _skalaListesi;
                if (dgvSkala.Columns.Contains("SkalaId")) dgvSkala.Columns["SkalaId"].ReadOnly = true;
                if (dgvSkala.Columns.Contains("HarfNotu")) dgvSkala.Columns["HarfNotu"].ReadOnly = true;

                dgvBagilTablo.DataSource = _yonetmelikVeri.BagilTSkoruTablosunuGetir();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Yönetmelik ayarları yüklenirken");
            }
        }

        private void btnKurallariKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                dgvKurallar.EndEdit();
                foreach (DataRow satir in _kurallarTablosu.Rows)
                {
                    string ad = satir["KuralAdi"]?.ToString();
                    string deger = satir["Deger"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(ad))
                    {
                        _yonetmelikVeri.KuralGuncelle(ad, deger);
                    }
                }
                TemaYardimcisi.BilgiGoster("Yönetmelik parametreleri güncellendi.");
                VerileriYukle();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Yönetmelik kuralları kaydedilirken");
            }
        }

        private void btnSkalayiKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                dgvSkala.EndEdit();
                foreach (HarfNotuTanimi tanim in _skalaListesi)
                {
                    _yonetmelikVeri.HarfNotuSkalasiGuncelle(tanim);
                }
                TemaYardimcisi.BilgiGoster("Harf notu skalası güncellendi.");
                VerileriYukle();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Harf skalası kaydedilirken");
            }
        }
    }
}
