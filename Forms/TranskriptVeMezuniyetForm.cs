using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class TranskriptVeMezuniyetForm : Form
    {
        private readonly OgrenciVeriErisim _ogrenciVeri = new OgrenciVeriErisim();
        private readonly OrtalamaVeTranskriptServisi _transkriptServisi = new OrtalamaVeTranskriptServisi();
        private readonly MezuniyetDenetimServisi _mezuniyetServisi = new MezuniyetDenetimServisi();

        private TranskriptRaporu _sonRapor;
        private MezuniyetDurumu _sonMezuniyet;

        public TranskriptVeMezuniyetForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvTranskript);
            TemaYardimcisi.GridStiliUygula(dgvDonemOzetleri);
        }

        private void TranskriptVeMezuniyetForm_Load(object sender, EventArgs e)
        {
            try
            {
                cmbOgrenci.DataSource = _ogrenciVeri.Listele();
                RaporuYukle();
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Transkript ekranı yüklenirken");
            }
        }

        private void RaporuYukle()
        {
            if (!(cmbOgrenci.SelectedItem is Ogrenci ogrenci))
            {
                return;
            }

            try
            {
                _sonRapor = _transkriptServisi.TranskriptOlustur(ogrenci.OgrenciId);
                _sonMezuniyet = _mezuniyetServisi.MezuniyetDenetle(ogrenci.OgrenciId);

                lblOgrenciOzet.Text = ogrenci.BilgileriOzetle();
                lblGnoDeger.Text = $"GNO: {_sonRapor.GenelNotOrtalamasi:0.00}";
                lblAktsDeger.Text = $"Başarılı AKTS: {_sonMezuniyet.TamamlananAKTS} / {_sonMezuniyet.GerekenAKTS}";
                lblKrediDeger.Text = $"Yerel Kredi: {_sonMezuniyet.TamamlananYerelKredi:0.##}";

                lblMezuniyetSonuc.Text = _sonMezuniyet.MezunOlabilirMi
                    ? "MEZUNİYETE UYGUN"
                    : "MEZUNİYET ŞARTLARI EKSİK";
                lblMezuniyetSonuc.ForeColor = _sonMezuniyet.MezunOlabilirMi
                    ? TemaYardimcisi.BasariYesil
                    : TemaYardimcisi.HataKirmizi;

                dgvTranskript.DataSource = _sonRapor.Satirlar;
                if (dgvTranskript.Columns.Contains("DonemId"))
                    dgvTranskript.Columns["DonemId"].Visible = false;
                if (dgvTranskript.Columns.Contains("DonemGorunumu"))
                    dgvTranskript.Columns["DonemGorunumu"].HeaderText = "Dönem";
                if (dgvTranskript.Columns.Contains("DersKodu"))
                    dgvTranskript.Columns["DersKodu"].HeaderText = "Kod";
                if (dgvTranskript.Columns.Contains("DersAdi"))
                    dgvTranskript.Columns["DersAdi"].HeaderText = "Ders";
                if (dgvTranskript.Columns.Contains("YerelKredi"))
                    dgvTranskript.Columns["YerelKredi"].HeaderText = "Kredi";
                if (dgvTranskript.Columns.Contains("AgirlikliBasariNotu"))
                    dgvTranskript.Columns["AgirlikliBasariNotu"].HeaderText = "Başarı";
                if (dgvTranskript.Columns.Contains("HarfNotu"))
                    dgvTranskript.Columns["HarfNotu"].HeaderText = "Harf";
                if (dgvTranskript.Columns.Contains("TekrarMi"))
                    dgvTranskript.Columns["TekrarMi"].HeaderText = "Tekrar";

                dgvDonemOzetleri.DataSource = _sonRapor.DonemOzetleri;
                if (dgvDonemOzetleri.Columns.Contains("DonemId"))
                    dgvDonemOzetleri.Columns["DonemId"].Visible = false;
                if (dgvDonemOzetleri.Columns.Contains("DonemGorunumu"))
                    dgvDonemOzetleri.Columns["DonemGorunumu"].HeaderText = "Dönem";
                if (dgvDonemOzetleri.Columns.Contains("DonemYerelKredi"))
                    dgvDonemOzetleri.Columns["DonemYerelKredi"].HeaderText = "Kredi";
                if (dgvDonemOzetleri.Columns.Contains("DonemAKTS"))
                    dgvDonemOzetleri.Columns["DonemAKTS"].HeaderText = "AKTS";

                lstMezuniyetMaddeleri.Items.Clear();
                foreach (string madde in _sonMezuniyet.DenetimMaddeleri)
                {
                    lstMezuniyetMaddeleri.Items.Add(madde);
                }
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Transkript ve mezuniyet raporu oluşturulurken");
            }
        }

        private void btnRaporGetir_Click(object sender, EventArgs e)
        {
            RaporuYukle();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (!(cmbOgrenci.SelectedItem is Ogrenci ogrenci) || _sonRapor == null || _sonMezuniyet == null)
            {
                TemaYardimcisi.UyariGoster("Önce bir öğrencinin transkript raporunu oluşturun.");
                return;
            }

            using (var kaydetDialog = new SaveFileDialog())
            {
                kaydetDialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                kaydetDialog.FileName = $"Transkript_{ogrenci.OgrenciNo}.txt";
                if (kaydetDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("============================================================");
                    sb.AppendLine("        AKADEMİK ÖĞRENCİ BİLGİ SİSTEMİ - TRANSKRİPT");
                    sb.AppendLine("============================================================");
                    sb.AppendLine(ogrenci.BilgileriOzetle());
                    sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
                    sb.AppendLine("------------------------------------------------------------");
                    foreach (TranskriptSatiri s in _sonRapor.Satirlar)
                    {
                        sb.AppendLine(
                            $"{s.DonemGorunumu,-18} | {s.DersKodu,-10} | {s.DersAdi,-28} | Krd:{s.YerelKredi,4:0.#} | AKTS:{s.AKTS,2} | Not:{(s.AgirlikliBasariNotu?.ToString("0.00") ?? "-"),6} | Harf:{s.HarfNotu,-2} | {s.Durum}");
                    }
                    sb.AppendLine("------------------------------------------------------------");
                    sb.AppendLine("DÖNEM ORTALAMALARI:");
                    foreach (DonemOrtalamasi d in _sonRapor.DonemOzetleri)
                    {
                        sb.AppendLine($"- {d.DonemGorunumu}: DNO = {d.DNO:0.00} (Kredi: {d.DonemYerelKredi:0.#}, AKTS: {d.DonemAKTS})");
                    }
                    sb.AppendLine("------------------------------------------------------------");
                    sb.AppendLine($"GENEL NOT ORTALAMASI (GNO): {_sonRapor.GenelNotOrtalamasi:0.00}");
                    sb.AppendLine($"BAŞARILI AKTS / YEREL KREDİ: {_sonMezuniyet.TamamlananAKTS} AKTS / {_sonMezuniyet.TamamlananYerelKredi:0.##} Kredi");
                    sb.AppendLine($"MEZUNİYET DURUMU: {(_sonMezuniyet.MezunOlabilirMi ? "MEZUNİYETE UYGUN" : "EKSİK ŞARTLAR MEVCUT")}");
                    foreach (string m in _sonMezuniyet.DenetimMaddeleri)
                    {
                        sb.AppendLine("  * " + m);
                    }

                    File.WriteAllText(kaydetDialog.FileName, sb.ToString(), Encoding.UTF8);
                    TemaYardimcisi.BilgiGoster("Transkript dosyası kaydedildi:\n" + kaydetDialog.FileName);
                }
                catch (Exception ex)
                {
                    TemaYardimcisi.HataGoster(ex, "Transkript dışa aktarma");
                }
            }
        }
    }
}
