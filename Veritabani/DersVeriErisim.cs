using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AOBS.Models;

namespace AOBS.Veritabani
{

    public class DersVeriErisim
    {
        public List<Ders> Listele(string aramaMetni = "")
        {
            var liste = new List<Ders>();
            string sql = @"
                SELECT DersId, DersKodu, DersAdi, YerelKredi, AKTS, DonemSeviyesi, ZorunluMu,
                       VizeOrani, FinalOrani, DegerlendirmeTuru, AktifMi
                FROM dbo.Dersler
                WHERE (@Arama = N''
                       OR DersKodu LIKE N'%' + @Arama + N'%'
                       OR DersAdi LIKE N'%' + @Arama + N'%')
                ORDER BY DonemSeviyesi ASC, DersKodu ASC;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@Arama", (aramaMetni ?? string.Empty).Trim());
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(SatirdanDersOku(okuyucu));
                    }
                }
            }
            return liste;
        }

        public Ders GetirIdIle(int dersId)
        {
            string sql = @"
                SELECT DersId, DersKodu, DersAdi, YerelKredi, AKTS, DonemSeviyesi, ZorunluMu,
                       VizeOrani, FinalOrani, DegerlendirmeTuru, AktifMi
                FROM dbo.Dersler
                WHERE DersId = @DersId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@DersId", dersId);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    return okuyucu.Read() ? SatirdanDersOku(okuyucu) : null;
                }
            }
        }

        public int Ekle(Ders ders)
        {
            ders.OranToplaminiDogrula();

            string sql = @"
                INSERT INTO dbo.Dersler
                    (DersKodu, DersAdi, YerelKredi, AKTS, DonemSeviyesi, ZorunluMu, VizeOrani, FinalOrani, DegerlendirmeTuru, AktifMi)
                VALUES
                    (@DersKodu, @DersAdi, @YerelKredi, @AKTS, @DonemSeviyesi, @ZorunluMu, @VizeOrani, @FinalOrani, @DegerlendirmeTuru, @AktifMi);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                DersParametreleriniEkle(komut, ders);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public void Guncelle(Ders ders)
        {
            ders.OranToplaminiDogrula();

            string sql = @"
                UPDATE dbo.Dersler
                SET DersKodu          = @DersKodu,
                    DersAdi           = @DersAdi,
                    YerelKredi        = @YerelKredi,
                    AKTS              = @AKTS,
                    DonemSeviyesi     = @DonemSeviyesi,
                    ZorunluMu         = @ZorunluMu,
                    VizeOrani         = @VizeOrani,
                    FinalOrani        = @FinalOrani,
                    DegerlendirmeTuru = @DegerlendirmeTuru,
                    AktifMi           = @AktifMi
                WHERE DersId = @DersId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@DersId", ders.DersId);
                DersParametreleriniEkle(komut, ders);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int dersId)
        {
            string kontrolSql = "SELECT COUNT(1) FROM dbo.DersKayitlari WHERE DersId = @DersId;";
            string silSql = "DELETE FROM dbo.Dersler WHERE DersId = @DersId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                using (SqlCommand kontrolKomut = new SqlCommand(kontrolSql, baglanti))
                {
                    VeritabaniBaglantisi.ParametreEkle(kontrolKomut, "@DersId", dersId);
                    int kayitSayisi = Convert.ToInt32(kontrolKomut.ExecuteScalar());
                    if (kayitSayisi > 0)
                    {
                        throw new InvalidOperationException(
                            "Bu derse kayıtlı öğrenciler olduğu için ders silinemez. Pasif duruma alabilirsiniz.");
                    }
                }

                using (SqlCommand silKomut = new SqlCommand(silSql, baglanti))
                {
                    VeritabaniBaglantisi.ParametreEkle(silKomut, "@DersId", dersId);
                    silKomut.ExecuteNonQuery();
                }
            }
        }

        public List<Donem> DonemleriListele()
        {
            var liste = new List<Donem>();
            string sql = "SELECT DonemId, AkademikYil, DonemAdi, AktifMi FROM dbo.Donemler ORDER BY AkademikYil DESC, DonemId ASC;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new Donem
                        {
                            DonemId = okuyucu.GetInt32(0),
                            AkademikYil = okuyucu.GetString(1),
                            DonemAdi = okuyucu.GetString(2),
                            AktifMi = okuyucu.GetBoolean(3)
                        });
                    }
                }
            }
            return liste;
        }

        public int DonemEkle(Donem donem)
        {
            string sql = @"
                INSERT INTO dbo.Donemler (AkademikYil, DonemAdi, AktifMi)
                VALUES (@AkademikYil, @DonemAdi, @AktifMi);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@AkademikYil", donem.AkademikYil);
                VeritabaniBaglantisi.ParametreEkle(komut, "@DonemAdi", donem.DonemAdi);
                VeritabaniBaglantisi.ParametreEkle(komut, "@AktifMi", donem.AktifMi);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public List<Ders> AktifZorunluDersleriGetir()
        {
            var liste = new List<Ders>();
            string sql = @"
                SELECT DersId, DersKodu, DersAdi, YerelKredi, AKTS, DonemSeviyesi, ZorunluMu,
                       VizeOrani, FinalOrani, DegerlendirmeTuru, AktifMi
                FROM dbo.Dersler
                WHERE AktifMi = 1 AND ZorunluMu = 1;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(SatirdanDersOku(okuyucu));
                    }
                }
            }
            return liste;
        }

        public int ToplamAktifDersSayisi()
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand("SELECT COUNT(1) FROM dbo.Dersler WHERE AktifMi = 1;", baglanti))
            {
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        private static void DersParametreleriniEkle(SqlCommand komut, Ders ders)
        {
            VeritabaniBaglantisi.ParametreEkle(komut, "@DersKodu", ders.DersKodu);
            VeritabaniBaglantisi.ParametreEkle(komut, "@DersAdi", ders.DersAdi);
            VeritabaniBaglantisi.ParametreEkle(komut, "@YerelKredi", ders.YerelKredi);
            VeritabaniBaglantisi.ParametreEkle(komut, "@AKTS", ders.AKTS);
            VeritabaniBaglantisi.ParametreEkle(komut, "@DonemSeviyesi", (byte)ders.DonemSeviyesi);
            VeritabaniBaglantisi.ParametreEkle(komut, "@ZorunluMu", ders.ZorunluMu);
            VeritabaniBaglantisi.ParametreEkle(komut, "@VizeOrani", (byte)ders.VizeOrani);
            VeritabaniBaglantisi.ParametreEkle(komut, "@FinalOrani", (byte)ders.FinalOrani);
            VeritabaniBaglantisi.ParametreEkle(komut, "@DegerlendirmeTuru", ders.DegerlendirmeTuru);
            VeritabaniBaglantisi.ParametreEkle(komut, "@AktifMi", ders.AktifMi);
        }

        private static Ders SatirdanDersOku(SqlDataReader okuyucu)
        {
            return new Ders
            {
                DersId = okuyucu.GetInt32(okuyucu.GetOrdinal("DersId")),
                DersKodu = okuyucu.GetString(okuyucu.GetOrdinal("DersKodu")),
                DersAdi = okuyucu.GetString(okuyucu.GetOrdinal("DersAdi")),
                YerelKredi = okuyucu.GetDecimal(okuyucu.GetOrdinal("YerelKredi")),
                AKTS = okuyucu.GetInt32(okuyucu.GetOrdinal("AKTS")),
                DonemSeviyesi = okuyucu.GetByte(okuyucu.GetOrdinal("DonemSeviyesi")),
                ZorunluMu = okuyucu.GetBoolean(okuyucu.GetOrdinal("ZorunluMu")),
                VizeOrani = okuyucu.GetByte(okuyucu.GetOrdinal("VizeOrani")),
                FinalOrani = okuyucu.GetByte(okuyucu.GetOrdinal("FinalOrani")),
                DegerlendirmeTuru = okuyucu.GetString(okuyucu.GetOrdinal("DegerlendirmeTuru")),
                AktifMi = okuyucu.GetBoolean(okuyucu.GetOrdinal("AktifMi"))
            };
        }
    }
}
