using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AOBS.Models;

namespace AOBS.Veritabani
{

    public class DersKayitVeriErisim
    {
        public List<DersKaydi> OgrenciDonemKayitlariniGetir(int ogrenciId, int donemId)
        {
            var liste = new List<DersKaydi>();
            string sql = @"
                SELECT dk.KayitId, dk.OgrenciId, dk.DersId, dk.DonemId, dk.KayitTarihi, dk.TekrarMi,
                       o.OgrenciNo, (o.Ad + N' ' + o.Soyad) AS OgrenciAdSoyad,
                       d.DersKodu, d.DersAdi, d.YerelKredi, d.AKTS,
                       (dn.AkademikYil + N' - ' + dn.DonemAdi) AS DonemGorunumu
                FROM dbo.DersKayitlari dk
                INNER JOIN dbo.Ogrenciler o ON dk.OgrenciId = o.OgrenciId
                INNER JOIN dbo.Dersler d ON dk.DersId = d.DersId
                INNER JOIN dbo.Donemler dn ON dk.DonemId = dn.DonemId
                WHERE dk.OgrenciId = @OgrenciId AND dk.DonemId = @DonemId
                ORDER BY d.DersKodu ASC;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@DonemId", donemId);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new DersKaydi
                        {
                            KayitId = okuyucu.GetInt32(okuyucu.GetOrdinal("KayitId")),
                            OgrenciId = okuyucu.GetInt32(okuyucu.GetOrdinal("OgrenciId")),
                            DersId = okuyucu.GetInt32(okuyucu.GetOrdinal("DersId")),
                            DonemId = okuyucu.GetInt32(okuyucu.GetOrdinal("DonemId")),
                            KayitTarihi = okuyucu.GetDateTime(okuyucu.GetOrdinal("KayitTarihi")),
                            TekrarMi = okuyucu.GetBoolean(okuyucu.GetOrdinal("TekrarMi")),
                            OgrenciNo = okuyucu.GetString(okuyucu.GetOrdinal("OgrenciNo")),
                            OgrenciAdSoyad = okuyucu.GetString(okuyucu.GetOrdinal("OgrenciAdSoyad")),
                            DersKodu = okuyucu.GetString(okuyucu.GetOrdinal("DersKodu")),
                            DersAdi = okuyucu.GetString(okuyucu.GetOrdinal("DersAdi")),
                            YerelKredi = okuyucu.GetDecimal(okuyucu.GetOrdinal("YerelKredi")),
                            AKTS = okuyucu.GetInt32(okuyucu.GetOrdinal("AKTS")),
                            DonemGorunumu = okuyucu.GetString(okuyucu.GetOrdinal("DonemGorunumu"))
                        });
                    }
                }
            }
            return liste;
        }

        public bool DersDahaOnceAlindiMi(int ogrenciId, int dersId, int haricDonemId)
        {
            string sql = @"
                SELECT COUNT(1)
                FROM dbo.DersKayitlari
                WHERE OgrenciId = @OgrenciId AND DersId = @DersId AND DonemId <> @HaricDonemId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@DersId", dersId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@HaricDonemId", haricDonemId);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        public int KayitEkle(int ogrenciId, int dersId, int donemId, bool tekrarMi)
        {
            string sql = @"
                INSERT INTO dbo.DersKayitlari (OgrenciId, DersId, DonemId, TekrarMi)
                VALUES (@OgrenciId, @DersId, @DonemId, @TekrarMi);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@DersId", dersId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@DonemId", donemId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@TekrarMi", tekrarMi);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public void KayitSil(int kayitId)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                using (SqlTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand notSil = new SqlCommand("DELETE FROM dbo.Notlar WHERE KayitId = @KayitId;", baglanti, islem))
                        {
                            VeritabaniBaglantisi.ParametreEkle(notSil, "@KayitId", kayitId);
                            notSil.ExecuteNonQuery();
                        }

                        using (SqlCommand kayitSil = new SqlCommand("DELETE FROM dbo.DersKayitlari WHERE KayitId = @KayitId;", baglanti, islem))
                        {
                            VeritabaniBaglantisi.ParametreEkle(kayitSil, "@KayitId", kayitId);
                            kayitSil.ExecuteNonQuery();
                        }

                        islem.Commit();
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
