using System.Data;
using LEFARM.Model;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class JadwalPakanController
    {
        private readonly JadwalPakanRepository repository;

        public JadwalPakanController()
        {
            repository = new JadwalPakanRepository();
        }

        public DataTable AmbilSemuaJadwal()
        {
            return repository.AmbilSemua();
        }

        public void TambahJadwal(JadwalPakan jadwal)
        {
            repository.Tambah(jadwal);
        }

        public void UbahJadwal(int idJadwal, JadwalPakan jadwal)
        {
            repository.Ubah(idJadwal, jadwal);
        }

        public void HapusJadwal(int idJadwal)
        {
            repository.Hapus(idJadwal);
        }
    }
}