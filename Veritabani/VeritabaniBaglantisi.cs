using System;
using System.Configuration;
using System.Data.SqlClient;

namespace AOBS.Veritabani
{

    public static class VeritabaniBaglantisi
    {
        private const string VarsayilanBaglantiCumlesi =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=AOBS_DB;Integrated Security=True;";

        public static string BaglantiCumlesi
        {
            get
            {
                var ayar = ConfigurationManager.ConnectionStrings["AOBS_Baglanti"];
                if (ayar != null && !string.IsNullOrWhiteSpace(ayar.ConnectionString))
                {
                    return ayar.ConnectionString;
                }
                return VarsayilanBaglantiCumlesi;
            }
        }

        public static SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(BaglantiCumlesi);
        }

        public static bool BaglantiyiTestEt(out string mesaj)
        {
            try
            {
                using (SqlConnection baglanti = BaglantiOlustur())
                {
                    baglanti.Open();
                    using (SqlCommand komut = new SqlCommand("SELECT DB_NAME()", baglanti))
                    {
                        string dbAdi = komut.ExecuteScalar()?.ToString();
                        mesaj = $"Bağlantı başarılı ({dbAdi} - .\\SQLEXPRESS)";
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                mesaj = $"SQL Server bağlantı hatası: {ex.Message}";
                return false;
            }
        }

        public static void ParametreEkle(SqlCommand komut, string ad, object deger)
        {
            komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
        }

        public static decimal? OkuNullableDecimal(SqlDataReader okuyucu, string kolon)
        {
            int indeks = okuyucu.GetOrdinal(kolon);
            return okuyucu.IsDBNull(indeks) ? (decimal?)null : okuyucu.GetDecimal(indeks);
        }

        public static string OkuNullableString(SqlDataReader okuyucu, string kolon)
        {
            int indeks = okuyucu.GetOrdinal(kolon);
            return okuyucu.IsDBNull(indeks) ? null : okuyucu.GetString(indeks);
        }
    }
}
