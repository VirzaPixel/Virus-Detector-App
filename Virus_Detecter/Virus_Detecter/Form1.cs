using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.Http;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using System.Windows.Forms.DataVisualization.Charting;

namespace Virus_Detecter
{
    public partial class VirusDetectorForm : Form
    {
        private List<string> signatures = new List<string>();

        public VirusDetectorForm()
        {
            InitializeComponent();
            LoadSignatures();
        }

        private void LoadSignatures()
        {
            try
            {
                // Membaca semua isi signatures.txt dan simpan ke List
                string path = Path.Combine(Application.StartupPath, "signatures.txt");

                if (File.Exists(path))
                {
                    signatures = File.ReadAllLines(path).ToList();
                    TBStatus.Text = $"Signatures loaded: {signatures.Count}";
                }
                else
                {
                    TBStatus.Text = "Signature database not found!";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading signatures: " + ex.Message);
            }
        }

        private string GetFileHash(string filePath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    byte[] hashBytes = md5.ComputeHash(stream);
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                }
            }
        }

        private void ScanFiles(string folderPath)
        {
            try
            {
                // Bersihkan ListView dulu sebelum mulai scan baru
                ResultLV.Items.Clear();

                // Ambil semua file dari folder (termasuk subfolder)
                var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);

                int detectedCount = 0;

                foreach (var file in files)
                {
                    // Hitung hash file
                    string fileHash = GetFileHash(file);

                    // Cek apakah hash file ada di database signatures
                    bool isVirus = signatures.Contains(fileHash);

                    // Buat ListView item baru
                    var item = new ListViewItem(Path.GetFileName(file)); // File Name
                    item.SubItems.Add(file); // File Location
                    item.SubItems.Add(isVirus ? "Virus Detected" : "Safe"); // Status

                    if (isVirus)
                    {
                        // Kalau virus, kasih warna background merah
                        item.BackColor = Color.Red;
                        detectedCount++;
                    }
                    else
                    {
                        // Kalau aman, kasih warna background hijau muda
                        item.BackColor = Color.LightGreen;
                    }

                    ResultLV.Items.Add(item);
                }

                // Update status
                TBStatus.Text = $"Scan Done. {files.Length} files scanned, {detectedCount} virus detected.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during scan: " + ex.Message);
            }
        }

        private string CalculateFileHash(string filePath)
        {
            using (var sha256 = SHA256.Create())
            using (var stream = File.OpenRead(filePath))
            {
                byte[] hashBytes = sha256.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private bool IsFileSignatureInDatabase(string fileHash)
        {
            string dbPath = Path.Combine(Application.StartupPath, "signature.txt");

            if (!File.Exists(dbPath))
            {
                MessageBox.Show("Signature file not found! Please make sure signature.txt is available.");
                return false;
            }

            var hashes = File.ReadAllLines(dbPath);
            return hashes.Contains(fileHash);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                // Jika folder dipilih
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    // Tampilkan path folder yang dipilih ke TextBox
                    TBFolderPath.Text = folderDialog.SelectedPath;

                    // Enable tombol "Mulai Scan"
                    btnStartScan.Enabled = true;

                    // Update status label
                    TBStatus.Text = "Folder Selected. Ready To Scan";
                }
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            btnStartScan.Enabled = false;
            ResultLV.Items.Clear();

            if (!Directory.Exists(TBFolderPath.Text))
            {
                MessageBox.Show("Invalid folder path.");
                btnStartScan.Enabled = true;
                return;
            }

            string[] files = Directory.GetFiles(TBFolderPath.Text, "*.*", SearchOption.AllDirectories);

            // ❗Batas maksimal file
            if (files.Length > 4)
            {
                MessageBox.Show("⚠️ Maksimal 4 file yang bisa discan dalam satu waktu. Kurangi jumlah file di folder yang dipilih.", "Batas Tercapai", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnStartScan.Enabled = true;
                return;
            }

            int virusCount = 0;
            int unknownCount = 0;
            int safeCount = 0;

            foreach (var file in files)
            {
                string status = await CheckVirusTotalAsync(file);

                // ❌ Jika error dari VirusTotal (misalnya NotFound), lewati tampilannya
                if (status.Contains("VirusTotal API Error"))
                    continue;

                var item = new ListViewItem(Path.GetFileName(file));  // File Name
                item.SubItems.Add(file);                              // File Location
                item.SubItems.Add(status);                            // Status

                // Berikan warna berdasarkan status
                if (status.Contains("Virus"))
                {
                    item.BackColor = Color.Red;
                    virusCount++;
                }
                else if (status.Contains("Safe"))
                {
                    item.BackColor = Color.LightGreen;
                    safeCount++;
                }
                else
                {
                    item.BackColor = Color.Yellow;
                    unknownCount++;
                }

                ResultLV.Items.Add(item);
            }

            TBStatus.Text = virusCount > 0
                ? $"Scan Done. {files.Length} file has been checked. ⚠️ {virusCount} Virus Detected!"
                : $"Scan Done. {files.Length} file has been checked. ✅ Your Files Are Safe";

            btnStartScan.Enabled = true;
        }




        private async Task DownloadSignatureFileAsync()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string serverUrl = "http://192.168.100.8:5000/signatures.txt"; // Sesuaikan IP nya
                    string savePath = Path.Combine(Application.StartupPath, "signatures.txt");

                    var response = await client.GetAsync(serverUrl);
                    response.EnsureSuccessStatusCode();

                    var content = await response.Content.ReadAsByteArrayAsync();
                    File.WriteAllBytes(savePath, content);

                    TBStatus.Text = "Signature updated from server.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to download signature: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void label2_Click(object sender, EventArgs e)
        {

            if (ResultLV.SelectedItems.Count == 0)
            {
                MessageBox.Show("Select the files you want to delete first. ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (ListViewItem item in ResultLV.SelectedItems)
            {
                string filePath = item.SubItems[1].Text; // Lokasi file

                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        item.Remove(); // Hapus dari ListView
                    }
                    else
                    {
                        MessageBox.Show($"file not found {filePath}", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("failed to delete file " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            TBStatus.Text = "successfully deleted files";

        }

        private void lblQuarantine_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            lblDelete.Enabled = false;
            lblDelete.Visible = false;

            lblQuarantine.Enabled = false;
            lblQuarantine.Visible = false;

            lblCancel.Enabled = false;
            lblCancel.Visible = false;

            flowLayoutPanel3.Visible = false;
            flowLayoutPanel4.Visible = false;
        }

        private void PBExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
            this.Close();
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private int splashCount = 0;

        private async void Form1_Load(object sender, EventArgs e)
        {
            fadeOutTimer = new Timer();
            fadeOutTimer.Interval = 10;
            fadeOutTimer.Tick += fadeOutTimer_Tick;

            // ⬇️ Tambahkan kolom kalau belum
            ResultLV.View = View.Details;
            ResultLV.FullRowSelect = true;

            if (ResultLV.Columns.Count == 0)
            {
                ResultLV.Columns.Add("File Name", 200);
                ResultLV.Columns.Add("Location", 400);
                ResultLV.Columns.Add("Status", 150);
            }

            await DownloadSignatureFileAsync(); // ⬅️ Unduh file dari server
            LoadSignatures(); // muat ulang setelah unduh
        }

        private void fadeOutTimer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity > 0.1)
            {
                this.Opacity -= 0.05; // pelan-pelan meredup
            }
            else
            {
                fadeOutTimer.Stop();
                this.WindowState = FormWindowState.Minimized;
                this.Opacity = 1; // reset supaya kembali normal saat restore
            }
        }

        private void splashTimer_Tick(object sender, EventArgs e)
        {

        }

        private void btnActicebtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Be Carefully, Now Button Delete and Button Quarantine will be Active. Are You Sure ?", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            lblDelete.Enabled = true;
            lblDelete.Visible = true;

            lblQuarantine.Enabled = true;
            lblQuarantine.Visible = true;

            lblCancel.Enabled = true;
            lblCancel.Visible = true;

            flowLayoutPanel3.Visible = true;
            flowLayoutPanel4.Visible = true;
        }

        private void ResultLV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DisplayScanResult(string filePath, string status)
        {
            // ❌ Jangan tampilkan file yang NotFound
            if (status.Contains("NotFound"))
                return;

            var item = new ListViewItem(Path.GetFileName(filePath));  // File Name
            item.SubItems.Add(filePath);                              // File Location
            item.SubItems.Add(status);                                // Status

            if (status.Contains("Virus"))
                item.BackColor = Color.Red;
            else
                item.BackColor = Color.LightGreen;

            ResultLV.Items.Add(item);
        }


        private async Task<string> CheckVirusTotalAsync(string filePath)
        {
            string fileHash = CalculateFileHash(filePath);
            string apiKey = "cd0971ed1f6c43109711e2ba692cd480514c273d52754e937c274c11dd5dd411";
            string url = $"https://www.virustotal.com/api/v3/files/{fileHash}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-apikey", apiKey);

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    return $"❌ VirusTotal API Error: {response.StatusCode}";
                }

                var content = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(content);

                int maliciousCount = json["data"]?["attributes"]?["last_analysis_stats"]?["malicious"]?.Value<int>() ?? 0;

                if (maliciousCount > 0)
                    return "⚠️ Virus Detected";
                else
                    return "✅ Safe File";
            }
        }



        private void ScanFiless(string folderPath)
        {
            try
            {
                ResultLV.Items.Clear();

                var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);
                int detectedCount = 0;

                // Tambahan: jalankan proses berat di thread background
                Task.Run(() =>
                {
                    foreach (var file in files)
                    {
                        string fileHash = GetFileHash(file);
                        bool isVirus = signatures.Contains(fileHash);

                        var item = new ListViewItem(Path.GetFileName(file));
                        item.SubItems.Add(file);
                        item.SubItems.Add(isVirus ? "Virus Detected" : "Safe");

                        if (isVirus)
                        {
                            item.BackColor = Color.Red;
                            detectedCount++;
                        }
                        else
                        {
                            item.BackColor = Color.LightGreen;
                        }

                        Invoke((Action)(() => ResultLV.Items.Add(item)));
                    }

                    Invoke((Action)(() =>
                    {
                        TBStatus.Text = $"Scan Done. {files.Length} files scanned, {detectedCount} virus detected.";
                    }));
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during scan: " + ex.Message);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            fadeOutTimer.Start();
            //this.WindowState = FormWindowState.Minimized;
        }

        private void TBStatus_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            AboutForm aboutForm = new AboutForm();
            aboutForm.Show();
            this.Hide();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            VirusDetectorForm virusDetectorForm = new VirusDetectorForm();
            virusDetectorForm.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AboutForm aboutform = new AboutForm();
            aboutform.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            fileForm fileform = new fileForm();
            fileform.Show();
            this.Hide();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void LogDeletedFile(string filename, string originalPath, string quarantinePath)
        {
            string logPath = Path.Combine(Application.StartupPath, "deleted_files.json");

            JArray log = new JArray();

            // Jika file sudah ada, baca isinya dulu
            if (File.Exists(logPath))
            {
                string existing = File.ReadAllText(logPath);
                if (!string.IsNullOrWhiteSpace(existing))
                    log = JArray.Parse(existing);
            }

            JObject newLog = new JObject
            {
                ["filename"] = filename,
                ["original_path"] = originalPath,
                ["quarantine_path"] = quarantinePath,
                ["deleted_at"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            log.Add(newLog);

            File.WriteAllText(logPath, log.ToString());
        }
    }
}