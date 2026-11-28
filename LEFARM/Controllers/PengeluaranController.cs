using System.Data;
using LEFARM.Model;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class PengeluaranController
    {
        private readonly PengeluaranRepository repository;

        public PengeluaranController()
        {
            repository = new PengeluaranRepository();
        }

        public DataTable AmbilSemuaPengeluaran()
        {
            return repository.AmbilSemua();
        }

        public void TambahPengeluaran(Pengeluaran pengeluaran)
        {
            repository.Tambah(pengeluaran);
        }

        public void UbahPengeluaran(int idPengeluaran, Pengeluaran pengeluaran)
        {
            repository.Ubah(idPengeluaran, pengeluaran);
        }

        public void HapusPengeluaran(int idPengeluaran)
        {
            repository.Hapus(idPengeluaran);
        }
    }
}