namespace Virus_Detecter
{
    partial class VirusDetectorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.TBFolderPath = new System.Windows.Forms.TextBox();
            this.btnChooseFile = new System.Windows.Forms.Button();
            this.btnStartScan = new System.Windows.Forms.Button();
            this.ResultLV = new System.Windows.Forms.ListView();
            this.FileName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.FileLocation = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblDelete = new System.Windows.Forms.Label();
            this.lblQuarantine = new System.Windows.Forms.Label();
            this.lblCancel = new System.Windows.Forms.Label();
            this.fadeOutTimer = new System.Windows.Forms.Timer(this.components);
            this.btnActicebtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.PBExit = new System.Windows.Forms.PictureBox();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.TBStatus = new System.Windows.Forms.TextBox();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel4 = new System.Windows.Forms.FlowLayoutPanel();
            this.button4 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBExit)).BeginInit();
            this.SuspendLayout();
            // 
            // TBFolderPath
            // 
            this.TBFolderPath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TBFolderPath.BackColor = System.Drawing.Color.White;
            this.TBFolderPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TBFolderPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TBFolderPath.Location = new System.Drawing.Point(271, 117);
            this.TBFolderPath.Multiline = true;
            this.TBFolderPath.Name = "TBFolderPath";
            this.TBFolderPath.ReadOnly = true;
            this.TBFolderPath.Size = new System.Drawing.Size(503, 20);
            this.TBFolderPath.TabIndex = 0;
            this.TBFolderPath.Text = "Selected Folder :";
            // 
            // btnChooseFile
            // 
            this.btnChooseFile.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnChooseFile.BackColor = System.Drawing.Color.White;
            this.btnChooseFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChooseFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnChooseFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChooseFile.ForeColor = System.Drawing.Color.Black;
            this.btnChooseFile.Location = new System.Drawing.Point(245, 455);
            this.btnChooseFile.Name = "btnChooseFile";
            this.btnChooseFile.Size = new System.Drawing.Size(104, 23);
            this.btnChooseFile.TabIndex = 1;
            this.btnChooseFile.Text = "Choose File";
            this.btnChooseFile.UseVisualStyleBackColor = false;
            this.btnChooseFile.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnStartScan
            // 
            this.btnStartScan.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnStartScan.BackColor = System.Drawing.Color.White;
            this.btnStartScan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStartScan.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnStartScan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartScan.ForeColor = System.Drawing.Color.Black;
            this.btnStartScan.Location = new System.Drawing.Point(697, 455);
            this.btnStartScan.Name = "btnStartScan";
            this.btnStartScan.Size = new System.Drawing.Size(105, 23);
            this.btnStartScan.TabIndex = 2;
            this.btnStartScan.Text = "Start Scan";
            this.btnStartScan.UseVisualStyleBackColor = false;
            this.btnStartScan.Click += new System.EventHandler(this.button2_Click);
            // 
            // ResultLV
            // 
            this.ResultLV.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ResultLV.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ResultLV.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.FileName,
            this.FileLocation,
            this.Status});
            this.ResultLV.HideSelection = false;
            this.ResultLV.Location = new System.Drawing.Point(245, 157);
            this.ResultLV.Name = "ResultLV";
            this.ResultLV.Size = new System.Drawing.Size(557, 229);
            this.ResultLV.TabIndex = 4;
            this.ResultLV.UseCompatibleStateImageBehavior = false;
            this.ResultLV.View = System.Windows.Forms.View.Details;
            this.ResultLV.SelectedIndexChanged += new System.EventHandler(this.ResultLV_SelectedIndexChanged);
            // 
            // FileName
            // 
            this.FileName.Text = "File Name";
            this.FileName.Width = 150;
            // 
            // FileLocation
            // 
            this.FileLocation.Text = "File Location";
            this.FileLocation.Width = 250;
            // 
            // Status
            // 
            this.Status.Text = "Status";
            this.Status.Width = 154;
            // 
            // lblDelete
            // 
            this.lblDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDelete.AutoSize = true;
            this.lblDelete.BackColor = System.Drawing.Color.White;
            this.lblDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDelete.Enabled = false;
            this.lblDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDelete.ForeColor = System.Drawing.Color.Black;
            this.lblDelete.Location = new System.Drawing.Point(268, 501);
            this.lblDelete.Name = "lblDelete";
            this.lblDelete.Size = new System.Drawing.Size(57, 19);
            this.lblDelete.TabIndex = 6;
            this.lblDelete.Text = "Delete";
            this.lblDelete.Visible = false;
            this.lblDelete.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblQuarantine
            // 
            this.lblQuarantine.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblQuarantine.AutoSize = true;
            this.lblQuarantine.BackColor = System.Drawing.Color.White;
            this.lblQuarantine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQuarantine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblQuarantine.Enabled = false;
            this.lblQuarantine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblQuarantine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuarantine.ForeColor = System.Drawing.Color.Black;
            this.lblQuarantine.Location = new System.Drawing.Point(486, 501);
            this.lblQuarantine.Name = "lblQuarantine";
            this.lblQuarantine.Size = new System.Drawing.Size(91, 19);
            this.lblQuarantine.TabIndex = 7;
            this.lblQuarantine.Text = "Quarantine";
            this.lblQuarantine.Visible = false;
            this.lblQuarantine.Click += new System.EventHandler(this.lblQuarantine_Click);
            // 
            // lblCancel
            // 
            this.lblCancel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCancel.AutoSize = true;
            this.lblCancel.BackColor = System.Drawing.Color.White;
            this.lblCancel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblCancel.Enabled = false;
            this.lblCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancel.ForeColor = System.Drawing.Color.Black;
            this.lblCancel.Location = new System.Drawing.Point(722, 501);
            this.lblCancel.Name = "lblCancel";
            this.lblCancel.Size = new System.Drawing.Size(64, 19);
            this.lblCancel.TabIndex = 8;
            this.lblCancel.Text = "Disable";
            this.lblCancel.Visible = false;
            this.lblCancel.Click += new System.EventHandler(this.label4_Click);
            // 
            // fadeOutTimer
            // 
            this.fadeOutTimer.Tick += new System.EventHandler(this.fadeOutTimer_Tick);
            // 
            // btnActicebtn
            // 
            this.btnActicebtn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnActicebtn.BackColor = System.Drawing.Color.White;
            this.btnActicebtn.CausesValidation = false;
            this.btnActicebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActicebtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnActicebtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActicebtn.ForeColor = System.Drawing.Color.Black;
            this.btnActicebtn.Location = new System.Drawing.Point(470, 455);
            this.btnActicebtn.Name = "btnActicebtn";
            this.btnActicebtn.Size = new System.Drawing.Size(115, 23);
            this.btnActicebtn.TabIndex = 16;
            this.btnActicebtn.Text = "Active Button";
            this.btnActicebtn.UseVisualStyleBackColor = false;
            this.btnActicebtn.Click += new System.EventHandler(this.btnActicebtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(88)))), ((int)(((byte)(121)))));
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 556);
            this.panel1.TabIndex = 17;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(170)))), ((int)(((byte)(219)))));
            this.button2.Dock = System.Windows.Forms.DockStyle.Top;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Image = global::Virus_Detecter.Properties.Resources.files_logo_icon_248553__1_;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(0, 129);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(30, 0, 20, 0);
            this.button2.Size = new System.Drawing.Size(200, 60);
            this.button2.TabIndex = 2;
            this.button2.Text = "FILE";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(138)))), ((int)(((byte)(196)))));
            this.button1.Dock = System.Windows.Forms.DockStyle.Top;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Image = global::Virus_Detecter.Properties.Resources.home_icon_icons_com_73532__1_;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(0, 69);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(30, 0, 20, 0);
            this.button1.Size = new System.Drawing.Size(200, 60);
            this.button1.TabIndex = 1;
            this.button1.Text = "HOME";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(88)))), ((int)(((byte)(121)))));
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.pictureBox2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 69);
            this.panel2.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.label2.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(45, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(139, 22);
            this.label2.TabIndex = 15;
            this.label2.Text = "Virxza Protector";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::Virus_Detecter.Properties.Resources.Shield;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Location = new System.Drawing.Point(12, 20);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(27, 25);
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(88)))), ((int)(((byte)(121)))));
            this.panel3.Controls.Add(this.pictureBox1);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.pictureBox5);
            this.panel3.Controls.Add(this.PBExit);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(200, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(651, 69);
            this.panel3.TabIndex = 19;
            this.panel3.Tag = "";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pictureBox1.BackgroundImage = global::Virus_Detecter.Properties.Resources.circle_outline_128__1_;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Location = new System.Drawing.Point(554, 7);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(25, 25);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Quicksand Medium", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(293, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "HOME";
            // 
            // pictureBox5
            // 
            this.pictureBox5.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.BackgroundImage = global::Virus_Detecter.Properties.Resources.circle_outline_128__1_;
            this.pictureBox5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox5.Location = new System.Drawing.Point(585, 7);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(25, 25);
            this.pictureBox5.TabIndex = 13;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Click += new System.EventHandler(this.pictureBox5_Click);
            // 
            // PBExit
            // 
            this.PBExit.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.PBExit.BackgroundImage = global::Virus_Detecter.Properties.Resources.circle_outline_128__1_;
            this.PBExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PBExit.Location = new System.Drawing.Point(616, 7);
            this.PBExit.Name = "PBExit";
            this.PBExit.Size = new System.Drawing.Size(25, 25);
            this.PBExit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.PBExit.TabIndex = 10;
            this.PBExit.TabStop = false;
            this.PBExit.Click += new System.EventHandler(this.PBExit_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel1.ForeColor = System.Drawing.Color.Black;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(245, 126);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(557, 259);
            this.flowLayoutPanel1.TabIndex = 20;
            // 
            // TBStatus
            // 
            this.TBStatus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.TBStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TBStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.TBStatus.Location = new System.Drawing.Point(271, 405);
            this.TBStatus.Name = "TBStatus";
            this.TBStatus.Size = new System.Drawing.Size(503, 22);
            this.TBStatus.TabIndex = 21;
            this.TBStatus.Text = "Status : ";
            this.TBStatus.TextChanged += new System.EventHandler(this.TBStatus_TextChanged);
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel2.ForeColor = System.Drawing.Color.Black;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(256, 415);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(533, 51);
            this.flowLayoutPanel2.TabIndex = 21;
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel3.ForeColor = System.Drawing.Color.Black;
            this.flowLayoutPanel3.Location = new System.Drawing.Point(271, 511);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Size = new System.Drawing.Size(508, 1);
            this.flowLayoutPanel3.TabIndex = 22;
            this.flowLayoutPanel3.Visible = false;
            // 
            // flowLayoutPanel4
            // 
            this.flowLayoutPanel4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.flowLayoutPanel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanel4.ForeColor = System.Drawing.Color.Black;
            this.flowLayoutPanel4.Location = new System.Drawing.Point(527, 472);
            this.flowLayoutPanel4.Name = "flowLayoutPanel4";
            this.flowLayoutPanel4.Size = new System.Drawing.Size(1, 47);
            this.flowLayoutPanel4.TabIndex = 22;
            this.flowLayoutPanel4.Visible = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(137)))), ((int)(((byte)(138)))), ((int)(((byte)(196)))));
            this.button4.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Image = global::Virus_Detecter.Properties.Resources.information_communication_support_service_faq_help_info_icon_219375__1_;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(0, 496);
            this.button4.Name = "button4";
            this.button4.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.button4.Size = new System.Drawing.Size(200, 60);
            this.button4.TabIndex = 4;
            this.button4.Text = "ABOUT";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // VirusDetectorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(211)))), ((int)(((byte)(196)))));
            this.ClientSize = new System.Drawing.Size(851, 556);
            this.Controls.Add(this.TBStatus);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.btnActicebtn);
            this.Controls.Add(this.lblCancel);
            this.Controls.Add(this.lblQuarantine);
            this.Controls.Add(this.lblDelete);
            this.Controls.Add(this.ResultLV);
            this.Controls.Add(this.btnStartScan);
            this.Controls.Add(this.btnChooseFile);
            this.Controls.Add(this.TBFolderPath);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.flowLayoutPanel3);
            this.Controls.Add(this.flowLayoutPanel4);
            this.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "VirusDetectorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Virxza Detector";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PBExit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TBFolderPath;
        private System.Windows.Forms.Button btnChooseFile;
        private System.Windows.Forms.Button btnStartScan;
        private System.Windows.Forms.ListView ResultLV;
        private System.Windows.Forms.ColumnHeader FileName;
        private System.Windows.Forms.ColumnHeader Status;
        private System.Windows.Forms.ColumnHeader FileLocation;
        private System.Windows.Forms.Label lblDelete;
        private System.Windows.Forms.Label lblQuarantine;
        private System.Windows.Forms.Label lblCancel;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Timer fadeOutTimer;
        private System.Windows.Forms.PictureBox PBExit;
        private System.Windows.Forms.Button btnActicebtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox TBStatus;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button4;
    }
}

