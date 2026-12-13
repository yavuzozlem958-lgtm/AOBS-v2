namespace AOBS.Forms
{
    partial class NotGirisForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUstKontrol;
        private System.Windows.Forms.Label lblDonem;
        private System.Windows.Forms.ComboBox cmbDonem;
        private System.Windows.Forms.Label lblDers;
        private System.Windows.Forms.ComboBox cmbDers;
        private System.Windows.Forms.Button btnSinifiGetir;
        private System.Windows.Forms.Button btnHesaplaVeKaydet;
        private System.Windows.Forms.Panel pnlHizliNot;
        private System.Windows.Forms.Label lblSeciliOgrenci;
        private System.Windows.Forms.Label lblVize;
        private System.Windows.Forms.TextBox txtVize;
        private System.Windows.Forms.Label lblFinal;
        private System.Windows.Forms.TextBox txtFinal;
        private System.Windows.Forms.Label lblButunleme;
        private System.Windows.Forms.TextBox txtButunleme;
        private System.Windows.Forms.Button btnSatirUygula;
        private System.Windows.Forms.Label lblDegerlendirmeOzeti;
        private System.Windows.Forms.Panel pnlNotGrid;
        private System.Windows.Forms.DataGridView dgvSinifNotlari;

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
            this.pnlUstKontrol = new System.Windows.Forms.Panel();
            this.btnHesaplaVeKaydet = new System.Windows.Forms.Button();
            this.btnSinifiGetir = new System.Windows.Forms.Button();
            this.cmbDers = new System.Windows.Forms.ComboBox();
            this.lblDers = new System.Windows.Forms.Label();
            this.cmbDonem = new System.Windows.Forms.ComboBox();
            this.lblDonem = new System.Windows.Forms.Label();
            this.pnlHizliNot = new System.Windows.Forms.Panel();
            this.lblDegerlendirmeOzeti = new System.Windows.Forms.Label();
            this.btnSatirUygula = new System.Windows.Forms.Button();
            this.txtButunleme = new System.Windows.Forms.TextBox();
            this.lblButunleme = new System.Windows.Forms.Label();
            this.txtFinal = new System.Windows.Forms.TextBox();
            this.lblFinal = new System.Windows.Forms.Label();
            this.txtVize = new System.Windows.Forms.TextBox();
            this.lblVize = new System.Windows.Forms.Label();
            this.lblSeciliOgrenci = new System.Windows.Forms.Label();
            this.pnlNotGrid = new System.Windows.Forms.Panel();
            this.dgvSinifNotlari = new System.Windows.Forms.DataGridView();
            this.pnlUstKontrol.SuspendLayout();
            this.pnlHizliNot.SuspendLayout();
            this.pnlNotGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinifNotlari)).BeginInit();
            this.SuspendLayout();

            this.pnlUstKontrol.BackColor = System.Drawing.Color.White;
            this.pnlUstKontrol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUstKontrol.Controls.Add(this.btnHesaplaVeKaydet);
            this.pnlUstKontrol.Controls.Add(this.btnSinifiGetir);
            this.pnlUstKontrol.Controls.Add(this.cmbDers);
            this.pnlUstKontrol.Controls.Add(this.lblDers);
            this.pnlUstKontrol.Controls.Add(this.cmbDonem);
            this.pnlUstKontrol.Controls.Add(this.lblDonem);
            this.pnlUstKontrol.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstKontrol.Location = new System.Drawing.Point(0, 0);
            this.pnlUstKontrol.Name = "pnlUstKontrol";
            this.pnlUstKontrol.Size = new System.Drawing.Size(988, 82);
            this.pnlUstKontrol.TabIndex = 0;

            this.lblDonem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDonem.Location = new System.Drawing.Point(16, 12);
            this.lblDonem.Name = "lblDonem";
            this.lblDonem.Size = new System.Drawing.Size(140, 18);
            this.lblDonem.TabIndex = 0;
            this.lblDonem.Text = "Akademik Dönem";

            this.cmbDonem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDonem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDonem.Location = new System.Drawing.Point(16, 34);
            this.cmbDonem.Name = "cmbDonem";
            this.cmbDonem.Size = new System.Drawing.Size(210, 24);
            this.cmbDonem.TabIndex = 1;

            this.lblDers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDers.Location = new System.Drawing.Point(242, 12);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new System.Drawing.Size(180, 18);
            this.lblDers.TabIndex = 2;
            this.lblDers.Text = "Ders Seçimi";

            this.cmbDers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDers.Location = new System.Drawing.Point(242, 34);
            this.cmbDers.Name = "cmbDers";
            this.cmbDers.Size = new System.Drawing.Size(345, 24);
            this.cmbDers.TabIndex = 3;

            this.btnSinifiGetir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnSinifiGetir.FlatAppearance.BorderSize = 0;
            this.btnSinifiGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSinifiGetir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSinifiGetir.ForeColor = System.Drawing.Color.White;
            this.btnSinifiGetir.Location = new System.Drawing.Point(604, 26);
            this.btnSinifiGetir.Name = "btnSinifiGetir";
            this.btnSinifiGetir.Size = new System.Drawing.Size(140, 38);
            this.btnSinifiGetir.TabIndex = 4;
            this.btnSinifiGetir.Text = "Sınıf Listesini Getir";
            this.btnSinifiGetir.UseVisualStyleBackColor = false;
            this.btnSinifiGetir.Click += new System.EventHandler(this.btnSinifiGetir_Click);

            this.btnHesaplaVeKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnHesaplaVeKaydet.FlatAppearance.BorderSize = 0;
            this.btnHesaplaVeKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesaplaVeKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHesaplaVeKaydet.ForeColor = System.Drawing.Color.White;
            this.btnHesaplaVeKaydet.Location = new System.Drawing.Point(756, 26);
            this.btnHesaplaVeKaydet.Name = "btnHesaplaVeKaydet";
            this.btnHesaplaVeKaydet.Size = new System.Drawing.Size(214, 38);
            this.btnHesaplaVeKaydet.TabIndex = 5;
            this.btnHesaplaVeKaydet.Text = "Değerlendir ve SQL'e Kaydet";
            this.btnHesaplaVeKaydet.UseVisualStyleBackColor = false;
            this.btnHesaplaVeKaydet.Click += new System.EventHandler(this.btnHesaplaVeKaydet_Click);

            this.pnlHizliNot.BackColor = System.Drawing.Color.White;
            this.pnlHizliNot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHizliNot.Controls.Add(this.lblDegerlendirmeOzeti);
            this.pnlHizliNot.Controls.Add(this.btnSatirUygula);
            this.pnlHizliNot.Controls.Add(this.txtButunleme);
            this.pnlHizliNot.Controls.Add(this.lblButunleme);
            this.pnlHizliNot.Controls.Add(this.txtFinal);
            this.pnlHizliNot.Controls.Add(this.lblFinal);
            this.pnlHizliNot.Controls.Add(this.txtVize);
            this.pnlHizliNot.Controls.Add(this.lblVize);
            this.pnlHizliNot.Controls.Add(this.lblSeciliOgrenci);
            this.pnlHizliNot.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHizliNot.Location = new System.Drawing.Point(0, 82);
            this.pnlHizliNot.Name = "pnlHizliNot";
            this.pnlHizliNot.Size = new System.Drawing.Size(988, 92);
            this.pnlHizliNot.TabIndex = 1;

            this.lblSeciliOgrenci.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSeciliOgrenci.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblSeciliOgrenci.Location = new System.Drawing.Point(16, 10);
            this.lblSeciliOgrenci.Name = "lblSeciliOgrenci";
            this.lblSeciliOgrenci.Size = new System.Drawing.Size(340, 22);
            this.lblSeciliOgrenci.TabIndex = 0;
            this.lblSeciliOgrenci.Text = "Seçili Öğrenci: Tablodan bir satır seçin";

            this.lblVize.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVize.Location = new System.Drawing.Point(16, 42);
            this.lblVize.Name = "lblVize";
            this.lblVize.Size = new System.Drawing.Size(45, 20);
            this.lblVize.TabIndex = 1;
            this.lblVize.Text = "Vize:";

            this.txtVize.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtVize.Location = new System.Drawing.Point(64, 39);
            this.txtVize.Name = "txtVize";
            this.txtVize.Size = new System.Drawing.Size(80, 24);
            this.txtVize.TabIndex = 2;

            this.lblFinal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFinal.Location = new System.Drawing.Point(160, 42);
            this.lblFinal.Name = "lblFinal";
            this.lblFinal.Size = new System.Drawing.Size(48, 20);
            this.lblFinal.TabIndex = 3;
            this.lblFinal.Text = "Final:";

            this.txtFinal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFinal.Location = new System.Drawing.Point(210, 39);
            this.txtFinal.Name = "txtFinal";
            this.txtFinal.Size = new System.Drawing.Size(80, 24);
            this.txtFinal.TabIndex = 4;

            this.lblButunleme.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblButunleme.Location = new System.Drawing.Point(306, 42);
            this.lblButunleme.Name = "lblButunleme";
            this.lblButunleme.Size = new System.Drawing.Size(112, 20);
            this.lblButunleme.TabIndex = 5;
            this.lblButunleme.Text = "Bütünleme (Ops.):";

            this.txtButunleme.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtButunleme.Location = new System.Drawing.Point(424, 39);
            this.txtButunleme.Name = "txtButunleme";
            this.txtButunleme.Size = new System.Drawing.Size(80, 24);
            this.txtButunleme.TabIndex = 6;

            this.btnSatirUygula.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnSatirUygula.FlatAppearance.BorderSize = 0;
            this.btnSatirUygula.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSatirUygula.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSatirUygula.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnSatirUygula.Location = new System.Drawing.Point(520, 36);
            this.btnSatirUygula.Name = "btnSatirUygula";
            this.btnSatirUygula.Size = new System.Drawing.Size(145, 30);
            this.btnSatirUygula.TabIndex = 7;
            this.btnSatirUygula.Text = "Notu Satıra Aktar";
            this.btnSatirUygula.UseVisualStyleBackColor = false;
            this.btnSatirUygula.Click += new System.EventHandler(this.btnSatirUygula_Click);

            this.lblDegerlendirmeOzeti.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDegerlendirmeOzeti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDegerlendirmeOzeti.Location = new System.Drawing.Point(680, 12);
            this.lblDegerlendirmeOzeti.Name = "lblDegerlendirmeOzeti";
            this.lblDegerlendirmeOzeti.Size = new System.Drawing.Size(290, 68);
            this.lblDegerlendirmeOzeti.TabIndex = 8;
            this.lblDegerlendirmeOzeti.Text = "Değerlendirme Özeti: Vize ve final notlarını girdikten sonra 'Değerlendir ve SQL\'e Kaydet' butonuna tıklayın.";

            this.pnlNotGrid.BackColor = System.Drawing.Color.White;
            this.pnlNotGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNotGrid.Controls.Add(this.dgvSinifNotlari);
            this.pnlNotGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotGrid.Location = new System.Drawing.Point(0, 174);
            this.pnlNotGrid.Name = "pnlNotGrid";
            this.pnlNotGrid.Padding = new System.Windows.Forms.Padding(14);
            this.pnlNotGrid.Size = new System.Drawing.Size(988, 450);
            this.pnlNotGrid.TabIndex = 2;

            this.dgvSinifNotlari.AllowUserToAddRows = false;
            this.dgvSinifNotlari.AllowUserToDeleteRows = false;
            this.dgvSinifNotlari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSinifNotlari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSinifNotlari.Location = new System.Drawing.Point(14, 14);
            this.dgvSinifNotlari.Name = "dgvSinifNotlari";
            this.dgvSinifNotlari.Size = new System.Drawing.Size(958, 420);
            this.dgvSinifNotlari.TabIndex = 0;
            this.dgvSinifNotlari.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSinifNotlari_CellClick);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(988, 624);
            this.Controls.Add(this.pnlNotGrid);
            this.Controls.Add(this.pnlHizliNot);
            this.Controls.Add(this.pnlUstKontrol);
            this.Name = "NotGirisForm";
            this.Text = "Not Girişi ve Değerlendirme";
            this.Load += new System.EventHandler(this.NotGirisForm_Load);
            this.pnlUstKontrol.ResumeLayout(false);
            this.pnlHizliNot.ResumeLayout(false);
            this.pnlHizliNot.PerformLayout();
            this.pnlNotGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSinifNotlari)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
