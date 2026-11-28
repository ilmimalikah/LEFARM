
using System;
using System.Data;
using LEFARM.Database;
using LEFARM.Model;
using Npgsql;
using NpgsqlTypes;

namespace LEFARM.Repositories
{
    public class KolamRepository
    {
        public DataTable AmbilSemua()
        {
            string sql = @"
                SELECT id_kolam, nama_kolam, panjang, lebar, luas
                FROM kolam
                ORDER BY id_kolam ASC";

            return Koneksi.AmbilData(sql);
        }

        public void Tambah(Kolam kolam)
        {
            string sql = @"
                INSERT INTO kolam (nama_kolam, panjang, lebar, luas)
                VALUES (@nama, @panjang, @lebar, @luas)";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@nama", kolam.NamaKolam),
                new NpgsqlParameter("@panjang", kolam.Panjang),
                new NpgsqlParameter("@lebar", kolam.Lebar),
                new NpgsqlParameter("@luas", kolam.Luas));
        }

        public void Ubah(Kolam kolam)
        {
            string sql = @"
                UPDATE kolam
                SET nama_kolam = @nama,
                    panjang = @panjang,
                    lebar = @lebar,
                    luas = @luas
                WHERE id_kolam = @id";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@nama", kolam.NamaKolam),
                new NpgsqlParameter("@panjang", kolam.Panjang),
                new NpgsqlParameter("@lebar", kolam.Lebar),
                new NpgsqlParameter("@luas", kolam.Luas),
                new NpgsqlParameter("@id", kolam.IdKolam));
        }

        public void Hapus(int idKolam)
        {
            string sql = "DELETE FROM kolam WHERE id_kolam = @id";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@id", idKolam));
        }
    }
}
