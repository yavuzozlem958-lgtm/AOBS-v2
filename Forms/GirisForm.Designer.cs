namespace AOBS.Forms
{
    partial class GirisForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUstBanner;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label lblGirisBaslik;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.CheckBox chkSifreGoster;
        private System.Windows.Forms.Button btnGirisYap;
        private System.Windows.Forms.Label lblHata;
        private System.Windows.Forms.Label lblBilgiNotu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlUstBanner = new System.Windows.Forms.Panel();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlKart = new System.Windows.Forms.Panel();
            this.lblBilgiNotu = new System.Windows.Forms.Label();
            this.lblHata = new System.Windows.Forms.Label();
            this.btnGirisYap = new System.Windows.Forms.Button();
            this.chkSifreGoster = new System.Windows.Forms.CheckBox();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.lblGirisBaslik = new System.Windows.Forms.Label();
            this.pnlUstBanner.SuspendLayout();
            this.pnlKart.SuspendLayout();
            this.SuspendLayout();

            this.pnlUstBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlUstBanner.Controls.Add(this.lblAltBaslik);
            this.pnlUstBanner.Controls.Add(this.lblLogo);
            this.pnlUstBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBanner.Name = "pnlUstBanner";
            this.pnlUstBanner.Size = new System.Drawing.Size(460, 96);
            this.pnlUstBanner.TabIndex = 0;

            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(24, 16);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(410, 38);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "AÖBS";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(24, 56);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(410, 24);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Akademik Öğrenci Bilgi Sistemi";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlKart.BackColor = System.Drawing.Color.White;
            this.pnlKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKart.Controls.Add(this.lblBilgiNotu);
            this.pnlKart.Controls.Add(this.lblHata);
            this.pnlKart.Controls.Add(this.btnGirisYap);
            this.pnlKart.Controls.Add(this.chkSifreGoster);
            this.pnlKart.Controls.Add(this.txtSifre);
            this.pnlKart.Controls.Add(this.lblSifre);
            this.pnlKart.Controls.Add(this.txtKullaniciAdi);
            this.pnlKart.Controls.Add(this.lblKullaniciAdi);
            this.pnlKart.Controls.Add(this.lblGirisBaslik);
            this.pnlKart.Location = new System.Drawing.Point(34, 120);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(392, 276);
            this.pnlKart.TabIndex = 1;

            this.lblGirisBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblGirisBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblGirisBaslik.Location = new System.Drawing.Point(24, 16);
            this.lblGirisBaslik.Name = "lblGirisBaslik";
            this.lblGirisBaslik.Size = new System.Drawing.Size(344, 28);
            this.lblGirisBaslik.TabIndex = 0;
            this.lblGirisBaslik.Text = "Kullanıcı Girişi";

            this.lblKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciAdi.Location = new System.Drawing.Point(24, 56);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(260, 18);
            this.lblKullaniciAdi.TabIndex = 1;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı / Öğrenci No";

            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(24, 76);
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(340, 25);
            this.txtKullaniciAdi.TabIndex = 2;

            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSifre.Location = new System.Drawing.Point(24, 112);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(260, 18);
            this.lblSifre.TabIndex = 3;
            this.lblSifre.Text = "Şifre";

            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSifre.Location = new System.Drawing.Point(24, 132);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(340, 25);
            this.txtSifre.TabIndex = 4;
            this.txtSifre.UseSystemPasswordChar = true;

            this.chkSifreGoster.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkSifreGoster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkSifreGoster.Location = new System.Drawing.Point(24, 162);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new System.Drawing.Size(160, 20);
            this.chkSifreGoster.TabIndex = 5;
            this.chkSifreGoster.Text = "Şifreyi göster";
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.chkSifreGoster_CheckedChanged);

            this.btnGirisYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnGirisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGirisYap.FlatAppearance.BorderSize = 0;
            this.btnGirisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGirisYap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGirisYap.ForeColor = System.Drawing.Color.White;
            this.btnGirisYap.Location = new System.Drawing.Point(24, 190);
            this.btnGirisYap.Name = "btnGirisYap";
            this.btnGirisYap.Size = new System.Drawing.Size(340, 38);
            this.btnGirisYap.TabIndex = 6;
            this.btnGirisYap.Text = "Giriş Yap";
            this.btnGirisYap.UseVisualStyleBackColor = false;
            this.btnGirisYap.Click += new System.EventHandler(this.btnGirisYap_Click);

            this.lblHata.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHata.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblHata.Location = new System.Drawing.Point(24, 232);
            this.lblHata.Name = "lblHata";
            this.lblHata.Size = new System.Drawing.Size(340, 20);
            this.lblHata.TabIndex = 7;

            this.lblBilgiNotu.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBilgiNotu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblBilgiNotu.Location = new System.Drawing.Point(24, 252);
            this.lblBilgiNotu.Name = "lblBilgiNotu";
            this.lblBilgiNotu.Size = new System.Drawing.Size(340, 18);
            this.lblBilgiNotu.TabIndex = 8;
            this.lblBilgiNotu.Text = "Öğrenciler kendi öğrenci numaraları ile giriş yapabilir.";
            this.lblBilgiNotu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.AcceptButton = this.btnGirisYap;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(460, 424);
            this.Controls.Add(this.pnlKart);
            this.Controls.Add(this.pnlUstBanner);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GirisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AÖBS - Kullanıcı Girişi";
            this.pnlUstBanner.ResumeLayout(false);
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
