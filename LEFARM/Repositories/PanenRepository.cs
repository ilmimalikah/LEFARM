using System.Data;
using LEFARM.Database;
using LEFARM.Model;
using Npgsql;

namespace LEFARM.Repositories
{
    public class PanenRepository
    {
        public DataTable AmbilSemua()
        {
            string sql = @"
                SELECT
                    p.id_panen,
                    p.id_kolam,
                    k.nama_kolam,
                    p.tanggal_panen,
                    p.berat_kg,
                    p.harga_per_kg,
                    p.total_harga
                FROM panen p
                JOIN kolam k ON p.id_kolam = k.id_kolam
                ORDER BY p.id_panen DESC";

            return Koneksi.AmbilData(sql);
        }

        public void Tambah(Panen panen)
        {
            string sql = @"
                INSERT INTO panen
                (id_kolam, tanggal_panen, berat_kg, harga_per_kg, total_harga)
                VALUES
                (@idKolam, @tanggal, @berat, @harga, @total)";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", panen.IdKolam),
                new NpgsqlParameter("@tanggal", panen.Tanggal),
                new NpgsqlParameter("@berat", panen.BeratKg),
                new NpgsqlParameter("@harga", panen.HargaPerKg),
                new NpgsqlParameter("@total", panen.HitungNilai()));
        }

        public void Ubah(int idPanen, Panen panen)
        {
            string sql = @"
                UPDATE panen
                SET id_kolam = @idKolam,
                    tanggal_panen = @tanggal,
                    berat_kg = @berat,
                    harga_per_kg = @harga,
                    total_harga = @total
                WHERE id_panen = @idPanen";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", panen.IdKolam),
                new NpgsqlParameter("@tanggal", panen.Tanggal),
                new NpgsqlParameter("@berat", panen.BeratKg),
                new NpgsqlParameter("@harga", panen.HargaPerKg),
                new NpgsqlParameter("@total", panen.HitungNilai()),
                new NpgsqlParameter("@idPanen", idPanen));
        }

        public void Hapus(int idPanen)
        {
            string sql = @"
                DELETE FROM panen
                WHERE id_panen = @idPanen";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idPanen", idPanen));
        }
    }
}