using System;
using System.Data;
using System.Windows.Forms;
using LEFARM.Model;
using LEFARM.Controllers;

namespace LEFARM
{
    public partial class UcJadwalPakan : UserControl
    {
        private int _idJadwal = 0;

        private readonly JadwalPakanController jadwalController;
        private readonly KolamController kolamController;

        public UcJadwalPakan()
        {
            InitializeComponent();

            jadwalController = new JadwalPakanController();
            kolamController = new KolamController();

            dtpTanggal.Format = DateTimePickerFormat.Custom;
            dtpTanggal.CustomFormat = "dd-MM-yyyy";

            cbStatus.Text = "Belum";
            cbKolam.DropDownStyle = ComboBoxStyle.DropDownList;

            dataGridView1.Enabled = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.BackgroundColor =
                System.Drawing.Color.White;

            dataGridView1.CellClick -= dataGridView1_CellClick;
            dataGridView1.CellClick += dataGridView1_CellClick;

            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible)
                    MuatKolam();
            };

            cbKolam.Enter += (s, e) => MuatKolam();

            MuatKolam();
            TampilData();
        }

        private void MuatKolam()
        {
            try
            {
                object terpilih = cbKolam.SelectedValue;

                DataTable dt = kolamController.AmbilSemuaKolam();

                cbKolam.DataSource = dt;
                cbKolam.DisplayMember = "nama_kolam";
                cbKolam.ValueMember = "id_kolam";

                if (terpilih != null)
                    cbKolam.SelectedValue = terpilih;
                else
                    cbKolam.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat daftar kolam: " + ex.Message);
            }
        }

        private void TampilData()
        {
            try
            {
                dataGridView1.DataSource =
                    jadwalController.AmbilSemuaJadwal();

                if (dataGridView1.Columns.Contains("id_jadwal"))
                    dataGridView1.Columns["id_jadwal"].Visible = false;

                if (dataGridView1.Columns.Contains("id_kolam"))
                    dataGridView1.Columns["id_kolam"].Visible = false;

                dataGridView1.Columns["nama_kolam"].HeaderText =
                    "Nama Kolam";

                dataGridView1.Columns["tanggal"].HeaderText =
                    "Tanggal";

                dataGridView1.Columns["jam"].HeaderText =
                    "Jam";

                dataGridView1.Columns["jenis_pakan"].HeaderText =
                    "Jenis Pakan";

                dataGridView1.Columns["jumlah_gram"].HeaderText =
                    "Jumlah Gram";

                dataGridView1.Columns["status"].HeaderText =
                    "Status";

                dataGridView1.Columns["tanggal"].DefaultCellStyle.Format =
                    "dd-MM-yyyy";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat data: " + ex.Message);
            }
        }

        private JadwalPakan BuatObjek()
        {
            if (cbKolam.SelectedValue == null ||
                cbKolam.SelectedValue is DataRowView)
            {
                throw new ArgumentException(
                    "Nama kolam wajib dipilih.");
            }

            if (!TimeSpan.TryParse(
                txtJam.Text,
                out TimeSpan jam))
            {
                throw new ArgumentException(
                    "Format jam salah. Contoh: 08:00");
            }

            if (!int.TryParse(
                txtJumlahGram.Text,
                out int gram))
            {
                throw new ArgumentException(
                    "Jumlah gram harus berupa angka.");
            }

            JadwalPakan jadwal = new JadwalPakan();

            jadwal.NamaKolam = cbKolam.Text;
            jadwal.IdKolam =
                Convert.ToInt32(cbKolam.SelectedValue);
            jadwal.Tanggal = dtpTanggal.Value.Date;
            jadwal.Jam = jam;
            jadwal.JenisPakan = txtJenisPakan.Text;
            jadwal.JumlahGram = gram;
            jadwal.StatusKerja = cbStatus.Text;

            return jadwal;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                JadwalPakan jadwal = BuatObjek();

                jadwalController.TambahJadwal(jadwal);

                MessageBox.Show(
                    "Data berhasil disimpan!\n" +
                    jadwal.Ringkasan());

                TampilData();
                btnBersihkan_Click(null, EventArgs.Empty);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (_idJadwal == 0)
            {
                MessageBox.Show(
                    "Pilih data dulu dari tabel yang mau diubah.");
                return;
            }

            try
            {
                JadwalPakan jadwal = BuatObjek();

                jadwalController.UbahJadwal(
                    _idJadwal,
                    jadwal);

                MessageBox.Show(
                    "Data berhasil diubah!\n" +
                    jadwal.Ringkasan());

                TampilData();
                btnBersihkan_Click(null, EventArgs.Empty);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (_idJadwal == 0)
            {
                MessageBox.Show(
                    "Pilih data dulu dari tabel yang mau dihapus.");
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Yakin ingin menghapus data ini?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
                return;

            try
            {
                jadwalController.HapusJadwal(_idJadwal);

                MessageBox.Show("Data berhasil dihapus!");

                TampilData();
                btnBersihkan_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dataGridView1.Rows[e.RowIndex];

            _idJadwal = Convert.ToInt32(
                row.Cells["id_jadwal"].Value);

            object idKolam = row.Cells["id_kolam"].Value;

            if (idKolam != null && idKolam != DBNull.Value)
                cbKolam.SelectedValue = Convert.ToInt32(idKolam);

            // Mengisi tanggal
            object tanggalValue = row.Cells["tanggal"].Value;

            if (tanggalValue != null && tanggalValue != DBNull.Value)
            {
                if (tanggalValue is DateOnly tanggal)
                {
                    dtpTanggal.Value = tanggal.ToDateTime(TimeOnly.MinValue);
                }
                else
                {
                    dtpTanggal.Value = Convert.ToDateTime(tanggalValue);
                }
            }

            // Mengisi jam
            object jamValue = row.Cells["jam"].Value;

            if (jamValue != null && jamValue != DBNull.Value)
            {
                if (jamValue is TimeOnly jam)
                {
                    txtJam.Text = jam.ToString("HH:mm");
                }
                else if (jamValue is TimeSpan jamSpan)
                {
                    txtJam.Text = jamSpan.ToString(@"hh\:mm");
                }
                else
                {
                    txtJam.Text = jamValue.ToString();
                }
            }
            else
            {
                txtJam.Clear();
            }

            txtJenisPakan.Text =
                row.Cells["jenis_pakan"].Value?.ToString() ?? "";

            txtJumlahGram.Text =
                row.Cells["jumlah_gram"].Value?.ToString() ?? "";

            cbStatus.Text =
                row.Cells["status"].Value?.ToString() ?? "";
        }


        private void cbStatus_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
        }

        private void btnBersihkan_Click(object sender, EventArgs e)
        {
            _idJadwal = 0;

            cbKolam.SelectedIndex = -1;
            dtpTanggal.Value = DateTime.Now;
            txtJam.Clear();
            txtJenisPakan.Clear();
            txtJumlahGram.Clear();
            cbStatus.Text = "Belum";

            dataGridView1.ClearSelection();

            cbKolam.Focus();
        }
    }
}