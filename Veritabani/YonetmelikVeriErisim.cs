using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using AOBS.Models;

namespace AOBS.Veritabani
{

    public class YonetmelikVeriErisim
    {
        public List<HarfNotuTanimi> HarfNotuSkalasiniGetir()
        {
            var liste = new List<HarfNotuTanimi>();
            string sql = @"
                SELECT SkalaId, HarfNotu, Katsayi, MinPuan, MaxPuan, BasariliMi, SartliMi
                FROM dbo.HarfNotuSkalasi
                ORDER BY MinPuan DESC;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new HarfNotuTanimi
                        {
                            SkalaId = okuyucu.GetInt32(0),
                            HarfNotu = okuyucu.GetString(1),
                            Katsayi = okuyucu.GetDecimal(2),
                            MinPuan = okuyucu.GetDecimal(3),
                            MaxPuan = okuyucu.GetDecimal(4),
                            BasariliMi = okuyucu.GetBoolean(5),
                            SartliMi = okuyucu.GetBoolean(6)
                        });
                    }
                }
            }
            return liste;
        }

        public List<BagilEsikSatiri> BagilTSkoruTablosunuGetir()
        {
            var liste = new List<BagilEsikSatiri>();
            string sql = @"
                SELECT EsikId, SinifDuzeyi, OrtMin, OrtMax, TSkoruAA, TSkoruBA, TSkoruBB, TSkoruCB, TSkoruCC, TSkoruDC, TSkoruDD
                FROM dbo.BagilTSkoruTablosu
                ORDER BY OrtMin DESC;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new BagilEsikSatiri
                        {
                            EsikId = okuyucu.GetInt32(0),
                            SinifDuzeyi = okuyucu.GetString(1),
                            OrtMin = okuyucu.GetDecimal(2),
                            OrtMax = okuyucu.GetDecimal(3),
                            TSkoruAA = okuyucu.GetDecimal(4),
                            TSkoruBA = okuyucu.GetDecimal(5),
                            TSkoruBB = okuyucu.GetDecimal(6),
                            TSkoruCB = okuyucu.GetDecimal(7),
                            TSkoruCC = okuyucu.GetDecimal(8),
                            TSkoruDC = okuyucu.GetDecimal(9),
                            TSkoruDD = okuyucu.GetDecimal(10)
                        });
                    }
                }
            }
            return liste;
        }

        public Dictionary<string, string> KurallariGetir()
        {
            var sozluk = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string sql = "SELECT KuralAdi, Deger FROM dbo.YonetmelikKurallari;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                baglanti.Open();
                using (SqlDataReader okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        sozluk[okuyucu.GetString(0)] = okuyucu.GetString(1);
                    }
                }
            }
            return sozluk;
        }

        public DataTable KurallariTabloOlarakGetir()
        {
            var tablo = new DataTable();
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand("SELECT KuralId, KuralAdi, Deger, Aciklama FROM dbo.YonetmelikKurallari ORDER BY KuralId;", baglanti))
            using (SqlDataAdapter adaptor = new SqlDataAdapter(komut))
            {
                adaptor.Fill(tablo);
            }
            return tablo;
        }

        public void KuralGuncelle(string kuralAdi, string yeniDeger)
        {
            string sql = "UPDATE dbo.YonetmelikKurallari SET Deger = @Deger WHERE KuralAdi = @KuralAdi;";
            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@KuralAdi", kuralAdi);
                VeritabaniBaglantisi.ParametreEkle(komut, "@Deger", (yeniDeger ?? string.Empty).Trim());
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        public void HarfNotuSkalasiGuncelle(HarfNotuTanimi tanim)
        {
            string sql = @"
                UPDATE dbo.HarfNotuSkalasi
                SET Katsayi = @Katsayi,
                    MinPuan = @MinPuan,
                    MaxPuan = @MaxPuan,
                    BasariliMi = @BasariliMi,
                    SartliMi = @SartliMi
                WHERE SkalaId = @SkalaId;";

            using (SqlConnection baglanti = VeritabaniBaglantisi.BaglantiOlustur())
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                VeritabaniBaglantisi.ParametreEkle(komut, "@SkalaId", tanim.SkalaId);
                VeritabaniBaglantisi.ParametreEkle(komut, "@Katsayi", tanim.Katsayi);
                VeritabaniBaglantisi.ParametreEkle(komut, "@MinPuan", tanim.MinPuan);
                VeritabaniBaglantisi.ParametreEkle(komut, "@MaxPuan", tanim.MaxPuan);
                VeritabaniBaglantisi.ParametreEkle(komut, "@BasariliMi", tanim.BasariliMi);
                VeritabaniBaglantisi.ParametreEkle(komut, "@SartliMi", tanim.SartliMi);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        public static decimal KuralDecimalOku(Dictionary<string, string> kurallar, string anahtar)
        {
            if (!kurallar.TryGetValue(anahtar, out string ham))
            {
                throw new InvalidOperationException($"Yönetmelik kuralı bulunamadı: {anahtar}");
            }
            return decimal.Parse(ham.Replace(',', '.'), CultureInfo.InvariantCulture);
        }

        public static int KuralIntOku(Dictionary<string, string> kurallar, string anahtar)
        {
            return Convert.ToInt32(KuralDecimalOku(kurallar, anahtar));
        }
    }
}
