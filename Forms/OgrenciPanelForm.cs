using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;

namespace AOBS.Forms
{
    public partial class OgrenciPanelForm : Form
    {
        private readonly OrtalamaVeTranskriptServisi _transkriptServisi = new OrtalamaVeTranskriptServisi();
        private readonly MezuniyetDenetimServisi _mezuniyetServisi = new MezuniyetDenetimServisi();
        private readonly GirisServisi _girisServisi = new GirisServisi();

        private TranskriptRaporu _sonRapor;
        private MezuniyetDurumu _sonMezuniyet;

        public OgrenciPanelForm()
        {
            InitializeComponent();
            TemaYardimcisi.GridStiliUygula(dgvTranskript);
            TemaYardimcisi.GridStiliUygula(dgvDonemOzetleri);
        }

        private void OgrenciPanelForm_Load(object sender, EventArgs e)
        {
            if (AktifOturum.Ogrenci == null || AktifOturum.Kullanici == null)
            {
                TemaYardimcisi.UyariGoster("Aktif öğrenci oturumu bulunamadı.");
                this.Close();
                return;
            }

            Ogrenci ogrenci = AktifOturum.Ogrenci;
            lblOgrenciBaslik.Text = $"Hoş Geldiniz, {ogrenci.AdSoyad}";
            lblProgramOzet.Text = ogrenci.BilgileriOzetle();
            lblProfilBilgi.Text = $"Kullanıcı Adı: {AktifOturum.Kullanici.KullaniciAdi}\n" + ogrenci.BilgileriOzetle();

            try
            {
                _sonRapor = _transkriptServisi.TranskriptOlustur(ogrenci.OgrenciId);
                _sonMezuniyet = _mezuniyetServisi.MezuniyetDenetle(ogrenci.OgrenciId);

                lblGno.Text = $"GNO: {_sonRapor.GenelNotOrtalamasi:0.00}";
                lblAkts.Text = $"Başarılı AKTS: {_sonMezuniyet.TamamlananAKTS} / {_sonMezuniyet.GerekenAKTS}";
                lblYerelKredi.Text = $"Yerel Kredi: {_sonMezuniyet.TamamlananYerelKredi:0.##}";

                lblMezuniyetDurumu.Text = _sonMezuniyet.MezunOlabilirMi
                    ? "MEZUNİYETE UYGUN"
                    : "MEZUNİYET ŞARTLARI EKSİK";
                lblMezuniyetDurumu.ForeColor = _sonMezuniyet.MezunOlabilirMi
                    ? TemaYardimcisi.BasariYesil
                    : TemaYardimcisi.HataKirmizi;

                dgvTranskript.DataSource = _sonRapor.Satirlar;
                if (dgvTranskript.Columns.Contains("DonemId"))
                    dgvTranskript.Columns["DonemId"].Visible = false;
                if (dgvTranskript.Columns.Contains("DonemGorunumu"))
                    dgvTranskript.Columns["DonemGorunumu"].HeaderText = "Dönem";
                if (dgvTranskript.Columns.Contains("DersKodu"))
                    dgvTranskript.Columns["DersKodu"].HeaderText = "Ders Kodu";
                if (dgvTranskript.Columns.Contains("DersAdi"))
                    dgvTranskript.Columns["DersAdi"].HeaderText = "Ders Adı";
                if (dgvTranskript.Columns.Contains("YerelKredi"))
                    dgvTranskript.Columns["YerelKredi"].HeaderText = "Kredi";
                if (dgvTranskript.Columns.Contains("AgirlikliBasariNotu"))
                    dgvTranskript.Columns["AgirlikliBasariNotu"].HeaderText = "Başarı Notu";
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
                TemaYardimcisi.HataGoster(ex, "Öğrenci bilgileri yüklenirken");
            }
        }

        private void btnSifreDegistir_Click(object sender, EventArgs e)
        {
            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                TemaYardimcisi.UyariGoster("Yeni şifre ve tekrarı birbiriyle uyuşmuyor.");
                return;
            }

            try
            {
                _girisServisi.KendiSifresiniDegistir(
                    AktifOturum.Kullanici.KullaniciId,
                    txtEskiSifre.Text,
                    txtYeniSifre.Text);

                txtEskiSifre.Clear();
                txtYeniSifre.Clear();
                txtYeniSifreTekrar.Clear();
                TemaYardimcisi.BilgiGoster("Şifreniz başarıyla güncellendi.");
            }
            catch (Exception ex)
            {
                TemaYardimcisi.HataGoster(ex, "Şifre değiştirme");
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            Ogrenci ogrenci = AktifOturum.Ogrenci;
            if (ogrenci == null || _sonRapor == null || _sonMezuniyet == null) return;

            using (var kaydetDialog = new SaveFileDialog())
            {
                kaydetDialog.Filter = "Metin Dosyası (*.txt)|*.txt";
                kaydetDialog.FileName = $"Transkript_{ogrenci.OgrenciNo}.txt";
                if (kaydetDialog.ShowDialog() != DialogResult.OK) return;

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
                    sb.AppendLine($"GENEL NOT ORTALAMASI (GNO): {_sonRapor.GenelNotOrtalamasi:0.00}");
                    sb.AppendLine($"BAŞARILI AKTS / YEREL KREDİ: {_sonMezuniyet.TamamlananAKTS} AKTS / {_sonMezuniyet.TamamlananYerelKredi:0.##} Kredi");
                    sb.AppendLine($"MEZUNİYET DURUMU: {(_sonMezuniyet.MezunOlabilirMi ? "MEZUNİYETE UYGUN" : "EKSİK ŞARTLAR MEVCUT")}");
                    File.WriteAllText(kaydetDialog.FileName, sb.ToString(), Encoding.UTF8);
                    TemaYardimcisi.BilgiGoster("Transkript dosyası kaydedildi:\n" + kaydetDialog.FileName);
                }
                catch (Exception ex)
                {
                    TemaYardimcisi.HataGoster(ex, "Transkript dışa aktarma");
                }
            }
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
