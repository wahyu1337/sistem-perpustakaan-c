namespace sistem_peminjaman_buku
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            // Read values from input controls
            string id = tbIdBuku.Text.Trim();
            string judul = tbJudulBuku.Text.Trim();
            string penulis = tbPenulis.Text.Trim();
            string penerbit = tbPenerbit.Text.Trim();
            string stok = tbStok.Text.Trim();
            string jenis = rbFiksi.Checked ? "Fiksi" : rbNonFiksi.Checked ? "Non Fiksi" : "";

            // Basic validation
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(judul))
            {
                MessageBox.Show("ID dan Judul wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(stok, out int stokInt))
            {
                MessageBox.Show("Stok harus berupa angka.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbStok.Focus();
                return;
            }

            // Penambahan baris ke grid
            dataGridView1.Rows.Add(id, judul, penulis, penerbit, jenis, stokInt.ToString());

            // Clear input setelah simpan.
            tbIdBuku.Text = "";
            tbJudulBuku.Text = "";
            tbPenulis.Text = "";
            tbPenerbit.Text = "";
            rbFiksi.Checked = false;
            rbNonFiksi.Checked = false;
            tbStok.Text = "";
            tbIdBuku.Focus();
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {

        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            tbIdBuku.Text = "";
            tbJudulBuku.Text = "";
            tbPenulis.Text = "";
            tbPenerbit.Text = "";
            rbFiksi.Checked = false;
            rbNonFiksi.Checked = false;
            tbStok.Text = "";
            tbIdBuku.Focus();
        }
    }
}
