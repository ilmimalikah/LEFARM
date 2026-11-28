using System;

namespace LEFARM.Model
{
    public class Pengeluaran : Transaksi
    {
        private string kategori = "";

        public Pengeluaran(
            int idKolam,
            DateTime tanggal,
            string keterangan,
            decimal jumlah,
            string kategori)
        {
            IdKolam = idKolam;
            Tanggal = tanggal;
            Keterangan = keterangan;
            Jumlah = jumlah;
            Kategori = kategori;
        }

        public string Kategori
        {
            get { return kategori; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Kategori pengeluaran wajib dipilih.");

                kategori = value.Trim();
            }
        }

        public override decimal HitungNilai()
        {
            return Jumlah;
        }

        public override string AmbilJenis()
        {
            return "Pengeluaran";
        }
    }
}