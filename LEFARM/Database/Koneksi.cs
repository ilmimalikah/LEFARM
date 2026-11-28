using System.Data;
using Npgsql;

namespace LEFARM.Database
{
    public class Koneksi
    {
        private static string alamat =
            "Host=localhost;Port=5432;Username=postgres;Password=q123;Database=lefarmWinform";

        public static NpgsqlConnection BuatKoneksi()
        {
            return new NpgsqlConnection(alamat);
        }


        public static DataTable AmbilData(
            string sql,
            params NpgsqlParameter[] parameter)
        {
            DataTable dt = new DataTable();

            using (NpgsqlConnection conn = BuatKoneksi())
            {
                conn.Open();

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    if (parameter != null)
                    {
                        cmd.Parameters.AddRange(parameter);
                    }

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }


        public static void Jalankan(string sql, params NpgsqlParameter[] parameter)
        {
            using (NpgsqlConnection conn = BuatKoneksi())
            {
                conn.Open();
                NpgsqlCommand perintah = new NpgsqlCommand(sql, conn);
                perintah.Parameters.AddRange(parameter);
                perintah.ExecuteNonQuery();
            }
        }

        public static bool TesKoneksi()
        {
            try
            {
                using (NpgsqlConnection conn = BuatKoneksi())
                {
                    conn.Open();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
    }
}
