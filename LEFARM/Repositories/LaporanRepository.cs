using System.Data;
using LEFARM.Database;
using Npgsql;

namespace LEFARM.Repositories
{
    public class LaporanRepository
    {
        public DataTable AmbilLaporan(int bulan, int tahun, int idKolam)
        {
            string sql = @"
                SELECT
                    COALESCE(SUM(p.jumlah), 0) AS total_pemasukan,
                    COALESCE((
                        SELECT SUM(e.jumlah)
                        FROM pengeluaran e
                        WHERE EXTRACT(MONTH FROM e.tanggal) = @bulan
                          AND EXTRACT(YEAR FROM e.tanggal) = @tahun
                          AND (@idKolam = 0 OR e.id_kolam = @idKolam)
                    ), 0) AS total_pengeluaran,
                    COALESCE((
                        SELECT SUM(h.total_harga)
                        FROM panen h
                        WHERE EXTRACT(MONTH FROM h.tanggal_panen) = @bulan
                          AND EXTRACT(YEAR FROM h.tanggal_panen) = @tahun
                          AND (@idKolam = 0 OR h.id_kolam = @idKolam)
                    ), 0) AS total_pendapatan_panen
                FROM pemasukan p
                WHERE EXTRACT(MONTH FROM p.tanggal) = @bulan
                  AND EXTRACT(YEAR FROM p.tanggal) = @tahun
                  AND (@idKolam = 0 OR p.id_kolam = @idKolam)";

            return Koneksi.AmbilData(sql,
                new NpgsqlParameter("@bulan", bulan),
                new NpgsqlParameter("@tahun", tahun),
                new NpgsqlParameter("@idKolam", idKolam));
        }

        public DataTable AmbilDetailPemasukan(int bulan, int tahun, int idKolam)
        {
            string sql = @"
                SELECT p.id_pemasukan, k.nama_kolam, p.tanggal,
                       p.keterangan, p.jumlah
                FROM pemasukan p
                JOIN kolam k ON p.id_kolam = k.id_kolam
                WHERE EXTRACT(MONTH FROM p.tanggal) = @bulan
                  AND EXTRACT(YEAR FROM p.tanggal) = @tahun
                  AND (@idKolam = 0 OR p.id_kolam = @idKolam)
                ORDER BY p.tanggal ASC";

            return Koneksi.AmbilData(sql,
                new NpgsqlParameter("@bulan", bulan),
                new NpgsqlParameter("@tahun", tahun),
                new NpgsqlParameter("@idKolam", idKolam));
        }

        public DataTable AmbilDetailPengeluaran(int bulan, int tahun, int idKolam)
        {
            string sql = @"
                SELECT e.id_pengeluaran, k.nama_kolam, e.tanggal,
                       e.kategori, e.keterangan, e.jumlah
                FROM pengeluaran e
                JOIN kolam k ON e.id_kolam = k.id_kolam
                WHERE EXTRACT(MONTH FROM e.tanggal) = @bulan
                  AND EXTRACT(YEAR FROM e.tanggal) = @tahun
                  AND (@idKolam = 0 OR e.id_kolam = @idKolam)
                ORDER BY e.tanggal ASC";

            return Koneksi.AmbilData(sql,
                new NpgsqlParameter("@bulan", bulan),
                new NpgsqlParameter("@tahun", tahun),
                new NpgsqlParameter("@idKolam", idKolam));
        }

        public DataTable AmbilDetailPanen(int bulan, int tahun, int idKolam)
        {
            string sql = @"
                SELECT h.id_panen, k.nama_kolam, h.tanggal_panen,
                       h.berat_kg, h.harga_per_kg, h.total_harga
                FROM panen h
                JOIN kolam k ON h.id_kolam = k.id_kolam
                WHERE EXTRACT(MONTH FROM h.tanggal_panen) = @bulan
                  AND EXTRACT(YEAR FROM h.tanggal_panen) = @tahun
                  AND (@idKolam = 0 OR h.id_kolam = @idKolam)
                ORDER BY h.tanggal_panen ASC";

            return Koneksi.AmbilData(sql,
                new NpgsqlParameter("@bulan", bulan),
                new NpgsqlParameter("@tahun", tahun),
                new NpgsqlParameter("@idKolam", idKolam));
        }
    }
}