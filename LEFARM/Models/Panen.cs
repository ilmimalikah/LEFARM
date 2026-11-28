using System;

namespace LEFARM.Model
{
    public class Panen : Transaksi
    {
        private int idPanen;
        private decimal beratKg;
        private decimal hargaPerKg;

        public Panen()
        {
        }

        public Panen(
            int idKolam,
            DateTime tanggal,
            decimal beratKg,
            decimal hargaPerKg)
        {
            IdKolam = idKolam;
            Tanggal = tanggal;
            BeratKg = beratKg;
            HargaPerKg = hargaPerKg;
        }

        public int IdPanen
        {
            get { return idPanen; }
            set { idPanen = value; }
        }

        public decimal BeratKg
        {
            get { return beratKg; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Berat panen harus lebih dari 0.");

                beratKg = value;
            }
        }

        public decimal HargaPerKg
        {
            get { return hargaPerKg; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Harga per kg harus lebih dari 0.");

                hargaPerKg = value;
            }
        }

        public decimal TotalHarga
        {
            get { return HitungNilai(); }
        }

        public override decimal HitungNilai()
        {
            return BeratKg * HargaPerKg;
        }

        public override string AmbilJenis()
        {
            return "Panen";
        }
    }
}