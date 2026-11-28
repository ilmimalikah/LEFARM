using System.Data;
using LEFARM.Database;
using LEFARM.Model;
using Npgsql;

namespace LEFARM.Repositories
{
    public class JadwalPengurasanRepository
    {
        public DataTable AmbilSemua()
        {
            string sql = @"
                SELECT
                    j.id_jadwal,
                    j.id_kolam,
                    k.nama_kolam,
                    j.tanggal,
                    j.jam,
                    j.keterangan,
                    j.status
                FROM jadwal_pengurasan j
                JOIN kolam k ON j.id_kolam = k.id_kolam
                ORDER BY j.tanggal ASC, j.jam ASC";

            return Koneksi.AmbilData(sql);
        }

        public void Tambah(JadwalPengurasan jadwal)
        {
            string sql = @"
                INSERT INTO jadwal_pengurasan
                (id_kolam, tanggal, jam, keterangan, status)
                VALUES
                (@idKolam, @tanggal, @jam, @keterangan, @status)";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", jadwal.IdKolam),
                new NpgsqlParameter("@tanggal", jadwal.Tanggal),
                new NpgsqlParameter("@jam", jadwal.Jam),
                new NpgsqlParameter("@keterangan", jadwal.Keterangan),
                new NpgsqlParameter("@status", jadwal.Status));
        }

        public void Ubah(int idJadwal, JadwalPengurasan jadwal)
        {
            string sql = @"
                UPDATE jadwal_pengurasan
                SET id_kolam = @idKolam,
                    tanggal = @tanggal,
                    jam = @jam,
                    keterangan = @keterangan,
                    status = @status
                WHERE id_jadwal = @idJadwal";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idKolam", jadwal.IdKolam),
                new NpgsqlParameter("@tanggal", jadwal.Tanggal),
                new NpgsqlParameter("@jam", jadwal.Jam),
                new NpgsqlParameter("@keterangan", jadwal.Keterangan),
                new NpgsqlParameter("@status", jadwal.Status),
                new NpgsqlParameter("@idJadwal", idJadwal));
        }

        public void Hapus(int idJadwal)
        {
            string sql = @"
                DELETE FROM jadwal_pengurasan
                WHERE id_jadwal = @idJadwal";

            Koneksi.Jalankan(sql,
                new NpgsqlParameter("@idJadwal", idJadwal));
        }
    }
}