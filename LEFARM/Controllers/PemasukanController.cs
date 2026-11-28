using System.Data;
using LEFARM.Model;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class PemasukanController
    {
        private readonly PemasukanRepository repository;

        public PemasukanController()
        {
            repository = new PemasukanRepository();
        }

        public DataTable AmbilSemuaPemasukan()
        {
            return repository.AmbilSemua();
        }

        public void TambahPemasukan(Pemasukan pemasukan)
        {
            repository.Tambah(pemasukan);
        }

        public void UbahPemasukan(int idPemasukan, Pemasukan pemasukan)
        {
            repository.Ubah(idPemasukan, pemasukan);
        }

        public void HapusPemasukan(int idPemasukan)
        {
            repository.Hapus(idPemasukan);
        }
    }
}