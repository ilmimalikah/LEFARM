using System.Data;
using LEFARM.Database;
using LEFARM.Model;
using Npgsql;

namespace LEFARM.Repositories
{
    public class JadwalPakanRepository
    {
        public DataTable AmbilSemua()
        {
            string sql = @"
                SELECT j.id_jadwal, j.id_kolam, k.nama_kolam,
                       j.tanggal, j.jam, j.jenis_pakan,
                       j.jumlah_gram, j.status
                FROM jadwal_pakan j
                JOIN kolam k ON j.id_kolam = k.id_kolam
                ORDER BY j.tanggal DESC, j.jam DESC";

            return Koneksi.AmbilData(sql);
        }

        public void Tambah(JadwalPakan jadwal)
        {
            string sql = @"
                INSERT INTO jadwal_pakan
                (id_kolam, tanggal, jam, jenis_pakan, jumlah_gram, status)
                VALUES (@idKolam, @tanggal, @jam, @jenisPakan, @jumlahGram, @status)";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", jadwal.IdKolam),
                new NpgsqlParameter("@tanggal", jadwal.Tanggal),
                new NpgsqlParameter("@jam", jadwal.Jam),
                new NpgsqlParameter("@jenisPakan", jadwal.JenisPakan),
                new NpgsqlParameter("@jumlahGram", jadwal.JumlahGram),
                new NpgsqlParameter("@status", jadwal.Status));
        }

        public void Ubah(int idJadwal, JadwalPakan jadwal)
        {
            string sql = @"
                UPDATE jadwal_pakan
                SET id_kolam = @idKolam,
                    tanggal = @tanggal,
                    jam = @jam,
                    jenis_pakan = @jenisPakan,
                    jumlah_gram = @jumlahGram,
                    status = @status
                WHERE id_jadwal = @idJadwal";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", jadwal.IdKolam),
                new NpgsqlParameter("@tanggal", jadwal.Tanggal),
                new NpgsqlParameter("@jam", jadwal.Jam),
                new NpgsqlParameter("@jenisPakan", jadwal.JenisPakan),
                new NpgsqlParameter("@jumlahGram", jadwal.JumlahGram),
                new NpgsqlParameter("@status", jadwal.Status),
                new NpgsqlParameter("@idJadwal", idJadwal));
        }

        public void Hapus(int idJadwal)
        {
            string sql = @"
                DELETE FROM jadwal_pakan
                WHERE id_jadwal = @id";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@id", idJadwal));
        }
    }
}