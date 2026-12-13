using System;

namespace AOBS.Models
{

    public abstract class Kisi
    {
        private string _tcKimlikNo;
        private string _ad;
        private string _soyad;
        private string _eposta;
        private string _telefon;

        public string TcKimlikNo
        {
            get => _tcKimlikNo;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (temiz.Length != 11 || !SadeceRakamMi(temiz))
                {
                    throw new ArgumentException("TC Kimlik Numarası 11 haneli rakamlardan oluşmalıdır.");
                }
                _tcKimlikNo = temiz;
            }
        }

        public string Ad
        {
            get => _ad;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(temiz))
                {
                    throw new ArgumentException("Ad alanı boş bırakılamaz.");
                }
                _ad = temiz;
            }
        }

        public string Soyad
        {
            get => _soyad;
            set
            {
                string temiz = (value ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(temiz))
                {
                    throw new ArgumentException("Soyad alanı boş bırakılamaz.");
                }
                _soyad = temiz;
            }
        }

        public string Eposta
        {
            get => _eposta;
            set => _eposta = (value ?? string.Empty).Trim();
        }

        public string Telefon
        {
            get => _telefon;
            set => _telefon = (value ?? string.Empty).Trim();
        }

        public string AdSoyad => $"{Ad} {Soyad}";

        public virtual string RolAdi => "Kişi";

        public abstract string BilgileriOzetle();

        private static bool SadeceRakamMi(string metin)
        {
            foreach (char c in metin)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
