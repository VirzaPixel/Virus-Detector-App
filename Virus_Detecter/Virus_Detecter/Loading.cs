using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Virus_Detecter
{
    public partial class LoadingForm : Form
    {
        Timer timer = new Timer();
        double fadeStep = 0.05;
        int duration = 30; // sekitar 1.5 detik
        int tick = 0;
        public LoadingForm()
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;
            this.Opacity = 0; // mulai dari transparan

            // Tambah PictureBox (untuk logo/loading)
            PictureBox pb = new PictureBox();
            pb.Image = Properties.Resources.Loading_icon; // tambahkan gif ke Resources
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Dock = DockStyle.Fill;
            pb.Margin = new Padding(20);
            this.Controls.Add(pb);

            // Timer animasi
            timer.Interval = 50;
            timer.Tick += loadingTimer_Tick;
            timer.Start();
        }

        private void loadingTimer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity < 1)
            {
                this.Opacity += fadeStep;
            }

            tick++;
            if (tick >= duration)
            {
                timer.Stop();
                // Tampilkan form utama
                VirusDetectorForm main = new VirusDetectorForm();
                main.Show();
                this.Hide();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
