using System.Data;
using Npgsql;

namespace DeveloperTracker
{
    // Repository: semua akses database (CRUD) lewat fungsi PostgreSQL.
    internal class DeveloperRepository
    {
        private const string conn = "Host=localhost;Port=5432;Username=postgres;Password=Eyak2336;Database=DeveloperTracker";
        private static NpgsqlConnection connection = null!;
        private static NpgsqlCommand cmd = null!;
        private static DataTable dt = null!;

        private DataGridView dgvData;
        private DataGridViewRow? row;

        public DataGridViewRow? Row { set { row = value; } }

        public DeveloperRepository(DataGridView _dgvData)
        {
            dgvData = _dgvData;
        }

        // Validasi input form; mengembalikan false (dan menampilkan pesan) jika tidak valid.
        private static bool TryReadInput(TextBox tbNama, ComboBox cbProyek, ComboBox cbStatus,
                                         TextBox tbFitur, TextBox tbBug, out int fitur, out int bug)
        {
            fitur = 0;
            bug = 0;

            if (string.IsNullOrWhiteSpace(tbNama.Text))
            {
                MessageBox.Show("Nama developer tidak boleh kosong");
                return false;
            }
            if (string.IsNullOrWhiteSpace(cbProyek.Text))
            {
                MessageBox.Show("Pilih proyek terlebih dahulu");
                return false;
            }
            if (string.IsNullOrWhiteSpace(cbStatus.Text))
            {
                MessageBox.Show("Pilih status kontrak terlebih dahulu");
                return false;
            }
            if (!int.TryParse(tbFitur.Text, out fitur) || fitur < 0)
            {
                MessageBox.Show("Fitur selesai harus berupa angka (0 atau lebih)");
                return false;
            }
            if (!int.TryParse(tbBug.Text, out bug) || bug < 0)
            {
                MessageBox.Show("Jumlah bug harus berupa angka (0 atau lebih)");
                return false;
            }
            return true;
        }

        private static void ClearInput(TextBox tbNama, ComboBox cbProyek, ComboBox cbStatus,
                                       TextBox tbFitur, TextBox tbBug)
        {
            tbNama.Clear();
            cbProyek.SelectedIndex = -1;
            cbStatus.SelectedIndex = -1;
            tbFitur.Clear();
            tbBug.Clear();
        }

        // Load
        public void Load()
        {
            connection = new NpgsqlConnection(conn);
            try
            {
                connection.Open();
                dgvData.DataSource = null;
                dt = new DataTable();
                string sql = "SELECT * FROM dev_select()";
                cmd = new NpgsqlCommand(sql, connection);

                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                TambahKolomKinerja();
                dgvData.DataSource = dt;
                AturTampilanGrid();
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { connection.Close(); }
        }

        // Perhitungan dilakukan polimorfik lewat Developer.Create (Fulltime / Freelance).
        private static void TambahKolomKinerja()
        {
            dt.Columns.Add("Skor", typeof(int));
            dt.Columns.Add("Grade", typeof(string));
            dt.Columns.Add("TotalGaji", typeof(decimal));

            var daftarSkor = new List<(DataRow Baris, int Skor)>();

            foreach (DataRow baris in dt.Rows)
            {
                Developer d = Developer.Create(
                    baris["_id_dev"].ToString() ?? "",
                    baris["_nama"].ToString() ?? "",
                    baris["_proyek"].ToString() ?? "",
                    baris["_status"].ToString() ?? "",
                    Convert.ToInt32(baris["_fitur"]),
                    Convert.ToInt32(baris["_bug"]));

                int skor = d.HitungSkor();
                baris["Skor"] = skor;
                baris["TotalGaji"] = d.HitungTotalGaji();
                daftarSkor.Add((baris, skor));
            }

            foreach (var item in daftarSkor)
            {
                item.Baris["Peringkat"] = 1 + daftarSkor.Count(x => x.Skor > item.Skor);
            }
        }

        private void AturTampilanGrid()
        {
            void Judul(string kolom, string teks)
            {
                if (dgvData.Columns.Contains(kolom))
                    dgvData.Columns[kolom].HeaderText = teks;
            }

            Judul("_id_dev", "ID");
            Judul("_nama", "Nama");
            Judul("_proyek", "Proyek");
            Judul("_status", "Status");
            Judul("_fitur", "Fitur");
            Judul("_bug", "Bug");
            Judul("Skor", "Skor");
            Judul("TotalGaji", "Total Gaji (Rp)");

            if (dgvData.Columns.Contains("TotalGaji"))
            {
                dgvData.Columns["TotalGaji"].DefaultCellStyle.Format = "N0";
                dgvData.Columns["TotalGaji"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("id-ID");
            }
        }

        // Insert
        public void Insert(TextBox tbNama, ComboBox cbProyek, ComboBox cbStatus,
                           TextBox tbFitur, TextBox tbBug, Button btnLoad)
        {
            if (!TryReadInput(tbNama, cbProyek, cbStatus, tbFitur, tbBug, out int fitur, out int bug))
                return;

            connection = new NpgsqlConnection(conn);
            try
            {
                connection.Open();
                string sql = @"SELECT * FROM dev_insert(:_nama, :_proyek, :_status, :_fitur, :_bug)";
                cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("_nama", tbNama.Text.Trim());
                cmd.Parameters.AddWithValue("_proyek", cbProyek.Text);
                cmd.Parameters.AddWithValue("_status", cbStatus.Text);
                cmd.Parameters.AddWithValue("_fitur", fitur);
                cmd.Parameters.AddWithValue("_bug", bug);

                if ((int)cmd.ExecuteScalar()! == 1)
                {
                    MessageBox.Show("Data berhasil ditambahkan");
                    connection.Close();
                    ClearInput(tbNama, cbProyek, cbStatus, tbFitur, tbBug);
                    btnLoad.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { connection.Close(); }
        }

        // Edit
        public void Edit(TextBox tbNama, ComboBox cbProyek, ComboBox cbStatus,
                         TextBox tbFitur, TextBox tbBug, Button btnLoad)
        {
            if (row == null)
            {
                MessageBox.Show("Mohon pilih baris data yang ingin diubah");
                return;
            }
            if (!TryReadInput(tbNama, cbProyek, cbStatus, tbFitur, tbBug, out int fitur, out int bug))
                return;

            connection = new NpgsqlConnection(conn);
            try
            {
                connection.Open();
                string sql = @"SELECT * FROM dev_update(:_id, :_nama, :_proyek, :_status, :_fitur, :_bug)";
                cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("_id", row.Cells["_id_dev"].Value.ToString()!);
                cmd.Parameters.AddWithValue("_nama", tbNama.Text.Trim());
                cmd.Parameters.AddWithValue("_proyek", cbProyek.Text);
                cmd.Parameters.AddWithValue("_status", cbStatus.Text);
                cmd.Parameters.AddWithValue("_fitur", fitur);
                cmd.Parameters.AddWithValue("_bug", bug);

                if ((int)cmd.ExecuteScalar()! == 1)
                {
                    MessageBox.Show("Data berhasil diubah");
                    connection.Close();
                    ClearInput(tbNama, cbProyek, cbStatus, tbFitur, tbBug);
                    row = null;
                    btnLoad.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { connection.Close(); }
        }

        // Delete
        public void Delete(TextBox tbNama, ComboBox cbProyek, ComboBox cbStatus,
                           TextBox tbFitur, TextBox tbBug, Button btnLoad)
        {
            if (row == null)
            {
                MessageBox.Show("Mohon pilih baris data yang ingin dihapus");
                return;
            }

            connection = new NpgsqlConnection(conn);
            try
            {
                connection.Open();
                string sql = @"SELECT * FROM dev_delete(:_id)";
                cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("_id", row.Cells["_id_dev"].Value.ToString()!);

                if ((int)cmd.ExecuteScalar()! == 1)
                {
                    MessageBox.Show("Data berhasil dihapus");
                    connection.Close();
                    ClearInput(tbNama, cbProyek, cbStatus, tbFitur, tbBug);
                    row = null;
                    btnLoad.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { connection.Close(); }
        }
    }
}
