using System;
using System.Windows.Forms;
using LEFARM.Database;

namespace LEFARM
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            if (!Koneksi.TesKoneksi())
            {
                MessageBox.Show(
                    "Koneksi database gagal. Aplikasi tidak dapat dijalankan."
                );
                return;
            }

            Application.Run(new FormUtama());
        }
    }
}