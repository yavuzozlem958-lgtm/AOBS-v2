namespace AOBS.Forms
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblUygulamaKisa;
        private System.Windows.Forms.Label lblUygulamaAlt;
        private System.Windows.Forms.Button btnAnaSayfa;
        private System.Windows.Forms.Button btnOgrenciYonetim;
        private System.Windows.Forms.Button btnDersYonetim;
        private System.Windows.Forms.Button btnDersKayit;
        private System.Windows.Forms.Button btnNotGiris;
        private System.Windows.Forms.Button btnTranskriptMezuniyet;
        private System.Windows.Forms.Button btnYonetmelik;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Panel pnlUstBaslik;
        private System.Windows.Forms.Label lblSayfaBasligi;
        private System.Windows.Forms.Label lblSqlDurum;
        private System.Windows.Forms.Button btnBaglantiYenile;
        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.Panel pnlOzet;
        private System.Windows.Forms.Label lblHosgeldiniz;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Panel pnlKartOgrenci;
        private System.Windows.Forms.Label lblKartOgrenciBaslik;
        private System.Windows.Forms.Label lblKartOgrenciSayi;
        private System.Windows.Forms.Panel pnlKartDers;
        private System.Windows.Forms.Label lblKartDersBaslik;
        private System.Windows.Forms.Label lblKartDersSayi;
        private System.Windows.Forms.Panel pnlKartDonem;
        private System.Windows.Forms.Label lblKartDonemBaslik;
        private System.Windows.Forms.Label lblKartDonemSayi;
        private System.Windows.Forms.Panel pnlHizliIslem;
        private System.Windows.Forms.Label lblHizliBaslik;
        private System.Windows.Forms.Label lblHizliIcerik;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnYonetmelik = new System.Windows.Forms.Button();
            this.btnTranskriptMezuniyet = new System.Windows.Forms.Button();
            this.btnNotGiris = new System.Windows.Forms.Button();
            this.btnDersKayit = new System.Windows.Forms.Button();
            this.btnDersYonetim = new System.Windows.Forms.Button();
            this.btnOgrenciYonetim = new System.Windows.Forms.Button();
            this.btnAnaSayfa = new System.Windows.Forms.Button();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblUygulamaAlt = new System.Windows.Forms.Label();
            this.lblUygulamaKisa = new System.Windows.Forms.Label();
            this.pnlUstBaslik = new System.Windows.Forms.Panel();
            this.btnBaglantiYenile = new System.Windows.Forms.Button();
            this.lblSqlDurum = new System.Windows.Forms.Label();
            this.lblSayfaBasligi = new System.Windows.Forms.Label();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlOzet = new System.Windows.Forms.Panel();
            this.pnlHizliIslem = new System.Windows.Forms.Panel();
            this.lblHizliIcerik = new System.Windows.Forms.Label();
            this.lblHizliBaslik = new System.Windows.Forms.Label();
            this.pnlKartDonem = new System.Windows.Forms.Panel();
            this.lblKartDonemSayi = new System.Windows.Forms.Label();
            this.lblKartDonemBaslik = new System.Windows.Forms.Label();
            this.pnlKartDers = new System.Windows.Forms.Panel();
            this.lblKartDersSayi = new System.Windows.Forms.Label();
            this.lblKartDersBaslik = new System.Windows.Forms.Label();
            this.pnlKartOgrenci = new System.Windows.Forms.Panel();
            this.lblKartOgrenciSayi = new System.Windows.Forms.Label();
            this.lblKartOgrenciBaslik = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblHosgeldiniz = new System.Windows.Forms.Label();
            this.pnlMenu.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlUstBaslik.SuspendLayout();
            this.pnlIcerik.SuspendLayout();
            this.pnlOzet.SuspendLayout();
            this.pnlHizliIslem.SuspendLayout();
            this.pnlKartDonem.SuspendLayout();
            this.pnlKartDers.SuspendLayout();
            this.pnlKartOgrenci.SuspendLayout();
            this.SuspendLayout();

            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlMenu.Controls.Add(this.btnCikisYap);
            this.pnlMenu.Controls.Add(this.btnYonetmelik);
            this.pnlMenu.Controls.Add(this.btnTranskriptMezuniyet);
            this.pnlMenu.Controls.Add(this.btnNotGiris);
            this.pnlMenu.Controls.Add(this.btnDersKayit);
            this.pnlMenu.Controls.Add(this.btnDersYonetim);
            this.pnlMenu.Controls.Add(this.btnOgrenciYonetim);
            this.pnlMenu.Controls.Add(this.btnAnaSayfa);
            this.pnlMenu.Controls.Add(this.pnlLogo);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(240, 720);
            this.pnlMenu.TabIndex = 0;

            this.btnYonetmelik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnYonetmelik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYonetmelik.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnYonetmelik.FlatAppearance.BorderSize = 0;
            this.btnYonetmelik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYonetmelik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnYonetmelik.ForeColor = System.Drawing.Color.White;
            this.btnYonetmelik.Location = new System.Drawing.Point(0, 383);
            this.btnYonetmelik.Name = "btnYonetmelik";
            this.btnYonetmelik.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnYonetmelik.Size = new System.Drawing.Size(240, 48);
            this.btnYonetmelik.TabIndex = 7;
            this.btnYonetmelik.Text = "Yönetmelik Ayarları";
            this.btnYonetmelik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnYonetmelik.UseVisualStyleBackColor = false;
            this.btnYonetmelik.Click += new System.EventHandler(this.btnYonetmelik_Click);

            this.btnCikisYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.btnCikisYap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCikisYap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikisYap.ForeColor = System.Drawing.Color.White;
            this.btnCikisYap.Location = new System.Drawing.Point(0, 672);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnCikisYap.Size = new System.Drawing.Size(240, 48);
            this.btnCikisYap.TabIndex = 8;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);

            this.btnTranskriptMezuniyet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnTranskriptMezuniyet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTranskriptMezuniyet.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTranskriptMezuniyet.FlatAppearance.BorderSize = 0;
            this.btnTranskriptMezuniyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTranskriptMezuniyet.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnTranskriptMezuniyet.ForeColor = System.Drawing.Color.White;
            this.btnTranskriptMezuniyet.Location = new System.Drawing.Point(0, 335);
            this.btnTranskriptMezuniyet.Name = "btnTranskriptMezuniyet";
            this.btnTranskriptMezuniyet.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnTranskriptMezuniyet.Size = new System.Drawing.Size(240, 48);
            this.btnTranskriptMezuniyet.TabIndex = 6;
            this.btnTranskriptMezuniyet.Text = "Transkript ve Mezuniyet";
            this.btnTranskriptMezuniyet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTranskriptMezuniyet.UseVisualStyleBackColor = false;
            this.btnTranskriptMezuniyet.Click += new System.EventHandler(this.btnTranskriptMezuniyet_Click);

            this.btnNotGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnNotGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNotGiris.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNotGiris.FlatAppearance.BorderSize = 0;
            this.btnNotGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNotGiris.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNotGiris.ForeColor = System.Drawing.Color.White;
            this.btnNotGiris.Location = new System.Drawing.Point(0, 287);
            this.btnNotGiris.Name = "btnNotGiris";
            this.btnNotGiris.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnNotGiris.Size = new System.Drawing.Size(240, 48);
            this.btnNotGiris.TabIndex = 5;
            this.btnNotGiris.Text = "Not Girişi ve Değerlendirme";
            this.btnNotGiris.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNotGiris.UseVisualStyleBackColor = false;
            this.btnNotGiris.Click += new System.EventHandler(this.btnNotGiris_Click);

            this.btnDersKayit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnDersKayit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDersKayit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDersKayit.FlatAppearance.BorderSize = 0;
            this.btnDersKayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersKayit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDersKayit.ForeColor = System.Drawing.Color.White;
            this.btnDersKayit.Location = new System.Drawing.Point(0, 239);
            this.btnDersKayit.Name = "btnDersKayit";
            this.btnDersKayit.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDersKayit.Size = new System.Drawing.Size(240, 48);
            this.btnDersKayit.TabIndex = 4;
            this.btnDersKayit.Text = "Ders Kayıt ve AKTS";
            this.btnDersKayit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDersKayit.UseVisualStyleBackColor = false;
            this.btnDersKayit.Click += new System.EventHandler(this.btnDersKayit_Click);

            this.btnDersYonetim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnDersYonetim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDersYonetim.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDersYonetim.FlatAppearance.BorderSize = 0;
            this.btnDersYonetim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersYonetim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDersYonetim.ForeColor = System.Drawing.Color.White;
            this.btnDersYonetim.Location = new System.Drawing.Point(0, 191);
            this.btnDersYonetim.Name = "btnDersYonetim";
            this.btnDersYonetim.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDersYonetim.Size = new System.Drawing.Size(240, 48);
            this.btnDersYonetim.TabIndex = 3;
            this.btnDersYonetim.Text = "Ders ve Dönem Yönetimi";
            this.btnDersYonetim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDersYonetim.UseVisualStyleBackColor = false;
            this.btnDersYonetim.Click += new System.EventHandler(this.btnDersYonetim_Click);

            this.btnOgrenciYonetim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnOgrenciYonetim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOgrenciYonetim.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOgrenciYonetim.FlatAppearance.BorderSize = 0;
            this.btnOgrenciYonetim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOgrenciYonetim.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnOgrenciYonetim.ForeColor = System.Drawing.Color.White;
            this.btnOgrenciYonetim.Location = new System.Drawing.Point(0, 143);
            this.btnOgrenciYonetim.Name = "btnOgrenciYonetim";
            this.btnOgrenciYonetim.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnOgrenciYonetim.Size = new System.Drawing.Size(240, 48);
            this.btnOgrenciYonetim.TabIndex = 2;
            this.btnOgrenciYonetim.Text = "Öğrenci Yönetimi";
            this.btnOgrenciYonetim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOgrenciYonetim.UseVisualStyleBackColor = false;
            this.btnOgrenciYonetim.Click += new System.EventHandler(this.btnOgrenciYonetim_Click);

            this.btnAnaSayfa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnAnaSayfa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnaSayfa.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAnaSayfa.FlatAppearance.BorderSize = 0;
            this.btnAnaSayfa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAnaSayfa.ForeColor = System.Drawing.Color.White;
            this.btnAnaSayfa.Location = new System.Drawing.Point(0, 95);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnAnaSayfa.Size = new System.Drawing.Size(240, 48);
            this.btnAnaSayfa.TabIndex = 1;
            this.btnAnaSayfa.Text = "Ana Sayfa / Özet";
            this.btnAnaSayfa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnaSayfa.UseVisualStyleBackColor = false;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);

            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(33)))), ((int)(((byte)(64)))));
            this.pnlLogo.Controls.Add(this.lblUygulamaAlt);
            this.pnlLogo.Controls.Add(this.lblUygulamaKisa);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Location = new System.Drawing.Point(0, 0);
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(240, 95);
            this.pnlLogo.TabIndex = 0;

            this.lblUygulamaAlt.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUygulamaAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(208)))), ((int)(((byte)(232)))));
            this.lblUygulamaAlt.Location = new System.Drawing.Point(18, 52);
            this.lblUygulamaAlt.Name = "lblUygulamaAlt";
            this.lblUygulamaAlt.Size = new System.Drawing.Size(204, 34);
            this.lblUygulamaAlt.TabIndex = 1;
            this.lblUygulamaAlt.Text = "Akademik Öğrenci Bilgi Sistemi";

            this.lblUygulamaKisa.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblUygulamaKisa.ForeColor = System.Drawing.Color.White;
            this.lblUygulamaKisa.Location = new System.Drawing.Point(18, 16);
            this.lblUygulamaKisa.Name = "lblUygulamaKisa";
            this.lblUygulamaKisa.Size = new System.Drawing.Size(200, 35);
            this.lblUygulamaKisa.TabIndex = 0;
            this.lblUygulamaKisa.Text = "AÖBS";

            this.pnlUstBaslik.BackColor = System.Drawing.Color.White;
            this.pnlUstBaslik.Controls.Add(this.btnBaglantiYenile);
            this.pnlUstBaslik.Controls.Add(this.lblSqlDurum);
            this.pnlUstBaslik.Controls.Add(this.lblSayfaBasligi);
            this.pnlUstBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBaslik.Location = new System.Drawing.Point(240, 0);
            this.pnlUstBaslik.Name = "pnlUstBaslik";
            this.pnlUstBaslik.Size = new System.Drawing.Size(1020, 64);
            this.pnlUstBaslik.TabIndex = 1;

            this.btnBaglantiYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBaglantiYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.btnBaglantiYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaglantiYenile.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnBaglantiYenile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnBaglantiYenile.Location = new System.Drawing.Point(892, 16);
            this.btnBaglantiYenile.Name = "btnBaglantiYenile";
            this.btnBaglantiYenile.Size = new System.Drawing.Size(106, 32);
            this.btnBaglantiYenile.TabIndex = 2;
            this.btnBaglantiYenile.Text = "Yenile / Test Et";
            this.btnBaglantiYenile.UseVisualStyleBackColor = false;
            this.btnBaglantiYenile.Click += new System.EventHandler(this.btnBaglantiYenile_Click);

            this.lblSqlDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSqlDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSqlDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblSqlDurum.Location = new System.Drawing.Point(560, 21);
            this.lblSqlDurum.Name = "lblSqlDurum";
            this.lblSqlDurum.Size = new System.Drawing.Size(320, 23);
            this.lblSqlDurum.TabIndex = 1;
            this.lblSqlDurum.Text = "SQL Durumu kontrol ediliyor...";
            this.lblSqlDurum.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblSayfaBasligi.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSayfaBasligi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblSayfaBasligi.Location = new System.Drawing.Point(24, 17);
            this.lblSayfaBasligi.Name = "lblSayfaBasligi";
            this.lblSayfaBasligi.Size = new System.Drawing.Size(480, 30);
            this.lblSayfaBasligi.TabIndex = 0;
            this.lblSayfaBasligi.Text = "Ana Sayfa / Sistem Özeti";
            this.lblSayfaBasligi.Click += new System.EventHandler(this.lblSayfaBasligi_Click);

            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlIcerik.Controls.Add(this.pnlOzet);
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(240, 64);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(16);
            this.pnlIcerik.Size = new System.Drawing.Size(1020, 656);
            this.pnlIcerik.TabIndex = 2;

            this.pnlOzet.Controls.Add(this.pnlHizliIslem);
            this.pnlOzet.Controls.Add(this.pnlKartDonem);
            this.pnlOzet.Controls.Add(this.pnlKartDers);
            this.pnlOzet.Controls.Add(this.pnlKartOgrenci);
            this.pnlOzet.Controls.Add(this.lblAciklama);
            this.pnlOzet.Controls.Add(this.lblHosgeldiniz);
            this.pnlOzet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOzet.Location = new System.Drawing.Point(16, 16);
            this.pnlOzet.Name = "pnlOzet";
            this.pnlOzet.Size = new System.Drawing.Size(988, 624);
            this.pnlOzet.TabIndex = 0;

            this.pnlHizliIslem.BackColor = System.Drawing.Color.White;
            this.pnlHizliIslem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHizliIslem.Controls.Add(this.lblHizliIcerik);
            this.pnlHizliIslem.Controls.Add(this.lblHizliBaslik);
            this.pnlHizliIslem.Location = new System.Drawing.Point(16, 256);
            this.pnlHizliIslem.Name = "pnlHizliIslem";
            this.pnlHizliIslem.Size = new System.Drawing.Size(947, 320);
            this.pnlHizliIslem.TabIndex = 5;

            this.lblHizliIcerik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHizliIcerik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblHizliIcerik.Location = new System.Drawing.Point(22, 60);
            this.lblHizliIcerik.Name = "lblHizliIcerik";
            this.lblHizliIcerik.Size = new System.Drawing.Size(895, 240);
            this.lblHizliIcerik.TabIndex = 1;
            this.lblHizliIcerik.Text = resources.GetString("lblHizliIcerik.Text");

            this.lblHizliBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHizliBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblHizliBaslik.Location = new System.Drawing.Point(22, 20);
            this.lblHizliBaslik.Name = "lblHizliBaslik";
            this.lblHizliBaslik.Size = new System.Drawing.Size(600, 28);
            this.lblHizliBaslik.TabIndex = 0;
            this.lblHizliBaslik.Text = "Sistem İş Akışı ve Uygulanan Akademik Kurallar";

            this.pnlKartDonem.BackColor = System.Drawing.Color.White;
            this.pnlKartDonem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartDonem.Controls.Add(this.lblKartDonemSayi);
            this.pnlKartDonem.Controls.Add(this.lblKartDonemBaslik);
            this.pnlKartDonem.Location = new System.Drawing.Point(668, 98);
            this.pnlKartDonem.Name = "pnlKartDonem";
            this.pnlKartDonem.Size = new System.Drawing.Size(295, 130);
            this.pnlKartDonem.TabIndex = 4;

            this.lblKartDonemSayi.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKartDonemSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblKartDonemSayi.Location = new System.Drawing.Point(18, 52);
            this.lblKartDonemSayi.Name = "lblKartDonemSayi";
            this.lblKartDonemSayi.Size = new System.Drawing.Size(250, 56);
            this.lblKartDonemSayi.TabIndex = 1;
            this.lblKartDonemSayi.Text = "0";

            this.lblKartDonemBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKartDonemBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKartDonemBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblKartDonemBaslik.Name = "lblKartDonemBaslik";
            this.lblKartDonemBaslik.Size = new System.Drawing.Size(250, 24);
            this.lblKartDonemBaslik.TabIndex = 0;
            this.lblKartDonemBaslik.Text = "TANIMLI DÖNEM SAYISI";

            this.pnlKartDers.BackColor = System.Drawing.Color.White;
            this.pnlKartDers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartDers.Controls.Add(this.lblKartDersSayi);
            this.pnlKartDers.Controls.Add(this.lblKartDersBaslik);
            this.pnlKartDers.Location = new System.Drawing.Point(342, 98);
            this.pnlKartDers.Name = "pnlKartDers";
            this.pnlKartDers.Size = new System.Drawing.Size(295, 130);
            this.pnlKartDers.TabIndex = 3;

            this.lblKartDersSayi.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKartDersSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblKartDersSayi.Location = new System.Drawing.Point(18, 52);
            this.lblKartDersSayi.Name = "lblKartDersSayi";
            this.lblKartDersSayi.Size = new System.Drawing.Size(250, 56);
            this.lblKartDersSayi.TabIndex = 1;
            this.lblKartDersSayi.Text = "0";

            this.lblKartDersBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKartDersBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKartDersBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblKartDersBaslik.Name = "lblKartDersBaslik";
            this.lblKartDersBaslik.Size = new System.Drawing.Size(250, 24);
            this.lblKartDersBaslik.TabIndex = 0;
            this.lblKartDersBaslik.Text = "AKTİF DERS SAYISI";

            this.pnlKartOgrenci.BackColor = System.Drawing.Color.White;
            this.pnlKartOgrenci.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKartOgrenci.Controls.Add(this.lblKartOgrenciSayi);
            this.pnlKartOgrenci.Controls.Add(this.lblKartOgrenciBaslik);
            this.pnlKartOgrenci.Location = new System.Drawing.Point(16, 98);
            this.pnlKartOgrenci.Name = "pnlKartOgrenci";
            this.pnlKartOgrenci.Size = new System.Drawing.Size(295, 130);
            this.pnlKartOgrenci.TabIndex = 2;

            this.lblKartOgrenciSayi.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblKartOgrenciSayi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblKartOgrenciSayi.Location = new System.Drawing.Point(18, 52);
            this.lblKartOgrenciSayi.Name = "lblKartOgrenciSayi";
            this.lblKartOgrenciSayi.Size = new System.Drawing.Size(250, 56);
            this.lblKartOgrenciSayi.TabIndex = 1;
            this.lblKartOgrenciSayi.Text = "0";

            this.lblKartOgrenciBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKartOgrenciBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblKartOgrenciBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblKartOgrenciBaslik.Name = "lblKartOgrenciBaslik";
            this.lblKartOgrenciBaslik.Size = new System.Drawing.Size(250, 24);
            this.lblKartOgrenciBaslik.TabIndex = 0;
            this.lblKartOgrenciBaslik.Text = "AKTİF ÖĞRENCİ SAYISI";

            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblAciklama.Location = new System.Drawing.Point(14, 50);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(880, 26);
            this.lblAciklama.TabIndex = 1;
            this.lblAciklama.Text = "Sol menüyü kullanarak öğrenci, ders, AKTS kontrollü ders kaydı, bağıl/mutlak not " +
    "değerlendirme, transkript ve mezuniyet işlemlerine erişebilirsiniz.";

            this.lblHosgeldiniz.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldiniz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblHosgeldiniz.Location = new System.Drawing.Point(12, 12);
            this.lblHosgeldiniz.Name = "lblHosgeldiniz";
            this.lblHosgeldiniz.Size = new System.Drawing.Size(760, 34);
            this.lblHosgeldiniz.TabIndex = 0;
            this.lblHosgeldiniz.Text = "Akademik Öğrenci Bilgi Sistemi (AÖBS) Yönetim Paneli";

            this.ClientSize = new System.Drawing.Size(1260, 720);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUstBaslik);
            this.Controls.Add(this.pnlMenu);
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "AnaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AÖBS - Akademik Öğrenci Bilgi Sistemi";
            this.Load += new System.EventHandler(this.AnaForm_Load);
            this.pnlMenu.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlUstBaslik.ResumeLayout(false);
            this.pnlIcerik.ResumeLayout(false);
            this.pnlOzet.ResumeLayout(false);
            this.pnlHizliIslem.ResumeLayout(false);
            this.pnlKartDonem.ResumeLayout(false);
            this.pnlKartDers.ResumeLayout(false);
            this.pnlKartOgrenci.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
