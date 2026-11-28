using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Npgsql;
using LEFARM.Model;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcKolam : UserControl
    {
        private int idTerpilih = 0;
        private readonly KolamController controller;

        public UcKolam()
        {
            InitializeComponent();

            controller = new KolamController();

            this.Load += UcKolam_Load;

            btnTambah.Click += btnTambah_Click;
            btnUbah.Click += btnUbah_Click;
            btnHapus.Click += btnHapus_Click;
            btnBersihkan.Click += btnBersihkan_Click;

            dgvKolam.CellClick += dgvKolam_CellClick;

            txtPanjang.TextChanged += HitungLuas;
            txtLebar.TextChanged += HitungLuas;
        }

        private void UcKolam_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            TampilkanData();
        }

        private void TampilkanData()
        {
            try
            {
                dgvKolam.DataSource = controller.AmbilSemuaKolam();

                dgvKolam.Columns["id_kolam"].HeaderText = "ID";
                dgvKolam.Columns["nama_kolam"].HeaderText = "Nama Kolam";
                dgvKolam.Columns["panjang"].HeaderText = "Panjang (m)";
                dgvKolam.Columns["lebar"].HeaderText = "Lebar (m)";
                dgvKolam.Columns["luas"].HeaderText = "Luas (m²)";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal mengambil data kolam: " + ex.Message);
            }
        }

        private void HitungLuas(object sender, EventArgs e)
        {
            if (CobaParseDecimal(txtPanjang.Text, out decimal panjang) &&
                CobaParseDecimal(txtLebar.Text, out decimal lebar) &&
                panjang > 0 && lebar > 0)
            {
                decimal luas = panjang * lebar;

                lblLuas.Text = "Luas: " +
                    luas.ToString("0.##") + " m²";
            }
            else
            {
                lblLuas.Text = "Luas: 0 m²";
            }
        }

        private bool CobaParseDecimal(string teks, out decimal nilai)
        {
            teks = teks.Trim();

            if (decimal.TryParse(
                teks,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out nilai))
            {
                return true;
            }

            return decimal.TryParse(
                teks,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out nilai);
        }

        private Kolam BuatKolamDariForm()
        {
            if (!CobaParseDecimal(txtPanjang.Text, out decimal panjang))
                throw new ArgumentException("Panjang kolam harus berupa angka.");

            if (!CobaParseDecimal(txtLebar.Text, out decimal lebar))
                throw new ArgumentException("Lebar kolam harus berupa angka.");

            Kolam kolam = new Kolam(
                txtNamaKolam.Text,
                panjang,
                lebar
            );

            kolam.IdKolam = idTerpilih;

            return kolam;
        }

        private void BersihkanForm()
        {
            idTerpilih = 0;

            txtNamaKolam.Clear();
            txtPanjang.Clear();
            txtLebar.Clear();

            lblLuas.Text = "Luas: 0 m²";

            dgvKolam.ClearSelection();
        }

        private void TambahData()
        {
            try
            {
                Kolam kolam = BuatKolamDariForm();

                controller.TambahKolam(kolam);

                MessageBox.Show("Data kolam berhasil ditambahkan!");

                TampilkanData();
                BersihkanForm();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan: " + ex.Message);
            }
        }

        private void UbahData()
        {
            if (idTerpilih == 0)
            {
                MessageBox.Show(
                    "Pilih terlebih dahulu data yang ingin diubah.");
                return;
            }

            try
            {
                Kolam kolam = BuatKolamDariForm();

                controller.UbahKolam(kolam);

                MessageBox.Show("Data kolam berhasil diubah!");

                TampilkanData();
                BersihkanForm();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan: " + ex.Message);
            }
        }

        private void HapusData()
        {
            if (idTerpilih == 0)
            {
                MessageBox.Show(
                    "Pilih terlebih dahulu data yang ingin dihapus.");
                return;
            }

            DialogResult jawab = MessageBox.Show(
                "Yakin ingin menghapus data kolam ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (jawab != DialogResult.Yes)
                return;

            try
            {
                controller.HapusKolam(idTerpilih);

                MessageBox.Show("Data kolam berhasil dihapus!");

                TampilkanData();
                BersihkanForm();
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show(
                    "Kolam tidak dapat dihapus karena masih digunakan oleh data lain.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan: " + ex.Message);
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            TambahData();
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            UbahData();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            HapusData();
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        private void dgvKolam_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow baris = dgvKolam.Rows[e.RowIndex];

            idTerpilih = Convert.ToInt32(
                baris.Cells["id_kolam"].Value);

            txtNamaKolam.Text = Convert.ToString(
                baris.Cells["nama_kolam"].Value);

            txtPanjang.Text = Convert.ToString(
                baris.Cells["panjang"].Value,
                CultureInfo.InvariantCulture);

            txtLebar.Text = Convert.ToString(
                baris.Cells["lebar"].Value,
                CultureInfo.InvariantCulture);

            HitungLuas(null, EventArgs.Empty);
        }
    }
}
