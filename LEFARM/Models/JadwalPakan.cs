using System;

namespace LEFARM.Model
{
    public class JadwalPakan : Jadwal
    {
        private string namaKolam = "";
        private string jenisPakan = "";
        private int jumlahGram;

        public string NamaKolam
        {
            get { return namaKolam; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama kolam wajib diisi.");

                namaKolam = value.Trim();
            }
        }

        public string StatusKerja
        {
            get { return Status; }
            set { Status = value; }
        }

        public string JenisPakan
        {
            get { return jenisPakan; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Jenis pakan wajib diisi.");

                jenisPakan = value.Trim();
            }
        }

        public int JumlahGram
        {
            get { return jumlahGram; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Jumlah pakan harus lebih dari 0 gram.");

                jumlahGram = value;
            }
        }

        public override string AmbilJenis()
        {
            return "Pakan";
        }

        public override string Ringkasan()
        {
            return "Pemberian pakan " + NamaKolam +
                   ": " + JenisPakan +
                   " sebanyak " + JumlahGram +
                   " gram (" + StatusKerja + ")";
        }
    }
}
