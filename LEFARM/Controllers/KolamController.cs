using System;
using System.Data;
using LEFARM.Model;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class KolamController
    {
        private readonly KolamRepository repository;

        public KolamController()
        {
            repository = new KolamRepository();
        }

        public DataTable AmbilSemuaKolam()
        {
            return repository.AmbilSemua();
        }

        public void TambahKolam(Kolam kolam)
        {
            repository.Tambah(kolam);
        }

        public void UbahKolam(Kolam kolam)
        {
            repository.Ubah(kolam);
        }

        public void HapusKolam(int idKolam)
        {
            repository.Hapus(idKolam);
        }
    }
}