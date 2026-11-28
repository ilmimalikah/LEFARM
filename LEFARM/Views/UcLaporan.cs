using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.IO;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcLaporan : UserControl
    {
        private PrintDocument dokumenCetak = new PrintDocument();

        private decimal totalPemasukan = 0;
        private decimal totalPengeluaran = 0;
        private decimal totalLabaRugi = 0;

        private bool laporanSudahDitampilkan = false;

        private readonly LaporanController laporanController;
        private readonly KolamController kolamController;

        public UcLaporan()
        {
            InitializeComponent();

            laporanController = new LaporanController();
            kolamController = new KolamController();

            Load += UcLaporan_Load;
            btnTampilkan.Click += btnTampilkan_Click;
            btnCetak.Click += btnCetak_Click;
            btnEksporExcel.Click += btnEksporExcel_Click;

            dokumenCetak.PrintPage += dokumenCetak_PrintPage;
        }

        private void lblJudulPemasukan_Click(object? sender, EventArgs e)
        {
        }

        private void UcLaporan_Load(object? sender, EventArgs e)
        {
            try
            {
                AturBulan();
                AturKolam();

                totalPemasukan = 0;
                totalPengeluaran = 0;
                totalLabaRugi = 0;
                laporanSudahDitampilkan = false;

                lblNominalPemasukan.Text = FormatRupiah(0);
                lblNominalPengeluaran.Text = FormatRupiah(0);
                lblNominalLabaRugi.Text = FormatRupiah(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat laporan: " + ex.Message,
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AturBulan()
        {
            cmbBulan.Items.Clear();

            for (int i = 1; i <= 12; i++)
            {
                string namaBulan = CultureInfo
                    .GetCultureInfo("id-ID")
                    .DateTimeFormat.GetMonthName(i);

                cmbBulan.Items.Add(
                    CultureInfo.GetCultureInfo("id-ID")
                    .TextInfo.ToTitleCase(namaBulan)
                );
            }

            cmbBulan.SelectedIndex = DateTime.Now.Month - 1;
        }

        private void AturKolam()
        {
            DataTable data = kolamController.AmbilSemuaKolam();

            cmbKolam.Items.Clear();

            cmbKolam.Items.Add(new PilihanKolam
            {
                Id = 0,
                Nama = "Semua Kolam"
            });

            foreach (DataRow row in data.Rows)
            {
                cmbKolam.Items.Add(new PilihanKolam
                {
                    Id = Convert.ToInt32(row["id_kolam"]),
                    Nama = row["nama_kolam"]?.ToString() ?? ""
                });
            }

            cmbKolam.DisplayMember = "Nama";
            cmbKolam.SelectedIndex = 0;
        }

        private void btnTampilkan_Click(object? sender, EventArgs e)
        {
            TampilkanLaporan();
        }

        private void TampilkanLaporan()
        {
            if (cmbBulan.SelectedIndex < 0 ||
                cmbKolam.SelectedItem == null)
            {
                MessageBox.Show("Silakan pilih bulan dan kolam.");
                return;
            }

            int bulan = cmbBulan.SelectedIndex + 1;
            int tahun = DateTime.Now.Year;

            int idKolam =
                ((PilihanKolam)cmbKolam.SelectedItem).Id;

            try
            {
                DataTable data = laporanController.AmbilLaporan(
                    bulan,
                    tahun,
                    idKolam
                );

                if (data.Rows.Count == 0)
                {
                    totalPemasukan = 0;
                    totalPengeluaran = 0;
                }
                else
                {
                    DataRow row = data.Rows[0];

                    decimal pemasukan = Convert.ToDecimal(
                        row["total_pemasukan"]);

                    decimal hasilPanen = Convert.ToDecimal(
                        row["total_pendapatan_panen"]);

                    totalPengeluaran = Convert.ToDecimal(
                        row["total_pengeluaran"]);

                    totalPemasukan = pemasukan + hasilPanen;
                }

                totalLabaRugi =
                    totalPemasukan - totalPengeluaran;

                lblNominalPemasukan.Text =
                    FormatRupiah(totalPemasukan);

                lblNominalPengeluaran.Text =
                    FormatRupiah(totalPengeluaran);

                lblNominalLabaRugi.Text =
                    FormatRupiah(totalLabaRugi);

                laporanSudahDitampilkan = true;
            }
            catch (Exception ex)
            {
                laporanSudahDitampilkan = false;

                MessageBox.Show(
                    "Gagal menampilkan laporan: " + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private string FormatRupiah(decimal angka)
        {
            return "Rp " + angka.ToString(
                "N0",
                CultureInfo.GetCultureInfo("id-ID")
            );
        }

        private string NamaBulanTerpilih()
        {
            if (cmbBulan.SelectedItem == null)
                return "";

            return cmbBulan.SelectedItem.ToString() ?? "";
        }

        private string NamaKolamTerpilih()
        {
            if (cmbKolam.SelectedItem == null)
                return "";

            return ((PilihanKolam)cmbKolam.SelectedItem).Nama;
        }

        private void btnCetak_Click(object? sender, EventArgs e)
        {
            if (!laporanSudahDitampilkan)
            {
                MessageBox.Show(
                    "Silakan tampilkan laporan terlebih dahulu.");
                return;
            }

            using (PrintPreviewDialog preview =
                new PrintPreviewDialog())
            {
                preview.Document = dokumenCetak;
                preview.WindowState = FormWindowState.Maximized;
                preview.ShowDialog();
            }
        }

        private void dokumenCetak_PrintPage(
            object? sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            using (Font fontJudul =
                new Font("Arial", 16, FontStyle.Bold))
            using (Font fontSubjudul =
                new Font("Arial", 11, FontStyle.Bold))
            using (Font fontIsi =
                new Font("Arial", 11, FontStyle.Regular))
            {
                float posisiY = 60;
                float posisiX = 60;

                g.DrawString(
                    "LAPORAN KEUANGAN LEFARM",
                    fontJudul,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                posisiY += 45;

                g.DrawString(
                    "Periode: " + NamaBulanTerpilih() +
                    " " + DateTime.Now.Year,
                    fontIsi,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                posisiY += 25;

                g.DrawString(
                    "Kolam: " + NamaKolamTerpilih(),
                    fontIsi,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                posisiY += 45;

                g.DrawString(
                    "RINGKASAN KEUANGAN",
                    fontSubjudul,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                posisiY += 35;

                g.DrawString(
                    "Total Pemasukan",
                    fontIsi,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                g.DrawString(
                    FormatRupiah(totalPemasukan),
                    fontIsi,
                    Brushes.Black,
                    posisiX + 220,
                    posisiY
                );

                posisiY += 30;

                g.DrawString(
                    "Total Pengeluaran",
                    fontIsi,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                g.DrawString(
                    FormatRupiah(totalPengeluaran),
                    fontIsi,
                    Brushes.Black,
                    posisiX + 220,
                    posisiY
                );

                posisiY += 30;

                g.DrawString(
                    "Laba / Rugi",
                    fontSubjudul,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );

                g.DrawString(
                    FormatRupiah(totalLabaRugi),
                    fontSubjudul,
                    Brushes.Black,
                    posisiX + 220,
                    posisiY
                );

                posisiY += 60;

                g.DrawString(
                    "Dicetak pada: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                    fontIsi,
                    Brushes.Black,
                    posisiX,
                    posisiY
                );
            }

            e.HasMorePages = false;
        }

        private void btnEksporExcel_Click(
            object? sender,
            EventArgs e)
        {
            if (!laporanSudahDitampilkan)
            {
                MessageBox.Show(
                    "Silakan tampilkan laporan terlebih dahulu.");
                return;
            }

            using (SaveFileDialog simpan = new SaveFileDialog())
            {
                simpan.Filter = "File Excel CSV (*.csv)|*.csv";
                simpan.FileName = "Laporan_Keuangan.csv";

                if (simpan.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder isi = new StringBuilder();

                    isi.AppendLine("LAPORAN KEUANGAN LEFARM");

                    isi.AppendLine(
                        "Periode," +
                        CSV(NamaBulanTerpilih() + " " +
                        DateTime.Now.Year)
                    );

                    isi.AppendLine(
                        "Kolam," + CSV(NamaKolamTerpilih())
                    );

                    isi.AppendLine();
                    isi.AppendLine("Keterangan,Nominal");

                    isi.AppendLine(
                        "Total Pemasukan," + CSV(totalPemasukan)
                    );

                    isi.AppendLine(
                        "Total Pengeluaran," + CSV(totalPengeluaran)
                    );

                    isi.AppendLine(
                        "Laba / Rugi," + CSV(totalLabaRugi)
                    );

                    File.WriteAllText(
                        simpan.FileName,
                        isi.ToString(),
                        new UTF8Encoding(true)
                    );

                    MessageBox.Show(
                        "Laporan berhasil diekspor.",
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private string CSV(object? nilai)
        {
            string teks = nilai?.ToString() ?? "";

            return "\"" + teks.Replace("\"", "\"\"") + "\"";
        }

        private class PilihanKolam
        {
            public int Id { get; set; }
            public string Nama { get; set; } = "";

            public override string ToString()
            {
                return Nama;
            }
        }
    }
}