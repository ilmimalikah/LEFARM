using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using LEFARM.Model;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcPemasukan : UserControl
    {
        private int idPemasukan = 0;

        private readonly PemasukanController pemasukanController;
        private readonly KolamController kolamController;

        public UcPemasukan()
        {
            InitializeComponent();

            pemasukanController = new PemasukanController();
            kolamController = new KolamController();

            btnTambah.Click += (s, e) => TambahData();
            btnUbah.Click += (s, e) => UbahData();
            btnHapus.Click += (s, e) => HapusData();
            btnBersihkan.Click += (s, e) => BersihkanForm();

            dgvPemasukan.CellClick += dgvPemasukan_CellClick;

            this.Load += UcPemasukan_Load;
        }

        private void UcPemasukan_Load(object sender, EventArgs e)
        {
            IsiComboKolam();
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
                    "Gagal memuat data kolam: " + ex.Message);
            }
        }

        private void TampilkanData()
        {
            try
            {
                DataTable tabel = pemasukanController.AmbilSemuaPemasukan();

                dgvPemasukan.DataSource = tabel;

                dgvPemasukan.Columns["id_pemasukan"].HeaderText = "ID";
                dgvPemasukan.Columns["id_kolam"].Visible = false;
                dgvPemasukan.Columns["nama_kolam"].HeaderText = "Kolam";
                dgvPemasukan.Columns["tanggal"].HeaderText = "Tanggal";
                dgvPemasukan.Columns["keterangan"].HeaderText = "Keterangan";
                dgvPemasukan.Columns["jumlah"].HeaderText = "Jumlah (Rp)";

                dgvPemasukan.Columns["tanggal"]
                    .DefaultCellStyle.Format = "dd/MM/yyyy";

                dgvPemasukan.Columns["jumlah"]
                    .DefaultCellStyle.Format = "N0";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menampilkan data: " + ex.Message);
            }
        }

        private bool ValidasiInput(
            out int idKolam,
            out decimal jumlah)
        {
            idKolam = 0;
            jumlah = 0;

            if (cmbKolam.SelectedIndex < 0 ||
                cmbKolam.SelectedValue == null ||
                cmbKolam.SelectedValue is DataRowView ||
                !int.TryParse(
                    cmbKolam.SelectedValue.ToString(),
                    out idKolam))
            {
                MessageBox.Show(
                    "Silakan pilih kolam terlebih dahulu.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKeterangan.Text))
            {
                MessageBox.Show("Keterangan wajib diisi.");
                txtKeterangan.Focus();
                return false;
            }

            if (!decimal.TryParse(
                txtJumlah.Text,
                NumberStyles.Number,
                CultureInfo.GetCultureInfo("id-ID"),
                out jumlah) || jumlah <= 0)
            {
                MessageBox.Show(
                    "Jumlah pemasukan tidak valid.");
                txtJumlah.Focus();
                return false;
            }

            return true;
        }

        private Pemasukan BuatPemasukanDariForm(
            int idKolam,
            decimal jumlah)
        {
            Pemasukan pemasukan = new Pemasukan(
                idKolam,
                dtpTanggal.Value.Date,
                txtKeterangan.Text.Trim(),
                jumlah
            );

            return pemasukan;
        }

        private void TambahData()
        {
            if (!ValidasiInput(out int idKolam, out decimal jumlah))
                return;

            try
            {
                Pemasukan pemasukan =
                    BuatPemasukanDariForm(idKolam, jumlah);

                // Polymorphism melalui class Transaksi
                Transaksi transaksi = pemasukan;

                pemasukanController.TambahPemasukan(pemasukan);

                MessageBox.Show(
                    transaksi.AmbilJenis() +
                    " berhasil ditambahkan."
                );

                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menambahkan data: " + ex.Message);
            }
        }

        private void UbahData()
        {
            if (idPemasukan == 0)
            {
                MessageBox.Show(
                    "Pilih data yang ingin diubah.");
                return;
            }

            if (!ValidasiInput(out int idKolam, out decimal jumlah))
                return;

            try
            {
                Pemasukan pemasukan =
                    BuatPemasukanDariForm(idKolam, jumlah);

                Transaksi transaksi = pemasukan;

                pemasukanController.UbahPemasukan(
                    idPemasukan,
                    pemasukan
                );

                MessageBox.Show(
                    transaksi.AmbilJenis() +
                    " berhasil diubah."
                );

                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengubah data: " + ex.Message);
            }
        }

        private void HapusData()
        {
            if (idPemasukan == 0)
            {
                MessageBox.Show(
                    "Pilih data yang ingin dihapus.");
                return;
            }

            DialogResult hasil = MessageBox.Show(
                "Yakin ingin menghapus data ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil != DialogResult.Yes)
                return;

            try
            {
                pemasukanController.HapusPemasukan(idPemasukan);

                MessageBox.Show(
                    "Data pemasukan berhasil dihapus.");

                TampilkanData();
                BersihkanForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal menghapus data: " + ex.Message);
            }
        }

        private void dgvPemasukan_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow baris = dgvPemasukan.Rows[e.RowIndex];

            idPemasukan = Convert.ToInt32(
                baris.Cells["id_pemasukan"].Value);

            cmbKolam.SelectedValue = Convert.ToInt32(
                baris.Cells["id_kolam"].Value);

            object nilaiTanggal = dgvPemasukan.Rows[e.RowIndex]
            .Cells["tanggal"].Value;
            if (nilaiTanggal is DateOnly tanggal)
            {
                dtpTanggal.Value = tanggal.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpTanggal.Value = Convert.ToDateTime(nilaiTanggal);
            }

            txtKeterangan.Text = Convert.ToString(
                baris.Cells["keterangan"].Value);

            txtJumlah.Text = Convert.ToDecimal(
                baris.Cells["jumlah"].Value)
                .ToString("N2", CultureInfo.GetCultureInfo("id-ID"));
        }

        private void BersihkanForm()
        {
            idPemasukan = 0;

            cmbKolam.SelectedIndex = -1;
            dtpTanggal.Value = DateTime.Today;

            txtKeterangan.Clear();
            txtJumlah.Clear();

            dgvPemasukan.ClearSelection();
        }
    }
}