namespace AOBS.Forms
{
    partial class DersYonetimForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSolKart;
        private System.Windows.Forms.Label lblDersKodu;
        private System.Windows.Forms.TextBox txtDersKodu;
        private System.Windows.Forms.Label lblDersAdi;
        private System.Windows.Forms.TextBox txtDersAdi;
        private System.Windows.Forms.Label lblYerelKredi;
        private System.Windows.Forms.NumericUpDown nudYerelKredi;
        private System.Windows.Forms.Label lblAkts;
        private System.Windows.Forms.NumericUpDown nudAkts;
        private System.Windows.Forms.Label lblDonemSeviyesi;
        private System.Windows.Forms.NumericUpDown nudDonemSeviyesi;
        private System.Windows.Forms.Label lblVizeOrani;
        private System.Windows.Forms.NumericUpDown nudVizeOrani;
        private System.Windows.Forms.Label lblFinalOrani;
        private System.Windows.Forms.NumericUpDown nudFinalOrani;
        private System.Windows.Forms.Label lblDegerlendirmeTuru;
        private System.Windows.Forms.ComboBox cmbDegerlendirmeTuru;
        private System.Windows.Forms.CheckBox chkZorunluMu;
        private System.Windows.Forms.CheckBox chkAktifMi;
        private System.Windows.Forms.Button btnDersEkle;
        private System.Windows.Forms.Button btnDersGuncelle;
        private System.Windows.Forms.Button btnDersSil;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.GroupBox grpYeniDonem;
        private System.Windows.Forms.TextBox txtAkademikYil;
        private System.Windows.Forms.ComboBox cmbDonemAdi;
        private System.Windows.Forms.Button btnDonemEkle;
        private System.Windows.Forms.Panel pnlSagListe;
        private System.Windows.Forms.TextBox txtDersAra;
        private System.Windows.Forms.Button btnDersAra;
        private System.Windows.Forms.Button btnDersYenile;
        private System.Windows.Forms.DataGridView dgvDersler;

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
            this.pnlSolKart = new System.Windows.Forms.Panel();
            this.grpYeniDonem = new System.Windows.Forms.GroupBox();
            this.btnDonemEkle = new System.Windows.Forms.Button();
            this.cmbDonemAdi = new System.Windows.Forms.ComboBox();
            this.txtAkademikYil = new System.Windows.Forms.TextBox();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.btnDersSil = new System.Windows.Forms.Button();
            this.btnDersGuncelle = new System.Windows.Forms.Button();
            this.btnDersEkle = new System.Windows.Forms.Button();
            this.chkAktifMi = new System.Windows.Forms.CheckBox();
            this.chkZorunluMu = new System.Windows.Forms.CheckBox();
            this.cmbDegerlendirmeTuru = new System.Windows.Forms.ComboBox();
            this.lblDegerlendirmeTuru = new System.Windows.Forms.Label();
            this.nudFinalOrani = new System.Windows.Forms.NumericUpDown();
            this.lblFinalOrani = new System.Windows.Forms.Label();
            this.nudVizeOrani = new System.Windows.Forms.NumericUpDown();
            this.lblVizeOrani = new System.Windows.Forms.Label();
            this.nudDonemSeviyesi = new System.Windows.Forms.NumericUpDown();
            this.lblDonemSeviyesi = new System.Windows.Forms.Label();
            this.nudAkts = new System.Windows.Forms.NumericUpDown();
            this.lblAkts = new System.Windows.Forms.Label();
            this.nudYerelKredi = new System.Windows.Forms.NumericUpDown();
            this.lblYerelKredi = new System.Windows.Forms.Label();
            this.txtDersAdi = new System.Windows.Forms.TextBox();
            this.lblDersAdi = new System.Windows.Forms.Label();
            this.txtDersKodu = new System.Windows.Forms.TextBox();
            this.lblDersKodu = new System.Windows.Forms.Label();
            this.pnlSagListe = new System.Windows.Forms.Panel();
            this.dgvDersler = new System.Windows.Forms.DataGridView();
            this.btnDersYenile = new System.Windows.Forms.Button();
            this.btnDersAra = new System.Windows.Forms.Button();
            this.txtDersAra = new System.Windows.Forms.TextBox();
            this.pnlSolKart.SuspendLayout();
            this.grpYeniDonem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFinalOrani)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVizeOrani)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonemSeviyesi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAkts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYerelKredi)).BeginInit();
            this.pnlSagListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersler)).BeginInit();
            this.SuspendLayout();

            this.pnlSolKart.BackColor = System.Drawing.Color.White;
            this.pnlSolKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSolKart.Controls.Add(this.grpYeniDonem);
            this.pnlSolKart.Controls.Add(this.btnTemizle);
            this.pnlSolKart.Controls.Add(this.btnDersSil);
            this.pnlSolKart.Controls.Add(this.btnDersGuncelle);
            this.pnlSolKart.Controls.Add(this.btnDersEkle);
            this.pnlSolKart.Controls.Add(this.chkAktifMi);
            this.pnlSolKart.Controls.Add(this.chkZorunluMu);
            this.pnlSolKart.Controls.Add(this.cmbDegerlendirmeTuru);
            this.pnlSolKart.Controls.Add(this.lblDegerlendirmeTuru);
            this.pnlSolKart.Controls.Add(this.nudFinalOrani);
            this.pnlSolKart.Controls.Add(this.lblFinalOrani);
            this.pnlSolKart.Controls.Add(this.nudVizeOrani);
            this.pnlSolKart.Controls.Add(this.lblVizeOrani);
            this.pnlSolKart.Controls.Add(this.nudDonemSeviyesi);
            this.pnlSolKart.Controls.Add(this.lblDonemSeviyesi);
            this.pnlSolKart.Controls.Add(this.nudAkts);
            this.pnlSolKart.Controls.Add(this.lblAkts);
            this.pnlSolKart.Controls.Add(this.nudYerelKredi);
            this.pnlSolKart.Controls.Add(this.lblYerelKredi);
            this.pnlSolKart.Controls.Add(this.txtDersAdi);
            this.pnlSolKart.Controls.Add(this.lblDersAdi);
            this.pnlSolKart.Controls.Add(this.txtDersKodu);
            this.pnlSolKart.Controls.Add(this.lblDersKodu);
            this.pnlSolKart.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSolKart.Location = new System.Drawing.Point(0, 0);
            this.pnlSolKart.Name = "pnlSolKart";
            this.pnlSolKart.Size = new System.Drawing.Size(345, 624);
            this.pnlSolKart.TabIndex = 0;

            this.lblDersKodu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDersKodu.Location = new System.Drawing.Point(16, 14);
            this.lblDersKodu.Name = "lblDersKodu";
            this.lblDersKodu.Size = new System.Drawing.Size(140, 18);
            this.lblDersKodu.TabIndex = 0;
            this.lblDersKodu.Text = "Ders Kodu *";

            this.txtDersKodu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDersKodu.Location = new System.Drawing.Point(16, 34);
            this.txtDersKodu.MaxLength = 20;
            this.txtDersKodu.Name = "txtDersKodu";
            this.txtDersKodu.Size = new System.Drawing.Size(145, 24);
            this.txtDersKodu.TabIndex = 1;

            this.lblDonemSeviyesi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDonemSeviyesi.Location = new System.Drawing.Point(176, 14);
            this.lblDonemSeviyesi.Name = "lblDonemSeviyesi";
            this.lblDonemSeviyesi.Size = new System.Drawing.Size(145, 18);
            this.lblDonemSeviyesi.TabIndex = 2;
            this.lblDonemSeviyesi.Text = "Yarıyıl (1-8) *";

            this.nudDonemSeviyesi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudDonemSeviyesi.Location = new System.Drawing.Point(176, 34);
            this.nudDonemSeviyesi.Maximum = new decimal(new int[] { 8, 0, 0, 0 });
            this.nudDonemSeviyesi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudDonemSeviyesi.Name = "nudDonemSeviyesi";
            this.nudDonemSeviyesi.Size = new System.Drawing.Size(150, 24);
            this.nudDonemSeviyesi.TabIndex = 3;
            this.nudDonemSeviyesi.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.lblDersAdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDersAdi.Location = new System.Drawing.Point(16, 66);
            this.lblDersAdi.Name = "lblDersAdi";
            this.lblDersAdi.Size = new System.Drawing.Size(180, 18);
            this.lblDersAdi.TabIndex = 4;
            this.lblDersAdi.Text = "Ders Adı *";

            this.txtDersAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDersAdi.Location = new System.Drawing.Point(16, 86);
            this.txtDersAdi.MaxLength = 120;
            this.txtDersAdi.Name = "txtDersAdi";
            this.txtDersAdi.Size = new System.Drawing.Size(310, 24);
            this.txtDersAdi.TabIndex = 5;

            this.lblYerelKredi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYerelKredi.Location = new System.Drawing.Point(16, 118);
            this.lblYerelKredi.Name = "lblYerelKredi";
            this.lblYerelKredi.Size = new System.Drawing.Size(140, 18);
            this.lblYerelKredi.TabIndex = 6;
            this.lblYerelKredi.Text = "Yerel Kredi *";

            this.nudYerelKredi.DecimalPlaces = 1;
            this.nudYerelKredi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudYerelKredi.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.nudYerelKredi.Location = new System.Drawing.Point(16, 138);
            this.nudYerelKredi.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudYerelKredi.Name = "nudYerelKredi";
            this.nudYerelKredi.Size = new System.Drawing.Size(145, 24);
            this.nudYerelKredi.TabIndex = 7;
            this.nudYerelKredi.Value = new decimal(new int[] { 3, 0, 0, 0 });

            this.lblAkts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAkts.Location = new System.Drawing.Point(176, 118);
            this.lblAkts.Name = "lblAkts";
            this.lblAkts.Size = new System.Drawing.Size(140, 18);
            this.lblAkts.TabIndex = 8;
            this.lblAkts.Text = "AKTS *";

            this.nudAkts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudAkts.Location = new System.Drawing.Point(176, 138);
            this.nudAkts.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.nudAkts.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudAkts.Name = "nudAkts";
            this.nudAkts.Size = new System.Drawing.Size(150, 24);
            this.nudAkts.TabIndex = 9;
            this.nudAkts.Value = new decimal(new int[] { 5, 0, 0, 0 });

            this.lblVizeOrani.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVizeOrani.Location = new System.Drawing.Point(16, 170);
            this.lblVizeOrani.Name = "lblVizeOrani";
            this.lblVizeOrani.Size = new System.Drawing.Size(140, 18);
            this.lblVizeOrani.TabIndex = 10;
            this.lblVizeOrani.Text = "Vize Oranı (%) *";

            this.nudVizeOrani.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudVizeOrani.Location = new System.Drawing.Point(16, 190);
            this.nudVizeOrani.Name = "nudVizeOrani";
            this.nudVizeOrani.Size = new System.Drawing.Size(145, 24);
            this.nudVizeOrani.TabIndex = 11;
            this.nudVizeOrani.Value = new decimal(new int[] { 40, 0, 0, 0 });
            this.nudVizeOrani.ValueChanged += new System.EventHandler(this.nudVizeOrani_ValueChanged);

            this.lblFinalOrani.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFinalOrani.Location = new System.Drawing.Point(176, 170);
            this.lblFinalOrani.Name = "lblFinalOrani";
            this.lblFinalOrani.Size = new System.Drawing.Size(140, 18);
            this.lblFinalOrani.TabIndex = 12;
            this.lblFinalOrani.Text = "Final Oranı (%) *";

            this.nudFinalOrani.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudFinalOrani.Location = new System.Drawing.Point(176, 190);
            this.nudFinalOrani.Name = "nudFinalOrani";
            this.nudFinalOrani.Size = new System.Drawing.Size(150, 24);
            this.nudFinalOrani.TabIndex = 13;
            this.nudFinalOrani.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.nudFinalOrani.ValueChanged += new System.EventHandler(this.nudFinalOrani_ValueChanged);

            this.lblDegerlendirmeTuru.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDegerlendirmeTuru.Location = new System.Drawing.Point(16, 222);
            this.lblDegerlendirmeTuru.Name = "lblDegerlendirmeTuru";
            this.lblDegerlendirmeTuru.Size = new System.Drawing.Size(200, 18);
            this.lblDegerlendirmeTuru.TabIndex = 14;
            this.lblDegerlendirmeTuru.Text = "Değerlendirme Yöntemi *";

            this.cmbDegerlendirmeTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDegerlendirmeTuru.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDegerlendirmeTuru.Items.AddRange(new object[] { "Mutlak", "Bagil" });
            this.cmbDegerlendirmeTuru.Location = new System.Drawing.Point(16, 242);
            this.cmbDegerlendirmeTuru.Name = "cmbDegerlendirmeTuru";
            this.cmbDegerlendirmeTuru.Size = new System.Drawing.Size(310, 24);
            this.cmbDegerlendirmeTuru.TabIndex = 15;

            this.chkZorunluMu.Checked = true;
            this.chkZorunluMu.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkZorunluMu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkZorunluMu.Location = new System.Drawing.Point(16, 276);
            this.chkZorunluMu.Name = "chkZorunluMu";
            this.chkZorunluMu.Size = new System.Drawing.Size(145, 24);
            this.chkZorunluMu.TabIndex = 16;
            this.chkZorunluMu.Text = "Zorunlu Ders";

            this.chkAktifMi.Checked = true;
            this.chkAktifMi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAktifMi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkAktifMi.Location = new System.Drawing.Point(176, 276);
            this.chkAktifMi.Name = "chkAktifMi";
            this.chkAktifMi.Size = new System.Drawing.Size(140, 24);
            this.chkAktifMi.TabIndex = 17;
            this.chkAktifMi.Text = "Aktif Ders";

            this.btnDersEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnDersEkle.FlatAppearance.BorderSize = 0;
            this.btnDersEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDersEkle.ForeColor = System.Drawing.Color.White;
            this.btnDersEkle.Location = new System.Drawing.Point(16, 312);
            this.btnDersEkle.Name = "btnDersEkle";
            this.btnDersEkle.Size = new System.Drawing.Size(145, 36);
            this.btnDersEkle.TabIndex = 18;
            this.btnDersEkle.Text = "Ders Ekle";
            this.btnDersEkle.UseVisualStyleBackColor = false;
            this.btnDersEkle.Click += new System.EventHandler(this.btnDersEkle_Click);

            this.btnDersGuncelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnDersGuncelle.FlatAppearance.BorderSize = 0;
            this.btnDersGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDersGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnDersGuncelle.Location = new System.Drawing.Point(176, 312);
            this.btnDersGuncelle.Name = "btnDersGuncelle";
            this.btnDersGuncelle.Size = new System.Drawing.Size(150, 36);
            this.btnDersGuncelle.TabIndex = 19;
            this.btnDersGuncelle.Text = "Güncelle";
            this.btnDersGuncelle.UseVisualStyleBackColor = false;
            this.btnDersGuncelle.Click += new System.EventHandler(this.btnDersGuncelle_Click);

            this.btnDersSil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnDersSil.FlatAppearance.BorderSize = 0;
            this.btnDersSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDersSil.ForeColor = System.Drawing.Color.White;
            this.btnDersSil.Location = new System.Drawing.Point(16, 356);
            this.btnDersSil.Name = "btnDersSil";
            this.btnDersSil.Size = new System.Drawing.Size(145, 36);
            this.btnDersSil.TabIndex = 20;
            this.btnDersSil.Text = "Sil";
            this.btnDersSil.UseVisualStyleBackColor = false;
            this.btnDersSil.Click += new System.EventHandler(this.btnDersSil_Click);

            this.btnTemizle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnTemizle.FlatAppearance.BorderSize = 0;
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTemizle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnTemizle.Location = new System.Drawing.Point(176, 356);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(150, 36);
            this.btnTemizle.TabIndex = 21;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.UseVisualStyleBackColor = false;
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.grpYeniDonem.Controls.Add(this.btnDonemEkle);
            this.grpYeniDonem.Controls.Add(this.cmbDonemAdi);
            this.grpYeniDonem.Controls.Add(this.txtAkademikYil);
            this.grpYeniDonem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpYeniDonem.Location = new System.Drawing.Point(16, 412);
            this.grpYeniDonem.Name = "grpYeniDonem";
            this.grpYeniDonem.Size = new System.Drawing.Size(310, 128);
            this.grpYeniDonem.TabIndex = 22;
            this.grpYeniDonem.TabStop = false;
            this.grpYeniDonem.Text = "Yeni Akademik Dönem Tanımla";

            this.txtAkademikYil.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAkademikYil.Location = new System.Drawing.Point(14, 30);
            this.txtAkademikYil.MaxLength = 9;
            this.txtAkademikYil.Name = "txtAkademikYil";
            this.txtAkademikYil.Size = new System.Drawing.Size(136, 24);
            this.txtAkademikYil.TabIndex = 0;
            this.txtAkademikYil.Text = "2026-2027";

            this.cmbDonemAdi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonemAdi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDonemAdi.Items.AddRange(new object[] { "Güz", "Bahar", "Yaz" });
            this.cmbDonemAdi.Location = new System.Drawing.Point(160, 30);
            this.cmbDonemAdi.Name = "cmbDonemAdi";
            this.cmbDonemAdi.Size = new System.Drawing.Size(134, 24);
            this.cmbDonemAdi.TabIndex = 1;

            this.btnDonemEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnDonemEkle.FlatAppearance.BorderSize = 0;
            this.btnDonemEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonemEkle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDonemEkle.ForeColor = System.Drawing.Color.White;
            this.btnDonemEkle.Location = new System.Drawing.Point(14, 70);
            this.btnDonemEkle.Name = "btnDonemEkle";
            this.btnDonemEkle.Size = new System.Drawing.Size(280, 36);
            this.btnDonemEkle.TabIndex = 2;
            this.btnDonemEkle.Text = "Dönem Ekle";
            this.btnDonemEkle.UseVisualStyleBackColor = false;
            this.btnDonemEkle.Click += new System.EventHandler(this.btnDonemEkle_Click);

            this.pnlSagListe.BackColor = System.Drawing.Color.White;
            this.pnlSagListe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSagListe.Controls.Add(this.dgvDersler);
            this.pnlSagListe.Controls.Add(this.btnDersYenile);
            this.pnlSagListe.Controls.Add(this.btnDersAra);
            this.pnlSagListe.Controls.Add(this.txtDersAra);
            this.pnlSagListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSagListe.Location = new System.Drawing.Point(345, 0);
            this.pnlSagListe.Name = "pnlSagListe";
            this.pnlSagListe.Size = new System.Drawing.Size(643, 624);
            this.pnlSagListe.TabIndex = 1;

            this.txtDersAra.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDersAra.Location = new System.Drawing.Point(14, 14);
            this.txtDersAra.Name = "txtDersAra";
            this.txtDersAra.Size = new System.Drawing.Size(325, 24);
            this.txtDersAra.TabIndex = 0;

            this.btnDersAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnDersAra.FlatAppearance.BorderSize = 0;
            this.btnDersAra.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersAra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDersAra.ForeColor = System.Drawing.Color.White;
            this.btnDersAra.Location = new System.Drawing.Point(347, 12);
            this.btnDersAra.Name = "btnDersAra";
            this.btnDersAra.Size = new System.Drawing.Size(90, 28);
            this.btnDersAra.TabIndex = 1;
            this.btnDersAra.Text = "Ara";
            this.btnDersAra.UseVisualStyleBackColor = false;
            this.btnDersAra.Click += new System.EventHandler(this.btnDersAra_Click);

            this.btnDersYenile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnDersYenile.FlatAppearance.BorderSize = 0;
            this.btnDersYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersYenile.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDersYenile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnDersYenile.Location = new System.Drawing.Point(445, 12);
            this.btnDersYenile.Name = "btnDersYenile";
            this.btnDersYenile.Size = new System.Drawing.Size(95, 28);
            this.btnDersYenile.TabIndex = 2;
            this.btnDersYenile.Text = "Tümünü Gör";
            this.btnDersYenile.UseVisualStyleBackColor = false;
            this.btnDersYenile.Click += new System.EventHandler(this.btnDersYenile_Click);

            this.dgvDersler.AllowUserToAddRows = false;
            this.dgvDersler.AllowUserToDeleteRows = false;
            this.dgvDersler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDersler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDersler.Location = new System.Drawing.Point(14, 50);
            this.dgvDersler.Name = "dgvDersler";
            this.dgvDersler.ReadOnly = true;
            this.dgvDersler.Size = new System.Drawing.Size(613, 558);
            this.dgvDersler.TabIndex = 3;
            this.dgvDersler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDersler_CellClick);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(988, 624);
            this.Controls.Add(this.pnlSagListe);
            this.Controls.Add(this.pnlSolKart);
            this.Name = "DersYonetimForm";
            this.Text = "Ders ve Dönem Yönetimi";
            this.Load += new System.EventHandler(this.DersYonetimForm_Load);
            this.pnlSolKart.ResumeLayout(false);
            this.pnlSolKart.PerformLayout();
            this.grpYeniDonem.ResumeLayout(false);
            this.grpYeniDonem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFinalOrani)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVizeOrani)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonemSeviyesi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAkts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYerelKredi)).EndInit();
            this.pnlSagListe.ResumeLayout(false);
            this.pnlSagListe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
