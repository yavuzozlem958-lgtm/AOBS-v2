namespace AOBS.Forms
{
    partial class TranskriptVeMezuniyetForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlUstSecim;
        private System.Windows.Forms.Label lblOgrenci;
        private System.Windows.Forms.ComboBox cmbOgrenci;
        private System.Windows.Forms.Button btnRaporGetir;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Label lblOgrenciOzet;
        private System.Windows.Forms.Panel pnlOzetKartlar;
        private System.Windows.Forms.Label lblGnoDeger;
        private System.Windows.Forms.Label lblAktsDeger;
        private System.Windows.Forms.Label lblKrediDeger;
        private System.Windows.Forms.Label lblMezuniyetSonuc;
        private System.Windows.Forms.SplitContainer spltAlt;
        private System.Windows.Forms.DataGridView dgvTranskript;
        private System.Windows.Forms.SplitContainer spltSag;
        private System.Windows.Forms.DataGridView dgvDonemOzetleri;
        private System.Windows.Forms.ListBox lstMezuniyetMaddeleri;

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
            this.lblOgrenciOzet = new System.Windows.Forms.Label();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.btnRaporGetir = new System.Windows.Forms.Button();
            this.cmbOgrenci = new System.Windows.Forms.ComboBox();
            this.lblOgrenci = new System.Windows.Forms.Label();
            this.pnlOzetKartlar = new System.Windows.Forms.Panel();
            this.lblMezuniyetSonuc = new System.Windows.Forms.Label();
            this.lblKrediDeger = new System.Windows.Forms.Label();
            this.lblAktsDeger = new System.Windows.Forms.Label();
            this.lblGnoDeger = new System.Windows.Forms.Label();
            this.spltAlt = new System.Windows.Forms.SplitContainer();
            this.dgvTranskript = new System.Windows.Forms.DataGridView();
            this.spltSag = new System.Windows.Forms.SplitContainer();
            this.dgvDonemOzetleri = new System.Windows.Forms.DataGridView();
            this.lstMezuniyetMaddeleri = new System.Windows.Forms.ListBox();
            this.pnlUstSecim.SuspendLayout();
            this.pnlOzetKartlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.spltAlt)).BeginInit();
            this.spltAlt.Panel1.SuspendLayout();
            this.spltAlt.Panel2.SuspendLayout();
            this.spltAlt.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTranskript)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spltSag)).BeginInit();
            this.spltSag.Panel1.SuspendLayout();
            this.spltSag.Panel2.SuspendLayout();
            this.spltSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonemOzetleri)).BeginInit();
            this.SuspendLayout();

            this.pnlUstSecim.BackColor = System.Drawing.Color.White;
            this.pnlUstSecim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlUstSecim.Controls.Add(this.lblOgrenciOzet);
            this.pnlUstSecim.Controls.Add(this.btnDisaAktar);
            this.pnlUstSecim.Controls.Add(this.btnRaporGetir);
            this.pnlUstSecim.Controls.Add(this.cmbOgrenci);
            this.pnlUstSecim.Controls.Add(this.lblOgrenci);
            this.pnlUstSecim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUstSecim.Location = new System.Drawing.Point(0, 0);
            this.pnlUstSecim.Name = "pnlUstSecim";
            this.pnlUstSecim.Size = new System.Drawing.Size(988, 86);
            this.pnlUstSecim.TabIndex = 0;

            this.lblOgrenci.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOgrenci.Location = new System.Drawing.Point(16, 12);
            this.lblOgrenci.Name = "lblOgrenci";
            this.lblOgrenci.Size = new System.Drawing.Size(160, 18);
            this.lblOgrenci.TabIndex = 0;
            this.lblOgrenci.Text = "Öğrenci Seçimi";

            this.cmbOgrenci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOgrenci.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbOgrenci.Location = new System.Drawing.Point(16, 34);
            this.cmbOgrenci.Name = "cmbOgrenci";
            this.cmbOgrenci.Size = new System.Drawing.Size(340, 24);
            this.cmbOgrenci.TabIndex = 1;

            this.btnRaporGetir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.btnRaporGetir.FlatAppearance.BorderSize = 0;
            this.btnRaporGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRaporGetir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRaporGetir.ForeColor = System.Drawing.Color.White;
            this.btnRaporGetir.Location = new System.Drawing.Point(372, 26);
            this.btnRaporGetir.Name = "btnRaporGetir";
            this.btnRaporGetir.Size = new System.Drawing.Size(190, 38);
            this.btnRaporGetir.TabIndex = 2;
            this.btnRaporGetir.Text = "Transkript ve Mezuniyet Hesapla";
            this.btnRaporGetir.UseVisualStyleBackColor = false;
            this.btnRaporGetir.Click += new System.EventHandler(this.btnRaporGetir_Click);

            this.btnDisaAktar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(122)))));
            this.btnDisaAktar.FlatAppearance.BorderSize = 0;
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(574, 26);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(170, 38);
            this.btnDisaAktar.TabIndex = 3;
            this.btnDisaAktar.Text = "Transkripti TXT Kaydet";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);

            this.lblOgrenciOzet.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOgrenciOzet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblOgrenciOzet.Location = new System.Drawing.Point(16, 62);
            this.lblOgrenciOzet.Name = "lblOgrenciOzet";
            this.lblOgrenciOzet.Size = new System.Drawing.Size(950, 20);
            this.lblOgrenciOzet.TabIndex = 4;
            this.lblOgrenciOzet.Text = "Öğrenci özeti burada görüntülenecektir.";

            this.pnlOzetKartlar.BackColor = System.Drawing.Color.White;
            this.pnlOzetKartlar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOzetKartlar.Controls.Add(this.lblMezuniyetSonuc);
            this.pnlOzetKartlar.Controls.Add(this.lblKrediDeger);
            this.pnlOzetKartlar.Controls.Add(this.lblAktsDeger);
            this.pnlOzetKartlar.Controls.Add(this.lblGnoDeger);
            this.pnlOzetKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOzetKartlar.Location = new System.Drawing.Point(0, 86);
            this.pnlOzetKartlar.Name = "pnlOzetKartlar";
            this.pnlOzetKartlar.Size = new System.Drawing.Size(988, 52);
            this.pnlOzetKartlar.TabIndex = 1;

            this.lblGnoDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGnoDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblGnoDeger.Location = new System.Drawing.Point(16, 14);
            this.lblGnoDeger.Name = "lblGnoDeger";
            this.lblGnoDeger.Size = new System.Drawing.Size(170, 24);
            this.lblGnoDeger.TabIndex = 0;
            this.lblGnoDeger.Text = "GNO: 0.00";

            this.lblAktsDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAktsDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblAktsDeger.Location = new System.Drawing.Point(200, 14);
            this.lblAktsDeger.Name = "lblAktsDeger";
            this.lblAktsDeger.Size = new System.Drawing.Size(210, 24);
            this.lblAktsDeger.TabIndex = 1;
            this.lblAktsDeger.Text = "Başarılı AKTS: 0 / 240";

            this.lblKrediDeger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKrediDeger.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(45)))), ((int)(((byte)(85)))));
            this.lblKrediDeger.Location = new System.Drawing.Point(425, 14);
            this.lblKrediDeger.Name = "lblKrediDeger";
            this.lblKrediDeger.Size = new System.Drawing.Size(200, 24);
            this.lblKrediDeger.TabIndex = 2;
            this.lblKrediDeger.Text = "Yerel Kredi: 0";

            this.lblMezuniyetSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMezuniyetSonuc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMezuniyetSonuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.lblMezuniyetSonuc.Location = new System.Drawing.Point(640, 14);
            this.lblMezuniyetSonuc.Name = "lblMezuniyetSonuc";
            this.lblMezuniyetSonuc.Size = new System.Drawing.Size(330, 24);
            this.lblMezuniyetSonuc.TabIndex = 3;
            this.lblMezuniyetSonuc.Text = "Mezuniyet Durumu: Bekleniyor";
            this.lblMezuniyetSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.spltAlt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spltAlt.Location = new System.Drawing.Point(0, 138);
            this.spltAlt.Name = "spltAlt";
            this.spltAlt.SplitterDistance = 610;
            this.spltAlt.TabIndex = 2;

            this.spltAlt.Panel1.BackColor = System.Drawing.Color.White;
            this.spltAlt.Panel1.Controls.Add(this.dgvTranskript);
            this.spltAlt.Panel1.Padding = new System.Windows.Forms.Padding(10);

            this.dgvTranskript.AllowUserToAddRows = false;
            this.dgvTranskript.AllowUserToDeleteRows = false;
            this.dgvTranskript.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTranskript.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTranskript.Location = new System.Drawing.Point(10, 10);
            this.dgvTranskript.Name = "dgvTranskript";
            this.dgvTranskript.ReadOnly = true;
            this.dgvTranskript.Size = new System.Drawing.Size(590, 466);
            this.dgvTranskript.TabIndex = 0;

            this.spltAlt.Panel2.BackColor = System.Drawing.Color.White;
            this.spltAlt.Panel2.Controls.Add(this.spltSag);
            this.spltAlt.Panel2.Padding = new System.Windows.Forms.Padding(10);

            this.spltSag.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spltSag.Location = new System.Drawing.Point(10, 10);
            this.spltSag.Name = "spltSag";
            this.spltSag.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.spltSag.SplitterDistance = 230;
            this.spltSag.TabIndex = 0;

            this.spltSag.Panel1.Controls.Add(this.dgvDonemOzetleri);

            this.dgvDonemOzetleri.AllowUserToAddRows = false;
            this.dgvDonemOzetleri.AllowUserToDeleteRows = false;
            this.dgvDonemOzetleri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDonemOzetleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonemOzetleri.Location = new System.Drawing.Point(0, 0);
            this.dgvDonemOzetleri.Name = "dgvDonemOzetleri";
            this.dgvDonemOzetleri.ReadOnly = true;
            this.dgvDonemOzetleri.Size = new System.Drawing.Size(354, 230);
            this.dgvDonemOzetleri.TabIndex = 0;

            this.spltSag.Panel2.Controls.Add(this.lstMezuniyetMaddeleri);

            this.lstMezuniyetMaddeleri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstMezuniyetMaddeleri.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstMezuniyetMaddeleri.FormattingEnabled = true;
            this.lstMezuniyetMaddeleri.ItemHeight = 21;
            this.lstMezuniyetMaddeleri.Location = new System.Drawing.Point(0, 0);
            this.lstMezuniyetMaddeleri.Name = "lstMezuniyetMaddeleri";
            this.lstMezuniyetMaddeleri.Size = new System.Drawing.Size(354, 232);
            this.lstMezuniyetMaddeleri.TabIndex = 0;

            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(988, 624);
            this.Controls.Add(this.spltAlt);
            this.Controls.Add(this.pnlOzetKartlar);
            this.Controls.Add(this.pnlUstSecim);
            this.Name = "TranskriptVeMezuniyetForm";
            this.Text = "Transkript ve Mezuniyet Denetimi";
            this.Load += new System.EventHandler(this.TranskriptVeMezuniyetForm_Load);
            this.pnlUstSecim.ResumeLayout(false);
            this.pnlOzetKartlar.ResumeLayout(false);
            this.spltAlt.Panel1.ResumeLayout(false);
            this.spltAlt.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spltAlt)).EndInit();
            this.spltAlt.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTranskript)).EndInit();
            this.spltSag.Panel1.ResumeLayout(false);
            this.spltSag.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.spltSag)).EndInit();
            this.spltSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonemOzetleri)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
