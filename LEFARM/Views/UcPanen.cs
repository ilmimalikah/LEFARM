using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using LEFARM.Model;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcPanen : UserControl
    {
        private readonly PanenController panenController;
        private readonly KolamController kolamController;

        public UcPanen()
        {
            InitializeComponent();

            panenController = new PanenController();
            kolamController = new KolamController();

            dgvPanen.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 9);
            dgvPanen.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Arial", 10);

            txtBeratKg.TextChanged += HitungTotalHarga;
            txtHargaPerKg.TextChanged += HitungTotalHarga;

            btnTambah.Click += btnTambah_Click;
            btnUbah.Click += btnUbah_Click;
            btnHapus.Click += btnHapus_Click;
            btnBersihkan.Click += btnBersihkan_Click;

            dgvPanen.CellClick += dgvPanen_CellClick;

            IsiComboKolam();
            TampilkanData();
        }

        private void IsiComboKolam()
        {
            try
            {
                DataTable tabel = kolamController.AmbilSemuaKolam();

                cmbKolam.DataSource = null;
                cmbKolam.DisplayMember = "nama_kolam";
                cmbKolam.ValueMember = "id_kolam";
                cmbKolam.DataSource = tabel;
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
                DataTable tabel = panenController.AmbilSemuaPanen();

                dgvPanen.AutoGenerateColumns = false;
                dgvPanen.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dgvPanen.MultiSelect = false;
                dgvPanen.AllowUserToAddRows = false;

                colIdPanen.DataPropertyName = "id_panen";
                colKolam.DataPropertyName = "nama_kolam";
                colTanggalPanen.DataPropertyName = "tanggal_panen";
                colBeratKg.DataPropertyName = "berat_kg";
                colHargaPerKg.DataPropertyName = "harga_per_kg";
                colTotalHarga.DataPropertyName = "total_harga";

                dgvPanen.DataSource = tabel;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan data panen: " + ex.Message);
            }
        }

        private void HitungTotalHarga(object sender, EventArgs e)
        {
            if (decimal.TryParse(
                    txtBeratKg.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal berat) &&
                decimal.TryParse(
                    txtHargaPerKg.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal harga))
            {
                txtTotalHarga.Text =
                    (berat * harga).ToString(
                        "N2",
                        CultureInfo.CurrentCulture);
            }
            else
            {
                txtTotalHarga.Clear();
            }
        }

        private bool ValidasiInput()
        {
            if (cmbKolam.SelectedIndex < 0 ||
                cmbKolam.SelectedValue == null ||
                cmbKolam.SelectedValue is DataRowView)
            {
                MessageBox.Show("Pilih kolam terlebih dahulu.");
                cmbKolam.Focus();
                return false;
            }

            if (!decimal.TryParse(
                txtBeratKg.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal berat) || berat <= 0)
            {
                MessageBox.Show("Masukkan berat panen yang benar.");
                txtBeratKg.Focus();
                return false;
            }

            if (!decimal.TryParse(
                txtHargaPerKg.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal harga) || harga <= 0)
            {
                MessageBox.Show("Masukkan harga per kg yang benar.");
                txtHargaPerKg.Focus();
                return false;
            }

            return true;
        }

        private Panen BuatObjekPanen()
        {
            decimal berat = decimal.Parse(
                txtBeratKg.Text,
                CultureInfo.CurrentCulture);

            decimal harga = decimal.Parse(
                txtHargaPerKg.Text,
                CultureInfo.CurrentCulture);

            return new Panen(
                Convert.ToInt32(cmbKolam.SelectedValue),
                dtpTanggalPanen.Value.Date,
                berat,
                harga);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (!ValidasiInput()) return;

            try
            {
                Panen panen = BuatObjekPanen();

                Transaksi transaksi = panen;

                panenController.TambahPanen(panen);

                MessageBox.Show(
                    transaksi.AmbilJenis() +
                    " berhasil ditambahkan.");

                BersihkanInput();
                TampilkanData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menambahkan data: " + ex.Message);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dgvPanen.CurrentRow == null)
            {
                MessageBox.Show("Pilih data yang ingin diubah.");
                return;
            }

            if (!ValidasiInput()) return;

            try
            {
                int idPanen = Convert.ToInt32(
                    dgvPanen.CurrentRow.Cells["colIdPanen"].Value);

                Panen panen = BuatObjekPanen();

                Transaksi transaksi = panen;

                panenController.UbahPanen(idPanen, panen);

                MessageBox.Show(
                    transaksi.AmbilJenis() + " berhasil diubah.");

                BersihkanInput();
                TampilkanData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengubah data: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvPanen.CurrentRow == null)
            {
                MessageBox.Show("Pilih data yang ingin dihapus.");
                return;
            }

            DialogResult hasil = MessageBox.Show(
                "Yakin ingin menghapus data panen ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (hasil != DialogResult.Yes) return;

            try
            {
                int idPanen = Convert.ToInt32(
                    dgvPanen.CurrentRow.Cells["colIdPanen"].Value);

                panenController.HapusPanen(idPanen);

                MessageBox.Show("Data panen berhasil dihapus.");

                BersihkanInput();
                TampilkanData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus data: " + ex.Message);
            }
        }

        private void dgvPanen_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow baris = dgvPanen.Rows[e.RowIndex];

                DataRowView data = baris.DataBoundItem as DataRowView;

                if (data != null)
                {
                    cmbKolam.SelectedValue = data["id_kolam"];
                }

                object nilaiTanggal = baris.Cells["colTanggalPanen"].Value;

                if (nilaiTanggal is DateOnly tanggal)
                {
                    dtpTanggalPanen.Value = tanggal.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    dtpTanggalPanen.Value = Convert.ToDateTime(nilaiTanggal);
                }

                txtBeratKg.Text = Convert.ToDecimal(
                    baris.Cells["colBeratKg"].Value
                ).ToString(CultureInfo.CurrentCulture);

                txtHargaPerKg.Text = Convert.ToDecimal(
                    baris.Cells["colHargaPerKg"].Value
                ).ToString(CultureInfo.CurrentCulture);

                txtTotalHarga.Text = Convert.ToDecimal(
                    baris.Cells["colTotalHarga"].Value
                ).ToString("N2", CultureInfo.CurrentCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memilih data: " + ex.Message);
            }
        }

        private void BersihkanInput()
        {
            cmbKolam.SelectedIndex = -1;
            dtpTanggalPanen.Value = DateTime.Today;

            txtBeratKg.Clear();
            txtHargaPerKg.Clear();
            txtTotalHarga.Clear();

            dgvPanen.ClearSelection();
            dgvPanen.CurrentCell = null;
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanInput();
        }

        private void lblTanggalPanen_Click(object sender, EventArgs e) { }
        private void lblDataPanen_Click(object sender, EventArgs e) { }
        private void lblTotalHarga_Click(object sender, EventArgs e) { }
        private void dgvPanen_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblBeratKg_Click(object sender, EventArgs e) { }
        private void UcPanen_Load(object sender, EventArgs e) { }
    }
}