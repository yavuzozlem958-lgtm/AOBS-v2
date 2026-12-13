using System;

namespace AOBS.Models
{

    public class Ogrenci : Kisi
    {
        private string _ogrenciNo;
        private string _bolum;
        private string _programTuru;

        public int OgrenciId { get; set; }

        public string OgrenciNo
        {
            get => _ogrenciNo;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(temiz))
                {
                    throw new ArgumentException("Öğrenci numarası boş bırakılamaz.");
                }
                _ogrenciNo = temiz;
            }
        }

        public string Bolum
        {
            get => _bolum;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(temiz))
                {
                    throw new ArgumentException("Bölüm alanı boş bırakılamaz.");
                }
                _bolum = temiz;
            }
        }

        public string ProgramTuru
        {
            get => _programTuru;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (temiz != "Önlisans" && temiz != "Lisans")
                {
                    throw new ArgumentException("Program türü yalnızca 'Önlisans' veya 'Lisans' olabilir.");
                }
                _programTuru = temiz;
            }
        }

        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;

        public override string RolAdi => "Öğrenci";

        public override string BilgileriOzetle()
        {
            return $"[{OgrenciNo}] {AdSoyad} - {Bolum} ({ProgramTuru})";
        }

        public override string ToString() => $"{OgrenciNo} - {AdSoyad}";
    }
}
