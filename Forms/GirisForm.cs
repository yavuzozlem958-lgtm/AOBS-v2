using System;
using System.Windows.Forms;
using AOBS.Models;
using AOBS.Services;

namespace AOBS.Forms
{
    public partial class GirisForm : Form
    {
        private readonly GirisServisi _girisServisi = new GirisServisi();

        public GirisForm()
        {
            InitializeComponent();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            lblHata.Text = string.Empty;

            try
            {
                Kullanici kullanici = _girisServisi.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);

                this.Hide();
                try
                {
                    if (kullanici.Rol == "Yonetici")
                    {
                        using (var anaForm = new AnaForm())
                        {
                            anaForm.ShowDialog();
                        }
                    }
                    else
                    {
                        using (var ogrenciPanel = new OgrenciPanelForm())
                        {
                            ogrenciPanel.ShowDialog();
                        }
                    }
                }
                finally
                {
                    AktifOturum.Kapat();
                    txtSifre.Clear();
                    this.Show();
                    txtKullaniciAdi.Focus();
                }
            }
            catch (Exception ex)
            {
                lblHata.Text = ex.Message;
            }
        }
    }
}
