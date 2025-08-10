using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Virus_Detecter
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            // Arahkan langsung ke file data.txt
            string dataFilePath = @"D:\SCHOOL - EXERCISE\RPL - PAK AROH\Tugas C#\Project - Virus Protecter\Virus_Detecter\Virus_Detecter\bin\Debug\data.txt";

            if (!File.Exists(dataFilePath))
            {
                MessageBox.Show("File data.txt tidak ditemukan.");
                return;
            }

            // Ambil semua path file yang ada di dalam data.txt
            string[] files = File.ReadAllLines(dataFilePath);

            string signaturePath = Path.Combine(Application.StartupPath, "signatures.txt");

            // Buat file jika belum ada
            if (!File.Exists(signaturePath))
            {
                File.Create(signaturePath).Close();
            }

            // Ambil semua hash yang sudah ada (hindari duplikat)
            HashSet<string> existingHashes = new HashSet<string>(File.ReadAllLines(signaturePath));

            using (StreamWriter writer = new StreamWriter(signaturePath, true))
            {
                MessageBox.Show("Jumlah file ditemukan: " + files.Length);
                foreach (string file in files)
                {
                    if (!File.Exists(file)) continue;

                    string hash = CalculateFileHash(file);
                    string status = await CheckVirusTotalAsync(hash);

                    if (status == "malicious")
                    {
                        if (!existingHashes.Contains(hash))
                        {
                            writer.WriteLine(hash);
                            existingHashes.Add(hash); // Tambahkan agar tidak ditulis 2x
                        }
                    }

                    await Task.Delay(1000); // Hindari rate-limit
                }
            }


            MessageBox.Show("Proses selesai. Hash malicious sudah ditambahkan ke signatures.txt");

            // Setelah selesai, buka Loading.cs
            LoadingForm loadingForm = new LoadingForm();
            loadingForm.Show();

            this.Hide(); // atau this.Close() kalau kamu ingin menutup form start
        }
        // Fungsi hash
        private string CalculateFileHash(string filePath)
        {
            using (var sha256 = SHA256.Create())
            using (var stream = File.OpenRead(filePath))
            {
                byte[] hashBytes = sha256.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
            }
        }

        // Fungsi cek ke VirusTotal
        private async Task<string> CheckVirusTotalAsync(string fileHash)
        {
            string apiKey = "cd0971ed1f6c43109711e2ba692cd480514c273d52754e937c274c11dd5dd411";
            string url = $"https://www.virustotal.com/api/v3/files/{fileHash}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("x-apikey", apiKey);
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return "API Error";

                var content = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(content);
                int malicious = json["data"]?["attributes"]?["last_analysis_stats"]?["malicious"]?.Value<int>() ?? 0;

                return malicious > 0 ? "Virus Detected" : "Safe";
            }
        }
    }
}
