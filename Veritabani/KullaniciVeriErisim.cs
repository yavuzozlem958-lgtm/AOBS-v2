using System;
using System.Data.SqlClient;
using AOBS.Models;

namespace AOBS.Veritabani
{

    public class KullaniciVeriErisim
    {
        public Kullanici KullaniciAdiIleGetir(string kullaniciAdi)
        {
            string sql = @"
                SELECT KullaniciId, KullaniciAdi, SifreHash, SifreSalt, Rol, OgrenciId, AktifMi, OlusturmaTarihi
                FROM dbo.Kullanicilar
                WHERE KullaniciAdi = @KullaniciAdi;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@KullaniciAdi", (kullaniciAdi ?? string.Empty).Trim());
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    return okuyucu.Read() ? SatirdanOku(okuyucu) : null;
                }
            }
        }

        public Kullanici OgrenciIdIleGetir(int ogrenciId)
        {
            string sql = @"
                SELECT KullaniciId, KullaniciAdi, SifreHash, SifreSalt, Rol, OgrenciId, AktifMi, OlusturmaTarihi
                FROM dbo.Kullanicilar
                WHERE OgrenciId = @OgrenciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    return okuyucu.Read() ? SatirdanOku(okuyucu) : null;
                }
            }
        }

        public Kullanici IdIleGetir(int kullaniciId)
        {
            string sql = @"
                SELECT KullaniciId, KullaniciAdi, SifreHash, SifreSalt, Rol, OgrenciId, AktifMi, OlusturmaTarihi
                FROM dbo.Kullanicilar
                WHERE KullaniciId = @KullaniciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@KullaniciId", kullaniciId);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    return okuyucu.Read() ? SatirdanOku(okuyucu) : null;
                }
            }
        }

        public int Ekle(Kullanici kullanici)
        {
            string sql = @"
                INSERT INTO dbo.Kullanicilar (KullaniciAdi, SifreHash, SifreSalt, Rol, OgrenciId, AktifMi)
                VALUES (@KullaniciAdi, @SifreHash, @SifreSalt, @Rol, @OgrenciId, @AktifMi);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@KullaniciAdi", kullanici.KullaniciAdi);
                VeritabaniBaglantisi.ParametreEkle(komut, "@SifreHash", kullanici.SifreHash);
                VeritabaniBaglantisi.ParametreEkle(komut, "@SifreSalt", kullanici.SifreSalt);
                VeritabaniBaglantisi.ParametreEkle(komut, "@Rol", kullanici.Rol);
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", kullanici.OgrenciId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@AktifMi", kullanici.AktifMi);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public void SifreGuncelle(int kullaniciId, string yeniHash, string yeniSalt)
        {
            string sql = @"
                UPDATE dbo.Kullanicilar
                SET SifreHash = @SifreHash,
                    SifreSalt = @SifreSalt
                WHERE KullaniciId = @KullaniciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@KullaniciId", kullaniciId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@SifreHash", yeniHash);
                VeritabaniBaglantisi.ParametreEkle(komut, "@SifreSalt", yeniSalt);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        public void OgrenciHesabiniSenkronizeEt(int ogrenciId, string yeniKullaniciAdi, bool aktifMi)
        {
            string sql = @"
                UPDATE dbo.Kullanicilar
                SET KullaniciAdi = @KullaniciAdi,
                    AktifMi      = @AktifMi
                WHERE OgrenciId = @OgrenciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@KullaniciAdi", (yeniKullaniciAdi ?? string.Empty).Trim());
                VeritabaniBaglantisi.ParametreEkle(komut, "@AktifMi", aktifMi);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        private static Kullanici SatirdanOku(SqlDataReader okuyucu)
        {
            int ogrIdIndex = okuyucu.GetOrdinal("OgrenciId");
            return new Kullanici
            {
                KullaniciId = okuyucu.GetInt32(okuyucu.GetOrdinal("KullaniciId")),
                KullaniciAdi = okuyucu.GetString(okuyucu.GetOrdinal("KullaniciAdi")),
                SifreHash = okuyucu.GetString(okuyucu.GetOrdinal("SifreHash")),
                SifreSalt = okuyucu.GetString(okuyucu.GetOrdinal("SifreSalt")),
                Rol = okuyucu.GetString(okuyucu.GetOrdinal("Rol")),
                OgrenciId = okuyucu.IsDBNull(ogrIdIndex) ? (int?)null : okuyucu.GetInt32(ogrIdIndex),
                AktifMi = okuyucu.GetBoolean(okuyucu.GetOrdinal("AktifMi")),
                OlusturmaTarihi = okuyucu.GetDateTime(okuyucu.GetOrdinal("OlusturmaTarihi"))
            };
        }
    }
}
