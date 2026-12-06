using MySqlConnector;
using System;

namespace Manav_otomasyonu
{
    public class DbBaglanti
    {
        private static readonly string BaglantiCumlesi =
            "Server=localhost;Port=3306;Database=manav_otomasyon;Uid=root;Pwd=;Charset=utf8mb4;";

        public static MySqlConnection BaglantiAl()
        {
            return new MySqlConnection(BaglantiCumlesi);
        }

        public static bool BaglantiTestEt(out string hataMesaji)
        {
            hataMesaji = string.Empty;
            try
            {
                using (var conn = BaglantiAl())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }
    }
}