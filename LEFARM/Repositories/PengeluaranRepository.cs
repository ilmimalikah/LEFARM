using System.Data;
using LEFARM.Database;
using LEFARM.Model;
using Npgsql;

namespace LEFARM.Repositories
{
    public class PengeluaranRepository
    {
        public DataTable AmbilSemua()
        {
            string sql = @"
                SELECT
                    p.id_pengeluaran,
                    p.id_kolam,
                    k.nama_kolam,
                    p.tanggal,
                    p.kategori,
                    p.keterangan,
                    p.jumlah
                FROM pengeluaran p
                JOIN kolam k ON p.id_kolam = k.id_kolam
                ORDER BY p.tanggal DESC";

            return Koneksi.AmbilData(sql);
        }

        public void Tambah(Pengeluaran pengeluaran)
        {
            string sql = @"
                INSERT INTO pengeluaran
                (id_kolam, tanggal, kategori, keterangan, jumlah)
                VALUES
                (@idKolam, @tanggal, @kategori, @keterangan, @jumlah)";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", pengeluaran.IdKolam),
                new NpgsqlParameter("@tanggal", pengeluaran.Tanggal),
                new NpgsqlParameter("@kategori", pengeluaran.Kategori),
                new NpgsqlParameter("@keterangan", pengeluaran.Keterangan),
                new NpgsqlParameter("@jumlah", pengeluaran.HitungNilai()));
        }

        public void Ubah(int idPengeluaran, Pengeluaran pengeluaran)
        {
            string sql = @"
                UPDATE pengeluaran
                SET id_kolam = @idKolam,
                    tanggal = @tanggal,
                    kategori = @kategori,
                    keterangan = @keterangan,
                    jumlah = @jumlah
                WHERE id_pengeluaran = @idPengeluaran";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", pengeluaran.IdKolam),
                new NpgsqlParameter("@tanggal", pengeluaran.Tanggal),
                new NpgsqlParameter("@kategori", pengeluaran.Kategori),
                new NpgsqlParameter("@keterangan", pengeluaran.Keterangan),
                new NpgsqlParameter("@jumlah", pengeluaran.HitungNilai()),
                new NpgsqlParameter("@idPengeluaran", idPengeluaran));
        }

        public void Hapus(int idPengeluaran)
        {
            string sql = @"
                DELETE FROM pengeluaran
                WHERE id_pengeluaran = @id";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@id", idPengeluaran));
        }
    }
}