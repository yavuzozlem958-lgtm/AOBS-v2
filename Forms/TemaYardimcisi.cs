using System;
using System.Drawing;
using System.Windows.Forms;

namespace AOBS.Forms
{

    public static class TemaYardimcisi
    {
        public static readonly Color LacivertKoyu = Color.FromArgb(20, 45, 85);
        public static readonly Color LacivertVurgu = Color.FromArgb(29, 66, 122);
        public static readonly Color AcikGriZemin = Color.FromArgb(242, 244, 248);
        public static readonly Color KartKenarlik = Color.FromArgb(218, 224, 234);
        public static readonly Color KoyuMetin = Color.FromArgb(30, 41, 59);
        public static readonly Color BasariYesil = Color.FromArgb(22, 128, 61);
        public static readonly Color HataKirmizi = Color.FromArgb(185, 28, 28);

        public static void GridStiliUygula(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = KartKenarlik;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 30;

            grid.ColumnHeadersDefaultCellStyle.BackColor = LacivertKoyu;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = KoyuMetin;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(226, 235, 248);
            grid.DefaultCellStyle.SelectionForeColor = LacivertKoyu;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        public static void BilgiGoster(string mesaj, string baslik = "AÖBS Bilgi")
        {
            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void UyariGoster(string mesaj, string baslik = "AÖBS Uyarı")
        {
            MessageBox.Show(mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void HataGoster(Exception ex, string islemAdi = "İşlem")
        {
            MessageBox.Show(
                $"{islemAdi} sırasında bir hata oluştu:\n\n{ex.Message}",
                "AÖBS Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        public static bool OnayIste(string mesaj, string baslik = "Onay")
        {
            return MessageBox.Show(mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
