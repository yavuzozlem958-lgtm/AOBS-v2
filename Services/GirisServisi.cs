using System;
using AOBS.Models;
using AOBS.Veritabani;

namespace AOBS.Services
{

    public class GirisServisi
    {
        private readonly KullaniciVeriErisim _kullaniciVeri = new KullaniciVeriErisim();
        private readonly OgrenciVeriErisim _ogrenciVeri = new OgrenciVeriErisim();

        public void IlkYoneticiyiOlustur()
        {
            if (_kullaniciVeri.KullaniciAdiIleGetir("admin") != null)
            {
                return;
            }

            var (hash, salt) = SifreYardimcisi.HashOlustur("1234");
            _kullaniciVeri.Ekle(new Kullanici
            {
                KullaniciAdi = "admin",
                SifreHash = hash,
                SifreSalt = salt,
                Rol = "Yonetici",
                OgrenciId = null,
                AktifMi = true
            });
        }

        public Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            string temizKullanici = (kullaniciAdi ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(temizKullanici) || string.IsNullOrEmpty(sifre))
            {
                throw new ArgumentException("Kullanıcı adı ve şifre boş bırakılamaz.");
            }

            Kullanici kullanici = _kullaniciVeri.KullaniciAdiIleGetir(temizKullanici);
            if (kullanici == null || !SifreYardimcisi.Dogrula(sifre, kullanici.SifreHash, kullanici.SifreSalt))
            {
                throw new UnauthorizedAccessException("Kullanıcı adı veya şifre hatalı.");
            }

            if (!kullanici.AktifMi)
            {
                throw new UnauthorizedAccessException("Bu kullanıcı hesabı pasif durumdadır.");
            }

            Ogrenci ogrenci = null;
            if (kullanici.Rol == "Ogrenci" && kullanici.OgrenciId.HasValue)
            {
                ogrenci = _ogrenciVeri.GetirIdIle(kullanici.OgrenciId.Value);
                if (ogrenci == null || !ogrenci.AktifMi)
                {
                    throw new UnauthorizedAccessException("Bağlı öğrenci hesabı aktif değil.");
                }
            }

            AktifOturum.Baslat(kullanici, ogrenci);
            return kullanici;
        }

        public void OgrenciHesabiOlustur(int ogrenciId, string ogrenciNo, string sifre, bool aktifMi)
        {
            string temizSifre = (sifre ?? string.Empty).Trim();
            if (temizSifre.Length < 4)
            {
                throw new ArgumentException("Öğrenci şifresi en az 4 karakter olmalıdır.");
            }

            var (hash, salt) = SifreYardimcisi.HashOlustur(temizSifre);
            _kullaniciVeri.Ekle(new Kullanici
            {
                KullaniciAdi = ogrenciNo.Trim(),
                SifreHash = hash,
                SifreSalt = salt,
                Rol = "Ogrenci",
                OgrenciId = ogrenciId,
                AktifMi = aktifMi
            });
        }

        public void OgrenciSifresiGuncelle(int ogrenciId, string ogrenciNo, string yeniSifre, bool aktifMi)
        {
            string temizSifre = (yeniSifre ?? string.Empty).Trim();
            if (temizSifre.Length < 4)
            {
                throw new ArgumentException("Yeni şifre en az 4 karakter olmalıdır.");
            }

            Kullanici mevcut = _kullaniciVeri.OgrenciIdIleGetir(ogrenciId);
            if (mevcut == null)
            {
                OgrenciHesabiOlustur(ogrenciId, ogrenciNo, temizSifre, aktifMi);
                return;
            }

            var (hash, salt) = SifreYardimcisi.HashOlustur(temizSifre);
            _kullaniciVeri.SifreGuncelle(mevcut.KullaniciId, hash, salt);
            _kullaniciVeri.OgrenciHesabiniSenkronizeEt(ogrenciId, ogrenciNo, aktifMi);
        }

        public void KendiSifresiniDegistir(int kullaniciId, string eskiSifre, string yeniSifre)
        {
            Kullanici kullanici = _kullaniciVeri.IdIleGetir(kullaniciId)
                ?? throw new InvalidOperationException("Kullanıcı hesabı bulunamadı.");

            if (!SifreYardimcisi.Dogrula(eskiSifre, kullanici.SifreHash, kullanici.SifreSalt))
            {
                throw new UnauthorizedAccessException("Mevcut şifrenizi yanlış girdiniz.");
            }

            string temizYeni = (yeniSifre ?? string.Empty).Trim();
            if (temizYeni.Length < 4)
            {
                throw new ArgumentException("Yeni şifre en az 4 karakter olmalıdır.");
            }

            var (hash, salt) = SifreYardimcisi.HashOlustur(temizYeni);
            _kullaniciVeri.SifreGuncelle(kullaniciId, hash, salt);
        }
    }
}
