namespace AOBS.Forms
{
    partial class OgrenciPanelForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUstBar;
        private System.Windows.Forms.Label lblOgrenciBaslik;
        private System.Windows.Forms.Label lblProgramOzet;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Button btnCikisYap;
        private System.Windows.Forms.Panel pnlOzetSerit;
        private System.Windows.Forms.Label lblGno;
        private System.Windows.Forms.Label lblAkts;
        private System.Windows.Forms.Label lblYerelKredi;
        private System.Windows.Forms.Label lblMezuniyetDurumu;
        private System.Windows.Forms.TabControl tabOgrenci;
        private System.Windows.Forms.TabPage tpTranskript;
        private System.Windows.Forms.DataGridView dgvTranskript;
        private System.Windows.Forms.TabPage tpMezuniyet;
        private System.Windows.Forms.SplitContainer spltMezuniyet;
        private System.Windows.Forms.DataGridView dgvDonemOzetleri;
        private System.Windows.Forms.ListBox lstMezuniyetMaddeleri;
        private System.Windows.Forms.TabPage tpSifre;
        private System.Windows.Forms.Panel pnlSifreKart;
        private System.Windows.Forms.Label lblProfilBilgi;
        private System.Windows.Forms.Label lblEskiSifre;
        private System.Windows.Forms.TextBox txtEskiSifre;
        private System.Windows.Forms.Label lblYeniSifre;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Label lblYeniSifreTekrar;
        private System.Windows.Forms.TextBox txtYeniSifreTekrar;
        private System.Windows.Forms.Button btnSifreDegistir;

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
            this.pnlUstBar = new System.Windows.Forms.Panel();
            this.btnCikisYap = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.lblProgramOzet = new System.Windows.Forms.Label();
            this.lblOgrenciBaslik = new System.Windows.Forms.Label();
            this.pnlOzetSerit = new System.Windows.Forms.Panel();
            this.lblMezuniyetDurumu = new System.Windows.Forms.Label();
            this.lblYerelKredi = new System.Windows.Forms.Label();
            this.lblAkts = new System.Windows.Forms.Label();
            this.lblGno = new System.Windows.Forms.Label();
            this.tabOgrenci = new System.Windows.Forms.TabControl();
            this.tpTranskript = new System.Windows.Forms.TabPage();
            this.dgvTranskript = new System.Windows.Forms.DataGridView();
            this.tpMezuniyet = new System.Windows.Forms.TabPage();
            this.spltMezuniyet = new System.Windows.Forms.SplitContainer();
            this.dgvDonemOzetleri = new System.Windows.Forms.DataGridView();
            this.lstMezuniyetMaddeleri = new System.Windows.Forms.ListBox();
            this.tpSifre = new System.Windows.Forms.TabPage();
            this.pnlSifreKart = new System.Windows.Forms.Panel();
            this.btnSifreDegistir = new System.Windows.Forms.Button();
            this.txtYeniSifreTekrar = new System.Windows.Forms.TextBox();
            this.lblYeniSifreTekrar = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.lblYeniSifre = new System.Windows.Forms.Label();
            this.txtEskiSifre = new System.Windows.Forms.TextBox();
            this.lblEskiSifre = new System.Windows.Forms.Label();
            this.lblProfilBilgi = new System.Windows.Forms.Label();
            this.pnlUstBar.SuspendLayout();
            this.pnlOzetSerit.SuspendLayout();
            this.tabOgrenci.SuspendLayout();
            this.tpTranskript.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTranskript)).BeginInit();
            this.tpMezuniyet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spltMezuniyet)).BeginInit();
            this.spltMezuniyet.Panel1.SuspendLayout();
            this.spltMezuniyet.Panel2.SuspendLayout();
            this.spltMezuniyet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonemOzetleri)).BeginInit();
            this.tpSifre.SuspendLayout();
            this.pnlSifreKart.SuspendLayout();
            this.SuspendLayout();

            this.pnlUstBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.pnlUstBar.Controls.Add(this.btnCikisYap);
            this.pnlUstBar.Controls.Add(this.btnDisaAktar);
            this.pnlUstBar.Controls.Add(this.lblProgramOzet);
            this.pnlUstBar.Controls.Add(this.lblOgrenciBaslik);
            this.pnlUstBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstBar.Location = new System.Drawing.Point(0, 0);
            this.pnlUstBar.Name = "pnlUstBar";
            this.pnlUstBar.Size = new System.Drawing.Size(1160, 74);
            this.pnlUstBar.TabIndex = 0;

            this.lblOgrenciBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblOgrenciBaslik.ForeColor = System.Drawing.Color.White;
            this.lblOgrenciBaslik.Location = new System.Drawing.Point(20, 12);
            this.lblOgrenciBaslik.Name = "lblOgrenciBaslik";
            this.lblOgrenciBaslik.Size = new System.Drawing.Size(700, 28);
            this.lblOgrenciBaslik.TabIndex = 0;
            this.lblOgrenciBaslik.Text = "AÖBS Öğrenci Bilgi Paneli";

            this.lblProgramOzet.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblProgramOzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblProgramOzet.Location = new System.Drawing.Point(22, 42);
            this.lblProgramOzet.Name = "lblProgramOzet";
            this.lblProgramOzet.Size = new System.Drawing.Size(700, 22);
            this.lblProgramOzet.TabIndex = 1;
            this.lblProgramOzet.Text = "Öğrenci bilgileri yükleniyor...";

            this.btnDisaAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnDisaAktar.FlatAppearance.BorderSize = 0;
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(842, 19);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(170, 36);
            this.btnDisaAktar.TabIndex = 2;
            this.btnDisaAktar.Text = "Transkripti TXT İndir";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);

            this.btnCikisYap.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCikisYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnCikisYap.FlatAppearance.BorderSize = 0;
            this.btnCikisYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisYap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCikisYap.ForeColor = System.Drawing.Color.White;
            this.btnCikisYap.Location = new System.Drawing.Point(1024, 19);
            this.btnCikisYap.Name = "btnCikisYap";
            this.btnCikisYap.Size = new System.Drawing.Size(116, 36);
            this.btnCikisYap.TabIndex = 3;
            this.btnCikisYap.Text = "Çıkış Yap";
            this.btnCikisYap.UseVisualStyleBackColor = false;
            this.btnCikisYap.Click += new System.EventHandler(this.btnCikisYap_Click);

            this.pnlOzetSerit.BackColor = System.Drawing.Color.White;
            this.pnlOzetSerit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOzetSerit.Controls.Add(this.lblMezuniyetDurumu);
            this.pnlOzetSerit.Controls.Add(this.lblYerelKredi);
            this.pnlOzetSerit.Controls.Add(this.lblAkts);
            this.pnlOzetSerit.Controls.Add(this.lblGno);
            this.pnlOzetSerit.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOzetSerit.Location = new System.Drawing.Point(0, 74);
            this.pnlOzetSerit.Name = "pnlOzetSerit";
            this.pnlOzetSerit.Size = new System.Drawing.Size(1160, 52);
            this.pnlOzetSerit.TabIndex = 1;

            this.lblGno.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblGno.Location = new System.Drawing.Point(20, 14);
            this.lblGno.Name = "lblGno";
            this.lblGno.Size = new System.Drawing.Size(180, 24);
            this.lblGno.TabIndex = 0;
            this.lblGno.Text = "GNO: 0.00";

            this.lblAkts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAkts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblAkts.Location = new System.Drawing.Point(215, 14);
            this.lblAkts.Name = "lblAkts";
            this.lblAkts.Size = new System.Drawing.Size(240, 24);
            this.lblAkts.TabIndex = 1;
            this.lblAkts.Text = "Başarılı AKTS: 0 / 240";

            this.lblYerelKredi.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblYerelKredi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblYerelKredi.Location = new System.Drawing.Point(475, 14);
            this.lblYerelKredi.Name = "lblYerelKredi";
            this.lblYerelKredi.Size = new System.Drawing.Size(220, 24);
            this.lblYerelKredi.TabIndex = 2;
            this.lblYerelKredi.Text = "Yerel Kredi: 0";

            this.lblMezuniyetDurumu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMezuniyetDurumu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMezuniyetDurumu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblMezuniyetDurumu.Location = new System.Drawing.Point(770, 14);
            this.lblMezuniyetDurumu.Name = "lblMezuniyetDurumu";
            this.lblMezuniyetDurumu.Size = new System.Drawing.Size(370, 24);
            this.lblMezuniyetDurumu.TabIndex = 3;
            this.lblMezuniyetDurumu.Text = "Mezuniyet: Kontrol Ediliyor";
            this.lblMezuniyetDurumu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.tabOgrenci.Controls.Add(this.tpTranskript);
            this.tabOgrenci.Controls.Add(this.tpMezuniyet);
            this.tabOgrenci.Controls.Add(this.tpSifre);
            this.tabOgrenci.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabOgrenci.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabOgrenci.Location = new System.Drawing.Point(0, 126);
            this.tabOgrenci.Name = "tabOgrenci";
            this.tabOgrenci.SelectedIndex = 0;
            this.tabOgrenci.Size = new System.Drawing.Size(1160, 554);
            this.tabOgrenci.TabIndex = 2;

            this.tpTranskript.Controls.Add(this.dgvTranskript);
            this.tpTranskript.Location = new System.Drawing.Point(4, 26);
            this.tpTranskript.Name = "tpTranskript";
            this.tpTranskript.Padding = new System.Windows.Forms.Padding(12);
            this.tpTranskript.Size = new System.Drawing.Size(1152, 524);
            this.tpTranskript.TabIndex = 0;
            this.tpTranskript.Text = "Derslerim ve Notlarım";
            this.tpTranskript.UseVisualStyleBackColor = true;

            this.dgvTranskript.AllowUserToAddRows = false;
            this.dgvTranskript.AllowUserToDeleteRows = false;
            this.dgvTranskript.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTranskript.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTranskript.Location = new System.Drawing.Point(12, 12);
            this.dgvTranskript.Name = "dgvTranskript";
            this.dgvTranskript.ReadOnly = true;
            this.dgvTranskript.Size = new System.Drawing.Size(1128, 500);
            this.dgvTranskript.TabIndex = 0;

            this.tpMezuniyet.Controls.Add(this.spltMezuniyet);
            this.tpMezuniyet.Location = new System.Drawing.Point(4, 26);
            this.tpMezuniyet.Name = "tpMezuniyet";
            this.tpMezuniyet.Padding = new System.Windows.Forms.Padding(12);
            this.tpMezuniyet.Size = new System.Drawing.Size(1152, 524);
            this.tpMezuniyet.TabIndex = 1;
            this.tpMezuniyet.Text = "Dönem Ortalamaları ve Mezuniyet";
            this.tpMezuniyet.UseVisualStyleBackColor = true;

            this.spltMezuniyet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spltMezuniyet.Location = new System.Drawing.Point(12, 12);
            this.spltMezuniyet.Name = "spltMezuniyet";
            this.spltMezuniyet.SplitterDistance = 520;
            this.spltMezuniyet.TabIndex = 0;

            this.spltMezuniyet.Panel1.Controls.Add(this.dgvDonemOzetleri);

            this.dgvDonemOzetleri.AllowUserToAddRows = false;
            this.dgvDonemOzetleri.AllowUserToDeleteRows = false;
            this.dgvDonemOzetleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonemOzetleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonemOzetleri.Location = new System.Drawing.Point(0, 0);
            this.dgvDonemOzetleri.Name = "dgvDonemOzetleri";
            this.dgvDonemOzetleri.ReadOnly = true;
            this.dgvDonemOzetleri.Size = new System.Drawing.Size(520, 500);
            this.dgvDonemOzetleri.TabIndex = 0;

            this.spltMezuniyet.Panel2.Controls.Add(this.lstMezuniyetMaddeleri);

            this.lstMezuniyetMaddeleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstMezuniyetMaddeleri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstMezuniyetMaddeleri.FormattingEnabled = true;
            this.lstMezuniyetMaddeleri.ItemHeight = 22;
            this.lstMezuniyetMaddeleri.Location = new System.Drawing.Point(0, 0);
            this.lstMezuniyetMaddeleri.Name = "lstMezuniyetMaddeleri";
            this.lstMezuniyetMaddeleri.Size = new System.Drawing.Size(604, 500);
            this.lstMezuniyetMaddeleri.TabIndex = 0;

            this.tpSifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.tpSifre.Controls.Add(this.pnlSifreKart);
            this.tpSifre.Location = new System.Drawing.Point(4, 26);
            this.tpSifre.Name = "tpSifre";
            this.tpSifre.Padding = new System.Windows.Forms.Padding(16);
            this.tpSifre.Size = new System.Drawing.Size(1152, 524);
            this.tpSifre.TabIndex = 2;
            this.tpSifre.Text = "Hesabım ve Şifre Değiştir";

            this.pnlSifreKart.BackColor = System.Drawing.Color.White;
            this.pnlSifreKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSifreKart.Controls.Add(this.btnSifreDegistir);
            this.pnlSifreKart.Controls.Add(this.txtYeniSifreTekrar);
            this.pnlSifreKart.Controls.Add(this.lblYeniSifreTekrar);
            this.pnlSifreKart.Controls.Add(this.txtYeniSifre);
            this.pnlSifreKart.Controls.Add(this.lblYeniSifre);
            this.pnlSifreKart.Controls.Add(this.txtEskiSifre);
            this.pnlSifreKart.Controls.Add(this.lblEskiSifre);
            this.pnlSifreKart.Controls.Add(this.lblProfilBilgi);
            this.pnlSifreKart.Location = new System.Drawing.Point(24, 24);
            this.pnlSifreKart.Name = "pnlSifreKart";
            this.pnlSifreKart.Size = new System.Drawing.Size(500, 320);
            this.pnlSifreKart.TabIndex = 0;

            this.lblProfilBilgi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProfilBilgi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblProfilBilgi.Location = new System.Drawing.Point(24, 20);
            this.lblProfilBilgi.Name = "lblProfilBilgi";
            this.lblProfilBilgi.Size = new System.Drawing.Size(448, 44);
            this.lblProfilBilgi.TabIndex = 0;
            this.lblProfilBilgi.Text = "Hesap Bilgileri";

            this.lblEskiSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEskiSifre.Location = new System.Drawing.Point(24, 78);
            this.lblEskiSifre.Name = "lblEskiSifre";
            this.lblEskiSifre.Size = new System.Drawing.Size(220, 18);
            this.lblEskiSifre.TabIndex = 1;
            this.lblEskiSifre.Text = "Mevcut Şifre";

            this.txtEskiSifre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEskiSifre.Location = new System.Drawing.Point(24, 98);
            this.txtEskiSifre.Name = "txtEskiSifre";
            this.txtEskiSifre.Size = new System.Drawing.Size(440, 25);
            this.txtEskiSifre.TabIndex = 2;
            this.txtEskiSifre.UseSystemPasswordChar = true;

            this.lblYeniSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYeniSifre.Location = new System.Drawing.Point(24, 134);
            this.lblYeniSifre.Name = "lblYeniSifre";
            this.lblYeniSifre.Size = new System.Drawing.Size(220, 18);
            this.lblYeniSifre.TabIndex = 3;
            this.lblYeniSifre.Text = "Yeni Şifre (en az 4 karakter)";

            this.txtYeniSifre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtYeniSifre.Location = new System.Drawing.Point(24, 154);
            this.txtYeniSifre.Name = "txtYeniSifre";
            this.txtYeniSifre.Size = new System.Drawing.Size(440, 25);
            this.txtYeniSifre.TabIndex = 4;
            this.txtYeniSifre.UseSystemPasswordChar = true;

            this.lblYeniSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYeniSifreTekrar.Location = new System.Drawing.Point(24, 190);
            this.lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
            this.lblYeniSifreTekrar.Size = new System.Drawing.Size(220, 18);
            this.lblYeniSifreTekrar.TabIndex = 5;
            this.lblYeniSifreTekrar.Text = "Yeni Şifre (Tekrar)";

            this.txtYeniSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtYeniSifreTekrar.Location = new System.Drawing.Point(24, 210);
            this.txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            this.txtYeniSifreTekrar.Size = new System.Drawing.Size(440, 25);
            this.txtYeniSifreTekrar.TabIndex = 6;
            this.txtYeniSifreTekrar.UseSystemPasswordChar = true;

            this.btnSifreDegistir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnSifreDegistir.FlatAppearance.BorderSize = 0;
            this.btnSifreDegistir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifreDegistir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifreDegistir.ForeColor = System.Drawing.Color.White;
            this.btnSifreDegistir.Location = new System.Drawing.Point(24, 254);
            this.btnSifreDegistir.Name = "btnSifreDegistir";
            this.btnSifreDegistir.Size = new System.Drawing.Size(210, 38);
            this.btnSifreDegistir.TabIndex = 7;
            this.btnSifreDegistir.Text = "Şifremi Güncelle";
            this.btnSifreDegistir.UseVisualStyleBackColor = false;
            this.btnSifreDegistir.Click += new System.EventHandler(this.btnSifreDegistir_Click);

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1160, 680);
            this.Controls.Add(this.tabOgrenci);
            this.Controls.Add(this.pnlOzetSerit);
            this.Controls.Add(this.pnlUstBar);
            this.MinimumSize = new System.Drawing.Size(960, 600);
            this.Name = "OgrenciPanelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AÖBS - Öğrenci Portalı";
            this.Load += new System.EventHandler(this.OgrenciPanelForm_Load);
            this.pnlUstBar.ResumeLayout(false);
            this.pnlOzetSerit.ResumeLayout(false);
            this.tabOgrenci.ResumeLayout(false);
            this.tpTranskript.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTranskript)).EndInit();
            this.tpMezuniyet.ResumeLayout(false);
            this.spltMezuniyet.Panel1.ResumeLayout(false);
            this.spltMezuniyet.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spltMezuniyet)).EndInit();
            this.spltMezuniyet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonemOzetleri)).EndInit();
            this.tpSifre.ResumeLayout(false);
            this.pnlSifreKart.ResumeLayout(false);
            this.pnlSifreKart.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
