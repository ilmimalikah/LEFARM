
using System;

namespace LEFARM.Model
{
    public class JadwalPengurasan : Jadwal
    {
        private string namaKolam = "";
        private string keterangan = "";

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

        public string Keterangan
        {
            get { return keterangan; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Keterangan wajib diisi.");

                keterangan = value.Trim();
            }
        }

        public override string AmbilJenis()
        {
            return "Pengurasan";
        }

        public override string Ringkasan()
        {
            return "Pengurasan " + NamaKolam + ": " +
                   Keterangan + " (" + StatusKerja + ")";
        }
    }
}
