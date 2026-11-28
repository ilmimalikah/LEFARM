using System.Data;
using LEFARM.Model;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class JadwalPengurasanController
    {
        private readonly JadwalPengurasanRepository repository;

        public JadwalPengurasanController()
        {
            repository = new JadwalPengurasanRepository();
        }

        public DataTable AmbilSemuaJadwal()
        {
            return repository.AmbilSemua();
        }

        public void TambahJadwal(JadwalPengurasan jadwal)
        {
            repository.Tambah(jadwal);
        }

        public void UbahJadwal(int idJadwal, JadwalPengurasan jadwal)
        {
            repository.Ubah(idJadwal, jadwal);
        }

        public void HapusJadwal(int idJadwal)
        {
            repository.Hapus(idJadwal);
        }
    }
}