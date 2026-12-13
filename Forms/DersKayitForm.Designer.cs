namespace AOBS.Forms
{
    partial class DersKayitForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUstSecim;
        private System.Windows.Forms.Label lblOgrenci;
        private System.Windows.Forms.ComboBox cmbOgrenci;
        private System.Windows.Forms.Label lblDonem;
        private System.Windows.Forms.ComboBox cmbDonem;
        private System.Windows.Forms.Label lblDers;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.Button btnKayitEkle;
        private System.Windows.Forms.Button btnKayitSil;
        private System.Windows.Forms.Panel pnlKrediDurum;
        private System.Windows.Forms.Label lblAktsDurum;
        private System.Windows.Forms.Label lblGnoBilgi;
        private System.Windows.Forms.ProgressBar prgAkts;
        private System.Windows.Forms.Panel pnlKayitListe;
        private System.Windows.Forms.DataGridView dgvDonemKayitlari;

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
            this.pnlUstSecim = new System.Windows.Forms.Panel();
            this.btnKayitSil = new System.Windows.Forms.Button();
            this.btnKayitEkle = new System.Windows.Forms.Button();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.lblDers = new System.Windows.Forms.Label();
            this.cmbDonem = new System.Windows.Forms.ComboBox();
            this.lblDonem = new System.Windows.Forms.Label();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox();
            this.lblOgrenci = new System.Windows.Forms.Label();
            this.pnlKrediDurum = new System.Windows.Forms.Panel();
            this.prgAkts = new System.Windows.Forms.ProgressBar();
            this.lblGnoBilgi = new System.Windows.Forms.Label();
            this.lblAktsDurum = new System.Windows.Forms.Label();
            this.pnlKayitListe = new System.Windows.Forms.Panel();
            this.dgvDonemKayitlari = new System.Windows.Forms.DataGridView();
            this.pnlUstSecim.SuspendLayout();
            this.pnlKrediDurum.SuspendLayout();
            this.pnlKayitListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonemKayitlari)).BeginInit();
            this.SuspendLayout();

            this.pnlUstSecim.BackColor = System.Drawing.Color.White;
            this.pnlUstSecim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUstSecim.Controls.Add(this.btnKayitSil);
            this.pnlUstSecim.Controls.Add(this.btnKayitEkle);
            this.pnlUstSecim.Controls.Add(this.cmbDers);
            this.pnlUstSecim.Controls.Add(this.lblDers);
            this.pnlUstSecim.Controls.Add(this.cmbDonem);
            this.pnlUstSecim.Controls.Add(this.lblDonem);
            this.pnlUstSecim.Controls.Add(this.cmbOgrenci);
            this.pnlUstSecim.Controls.Add(this.lblOgrenci);
            this.pnlUstSecim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstSecim.Location = new System.Drawing.Point(0, 0);
            this.pnlUstSecim.Name = "pnlUstSecim";
            this.pnlUstSecim.Size = new System.Drawing.Size(988, 128);
            this.pnlUstSecim.TabIndex = 0;

            this.lblOgrenci.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOgrenci.Location = new System.Drawing.Point(16, 14);
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Size = new System.Drawing.Size(160, 18);
            this.lblOgrenci.TabIndex = 0;
            this.lblOgrenci.Text = "Öğrenci Seçimi";

            this.cmbOgrenci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgrenci.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbOgrenci.Location = new System.Drawing.Point(16, 36);
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Size = new System.Drawing.Size(340, 24);
            this.cmbOgrenci.TabIndex = 1;
            this.cmbOgrenci.SelectedIndexChanged += new System.EventHandler(this.SecimDegisti);

            this.lblDonem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDonem.Location = new System.Drawing.Point(374, 14);
            this.lblDonem.Name = "lblDonem";
            this.lblDonem.Size = new System.Drawing.Size(160, 18);
            this.lblDonem.TabIndex = 2;
            this.lblDonem.Text = "Akademik Dönem";

            this.cmbDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDonem.Location = new System.Drawing.Point(374, 36);
            this.cmbDonem.Name = "cmbDonem";
            this.cmbDonem.Size = new System.Drawing.Size(230, 24);
            this.cmbDonem.TabIndex = 3;
            this.cmbDonem.SelectedIndexChanged += new System.EventHandler(this.SecimDegisti);

            this.lblDers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDers.Location = new System.Drawing.Point(16, 68);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new System.Drawing.Size(180, 18);
            this.lblDers.TabIndex = 4;
            this.lblDers.Text = "Eklenecek Ders";

            this.cmbDers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDers.Location = new System.Drawing.Point(16, 88);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(588, 24);
            this.cmbDers.TabIndex = 5;

            this.btnKayitEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnKayitEkle.FlatAppearance.BorderSize = 0;
            this.btnKayitEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayitEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKayitEkle.ForeColor = System.Drawing.Color.White;
            this.btnKayitEkle.Location = new System.Drawing.Point(626, 80);
            this.btnKayitEkle.Name = "btnKayitEkle";
            this.btnKayitEkle.Size = new System.Drawing.Size(165, 36);
            this.btnKayitEkle.TabIndex = 6;
            this.btnKayitEkle.Text = "Dersi Ekle (AKTS Kontrol)";
            this.btnKayitEkle.UseVisualStyleBackColor = false;
            this.btnKayitEkle.Click += new System.EventHandler(this.btnKayitEkle_Click);

            this.btnKayitSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnKayitSil.FlatAppearance.BorderSize = 0;
            this.btnKayitSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayitSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKayitSil.ForeColor = System.Drawing.Color.White;
            this.btnKayitSil.Location = new System.Drawing.Point(804, 80);
            this.btnKayitSil.Name = "btnKayitSil";
            this.btnKayitSil.Size = new System.Drawing.Size(160, 36);
            this.btnKayitSil.TabIndex = 7;
            this.btnKayitSil.Text = "Seçili Kaydı Sil";
            this.btnKayitSil.UseVisualStyleBackColor = false;
            this.btnKayitSil.Click += new System.EventHandler(this.btnKayitSil_Click);

            this.pnlKrediDurum.BackColor = System.Drawing.Color.White;
            this.pnlKrediDurum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKrediDurum.Controls.Add(this.prgAkts);
            this.pnlKrediDurum.Controls.Add(this.lblGnoBilgi);
            this.pnlKrediDurum.Controls.Add(this.lblAktsDurum);
            this.pnlKrediDurum.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKrediDurum.Location = new System.Drawing.Point(0, 128);
            this.pnlKrediDurum.Name = "pnlKrediDurum";
            this.pnlKrediDurum.Size = new System.Drawing.Size(988, 66);
            this.pnlKrediDurum.TabIndex = 1;

            this.lblAktsDurum.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAktsDurum.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblAktsDurum.Location = new System.Drawing.Point(16, 10);
            this.lblAktsDurum.Name = "lblAktsDurum";
            this.lblAktsDurum.Size = new System.Drawing.Size(560, 22);
            this.lblAktsDurum.TabIndex = 0;
            this.lblAktsDurum.Text = "Dönem Yükü: 0 / 30 AKTS | Yerel Kredi: 0";

            this.lblGnoBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGnoBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGnoBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblGnoBilgi.Location = new System.Drawing.Point(610, 10);
            this.lblGnoBilgi.Name = "lblGnoBilgi";
            this.lblGnoBilgi.Size = new System.Drawing.Size(356, 22);
            this.lblGnoBilgi.TabIndex = 1;
            this.lblGnoBilgi.Text = "Mevcut GNO: 0.00 | Maksimum AKTS Hakkı: 30";
            this.lblGnoBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.prgAkts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prgAkts.Location = new System.Drawing.Point(16, 38);
            this.prgAkts.Maximum = 45;
            this.prgAkts.Name = "prgAkts";
            this.prgAkts.Size = new System.Drawing.Size(950, 16);
            this.prgAkts.TabIndex = 2;

            this.pnlKayitListe.BackColor = System.Drawing.Color.White;
            this.pnlKayitListe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKayitListe.Controls.Add(this.dgvDonemKayitlari);
            this.pnlKayitListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKayitListe.Location = new System.Drawing.Point(0, 194);
            this.pnlKayitListe.Name = "pnlKayitListe";
            this.pnlKayitListe.Padding = new System.Windows.Forms.Padding(14);
            this.pnlKayitListe.Size = new System.Drawing.Size(988, 430);
            this.pnlKayitListe.TabIndex = 2;

            this.dgvDonemKayitlari.AllowUserToAddRows = false;
            this.dgvDonemKayitlari.AllowUserToDeleteRows = false;
            this.dgvDonemKayitlari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonemKayitlari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonemKayitlari.Location = new System.Drawing.Point(14, 14);
            this.dgvDonemKayitlari.Name = "dgvDonemKayitlari";
            this.dgvDonemKayitlari.ReadOnly = true;
            this.dgvDonemKayitlari.Size = new System.Drawing.Size(958, 400);
            this.dgvDonemKayitlari.TabIndex = 0;

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(988, 624);
            this.Controls.Add(this.pnlKayitListe);
            this.Controls.Add(this.pnlKrediDurum);
            this.Controls.Add(this.pnlUstSecim);
            this.Name = "DersKayitForm";
            this.Text = "Ders Kayıt ve AKTS Kontrolü";
            this.Load += new System.EventHandler(this.DersKayitForm_Load);
            this.pnlUstSecim.ResumeLayout(false);
            this.pnlKrediDurum.ResumeLayout(false);
            this.pnlKayitListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonemKayitlari)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
