using System.Data;

namespace DeveloperTracker
{
    public partial class Form1 : Form
    {
        private DataGridViewRow? r;
        private Developer? dev;
        private DeveloperRepository repo = null!;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            repo = new DeveloperRepository(dgvData);

            dgvData.ReadOnly = true;
            dgvData.AllowUserToAddRows = false;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.MultiSelect = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // dgvStat.ReadOnly = true;
            // dgvStat.AllowUserToAddRows = false;
            // dgvStat.RowHeadersVisible = false;
            // dgvStat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // dgvStat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnLoad.PerformClick();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            r = null;
            dev = null;
            repo.Row = null;
            repo.Load();
            TerapkanFilter();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            repo.Insert(tbNama, cbProyek, cbStatus, tbFitur, tbBug, btnLoad);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            repo.Edit(tbNama, cbProyek, cbStatus, tbFitur, tbBug, btnLoad);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            repo.Delete(tbNama, cbProyek, cbStatus, tbFitur, tbBug, btnLoad);
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            r = dgvData.Rows[e.RowIndex];
            tbNama.Text = r.Cells["_nama"].Value?.ToString();
            cbProyek.Text = r.Cells["_proyek"].Value?.ToString();
            cbStatus.Text = r.Cells["_status"].Value?.ToString();
            tbFitur.Text = r.Cells["_fitur"].Value?.ToString();
            tbBug.Text = r.Cells["_bug"].Value?.ToString();

            repo.Row = r;

            // POLIMORFISME: objek konkret (Fulltime/Freelance) dibuat sesuai status kontrak.
            dev = Developer.Create(
                r.Cells["_id_dev"].Value?.ToString() ?? "",
                tbNama.Text,
                cbProyek.Text,
                cbStatus.Text,
                int.TryParse(tbFitur.Text, out int f) ? f : 0,
                int.TryParse(tbBug.Text, out int b) ? b : 0);
        }

        private void btnWindow_Click(object sender, EventArgs e)
        {
            if (r == null || dev == null)
            {
                MessageBox.Show("Mohon pilih baris data yang diinginkan", "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form2 form2 = new Form2(dev);
            form2.Show();
        }

        // Pencarian: filter grid berdasarkan ID, nama, proyek, atau status.
        private void tbCari_TextChanged(object sender, EventArgs e)
        {
            TerapkanFilter();
        }

        private void TerapkanFilter()
        {
            if (dgvData.DataSource is not DataTable tabel) return;

            string kata = tbCari.Text.Trim();
            if (kata.Length == 0)
            {
                tabel.DefaultView.RowFilter = "";
                return;
            }

            // Escape karakter khusus agar aman dipakai di RowFilter (LIKE).
            string aman = kata.Replace("'", "''")
                              .Replace("[", "[[]")
                              .Replace("%", "[%]")
                              .Replace("*", "[*]");

            tabel.DefaultView.RowFilter =
                $"_id_dev LIKE '%{aman}%' OR _nama LIKE '%{aman}%' OR " +
                $"_proyek LIKE '%{aman}%' OR _status LIKE '%{aman}%'";
        }

        // Warna baris sesuai grade: A/B hijau, C kuning, D/E merah.
        private void dgvData_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (!dgvData.Columns.Contains("Grade")) return;

            foreach (DataGridViewRow baris in dgvData.Rows)
            {
                string grade = baris.Cells["Grade"].Value?.ToString() ?? "";
                Color warna = grade switch
                {
                    "A" or "B" => Color.FromArgb(198, 239, 206),
                    "C" => Color.FromArgb(255, 235, 156),
                    "D" or "E" => Color.FromArgb(255, 199, 206),
                    _ => Color.White
                };
                baris.DefaultCellStyle.BackColor = warna;
                baris.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
