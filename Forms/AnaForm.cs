using System;
using System.Windows.Forms;
using AOBS.Veritabani;

namespace AOBS.Forms
{
    public partial class AnaForm : Form
    {
        private Form _aktifAltForm;
        private Button _aktifMenuButonu;

        public AnaForm()
        {
            InitializeComponent();
            _aktifMenuButonu = btnAnaSayfa;
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            OzetVeBaglantiYenile();
        }

        private void OzetVeBaglantiYenile()
        {
            if (VeritabaniBaglantisi.BaglantiyiTestEt(out string mesaj))
            {
                lblSqlDurum.Text = mesaj;
                lblSqlDurum.ForeColor = TemaYardimcisi.BasariYesil;

                try
                {
                    lblKartOgrenciSayi.Text = new OgrenciVeriErisim().ToplamAktifOgrenciSayisi().ToString();
                    var dersVeri = new DersVeriErisim();
                    lblKartDersSayi.Text = dersVeri.ToplamAktifDersSayisi().ToString();
                    lblKartDonemSayi.Text = dersVeri.DonemleriListele().Count.ToString();
                }
                catch (Exception ex)
                {
                    TemaYardimcisi.HataGoster(ex, "Özet veriler yüklenirken");
                }
            }
            else
            {
                lblSqlDurum.Text = mesaj;
                lblSqlDurum.ForeColor = TemaYardimcisi.HataKirmizi;
            }
        }

        private void MenuVurgusunuGuncelle(Button secilenButon, string baslik)
        {
            if (_aktifMenuButonu != null)
            {
                _aktifMenuButonu.BackColor = TemaYardimcisi.LacivertKoyu;
                _aktifMenuButonu.Font = new System.Drawing.Font("Segoe UI", 10F);
            }

            _aktifMenuButonu = secilenButon;
            _aktifMenuButonu.BackColor = TemaYardimcisi.LacivertVurgu;
            _aktifMenuButonu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblSayfaBasligi.Text = baslik;
        }

        private void AltFormAc(Form yeniForm, Button menuButonu, string baslik)
        {
            MenuVurgusunuGuncelle(menuButonu, baslik);
            pnlOzet.Visible = false;

            if (_aktifAltForm != null)
            {
                _aktifAltForm.Close();
                _aktifAltForm.Dispose();
                _aktifAltForm = null;
            }

            _aktifAltForm = yeniForm;
            yeniForm.TopLevel = false;
            yeniForm.FormBorderStyle = FormBorderStyle.None;
            yeniForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(yeniForm);
            yeniForm.BringToFront();
            yeniForm.Show();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            MenuVurgusunuGuncelle(btnAnaSayfa, "Ana Sayfa / Sistem Özeti");
            if (_aktifAltForm != null)
            {
                _aktifAltForm.Close();
                _aktifAltForm.Dispose();
                _aktifAltForm = null;
            }
            pnlOzet.Visible = true;
            pnlOzet.BringToFront();
            OzetVeBaglantiYenile();
        }

        private void btnOgrenciYonetim_Click(object sender, EventArgs e)
        {
            AltFormAc(new OgrenciYonetimForm(), btnOgrenciYonetim, "Öğrenci Kayıt ve Yönetimi");
        }

        private void btnDersYonetim_Click(object sender, EventArgs e)
        {
            AltFormAc(new DersYonetimForm(), btnDersYonetim, "Ders ve Dönem Yönetimi");
        }

        private void btnDersKayit_Click(object sender, EventArgs e)
        {
            AltFormAc(new DersKayitForm(), btnDersKayit, "Öğrenci Ders Kayıt ve AKTS Kontrolü");
        }

        private void btnNotGiris_Click(object sender, EventArgs e)
        {
            AltFormAc(new NotGirisForm(), btnNotGiris, "Vize-Final Not Girişi ve Değerlendirme");
        }

        private void btnTranskriptMezuniyet_Click(object sender, EventArgs e)
        {
            AltFormAc(new TranskriptVeMezuniyetForm(), btnTranskriptMezuniyet, "Transkript ve Mezuniyet Denetimi");
        }

        private void btnYonetmelik_Click(object sender, EventArgs e)
        {
            AltFormAc(new YonetmelikAyarlariForm(), btnYonetmelik, "Üniversite Yönetmelik Ayarları");
        }

        private void btnBaglantiYenile_Click(object sender, EventArgs e)
        {
            OzetVeBaglantiYenile();
        }

        private void lblSayfaBasligi_Click(object sender, EventArgs e)
        {

        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
