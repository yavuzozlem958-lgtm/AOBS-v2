using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using AOBS.Models;

namespace AOBS.Veritabani
{
    public class NotVeriErisim
    {
        public List<NotKaydi> DersSinifNotlariniGetir(int dersId, int donemId)
        {
            string sql = NotSorguTemeli() + @"
                WHERE dk.DersId = @DersId AND dk.DonemId = @DonemId
                ORDER BY o.OgrenciNo ASC;";

            return NotListesiCalistir(sql, komut =>
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@DersId", dersId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@DonemId", donemId);
            });
        }

        public List<NotKaydi> OgrenciTumNotlariniGetir(int ogrenciId)
        {
            string sql = NotSorguTemeli() + @"
                WHERE dk.OgrenciId = @OgrenciId
                ORDER BY dn.AkademikYil ASC, dk.DonemId ASC, d.DersKodu ASC;";

            return NotListesiCalistir(sql, komut =>
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@OgrenciId", ogrenciId);
            });
        }

        public void NotKaydetVeyaGuncelle(NotKaydi notKaydi)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                TekNotKaydet(baglanti, null, notKaydi);
            }
        }

        public void SinifNotlariniTopluGuncelle(IEnumerable<NotKaydi> notlar)
        {
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            {
                baglanti.Open();
                using (SqlTransaction islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        foreach (NotKaydi notKaydi in notlar)
                        {
                            TekNotKaydet(baglanti, islem, notKaydi);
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

        private static void TekNotKaydet(SqlConnection baglanti, SqlTransaction islem, NotKaydi notKaydi)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.Notlar WHERE KayitId = @KayitId)
                BEGIN
                    UPDATE dbo.Notlar
                    SET VizeNotu            = @VizeNotu,
                        FinalNotu           = @FinalNotu,
                        ButunlemeNotu       = @ButunlemeNotu,
                        AgirlikliBasariNotu = @AgirlikliBasariNotu,
                        TSkoru              = @TSkoru,
                        HarfNotu            = @HarfNotu,
                        Katsayi             = @Katsayi,
                        Durum               = @Durum,
                        GuncellemeTarihi    = GETDATE()
                    WHERE KayitId = @KayitId;
                END
                ELSE
                BEGIN
                    INSERT INTO dbo.Notlar
                        (KayitId, VizeNotu, FinalNotu, ButunlemeNotu, AgirlikliBasariNotu, TSkoru, HarfNotu, Katsayi, Durum)
                    VALUES
                        (@KayitId, @VizeNotu, @FinalNotu, @ButunlemeNotu, @AgirlikliBasariNotu, @TSkoru, @HarfNotu, @Katsayi, @Durum);
                END";

            using (SqlCommand komut = islem == null
                ? new SqlCommand(sql, baglanti)
                : new SqlCommand(sql, baglanti, islem))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@KayitId", notKaydi.KayitId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@VizeNotu", notKaydi.VizeNotu);
                VeritabaniBaglantisi.ParametreEkle(komut, "@FinalNotu", notKaydi.FinalNotu);
                VeritabaniBaglantisi.ParametreEkle(komut, "@ButunlemeNotu", notKaydi.ButunlemeNotu);
                VeritabaniBaglantisi.ParametreEkle(komut, "@AgirlikliBasariNotu", notKaydi.AgirlikliBasariNotu);
                VeritabaniBaglantisi.ParametreEkle(komut, "@TSkoru", notKaydi.TSkoru);
                VeritabaniBaglantisi.ParametreEkle(komut, "@HarfNotu", notKaydi.HarfNotu);
                VeritabaniBaglantisi.ParametreEkle(komut, "@Katsayi", notKaydi.Katsayi);
                VeritabaniBaglantisi.ParametreEkle(komut, "@Durum", notKaydi.Durum);
                komut.ExecuteNonQuery();
            }
        }

        private static string NotSorguTemeli()
        {
            return @"
                SELECT ISNULL(n.NotId, 0) AS NotId,
                       dk.KayitId, dk.OgrenciId, dk.DersId, dk.DonemId,
                       o.OgrenciNo, (o.Ad + N' ' + o.Soyad) AS OgrenciAdSoyad,
                       d.DersKodu, d.DersAdi, d.YerelKredi, d.AKTS,
                       d.VizeOrani, d.FinalOrani, d.DegerlendirmeTuru,
                       (dn.AkademikYil + N' - ' + dn.DonemAdi) AS DonemGorunumu,
                       n.VizeNotu, n.FinalNotu, n.ButunlemeNotu,
                       n.AgirlikliBasariNotu, n.TSkoru, n.HarfNotu, n.Katsayi, n.Durum
                FROM dbo.DersKayitlari dk
                INNER JOIN dbo.Ogrenciler o ON dk.OgrenciId = o.OgrenciId
                INNER JOIN dbo.Dersler d ON dk.DersId = d.DersId
                INNER JOIN dbo.Donemler dn ON dk.DonemId = dn.DonemId
                LEFT JOIN dbo.Notlar n ON dk.KayitId = n.KayitId";
        }

        private static List<NotKaydi> NotListesiCalistir(string sql, Action<SqlCommand> parametreAyarlayici)
        {
            var liste = new List<NotKaydi>();
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                parametreAyarlayici(komut);
                baglanti.Open();

                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new NotKaydi
                        {
                            NotId = okuyucu.GetInt32(okuyucu.GetOrdinal("NotId")),
                            KayitId = okuyucu.GetInt32(okuyucu.GetOrdinal("KayitId")),
                            OgrenciId = okuyucu.GetInt32(okuyucu.GetOrdinal("OgrenciId")),
                            DersId = okuyucu.GetInt32(okuyucu.GetOrdinal("DersId")),
                            DonemId = okuyucu.GetInt32(okuyucu.GetOrdinal("DonemId")),
                            OgrenciNo = okuyucu.GetString(okuyucu.GetOrdinal("OgrenciNo")),
                            OgrenciAdSoyad = okuyucu.GetString(okuyucu.GetOrdinal("OgrenciAdSoyad")),
                            DersKodu = okuyucu.GetString(okuyucu.GetOrdinal("DersKodu")),
                            DersAdi = okuyucu.GetString(okuyucu.GetOrdinal("DersAdi")),
                            YerelKredi = okuyucu.GetDecimal(okuyucu.GetOrdinal("YerelKredi")),
                            AKTS = okuyucu.GetInt32(okuyucu.GetOrdinal("AKTS")),
                            VizeOrani = okuyucu.GetByte(okuyucu.GetOrdinal("VizeOrani")),
                            FinalOrani = okuyucu.GetByte(okuyucu.GetOrdinal("FinalOrani")),
                            DegerlendirmeTuru = okuyucu.GetString(okuyucu.GetOrdinal("DegerlendirmeTuru")),
                            DonemGorunumu = okuyucu.GetString(okuyucu.GetOrdinal("DonemGorunumu")),
                            VizeNotu = VeritabaniBaglantisi.OkuNullableDecimal(okuyucu, "VizeNotu"),
                            FinalNotu = VeritabaniBaglantisi.OkuNullableDecimal(okuyucu, "FinalNotu"),
                            ButunlemeNotu = VeritabaniBaglantisi.OkuNullableDecimal(okuyucu, "ButunlemeNotu"),
                            AgirlikliBasariNotu = VeritabaniBaglantisi.OkuNullableDecimal(okuyucu, "AgirlikliBasariNotu"),
                            TSkoru = VeritabaniBaglantisi.OkuNullableDecimal(okuyucu, "TSkoru"),
                            HarfNotu = VeritabaniBaglantisi.OkuNullableString(okuyucu, "HarfNotu"),
                            Katsayi = VeritabaniBaglantisi.OkuNullableDecimal(okuyucu, "Katsayi"),
                            Durum = VeritabaniBaglantisi.OkuNullableString(okuyucu, "Durum")
                        });
                    }
                }
            }
            return liste;
        }
    }
}
