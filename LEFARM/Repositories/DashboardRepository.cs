using System.Data;
using LEFARM.Database;

namespace LEFARM.Repositories
{
    public class DashboardRepository
    {
        public DataTable AmbilRingkasan()
        {
            string sql = @"
                SELECT
                    (SELECT COALESCE(SUM(jumlah), 0)
                     FROM pemasukan) AS total_pemasukan,

                    (SELECT COALESCE(SUM(jumlah), 0)
                     FROM pengeluaran) AS total_pengeluaran,

                    (SELECT COALESCE(SUM(total_harga), 0)
                     FROM panen) AS total_pendapatan_panen,

                    (SELECT COALESCE(SUM(berat_kg), 0)
                     FROM panen) AS total_berat_panen";

            return Koneksi.AmbilData(sql);
        }

        public DataTable AmbilJadwalMendatang()
        {
            string sql = @"
                SELECT
                    'Pengurasan' AS jenis,
                    k.nama_kolam,
                    j.tanggal,
                    j.jam,
                    j.keterangan,
                    j.status
                FROM jadwal_pengurasan j
                JOIN kolam k ON j.id_kolam = k.id_kolam
                WHERE j.status = 'Belum'
                  AND j.tanggal >= CURRENT_DATE

                UNION ALL

                SELECT
                    'Pakan' AS jenis,
                    k.nama_kolam,
                    j.tanggal,
                    j.jam,
                    j.jenis_pakan || ' (' ||
                    j.jumlah_gram || ' gram)' AS keterangan,
                    j.status
                FROM jadwal_pakan j
                JOIN kolam k ON j.id_kolam = k.id_kolam
                WHERE j.status = 'Belum'
                  AND j.tanggal >= CURRENT_DATE

                ORDER BY tanggal ASC, jam ASC
                LIMIT 5";

            return Koneksi.AmbilData(sql);
        }
    }
}