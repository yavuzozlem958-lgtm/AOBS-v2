using System;
using System.Security.Cryptography;
using System.Text;

namespace AOBS.Services
{

    public static class SifreYardimcisi
    {
        public static (string Hash, string Salt) HashOlustur(string sifre)
        {
            if (string.IsNullOrEmpty(sifre))
            {
                throw new ArgumentException("Şifre boş bırakılamaz.");
            }

            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            string salt = Convert.ToBase64String(saltBytes);
            string hash = HashHesapla(sifre, salt);
            return (hash, salt);
        }

        public static bool Dogrula(string girilenSifre, string kayitliHash, string kayitliSalt)
        {
            if (string.IsNullOrEmpty(girilenSifre) || string.IsNullOrEmpty(kayitliHash) || string.IsNullOrEmpty(kayitliSalt))
            {
                return false;
            }

            string hesaplanan = HashHesapla(girilenSifre, kayitliSalt);
            return string.Equals(hesaplanan, kayitliHash, StringComparison.Ordinal);
        }

        private static string HashHesapla(string sifre, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] veri = Encoding.UTF8.GetBytes(salt + ":" + sifre);
                byte[] ozet = sha256.ComputeHash(veri);
                return Convert.ToBase64String(ozet);
            }
        }
    }
}
