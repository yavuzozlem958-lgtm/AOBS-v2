using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AOBS.Models;

namespace AOBS.Veritabani
{

    public class OgrenciVeriErisim
    {
        public List<Ogrenci> Listele(string aramaMetni = "")
        {
            var liste = new List<Ogrenci>();
            string sql = @"
                SELECT OgrenciId, OgrenciNo, TcKimlikNo, Ad, Soyad, Eposta, Telefon, Bolum, ProgramTuru, KayitTarihi, AktifMi
                FROM dbo.Ogrenciler
                WHERE (@Arama = N''
                       OR OgrenciNo LIKE N'%' + @Arama + N'%'
                       OR Ad LIKE N'%' + @Arama + N'%'
                       OR Soyad LIKE N'%' + @Arama + N'%'
                       OR Bolum LIKE N'%' + @Arama + N'%')
                ORDER BY OgrenciNo ASC;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@Arama", (aramaMetni ?? string.Empty).Trim());
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(SatirdanOgrenciOku(okuyucu));
                    }
                }
            }
            return liste;
        }

        public Ogrenci GetirIdIle(int ogrenciId)
        {
            string sql = @"
                SELECT OgrenciId, OgrenciNo, TcKimlikNo, Ad, Soyad, Eposta, Telefon, Bolum, ProgramTuru, KayitTarihi, AktifMi
                FROM dbo.Ogrenciler
                WHERE OgrenciId = @OgrenciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    return okuyucu.Read() ? SatirdanOgrenciOku(okuyucu) : null;
                }
            }
        }

        public int Ekle(Ogrenci ogrenci)
        {
            string sql = @"
                INSERT INTO dbo.Ogrenciler
                    (OgrenciNo, TcKimlikNo, Ad, Soyad, Eposta, Telefon, Bolum, ProgramTuru, AktifMi)
                VALUES
                    (@OgrenciNo, @TcKimlikNo, @Ad, @Soyad, @Eposta, @Telefon, @Bolum, @ProgramTuru, @AktifMi);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                OgrenciParametreleriniEkle(komut, ogrenci);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public void Guncelle(Ogrenci ogrenci)
        {
            string sql = @"
                UPDATE dbo.Ogrenciler
                SET OgrenciNo   = @OgrenciNo,
                    TcKimlikNo  = @TcKimlikNo,
                    Ad          = @Ad,
                    Soyad       = @Soyad,
                    Eposta      = @Eposta,
                    Telefon     = @Telefon,
                    Bolum       = @Bolum,
                    ProgramTuru = @ProgramTuru,
                    AktifMi     = @AktifMi
                WHERE OgrenciId = @OgrenciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenci.OgrenciId);
                OgrenciParametreleriniEkle(komut, ogrenci);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int ogrenciId)
        {
            string kontrolSql = "SELECT COUNT(1) FROM dbo.DersKayitlari WHERE OgrenciId = @OgrenciId;";
            string silSql = "DELETE FROM dbo.Ogrenciler WHERE OgrenciId = @OgrenciId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                using (SqlCommand kontrolKomut = new SqlCommand(kontrolSql, baglanti))
                {
                    VeritabaniBaglantisi.ParametreEkle(kontrolKomut, "@OgrenciId", ogrenciId);
                    int kayitSayisi = Convert.ToInt32(kontrolKomut.ExecuteScalar());
                    if (kayitSayisi > 0)
                    {
                        throw new InvalidOperationException(
                            "Bu öğrencinin ders kayıtları bulunduğu için silinemez. Bunun yerine 'Aktif Değil' durumuna alabilirsiniz.");
                    }
                }

                using (SqlCommand kullaniciSil = new SqlCommand("DELETE FROM dbo.Kullanicilar WHERE OgrenciId = @OgrenciId;", baglanti))
                {
                    VeritabaniBaglantisi.ParametreEkle(kullaniciSil, "@OgrenciId", ogrenciId);
                    kullaniciSil.ExecuteNonQuery();
                }

                using (SqlCommand silKomut = new SqlCommand(silSql, baglanti))
                {
                    VeritabaniBaglantisi.ParametreEkle(silKomut, "@OgrenciId", ogrenciId);
                    silKomut.ExecuteNonQuery();
                }
            }
        }

        public int ToplamAktifOgrenciSayisi()
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand("SELECT COUNT(1) FROM dbo.Ogrenciler WHERE AktifMi = 1;", baglanti))
            {
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        private static void OgrenciParametreleriniEkle(SqlCommand komut, Ogrenci ogrenci)
        {
            VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciNo", ogrenci.OgrenciNo);
            VeritabaniBaglantisi.ParametreEkle(komut, "@TcKimlikNo", ogrenci.TcKimlikNo);
            VeritabaniBaglantisi.ParametreEkle(komut, "@Ad", ogrenci.Ad);
            VeritabaniBaglantisi.ParametreEkle(komut, "@Soyad", ogrenci.Soyad);
            VeritabaniBaglantisi.ParametreEkle(komut, "@Eposta", string.IsNullOrWhiteSpace(ogrenci.Eposta) ? null : ogrenci.Eposta);
            VeritabaniBaglantisi.ParametreEkle(komut, "@Telefon", string.IsNullOrWhiteSpace(ogrenci.Telefon) ? null : ogrenci.Telefon);
            VeritabaniBaglantisi.ParametreEkle(komut, "@Bolum", ogrenci.Bolum);
            VeritabaniBaglantisi.ParametreEkle(komut, "@ProgramTuru", ogrenci.ProgramTuru);
            VeritabaniBaglantisi.ParametreEkle(komut, "@AktifMi", ogrenci.AktifMi);
        }

        private static Ogrenci SatirdanOgrenciOku(SqlDataReader okuyucu)
        {
            return new Ogrenci
            {
                OgrenciId = okuyucu.GetInt32(okuyucu.GetOrdinal("OgrenciId")),
                OgrenciNo = okuyucu.GetString(okuyucu.GetOrdinal("OgrenciNo")),
                TcKimlikNo = okuyucu.GetString(okuyucu.GetOrdinal("TcKimlikNo")),
                Ad = okuyucu.GetString(okuyucu.GetOrdinal("Ad")),
                Soyad = okuyucu.GetString(okuyucu.GetOrdinal("Soyad")),
                Eposta = VeritabaniBaglantisi.OkuNullableString(okuyucu, "Eposta"),
                Telefon = VeritabaniBaglantisi.OkuNullableString(okuyucu, "Telefon"),
                Bolum = okuyucu.GetString(okuyucu.GetOrdinal("Bolum")),
                ProgramTuru = okuyucu.GetString(okuyucu.GetOrdinal("ProgramTuru")),
                KayitTarihi = okuyucu.GetDateTime(okuyucu.GetOrdinal("KayitTarihi")),
                AktifMi = okuyucu.GetBoolean(okuyucu.GetOrdinal("AktifMi"))
            };
        }
    }
}
