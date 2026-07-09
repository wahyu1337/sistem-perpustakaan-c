using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace sistem_peminjaman_buku
{
    public partial class Form1 : Form
    {
        private enum Mode { Normal, Tambah, Ubah }
        private Mode currentMode = Mode.Normal;
        
        // Sesuaikan connection string dengan setup MySQL/MariaDB Anda (username, password, server)
        private string connectionString = "Server=localhost;Database=perpustakaan_c;Uid=root;Pwd=;";

        public Form1()
        {
            InitializeComponent();
            SetMode(Mode.Normal);
            
            // UI tweaks
            this.BackColor = Color.WhiteSmoke;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            
            // Load initial data
            LoadData();
        }

        private void LoadData()
        {
            dataGridView1.Rows.Clear();
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT id_buku, judul_buku, penulis, penerbit, jenis_buku, stok FROM buku";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dataGridView1.Rows.Add(
                                    reader["id_buku"].ToString(),
                                    reader["judul_buku"].ToString(),
                                    reader["penulis"].ToString(),
                                    reader["penerbit"].ToString(),
                                    reader["jenis_buku"].ToString(),
                                    reader["stok"].ToString()
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data dari database:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetMode(Mode mode)
        {
            currentMode = mode;
            bool isInputEnabled = (mode == Mode.Tambah || mode == Mode.Ubah);
            
            tbIdBuku.Enabled = false; // ID is Auto Increment
            tbJudulBuku.Enabled = isInputEnabled;
            tbPenulis.Enabled = isInputEnabled;
            tbPenerbit.Enabled = isInputEnabled;
            tbStok.Enabled = isInputEnabled;
            rbFiksi.Enabled = isInputEnabled;
            rbNonFiksi.Enabled = isInputEnabled;

            if (mode == Mode.Normal)
            {
                btnSimpan.Text = "Tambah";
                btnUbah.Enabled = true;
                btnHapus.Enabled = true;
                btnBatal.Enabled = false;
                ClearInput();
            }
            else if (mode == Mode.Tambah)
            {
                btnSimpan.Text = "Simpan";
                btnUbah.Enabled = false;
                btnHapus.Enabled = false;
                btnBatal.Enabled = true;
                ClearInput();
                tbJudulBuku.Focus();
            }
            else if (mode == Mode.Ubah)
            {
                btnSimpan.Text = "Simpan";
                btnUbah.Enabled = false;
                btnHapus.Enabled = false;
                btnBatal.Enabled = true;
                tbJudulBuku.Focus();
            }
        }

        private void ClearInput()
        {
            tbIdBuku.Text = "";
            tbJudulBuku.Text = "";
            tbPenulis.Text = "";
            tbPenerbit.Text = "";
            rbFiksi.Checked = false;
            rbNonFiksi.Checked = false;
            tbStok.Text = "";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (currentMode == Mode.Normal)
            {
                SetMode(Mode.Tambah);
                return;
            }

            // Read values from input controls
            string id = tbIdBuku.Text.Trim();
            string judul = tbJudulBuku.Text.Trim();
            string penulis = tbPenulis.Text.Trim();
            string penerbit = tbPenerbit.Text.Trim();
            string stok = tbStok.Text.Trim();
            string jenis = rbFiksi.Checked ? "Fiksi" : rbNonFiksi.Checked ? "Non-Fiksi" : "";

            // Basic validation
            if (string.IsNullOrEmpty(judul))
            {
                MessageBox.Show("Judul wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(stok, out int stokInt))
            {
                MessageBox.Show("Stok harus berupa angka.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbStok.Focus();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    if (currentMode == Mode.Tambah)
                    {
                        string query = "INSERT INTO buku (judul_buku, penulis, penerbit, jenis_buku, stok) VALUES (@judul, @penulis, @penerbit, @jenis, @stok)";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@judul", judul);
                            cmd.Parameters.AddWithValue("@penulis", penulis);
                            cmd.Parameters.AddWithValue("@penerbit", penerbit);
                            cmd.Parameters.AddWithValue("@jenis", jenis);
                            cmd.Parameters.AddWithValue("@stok", stokInt);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Data berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else if (currentMode == Mode.Ubah)
                    {
                        string query = "UPDATE buku SET judul_buku=@judul, penulis=@penulis, penerbit=@penerbit, jenis_buku=@jenis, stok=@stok WHERE id_buku=@id";
                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@judul", judul);
                            cmd.Parameters.AddWithValue("@penulis", penulis);
                            cmd.Parameters.AddWithValue("@penerbit", penerbit);
                            cmd.Parameters.AddWithValue("@jenis", jenis);
                            cmd.Parameters.AddWithValue("@stok", stokInt);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Data berhasil diubah.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                
                // Refresh grid
                LoadData();
                SetMode(Mode.Normal);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan saat menyimpan data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0 && !dataGridView1.CurrentRow.IsNewRow)
            {
                SetMode(Mode.Ubah);
                tbIdBuku.Text = dataGridView1.CurrentRow.Cells[0].Value?.ToString();
                tbJudulBuku.Text = dataGridView1.CurrentRow.Cells[1].Value?.ToString();
                tbPenulis.Text = dataGridView1.CurrentRow.Cells[2].Value?.ToString();
                tbPenerbit.Text = dataGridView1.CurrentRow.Cells[3].Value?.ToString();
                string jenis = dataGridView1.CurrentRow.Cells[4].Value?.ToString();
                if (jenis == "Fiksi") rbFiksi.Checked = true;
                else if (jenis == "Non-Fiksi") rbNonFiksi.Checked = true;
                tbStok.Text = dataGridView1.CurrentRow.Cells[5].Value?.ToString();
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin diubah terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            SetMode(Mode.Normal);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0 && !dataGridView1.CurrentRow.IsNewRow)
            {
                if (MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string id = dataGridView1.CurrentRow.Cells[0].Value?.ToString();
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connectionString))
                        {
                            conn.Open();
                            string query = "DELETE FROM buku WHERE id_buku = @id";
                            using (MySqlCommand cmd = new MySqlCommand(query, conn))
                            {
                                cmd.Parameters.AddWithValue("@id", id);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        LoadData();
                        MessageBox.Show("Data berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Terjadi kesalahan saat menghapus data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Pilih data yang ingin dihapus terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
