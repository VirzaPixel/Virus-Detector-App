using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Virus_Detecter
{
    public partial class fileForm : Form
    {
        private readonly string jsonPath = Path.Combine(Application.StartupPath, "deleted_files.json");

        public fileForm()
        {
            InitializeComponent();
        }

        #region Navigasi Sidebar

        private void button1_Click(object sender, EventArgs e)
        {
            new VirusDetectorForm().Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Cegah membuka form yang sama berulang
            MessageBox.Show("You are already on the File page.");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new AboutForm().Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.Show();
            this.Hide();
        }

        #endregion

        #region Window Control (Minimize, Maximize, Exit)

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            this.WindowState = (this.WindowState == FormWindowState.Maximized)
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        }

        private void PBExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion

        #region Tombol Restore

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (!File.Exists(jsonPath))
            {
                MessageBox.Show("Log file not found.");
                return;
            }

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a file to restore.");
                return;
            }

            var json = File.ReadAllText(jsonPath);
            var files = JArray.Parse(json);

            bool restoredAny = false;

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                string filename = row.Cells["filename"].Value.ToString();
                string quarantinePath = row.Cells["quarantine_path"].Value.ToString();
                string originalPath = row.Cells["original_path"].Value.ToString();

                var entry = files.FirstOrDefault(f => f["filename"]?.ToString() == filename);

                try
                {
                    if (File.Exists(quarantinePath))
                    {
                        // Cek apakah file tujuan sudah ada
                        if (File.Exists(originalPath))
                        {
                            string newPath = originalPath.Insert(originalPath.LastIndexOf('.'), "_restored");
                            File.Move(quarantinePath, newPath);
                            MessageBox.Show($"Restored with rename: {filename}");
                        }
                        else
                        {
                            File.Move(quarantinePath, originalPath);
                            MessageBox.Show($"Restored: {filename}");
                        }

                        files.Remove(entry);
                        restoredAny = true;
                    }
                    else
                    {
                        MessageBox.Show($"File not found in quarantine: {quarantinePath}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error restoring file: " + ex.Message);
                }
            }

            // Simpan ulang JSON jika ada file yang berhasil dipulihkan
            if (restoredAny)
            {
                File.WriteAllText(jsonPath, files.ToString());
                btnRefresh.PerformClick(); // Refresh tabel
            }
        }

        #endregion

        #region Tombol Refresh

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!File.Exists(jsonPath))
            {
                MessageBox.Show("Log file not found.");
                return;
            }

            var json = File.ReadAllText(jsonPath);
            var data = JArray.Parse(json);

            // Reset kolom hanya jika kosong
            if (dataGridView1.Columns.Count == 0)
            {
                dataGridView1.Columns.Add("filename", "File Name");
                dataGridView1.Columns.Add("original_path", "Original Path");
                dataGridView1.Columns.Add("deleted_at", "Deleted At");
                dataGridView1.Columns.Add("quarantine_path", "Quarantine Path");

                // Sembunyikan kolom path karantina
                dataGridView1.Columns["quarantine_path"].Visible = false;

                // Untuk tampilan
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
            }

            dataGridView1.Rows.Clear();

            foreach (var item in data)
            {
                dataGridView1.Rows.Add(
                    item["filename"]?.ToString(),
                    item["original_path"]?.ToString(),
                    item["deleted_at"]?.ToString(),
                    item["quarantine_path"]?.ToString()
                );
            }
        }

        #endregion
    }
}
