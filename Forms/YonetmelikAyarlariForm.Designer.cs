namespace AOBS.Forms
{
    partial class YonetmelikAyarlariForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUstBilgi;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Button btnKurallariKaydet;
        private System.Windows.Forms.Button btnSkalayiKaydet;
        private System.Windows.Forms.TabControl tabYonetmelik;
        private System.Windows.Forms.TabPage tpKurallar;
        private System.Windows.Forms.DataGridView dgvKurallar;
        private System.Windows.Forms.TabPage tpHarfSkalasi;
        private System.Windows.Forms.DataGridView dgvSkala;
        private System.Windows.Forms.TabPage tpBagilTablo;
        private System.Windows.Forms.DataGridView dgvBagilTablo;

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
            this.pnlUstBilgi = new System.Windows.Forms.Panel();
            this.btnSkalayiKaydet = new System.Windows.Forms.Button();
            this.btnKurallariKaydet = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.tabYonetmelik = new System.Windows.Forms.TabControl();
            this.tpKurallar = new System.Windows.Forms.TabPage();
            this.dgvKurallar = new System.Windows.Forms.DataGridView();
            this.tpHarfSkalasi = new System.Windows.Forms.TabPage();
            this.dgvSkala = new System.Windows.Forms.DataGridView();
            this.tpBagilTablo = new System.Windows.Forms.TabPage();
            this.dgvBagilTablo = new System.Windows.Forms.DataGridView();
            this.pnlUstBilgi.SuspendLayout();
            this.tabYonetmelik.SuspendLayout();
            this.tpKurallar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKurallar)).BeginInit();
            this.tpHarfSkalasi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkala)).BeginInit();
            this.tpBagilTablo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBagilTablo)).BeginInit();
            this.SuspendLayout();

            this.pnlUstBilgi.BackColor = System.Drawing.Color.White;
            this.pnlUstBilgi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUstBilgi.Controls.Add(this.btnSkalayiKaydet);
            this.pnlUstBilgi.Controls.Add(this.btnKurallariKaydet);
            this.pnlUstBilgi.Controls.Add(this.lblBilgi);
            this.pnlUstBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBilgi.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBilgi.Name = "pnlUstBilgi";
            this.pnlUstBilgi.Size = new System.Drawing.Size(988, 68);
            this.pnlUstBilgi.TabIndex = 0;

            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblBilgi.Location = new System.Drawing.Point(16, 14);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(580, 40);
            this.lblBilgi.TabIndex = 0;
            this.lblBilgi.Text = "Varsayılan değerler Ondokuz Mayıs Üniversitesi (OMÜ) Yönetmeliği esas alınarak yüklenmiştir. Kendi üniversite yönetmeliğinize göre tablolardan güncelleyip kaydedebilirsiniz.";

            this.btnKurallariKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKurallariKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnKurallariKaydet.FlatAppearance.BorderSize = 0;
            this.btnKurallariKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKurallariKaydet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKurallariKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKurallariKaydet.Location = new System.Drawing.Point(626, 16);
            this.btnKurallariKaydet.Name = "btnKurallariKaydet";
            this.btnKurallariKaydet.Size = new System.Drawing.Size(168, 36);
            this.btnKurallariKaydet.TabIndex = 1;
            this.btnKurallariKaydet.Text = "Kuralları Kaydet";
            this.btnKurallariKaydet.UseVisualStyleBackColor = false;
            this.btnKurallariKaydet.Click += new System.EventHandler(this.btnKurallariKaydet_Click);

            this.btnSkalayiKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSkalayiKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnSkalayiKaydet.FlatAppearance.BorderSize = 0;
            this.btnSkalayiKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSkalayiKaydet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSkalayiKaydet.ForeColor = System.Drawing.Color.White;
            this.btnSkalayiKaydet.Location = new System.Drawing.Point(804, 16);
            this.btnSkalayiKaydet.Name = "btnSkalayiKaydet";
            this.btnSkalayiKaydet.Size = new System.Drawing.Size(168, 36);
            this.btnSkalayiKaydet.TabIndex = 2;
            this.btnSkalayiKaydet.Text = "Harf Skalası Kaydet";
            this.btnSkalayiKaydet.UseVisualStyleBackColor = false;
            this.btnSkalayiKaydet.Click += new System.EventHandler(this.btnSkalayiKaydet_Click);

            this.tabYonetmelik.Controls.Add(this.tpKurallar);
            this.tabYonetmelik.Controls.Add(this.tpHarfSkalasi);
            this.tabYonetmelik.Controls.Add(this.tpBagilTablo);
            this.tabYonetmelik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabYonetmelik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabYonetmelik.Location = new System.Drawing.Point(0, 68);
            this.tabYonetmelik.Name = "tabYonetmelik";
            this.tabYonetmelik.SelectedIndex = 0;
            this.tabYonetmelik.Size = new System.Drawing.Size(988, 556);
            this.tabYonetmelik.TabIndex = 1;

            this.tpKurallar.Controls.Add(this.dgvKurallar);
            this.tpKurallar.Location = new System.Drawing.Point(4, 26);
            this.tpKurallar.Name = "tpKurallar";
            this.tpKurallar.Padding = new System.Windows.Forms.Padding(8);
            this.tpKurallar.Size = new System.Drawing.Size(980, 526);
            this.tpKurallar.TabIndex = 0;
            this.tpKurallar.Text = "Yönetmelik Parametreleri";
            this.tpKurallar.UseVisualStyleBackColor = true;

            this.dgvKurallar.AllowUserToAddRows = false;
            this.dgvKurallar.AllowUserToDeleteRows = false;
            this.dgvKurallar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKurallar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKurallar.Location = new System.Drawing.Point(8, 8);
            this.dgvKurallar.Name = "dgvKurallar";
            this.dgvKurallar.Size = new System.Drawing.Size(964, 510);
            this.dgvKurallar.TabIndex = 0;

            this.tpHarfSkalasi.Controls.Add(this.dgvSkala);
            this.tpHarfSkalasi.Location = new System.Drawing.Point(4, 26);
            this.tpHarfSkalasi.Name = "tpHarfSkalasi";
            this.tpHarfSkalasi.Padding = new System.Windows.Forms.Padding(8);
            this.tpHarfSkalasi.Size = new System.Drawing.Size(980, 526);
            this.tpHarfSkalasi.TabIndex = 1;
            this.tpHarfSkalasi.Text = "Mutlak Harf Notu Skalası";
            this.tpHarfSkalasi.UseVisualStyleBackColor = true;

            this.dgvSkala.AllowUserToAddRows = false;
            this.dgvSkala.AllowUserToDeleteRows = false;
            this.dgvSkala.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSkala.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSkala.Location = new System.Drawing.Point(8, 8);
            this.dgvSkala.Name = "dgvSkala";
            this.dgvSkala.Size = new System.Drawing.Size(964, 510);
            this.dgvSkala.TabIndex = 0;

            this.tpBagilTablo.Controls.Add(this.dgvBagilTablo);
            this.tpBagilTablo.Location = new System.Drawing.Point(4, 26);
            this.tpBagilTablo.Name = "tpBagilTablo";
            this.tpBagilTablo.Padding = new System.Windows.Forms.Padding(8);
            this.tpBagilTablo.Size = new System.Drawing.Size(980, 526);
            this.tpBagilTablo.TabIndex = 2;
            this.tpBagilTablo.Text = "Bağıl T-Skoru Matrisi";
            this.tpBagilTablo.UseVisualStyleBackColor = true;

            this.dgvBagilTablo.AllowUserToAddRows = false;
            this.dgvBagilTablo.AllowUserToDeleteRows = false;
            this.dgvBagilTablo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBagilTablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBagilTablo.Location = new System.Drawing.Point(8, 8);
            this.dgvBagilTablo.Name = "dgvBagilTablo";
            this.dgvBagilTablo.ReadOnly = true;
            this.dgvBagilTablo.Size = new System.Drawing.Size(964, 510);
            this.dgvBagilTablo.TabIndex = 0;

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(988, 624);
            this.Controls.Add(this.tabYonetmelik);
            this.Controls.Add(this.pnlUstBilgi);
            this.Name = "YonetmelikAyarlariForm";
            this.Text = "Yönetmelik Ayarları";
            this.Load += new System.EventHandler(this.YonetmelikAyarlariForm_Load);
            this.pnlUstBilgi.ResumeLayout(false);
            this.tabYonetmelik.ResumeLayout(false);
            this.tpKurallar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKurallar)).EndInit();
            this.tpHarfSkalasi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSkala)).EndInit();
            this.tpBagilTablo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBagilTablo)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
