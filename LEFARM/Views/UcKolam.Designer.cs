
namespace LEFARM
{
    partial class UcKolam
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            lblLuas = new Label();

            txtNamaKolam = new TextBox();
            txtPanjang = new TextBox();
            txtLebar = new TextBox();

            btnTambah = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            btnBersihkan = new Button();

            dgvKolam = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)dgvKolam).BeginInit();
            SuspendLayout();

            // label1
            label1.AutoSize = true;
            label1.Location = new Point(25, 25);
            label1.Name = "label1";
            label1.Size = new Size(114, 25);
            label1.TabIndex = 0;
            label1.Text = "Nama Kolam";

            // label2
            label2.AutoSize = true;
            label2.Location = new Point(275, 25);
            label2.Name = "label2";
            label2.Size = new Size(100, 25);
            label2.TabIndex = 1;
            label2.Text = "Panjang (m)";

            // label3
            label3.AutoSize = true;
            label3.Location = new Point(450, 25);
            label3.Name = "label3";
            label3.Size = new Size(85, 25);
            label3.TabIndex = 2;
            label3.Text = "Lebar (m)";

            // lblLuas
            lblLuas.AutoSize = true;
            lblLuas.Location = new Point(625, 57);
            lblLuas.Name = "lblLuas";
            lblLuas.Size = new Size(100, 25);
            lblLuas.TabIndex = 3;
            lblLuas.Text = "Luas: 0 m²";

            // txtNamaKolam
            txtNamaKolam.Location = new Point(25, 52);
            txtNamaKolam.Name = "txtNamaKolam";
            txtNamaKolam.Size = new Size(224, 31);
            txtNamaKolam.TabIndex = 4;

            // txtPanjang
            txtPanjang.Location = new Point(275, 52);
            txtPanjang.Name = "txtPanjang";
            txtPanjang.Size = new Size(150, 31);
            txtPanjang.TabIndex = 5;

            // txtLebar
            txtLebar.Location = new Point(450, 52);
            txtLebar.Name = "txtLebar";
            txtLebar.Size = new Size(150, 31);
            txtLebar.TabIndex = 6;

            // btnTambah
            btnTambah.Location = new Point(25, 100);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(125, 40);
            btnTambah.TabIndex = 7;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;

            // btnUbah
            btnUbah.Location = new Point(162, 100);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(125, 40);
            btnUbah.TabIndex = 8;
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = true;

            // btnHapus
            btnHapus.Location = new Point(300, 100);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(125, 40);
            btnHapus.TabIndex = 9;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;

            // btnBersihkan
            btnBersihkan.Location = new Point(438, 100);
            btnBersihkan.Name = "btnBersihkan";
            btnBersihkan.Size = new Size(125, 40);
            btnBersihkan.TabIndex = 10;
            btnBersihkan.Text = "Clear";
            btnBersihkan.UseVisualStyleBackColor = true;

            // dgvKolam
            dgvKolam.AllowUserToAddRows = false;
            dgvKolam.AllowUserToDeleteRows = false;
            dgvKolam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKolam.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKolam.Location = new Point(25, 162);
            dgvKolam.Name = "dgvKolam";
            dgvKolam.ReadOnly = true;
            dgvKolam.RowHeadersVisible = false;
            dgvKolam.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvKolam.Size = new Size(1150, 350);
            dgvKolam.TabIndex = 11;

            // UcKolam
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;

            Controls.Add(dgvKolam);
            Controls.Add(btnBersihkan);
            Controls.Add(btnHapus);
            Controls.Add(btnUbah);
            Controls.Add(btnTambah);
            Controls.Add(lblLuas);
            Controls.Add(txtLebar);
            Controls.Add(txtPanjang);
            Controls.Add(txtNamaKolam);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);

            Name = "UcKolam";
            Size = new Size(1200, 550);

            ((System.ComponentModel.ISupportInitialize)dgvKolam).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblLuas;

        private TextBox txtNamaKolam;
        private TextBox txtPanjang;
        private TextBox txtLebar;

        private Button btnTambah;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnBersihkan;

        private DataGridView dgvKolam;
    }
}
