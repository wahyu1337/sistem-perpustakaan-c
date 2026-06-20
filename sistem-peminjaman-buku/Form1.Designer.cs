namespace sistem_peminjaman_buku
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            lblIdBuku = new Label();
            lblJudulBuku = new Label();
            lblPenulis = new Label();
            idBuku = new DataGridViewTextBoxColumn();
            JBuku = new DataGridViewTextBoxColumn();
            penulisBuku = new DataGridViewTextBoxColumn();
            penerbitBuku = new DataGridViewTextBoxColumn();
            jenisBuku = new DataGridViewTextBoxColumn();
            stokBuku = new DataGridViewTextBoxColumn();
            lblPenerbit = new Label();
            lblJenisBuku = new Label();
            lblStok = new Label();
            tbIdBuku = new TextBox();
            tbJudulBuku = new TextBox();
            tbPenulis = new TextBox();
            tbPenerbit = new TextBox();
            textBox1 = new TextBox();
            rbFiksi = new RadioButton();
            rbNonFiksi = new RadioButton();
            btnTambah = new Button();
            btnSimpan = new Button();
            btnUbah = new Button();
            btnHapus = new Button();
            btnBatal = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { idBuku, JBuku, penulisBuku, penerbitBuku, jenisBuku, stokBuku });
            dataGridView1.Location = new Point(12, 1);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(660, 197);
            dataGridView1.TabIndex = 0;
            // 
            // lblIdBuku
            // 
            lblIdBuku.AutoSize = true;
            lblIdBuku.Location = new Point(41, 223);
            lblIdBuku.Name = "lblIdBuku";
            lblIdBuku.Size = new Size(48, 15);
            lblIdBuku.TabIndex = 1;
            lblIdBuku.Text = "ID Buku";
            // 
            // lblJudulBuku
            // 
            lblJudulBuku.AutoSize = true;
            lblJudulBuku.Location = new Point(41, 252);
            lblJudulBuku.Name = "lblJudulBuku";
            lblJudulBuku.Size = new Size(65, 15);
            lblJudulBuku.TabIndex = 2;
            lblJudulBuku.Text = "Judul Buku";
            // 
            // lblPenulis
            // 
            lblPenulis.AutoSize = true;
            lblPenulis.Location = new Point(41, 281);
            lblPenulis.Name = "lblPenulis";
            lblPenulis.Size = new Size(45, 15);
            lblPenulis.TabIndex = 3;
            lblPenulis.Text = "Penulis";
            // 
            // idBuku
            // 
            idBuku.HeaderText = "ID Buku";
            idBuku.Name = "idBuku";
            // 
            // JBuku
            // 
            JBuku.HeaderText = "Judul Buku";
            JBuku.Name = "JBuku";
            // 
            // penulisBuku
            // 
            penulisBuku.HeaderText = "Penulis";
            penulisBuku.Name = "penulisBuku";
            // 
            // penerbitBuku
            // 
            penerbitBuku.HeaderText = "Penerbit";
            penerbitBuku.Name = "penerbitBuku";
            // 
            // jenisBuku
            // 
            jenisBuku.HeaderText = "Jenis Buku";
            jenisBuku.Name = "jenisBuku";
            // 
            // stokBuku
            // 
            stokBuku.HeaderText = "Stok";
            stokBuku.Name = "stokBuku";
            // 
            // lblPenerbit
            // 
            lblPenerbit.AutoSize = true;
            lblPenerbit.Location = new Point(41, 310);
            lblPenerbit.Name = "lblPenerbit";
            lblPenerbit.Size = new Size(51, 15);
            lblPenerbit.TabIndex = 4;
            lblPenerbit.Text = "Penerbit";
            // 
            // lblJenisBuku
            // 
            lblJenisBuku.AutoSize = true;
            lblJenisBuku.Location = new Point(342, 218);
            lblJenisBuku.Name = "lblJenisBuku";
            lblJenisBuku.Size = new Size(62, 15);
            lblJenisBuku.TabIndex = 5;
            lblJenisBuku.Text = "Jenis Buku";
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Location = new Point(342, 245);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(30, 15);
            lblStok.TabIndex = 6;
            lblStok.Text = "Stok";
            // 
            // tbIdBuku
            // 
            tbIdBuku.Location = new Point(112, 220);
            tbIdBuku.Name = "tbIdBuku";
            tbIdBuku.Size = new Size(160, 23);
            tbIdBuku.TabIndex = 7;
            tbIdBuku.TextChanged += textBox1_TextChanged;
            // 
            // tbJudulBuku
            // 
            tbJudulBuku.Location = new Point(112, 249);
            tbJudulBuku.Name = "tbJudulBuku";
            tbJudulBuku.Size = new Size(160, 23);
            tbJudulBuku.TabIndex = 8;
            // 
            // tbPenulis
            // 
            tbPenulis.Location = new Point(112, 278);
            tbPenulis.Name = "tbPenulis";
            tbPenulis.Size = new Size(160, 23);
            tbPenulis.TabIndex = 9;
            // 
            // tbPenerbit
            // 
            tbPenerbit.Location = new Point(112, 307);
            tbPenerbit.Name = "tbPenerbit";
            tbPenerbit.Size = new Size(160, 23);
            tbPenerbit.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(416, 242);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(132, 23);
            textBox1.TabIndex = 11;
            // 
            // rbFiksi
            // 
            rbFiksi.AutoSize = true;
            rbFiksi.Location = new Point(420, 217);
            rbFiksi.Name = "rbFiksi";
            rbFiksi.Size = new Size(48, 19);
            rbFiksi.TabIndex = 12;
            rbFiksi.TabStop = true;
            rbFiksi.Text = "Fiksi";
            rbFiksi.UseVisualStyleBackColor = true;
            // 
            // rbNonFiksi
            // 
            rbNonFiksi.AutoSize = true;
            rbNonFiksi.Location = new Point(474, 217);
            rbNonFiksi.Name = "rbNonFiksi";
            rbNonFiksi.Size = new Size(74, 19);
            rbNonFiksi.TabIndex = 13;
            rbNonFiksi.TabStop = true;
            rbNonFiksi.Text = "Non Fiksi";
            rbNonFiksi.UseVisualStyleBackColor = true;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.Green;
            btnTambah.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(41, 367);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(101, 45);
            btnTambah.TabIndex = 14;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(0, 0, 192);
            btnSimpan.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(255, 367);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(101, 45);
            btnSimpan.TabIndex = 15;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            // 
            // btnUbah
            // 
            btnUbah.BackColor = Color.Olive;
            btnUbah.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUbah.ForeColor = Color.White;
            btnUbah.Location = new Point(148, 367);
            btnUbah.Name = "btnUbah";
            btnUbah.Size = new Size(101, 45);
            btnUbah.TabIndex = 16;
            btnUbah.Text = "Ubah";
            btnUbah.UseVisualStyleBackColor = false;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.FromArgb(192, 0, 0);
            btnHapus.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.White;
            btnHapus.Location = new Point(447, 367);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(101, 45);
            btnHapus.TabIndex = 17;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = Color.LightGray;
            btnBatal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBatal.ForeColor = Color.DimGray;
            btnBatal.Location = new Point(555, 367);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(101, 45);
            btnBatal.TabIndex = 18;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            btnBatal.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(677, 439);
            Controls.Add(btnBatal);
            Controls.Add(btnHapus);
            Controls.Add(btnUbah);
            Controls.Add(btnSimpan);
            Controls.Add(btnTambah);
            Controls.Add(rbNonFiksi);
            Controls.Add(rbFiksi);
            Controls.Add(textBox1);
            Controls.Add(tbPenerbit);
            Controls.Add(tbPenulis);
            Controls.Add(tbJudulBuku);
            Controls.Add(tbIdBuku);
            Controls.Add(lblStok);
            Controls.Add(lblJenisBuku);
            Controls.Add(lblPenerbit);
            Controls.Add(lblPenulis);
            Controls.Add(lblJudulBuku);
            Controls.Add(lblIdBuku);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Sistem Perpustakaan";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn idBuku;
        private DataGridViewTextBoxColumn JBuku;
        private DataGridViewTextBoxColumn penulisBuku;
        private DataGridViewTextBoxColumn penerbitBuku;
        private DataGridViewTextBoxColumn jenisBuku;
        private DataGridViewTextBoxColumn stokBuku;
        private Label lblIdBuku;
        private Label lblJudulBuku;
        private Label lblPenulis;
        private Label lblPenerbit;
        private Label lblJenisBuku;
        private Label lblStok;
        private TextBox tbIdBuku;
        private TextBox tbJudulBuku;
        private TextBox tbPenulis;
        private TextBox tbPenerbit;
        private TextBox textBox1;
        private RadioButton rbFiksi;
        private RadioButton rbNonFiksi;
        private Button btnTambah;
        private Button btnSimpan;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnBatal;
    }
}
