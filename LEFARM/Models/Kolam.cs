
namespace LEFARM.Model
{
    public class Kolam
    {
        private int idKolam;
        private string namaKolam = "";
        private decimal panjang;
        private decimal lebar;

        public Kolam()
        {
        }

        public Kolam(string namaKolam, decimal panjang, decimal lebar)
        {
            NamaKolam = namaKolam;
            Panjang = panjang;
            Lebar = lebar;
        }

        public int IdKolam
        {
            get { return idKolam; }
            set { idKolam = value; }
        }

        public string NamaKolam
        {
            get { return namaKolam; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new System.ArgumentException("Nama kolam tidak boleh kosong.");

                namaKolam = value.Trim();
            }
        }

        public decimal Panjang
        {
            get { return panjang; }
            set
            {
                if (value <= 0)
                    throw new System.ArgumentException("Panjang kolam harus lebih dari 0.");

                panjang = value;
            }
        }

        public decimal Lebar
        {
            get { return lebar; }
            set
            {
                if (value <= 0)
                    throw new System.ArgumentException("Lebar kolam harus lebih dari 0.");

                lebar = value;
            }
        }

        public decimal Luas
        {
            get { return panjang * lebar; }
        }
    }
}
