using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcBeranda : UserControl
    {
        private CultureInfo idr = new CultureInfo("id-ID");

        private readonly DashboardController dashboardController;

        public UcBeranda()
        {
            InitializeComponent();

            dashboardController = new DashboardController();

            this.Load += UcBeranda_Load;
        }

        private void UcBeranda_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            TampilkanRingkasan();
            TampilkanJadwal();
        }

        private string FormatRupiah(decimal angka)
        {
            return "Rp " + angka.ToString("N0", idr);
        }

        private void TampilkanRingkasan()
        {
            try
            {
                DataTable tabel =
                    dashboardController.AmbilRingkasan();

                if (tabel.Rows.Count == 0)
                    return;

                decimal pemasukan = Convert.ToDecimal(
                    tabel.Rows[0]["total_pemasukan"]);

                decimal hasilPanen = Convert.ToDecimal(
                    tabel.Rows[0]["total_pendapatan_panen"]);

                decimal pengeluaran = Convert.ToDecimal(
                    tabel.Rows[0]["total_pengeluaran"]);

                decimal beratPanen = Convert.ToDecimal(
                    tabel.Rows[0]["total_berat_panen"]);

                decimal totalPemasukan = pemasukan + hasilPanen;

                lblTotalPemasukan.Text =
                    FormatRupiah(totalPemasukan);

                lblTotalPengeluaran.Text =
                    FormatRupiah(pengeluaran);

                lblLabaBersih.Text =
                    FormatRupiah(totalPemasukan - pengeluaran);

                lblTotalPanen.Text =
                    beratPanen.ToString("N0", idr) + " kg";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengambil data: " + ex.Message);
            }
        }

        private void TampilkanJadwal()
        {
            try
            {
                dgvJadwal.DataSource =
                    dashboardController.AmbilJadwalMendatang();

                dgvJadwal.Columns["tanggal"].HeaderText =
                    "Tanggal";

                dgvJadwal.Columns["jenis"].HeaderText =
                    "Jenis";

                dgvJadwal.Columns["nama_kolam"].HeaderText =
                    "Kolam";

                dgvJadwal.Columns["keterangan"].HeaderText =
                    "Keterangan";

                dgvJadwal.Columns["status"].Visible = false;

                dgvJadwal.Columns["jam"].HeaderText =
                    "Jam";

                dgvJadwal.Columns["tanggal"].DefaultCellStyle.Format =
                    "dd/MM/yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengambil data jadwal: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}