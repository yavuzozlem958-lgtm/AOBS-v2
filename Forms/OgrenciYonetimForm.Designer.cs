namespace AOBS.Forms
{
    partial class OgrenciYonetimForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFormKart;
        private System.Windows.Forms.Label lblOgrenciNo;
        private System.Windows.Forms.TextBox txtOgrenciNo;
        private System.Windows.Forms.Label lblTcKimlik;
        private System.Windows.Forms.TextBox txtTcKimlikNo;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblBolum;
        private System.Windows.Forms.TextBox txtBolum;
        private System.Windows.Forms.Label lblProgramTuru;
        private System.Windows.Forms.ComboBox cmbProgramTuru;
        private System.Windows.Forms.CheckBox chkAktifMi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Button btnSifreGuncelle;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Panel pnlListeKart;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.DataGridView dgvOgrenciler;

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
            this.pnlFormKart = new System.Windows.Forms.Panel();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnEkle = new System.Windows.Forms.Button();
            this.btnSifreGuncelle = new System.Windows.Forms.Button();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.chkAktifMi = new System.Windows.Forms.CheckBox();
            this.cmbProgramTuru = new System.Windows.Forms.ComboBox();
            this.lblProgramTuru = new System.Windows.Forms.Label();
            this.txtBolum = new System.Windows.Forms.TextBox();
            this.lblBolum = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.txtTcKimlikNo = new System.Windows.Forms.TextBox();
            this.lblTcKimlik = new System.Windows.Forms.Label();
            this.txtOgrenciNo = new System.Windows.Forms.TextBox();
            this.lblOgrenciNo = new System.Windows.Forms.Label();
            this.pnlListeKart = new System.Windows.Forms.Panel();
            this.dgvOgrenciler = new System.Windows.Forms.DataGridView();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnAra = new System.Windows.Forms.Button();
            this.txtAra = new System.Windows.Forms.TextBox();
            this.pnlFormKart.SuspendLayout();
            this.pnlListeKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).BeginInit();
            this.SuspendLayout();

            this.pnlFormKart.BackColor = System.Drawing.Color.White;
            this.pnlFormKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFormKart.Controls.Add(this.btnTemizle);
            this.pnlFormKart.Controls.Add(this.btnSil);
            this.pnlFormKart.Controls.Add(this.btnGuncelle);
            this.pnlFormKart.Controls.Add(this.btnEkle);
            this.pnlFormKart.Controls.Add(this.btnSifreGuncelle);
            this.pnlFormKart.Controls.Add(this.txtSifre);
            this.pnlFormKart.Controls.Add(this.lblSifre);
            this.pnlFormKart.Controls.Add(this.chkAktifMi);
            this.pnlFormKart.Controls.Add(this.cmbProgramTuru);
            this.pnlFormKart.Controls.Add(this.lblProgramTuru);
            this.pnlFormKart.Controls.Add(this.txtBolum);
            this.pnlFormKart.Controls.Add(this.lblBolum);
            this.pnlFormKart.Controls.Add(this.txtTelefon);
            this.pnlFormKart.Controls.Add(this.lblTelefon);
            this.pnlFormKart.Controls.Add(this.txtEposta);
            this.pnlFormKart.Controls.Add(this.lblEposta);
            this.pnlFormKart.Controls.Add(this.txtSoyad);
            this.pnlFormKart.Controls.Add(this.lblSoyad);
            this.pnlFormKart.Controls.Add(this.txtAd);
            this.pnlFormKart.Controls.Add(this.lblAd);
            this.pnlFormKart.Controls.Add(this.txtTcKimlikNo);
            this.pnlFormKart.Controls.Add(this.lblTcKimlik);
            this.pnlFormKart.Controls.Add(this.txtOgrenciNo);
            this.pnlFormKart.Controls.Add(this.lblOgrenciNo);
            this.pnlFormKart.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFormKart.Location = new System.Drawing.Point(0, 0);
            this.pnlFormKart.Name = "pnlFormKart";
            this.pnlFormKart.Size = new System.Drawing.Size(330, 624);
            this.pnlFormKart.TabIndex = 0;

            this.lblOgrenciNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOgrenciNo.Location = new System.Drawing.Point(16, 16);
            this.lblOgrenciNo.Name = "lblOgrenciNo";
            this.lblOgrenciNo.Size = new System.Drawing.Size(180, 18);
            this.lblOgrenciNo.TabIndex = 0;
            this.lblOgrenciNo.Text = "Öğrenci No *";

            this.txtOgrenciNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtOgrenciNo.Location = new System.Drawing.Point(16, 36);
            this.txtOgrenciNo.MaxLength = 20;
            this.txtOgrenciNo.Name = "txtOgrenciNo";
            this.txtOgrenciNo.Size = new System.Drawing.Size(294, 24);
            this.txtOgrenciNo.TabIndex = 1;

            this.lblTcKimlik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTcKimlik.Location = new System.Drawing.Point(16, 68);
            this.lblTcKimlik.Name = "lblTcKimlik";
            this.lblTcKimlik.Size = new System.Drawing.Size(180, 18);
            this.lblTcKimlik.TabIndex = 2;
            this.lblTcKimlik.Text = "TC Kimlik No (11 Hane) *";

            this.txtTcKimlikNo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTcKimlikNo.Location = new System.Drawing.Point(16, 88);
            this.txtTcKimlikNo.MaxLength = 11;
            this.txtTcKimlikNo.Name = "txtTcKimlikNo";
            this.txtTcKimlikNo.Size = new System.Drawing.Size(294, 24);
            this.txtTcKimlikNo.TabIndex = 3;

            this.lblAd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAd.Location = new System.Drawing.Point(16, 120);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(130, 18);
            this.lblAd.TabIndex = 4;
            this.lblAd.Text = "Ad *";

            this.txtAd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAd.Location = new System.Drawing.Point(16, 140);
            this.txtAd.MaxLength = 50;
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(140, 24);
            this.txtAd.TabIndex = 5;

            this.lblSoyad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSoyad.Location = new System.Drawing.Point(170, 120);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(130, 18);
            this.lblSoyad.TabIndex = 6;
            this.lblSoyad.Text = "Soyad *";

            this.txtSoyad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSoyad.Location = new System.Drawing.Point(170, 140);
            this.txtSoyad.MaxLength = 50;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(140, 24);
            this.txtSoyad.TabIndex = 7;

            this.lblEposta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEposta.Location = new System.Drawing.Point(16, 172);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(180, 18);
            this.lblEposta.TabIndex = 8;
            this.lblEposta.Text = "E-posta";

            this.txtEposta.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEposta.Location = new System.Drawing.Point(16, 192);
            this.txtEposta.MaxLength = 100;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(294, 24);
            this.txtEposta.TabIndex = 9;

            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.Location = new System.Drawing.Point(16, 224);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(180, 18);
            this.lblTelefon.TabIndex = 10;
            this.lblTelefon.Text = "Telefon";

            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTelefon.Location = new System.Drawing.Point(16, 244);
            this.txtTelefon.MaxLength = 20;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(294, 24);
            this.txtTelefon.TabIndex = 11;

            this.lblBolum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBolum.Location = new System.Drawing.Point(16, 276);
            this.lblBolum.Name = "lblBolum";
            this.lblBolum.Size = new System.Drawing.Size(180, 18);
            this.lblBolum.TabIndex = 12;
            this.lblBolum.Text = "Bölüm *";

            this.txtBolum.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBolum.Location = new System.Drawing.Point(16, 296);
            this.txtBolum.MaxLength = 100;
            this.txtBolum.Name = "txtBolum";
            this.txtBolum.Size = new System.Drawing.Size(294, 24);
            this.txtBolum.TabIndex = 13;

            this.lblProgramTuru.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProgramTuru.Location = new System.Drawing.Point(16, 328);
            this.lblProgramTuru.Name = "lblProgramTuru";
            this.lblProgramTuru.Size = new System.Drawing.Size(180, 18);
            this.lblProgramTuru.TabIndex = 14;
            this.lblProgramTuru.Text = "Program Türü *";

            this.cmbProgramTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProgramTuru.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbProgramTuru.Items.AddRange(new object[] { "Lisans", "Önlisans" });
            this.cmbProgramTuru.Location = new System.Drawing.Point(16, 348);
            this.cmbProgramTuru.Name = "cmbProgramTuru";
            this.cmbProgramTuru.Size = new System.Drawing.Size(294, 24);
            this.cmbProgramTuru.TabIndex = 15;

            this.chkAktifMi.Checked = true;
            this.chkAktifMi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktifMi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkAktifMi.Location = new System.Drawing.Point(16, 380);
            this.chkAktifMi.Name = "chkAktifMi";
            this.chkAktifMi.Size = new System.Drawing.Size(160, 24);
            this.chkAktifMi.TabIndex = 16;
            this.chkAktifMi.Text = "Aktif Öğrenci";

            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSifre.Location = new System.Drawing.Point(16, 410);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(290, 18);
            this.lblSifre.TabIndex = 17;
            this.lblSifre.Text = "Giriş Şifresi (Kayıtta zorunlu, min 4 karakter)";

            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSifre.Location = new System.Drawing.Point(16, 430);
            this.txtSifre.MaxLength = 50;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(294, 24);
            this.txtSifre.TabIndex = 18;
            this.txtSifre.UseSystemPasswordChar = true;

            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(16, 466);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(140, 38);
            this.btnEkle.TabIndex = 19;
            this.btnEkle.Text = "Öğrenci Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.btnGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(170, 466);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(140, 38);
            this.btnGuncelle.TabIndex = 20;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);

            this.btnSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(16, 512);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(140, 38);
            this.btnSil.TabIndex = 21;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTemizle.Location = new System.Drawing.Point(170, 512);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(140, 38);
            this.btnTemizle.TabIndex = 22;
            this.btnTemizle.Text = "Formu Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.btnSifreGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnSifreGuncelle.FlatAppearance.BorderSize = 0;
            this.btnSifreGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifreGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifreGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnSifreGuncelle.Location = new System.Drawing.Point(16, 558);
            this.btnSifreGuncelle.Name = "btnSifreGuncelle";
            this.btnSifreGuncelle.Size = new System.Drawing.Size(294, 38);
            this.btnSifreGuncelle.TabIndex = 23;
            this.btnSifreGuncelle.Text = "Seçili Öğrencinin Şifresini Güncelle";
            this.btnSifreGuncelle.UseVisualStyleBackColor = false;
            this.btnSifreGuncelle.Click += new System.EventHandler(this.btnSifreGuncelle_Click);

            this.pnlListeKart.BackColor = System.Drawing.Color.White;
            this.pnlListeKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlListeKart.Controls.Add(this.dgvOgrenciler);
            this.pnlListeKart.Controls.Add(this.btnYenile);
            this.pnlListeKart.Controls.Add(this.btnAra);
            this.pnlListeKart.Controls.Add(this.txtAra);
            this.pnlListeKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlListeKart.Location = new System.Drawing.Point(330, 0);
            this.pnlListeKart.Name = "pnlListeKart";
            this.pnlListeKart.Padding = new System.Windows.Forms.Padding(14);
            this.pnlListeKart.Size = new System.Drawing.Size(658, 624);
            this.pnlListeKart.TabIndex = 1;

            this.txtAra.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAra.Location = new System.Drawing.Point(14, 14);
            this.txtAra.Name = "txtAra";
            this.txtAra.Size = new System.Drawing.Size(340, 24);
            this.txtAra.TabIndex = 0;

            this.btnAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnAra.FlatAppearance.BorderSize = 0;
            this.btnAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAra.ForeColor = System.Drawing.Color.White;
            this.btnAra.Location = new System.Drawing.Point(362, 12);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(90, 28);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "Ara";
            this.btnAra.UseVisualStyleBackColor = false;
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);

            this.btnYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnYenile.Location = new System.Drawing.Point(458, 12);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(95, 28);
            this.btnYenile.TabIndex = 2;
            this.btnYenile.Text = "Tümünü Gör";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.dgvOgrenciler.AllowUserToAddRows = false;
            this.dgvOgrenciler.AllowUserToDeleteRows = false;
            this.dgvOgrenciler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOgrenciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOgrenciler.Location = new System.Drawing.Point(14, 50);
            this.dgvOgrenciler.Name = "dgvOgrenciler";
            this.dgvOgrenciler.ReadOnly = true;
            this.dgvOgrenciler.Size = new System.Drawing.Size(628, 558);
            this.dgvOgrenciler.TabIndex = 3;
            this.dgvOgrenciler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOgrenciler_CellClick);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(988, 624);
            this.Controls.Add(this.pnlListeKart);
            this.Controls.Add(this.pnlFormKart);
            this.Name = "OgrenciYonetimForm";
            this.Text = "Öğrenci Yönetimi";
            this.Load += new System.EventHandler(this.OgrenciYonetimForm_Load);
            this.pnlFormKart.ResumeLayout(false);
            this.pnlFormKart.PerformLayout();
            this.pnlListeKart.ResumeLayout(false);
            this.pnlListeKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOgrenciler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
