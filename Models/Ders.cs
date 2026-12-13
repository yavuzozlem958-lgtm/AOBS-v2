using System;

namespace AOBS.Models
{

    public class Ders
    {
        private string _dersKodu;
        private string _dersAdi;
        private decimal _yerelKredi;
        private int _akts;
        private int _donemSeviyesi;
        private int _vizeOrani;
        private int _finalOrani;
        private string _degerlendirmeTuru = "Mutlak";

        public int DersId { get; set; }

        public string DersKodu
        {
            get => _dersKodu;
            set
            {
                string temiz = (value ?? string.Empty).Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(temiz))
                {
                    throw new ArgumentException("Ders kodu boş bırakılamaz.");
                }
                _dersKodu = temiz;
            }
        }

        public string DersAdi
        {
            get => _dersAdi;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(temiz))
                {
                    throw new ArgumentException("Ders adı boş bırakılamaz.");
                }
                _dersAdi = temiz;
            }
        }

        public decimal YerelKredi
        {
            get => _yerelKredi;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Yerel kredi negatif olamaz.");
                }
                _yerelKredi = value;
            }
        }

        public int AKTS
        {
            get => _akts;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("AKTS değeri 0'dan büyük olmalıdır.");
                }
                _akts = value;
            }
        }

        public int DonemSeviyesi
        {
            get => _donemSeviyesi;
            set
            {
                if (value < 1 || value > 8)
                {
                    throw new ArgumentException("Dönem seviyesi 1 ile 8 arasında olmalıdır.");
                }
                _donemSeviyesi = value;
            }
        }

        public bool ZorunluMu { get; set; } = true;

        public int VizeOrani
        {
            get => _vizeOrani;
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Vize oranı 0 ile 100 arasında olmalıdır.");
                }
                _vizeOrani = value;
            }
        }

        public int FinalOrani
        {
            get => _finalOrani;
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Final oranı 0 ile 100 arasında olmalıdır.");
                }
                _finalOrani = value;
            }
        }

        public string DegerlendirmeTuru
        {
            get => _degerlendirmeTuru;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (temiz != "Mutlak" && temiz != "Bagil")
                {
                    throw new ArgumentException("Değerlendirme türü 'Mutlak' veya 'Bagil' olmalıdır.");
                }
                _degerlendirmeTuru = temiz;
            }
        }

        public bool AktifMi { get; set; } = true;

        public void OranToplaminiDogrula()
        {
            if (VizeOrani + FinalOrani != 100)
            {
                throw new InvalidOperationException("Vize ve Final oranlarının toplamı tam olarak 100 olmalıdır.");
            }
        }

        public override string ToString() => $"{DersKodu} - {DersAdi} ({AKTS} AKTS)";
    }
}
