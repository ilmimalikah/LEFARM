using System.Data;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class LaporanController
    {
        private readonly LaporanRepository repository;

        public LaporanController()
        {
            repository = new LaporanRepository();
        }

        public DataTable AmbilLaporan(int bulan, int tahun, int idKolam)
        {
            return repository.AmbilLaporan(bulan, tahun, idKolam);
        }

        public DataTable AmbilDetailPemasukan(int bulan, int tahun, int idKolam)
        {
            return repository.AmbilDetailPemasukan(bulan, tahun, idKolam);
        }

        public DataTable AmbilDetailPengeluaran(int bulan, int tahun, int idKolam)
        {
            return repository.AmbilDetailPengeluaran(bulan, tahun, idKolam);
        }

        public DataTable AmbilDetailPanen(int bulan, int tahun, int idKolam)
        {
            return repository.AmbilDetailPanen(bulan, tahun, idKolam);
        }
    }
}