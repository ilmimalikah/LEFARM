using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using LEFARM.Model;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcPengeluaran : UserControl
    {
        private int idPengeluaran = 0;

        private readonly PengeluaranController pengeluaranController;
        private readonly KolamController kolamController;

        public UcPengeluaran()
        {
            InitializeComponent();

            pengeluaranController = new PengeluaranController();
            kolamController = new KolamController();

            btnTambah.Click += btnTambah_Click;
            btnUbah.Click += btnUbah_Click;
            btnHapus.Click += btnHapus_Click;
            btnBersihkan.Click += btnBersihkan_Click;
            dgvPengeluaran.CellClick += dgvPengeluaran_CellClick;
            this.Load += UcPengeluaran_Load;
        }

        private void UcPengeluaran_Load(object sender, EventArgs e)
        {
            IsiComboKolam();

            cmbKategori.Items.Clear();
            cmbKategori.Items.AddRange(new object[]
            {
                "Pakan",
                "Bibit",
                "Obat",
                "Lainnya"
            });

            cmbKategori.SelectedIndex = -1;

            TampilkanData();
            BersihkanForm();
        }

        private void IsiComboKolam()
        {
            try
            {
                DataTable tabel = kolamController.AmbilSemuaKolam();

                cmbKolam.DataSource = tabel;
                cmbKolam.DisplayMember = "nama_kolam";
                cmbKolam.ValueMember = "id_kolam";
                cmbKolam.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengambil data kolam: " + ex.Message);
            }
        }

        private void TampilkanData()
        {
            try
            {
                dgvPengeluaran.DataSource =
                    pengeluaranController.AmbilSemuaPengeluaran();

                if (dgvPengeluaran.Columns.Contains("id_kolam"))
                    dgvPengeluaran.Columns["id_kolam"].Visible = false;

                if (dgvPengeluaran.Columns.Contains("id_pengeluaran"))
                {
                    dgvPengeluaran.Columns["id_pengeluaran"].HeaderText = "ID";
                }

                if (dgvPengeluaran.Columns.Contains("nama_kolam"))
                {
                    dgvPengeluaran.Columns["nama_kolam"].HeaderText = "Kolam";
                }

                if (dgvPengeluaran.Columns.Contains("tanggal"))
                {
                    dgvPengeluaran.Columns["tanggal"].HeaderText = "Tanggal";
                    dgvPengeluaran.Columns["tanggal"].DefaultCellStyle.Format =
                        "dd/MM/yyyy";
                }

                if (dgvPengeluaran.Columns.Contains("kategori"))
                {
                    dgvPengeluaran.Columns["kategori"].HeaderText = "Kategori";
                }

                if (dgvPengeluaran.Columns.Contains("keterangan"))
                {
                    dgvPengeluaran.Columns["keterangan"].HeaderText =
                        "Keterangan";
                }

                if (dgvPengeluaran.Columns.Contains("jumlah"))
                {
                    dgvPengeluaran.Columns["jumlah"].HeaderText = "Jumlah (Rp)";
                    dgvPengeluaran.Columns["jumlah"].DefaultCellStyle.Format =
                        "N2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan pengeluaran: " + ex.Message);
            }
        }

        private bool ValidasiInput()
        {
            if (cmbKolam.SelectedIndex < 0 ||
                cmbKolam.SelectedValue == null ||
                cmbKolam.SelectedValue is DataRowView)
            {
                MessageBox.Show("Pilih kolam terlebih dahulu.");
                return false;
            }

            if (cmbKategori.SelectedIndex < 0)
            {
                MessageBox.Show("Pilih kategori pengeluaran.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKeterangan.Text))
            {
                MessageBox.Show("Keterangan wajib diisi.");
                txtKeterangan.Focus();
                return false;
            }

            decimal jumlah;

            if (!decimal.TryParse(
                txtJumlah.Text,
                NumberStyles.Number,
                CultureInfo.GetCultureInfo("id-ID"),
                out jumlah) || jumlah <= 0)
            {
                MessageBox.Show(
                    "Masukkan jumlah yang valid dan lebih dari nol.");
                txtJumlah.Focus();
                return false;
            }

            return true;
        }

        private Pengeluaran BuatObjekPengeluaran()
        {
            decimal jumlah = decimal.Parse(
                txtJumlah.Text,
                CultureInfo.GetCultureInfo("id-ID"));

            return new Pengeluaran(
                Convert.ToInt32(cmbKolam.SelectedValue),
                dtpTanggal.Value.Date,
                txtKeterangan.Text.Trim(),
                jumlah,
                cmbKategori.Text
            );
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!ValidasiInput()) return;

            try
            {
                Pengeluaran pengeluaran = BuatObjekPengeluaran();

                Transaksi transaksi = pengeluaran;

                pengeluaranController.TambahPengeluaran(pengeluaran);

                MessageBox.Show(
                    transaksi.AmbilJenis() + " berhasil ditambahkan.");

                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menambahkan data: " + ex.Message);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (idPengeluaran == 0)
            {
                MessageBox.Show("Pilih data yang ingin diubah.");
                return;
            }

            if (!ValidasiInput()) return;

            try
            {
                Pengeluaran pengeluaran = BuatObjekPengeluaran();

                Transaksi transaksi = pengeluaran;

                pengeluaranController.UbahPengeluaran(
                    idPengeluaran,
                    pengeluaran);

                MessageBox.Show(
                    transaksi.AmbilJenis() + " berhasil diubah.");

                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengubah data: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (idPengeluaran == 0)
            {
                MessageBox.Show("Pilih data yang ingin dihapus.");
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Yakin ingin menghapus data ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes) return;

            try
            {
                pengeluaranController.HapusPengeluaran(idPengeluaran);

                MessageBox.Show(
                    "Data pengeluaran berhasil dihapus.");

                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus data: " + ex.Message);
            }
        }

        private void dgvPengeluaran_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow baris =
                dgvPengeluaran.Rows[e.RowIndex];

            idPengeluaran = Convert.ToInt32(
                baris.Cells["id_pengeluaran"].Value);

            cmbKolam.SelectedValue = Convert.ToInt32(
                baris.Cells["id_kolam"].Value);

            object nilaiTanggal = dgvPengeluaran.Rows[e.RowIndex]
            .Cells["tanggal"].Value;

            if (nilaiTanggal is DateOnly tanggal)
            {
                dtpTanggal.Value = tanggal.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpTanggal.Value = Convert.ToDateTime(nilaiTanggal);
            }

            cmbKategori.Text =
                baris.Cells["kategori"].Value.ToString();

            txtKeterangan.Text =
                baris.Cells["keterangan"].Value.ToString();

            txtJumlah.Text = Convert.ToDecimal(
                baris.Cells["jumlah"].Value
            ).ToString("0.##", CultureInfo.GetCultureInfo("id-ID"));
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        private void BersihkanForm()
        {
            idPengeluaran = 0;

            cmbKolam.SelectedIndex = -1;
            cmbKategori.SelectedIndex = -1;

            dtpTanggal.Value = DateTime.Today;

            txtKeterangan.Clear();
            txtJumlah.Clear();

            dgvPengeluaran.ClearSelection();
        }

        private void dgvPengeluaran_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }
    }
}