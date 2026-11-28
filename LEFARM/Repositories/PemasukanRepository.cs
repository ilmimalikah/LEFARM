using System.Data;
using LEFARM.Database;
using LEFARM.Model;
using Npgsql;

namespace LEFARM.Repositories
{
    public class PemasukanRepository
    {
        public DataTable AmbilSemua()
        {
            string sql = @"
                SELECT p.id_pemasukan, p.id_kolam, k.nama_kolam,
                       p.tanggal, p.keterangan, p.jumlah
                FROM pemasukan p
                JOIN kolam k ON p.id_kolam = k.id_kolam
                ORDER BY p.tanggal DESC";

            return Koneksi.AmbilData(sql);
        }

        public void Tambah(Pemasukan pemasukan)
        {
            string sql = @"
                INSERT INTO pemasukan
                (id_kolam, tanggal, keterangan, jumlah)
                VALUES (@idKolam, @tanggal, @keterangan, @jumlah)";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", pemasukan.IdKolam),
                new NpgsqlParameter("@tanggal", pemasukan.Tanggal),
                new NpgsqlParameter("@keterangan", pemasukan.Keterangan),
                new NpgsqlParameter("@jumlah", pemasukan.HitungNilai()));
        }

        public void Ubah(int idPemasukan, Pemasukan pemasukan)
        {
            string sql = @"
                UPDATE pemasukan
                SET id_kolam = @idKolam,
                    tanggal = @tanggal,
                    keterangan = @keterangan,
                    jumlah = @jumlah
                WHERE id_pemasukan = @idPemasukan";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", pemasukan.IdKolam),
                new NpgsqlParameter("@tanggal", pemasukan.Tanggal),
                new NpgsqlParameter("@keterangan", pemasukan.Keterangan),
                new NpgsqlParameter("@jumlah", pemasukan.HitungNilai()),
                new NpgsqlParameter("@idPemasukan", idPemasukan));
        }

        public void Hapus(int idPemasukan)
        {
            string sql = "DELETE FROM pemasukan WHERE id_pemasukan = @id";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@id", idPemasukan));
        }
    }
}