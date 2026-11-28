using System.Data;
using LEFARM.Model;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class PanenController
    {
        private readonly PanenRepository repository;

        public PanenController()
        {
            repository = new PanenRepository();
        }

        public DataTable AmbilSemuaPanen()
        {
            return repository.AmbilSemua();
        }

        public void TambahPanen(Panen panen)
        {
            repository.Tambah(panen);
        }

        public void UbahPanen(int idPanen, Panen panen)
        {
            repository.Ubah(idPanen, panen);
        }

        public void HapusPanen(int idPanen)
        {
            repository.Hapus(idPanen);
        }
    }
}