using System.Data;
using LEFARM.Repositories;

namespace LEFARM.Controllers
{
    public class DashboardController
    {
        private readonly DashboardRepository repository;

        public DashboardController()
        {
            repository = new DashboardRepository();
        }

        public DataTable AmbilRingkasan()
        {
            return repository.AmbilRingkasan();
        }

        public DataTable AmbilJadwalMendatang()
        {
            return repository.AmbilJadwalMendatang();
        }
    }
}