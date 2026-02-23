namespace ProjectUH_DataAbsen
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dateHariTanggal = new System.Windows.Forms.DateTimePicker();
            this.txtNamaSiswa = new System.Windows.Forms.TextBox();
            this.txtKelasSiswa = new System.Windows.Forms.TextBox();
            this.nuNISSiswa = new System.Windows.Forms.NumericUpDown();
            this.nuAbsenSiswa = new System.Windows.Forms.NumericUpDown();
            this.cbKehadiranSiswa = new System.Windows.Forms.ComboBox();
            this.rtbAlasan = new System.Windows.Forms.RichTextBox();
            this.btntambah = new System.Windows.Forms.Button();
            this.PanelEdit = new System.Windows.Forms.Panel();
            this.btncloseedit = new System.Windows.Forms.Button();
            this.label17 = new System.Windows.Forms.Label();
            this.btnedit = new System.Windows.Forms.Button();
            this.editalasan = new System.Windows.Forms.RichTextBox();
            this.editkehadiran = new System.Windows.Forms.ComboBox();
            this.editabsen = new System.Windows.Forms.NumericUpDown();
            this.editNIS = new System.Windows.Forms.NumericUpDown();
            this.editkelas = new System.Windows.Forms.TextBox();
            this.editnama = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Idsiswa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NamaSiswaini = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noNIS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kelasini = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noAbsen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hadir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.alasansiswa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.HariTanggalIni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.chHADIR = new System.Windows.Forms.CheckBox();
            this.chSAKIT = new System.Windows.Forms.CheckBox();
            this.chIZIN = new System.Windows.Forms.CheckBox();
            this.chALFA = new System.Windows.Forms.CheckBox();
            this.btnHapusData = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nuNISSiswa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuAbsenSiswa)).BeginInit();
            this.PanelEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.editabsen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.editNIS)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Courier New", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(68, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(319, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Data Absen Siswa";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(48, 180);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 20);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nama Siswa :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(48, 229);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "NIS :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label4.Location = new System.Drawing.Point(48, 278);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 4;
            this.label4.Text = "Kelas :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label5.Location = new System.Drawing.Point(50, 323);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 5;
            this.label5.Text = "Absen :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label6.Location = new System.Drawing.Point(46, 382);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 20);
            this.label6.TabIndex = 6;
            this.label6.Text = "Kehadiran :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label7.Location = new System.Drawing.Point(46, 438);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 20);
            this.label7.TabIndex = 7;
            this.label7.Text = "Alasan :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label8.Location = new System.Drawing.Point(44, 105);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(115, 20);
            this.label8.TabIndex = 8;
            this.label8.Text = "Hari / Tanggal :";
            // 
            // dateHariTanggal
            // 
            this.dateHariTanggal.Location = new System.Drawing.Point(176, 98);
            this.dateHariTanggal.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dateHariTanggal.Name = "dateHariTanggal";
            this.dateHariTanggal.Size = new System.Drawing.Size(298, 26);
            this.dateHariTanggal.TabIndex = 9;
            // 
            // txtNamaSiswa
            // 
            this.txtNamaSiswa.Location = new System.Drawing.Point(176, 175);
            this.txtNamaSiswa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNamaSiswa.Name = "txtNamaSiswa";
            this.txtNamaSiswa.Size = new System.Drawing.Size(298, 26);
            this.txtNamaSiswa.TabIndex = 10;
            this.txtNamaSiswa.TextChanged += new System.EventHandler(this.txtNamaSiswa_TextChanged);
            // 
            // txtKelasSiswa
            // 
            this.txtKelasSiswa.Enabled = false;
            this.txtKelasSiswa.Location = new System.Drawing.Point(176, 274);
            this.txtKelasSiswa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtKelasSiswa.Name = "txtKelasSiswa";
            this.txtKelasSiswa.Size = new System.Drawing.Size(298, 26);
            this.txtKelasSiswa.TabIndex = 11;
            // 
            // nuNISSiswa
            // 
            this.nuNISSiswa.Enabled = false;
            this.nuNISSiswa.Location = new System.Drawing.Point(176, 226);
            this.nuNISSiswa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nuNISSiswa.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.nuNISSiswa.Name = "nuNISSiswa";
            this.nuNISSiswa.Size = new System.Drawing.Size(300, 26);
            this.nuNISSiswa.TabIndex = 12;
            // 
            // nuAbsenSiswa
            // 
            this.nuAbsenSiswa.Enabled = false;
            this.nuAbsenSiswa.Location = new System.Drawing.Point(176, 320);
            this.nuAbsenSiswa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nuAbsenSiswa.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.nuAbsenSiswa.Name = "nuAbsenSiswa";
            this.nuAbsenSiswa.Size = new System.Drawing.Size(300, 26);
            this.nuAbsenSiswa.TabIndex = 13;
            // 
            // cbKehadiranSiswa
            // 
            this.cbKehadiranSiswa.Enabled = false;
            this.cbKehadiranSiswa.FormattingEnabled = true;
            this.cbKehadiranSiswa.Location = new System.Drawing.Point(176, 377);
            this.cbKehadiranSiswa.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cbKehadiranSiswa.Name = "cbKehadiranSiswa";
            this.cbKehadiranSiswa.Size = new System.Drawing.Size(298, 28);
            this.cbKehadiranSiswa.TabIndex = 14;
            this.cbKehadiranSiswa.Text = "None";
            this.cbKehadiranSiswa.SelectedIndexChanged += new System.EventHandler(this.cbKehadiranSiswa_SelectedIndexChanged);
            // 
            // rtbAlasan
            // 
            this.rtbAlasan.Enabled = false;
            this.rtbAlasan.Location = new System.Drawing.Point(176, 438);
            this.rtbAlasan.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.rtbAlasan.Name = "rtbAlasan";
            this.rtbAlasan.Size = new System.Drawing.Size(298, 170);
            this.rtbAlasan.TabIndex = 15;
            this.rtbAlasan.Text = "none";
            // 
            // btntambah
            // 
            this.btntambah.Location = new System.Drawing.Point(176, 620);
            this.btntambah.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btntambah.Name = "btntambah";
            this.btntambah.Size = new System.Drawing.Size(300, 35);
            this.btntambah.TabIndex = 16;
            this.btntambah.Text = "Tambah";
            this.btntambah.UseVisualStyleBackColor = true;
            this.btntambah.Click += new System.EventHandler(this.btntambah_Click);
            // 
            // PanelEdit
            // 
            this.PanelEdit.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.PanelEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PanelEdit.Controls.Add(this.btncloseedit);
            this.PanelEdit.Controls.Add(this.label17);
            this.PanelEdit.Controls.Add(this.btnedit);
            this.PanelEdit.Controls.Add(this.editalasan);
            this.PanelEdit.Controls.Add(this.editkehadiran);
            this.PanelEdit.Controls.Add(this.editabsen);
            this.PanelEdit.Controls.Add(this.editNIS);
            this.PanelEdit.Controls.Add(this.editkelas);
            this.PanelEdit.Controls.Add(this.editnama);
            this.PanelEdit.Controls.Add(this.label11);
            this.PanelEdit.Controls.Add(this.label12);
            this.PanelEdit.Controls.Add(this.label13);
            this.PanelEdit.Controls.Add(this.label14);
            this.PanelEdit.Controls.Add(this.label15);
            this.PanelEdit.Controls.Add(this.label16);
            this.PanelEdit.Location = new System.Drawing.Point(1316, 51);
            this.PanelEdit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.PanelEdit.Name = "PanelEdit";
            this.PanelEdit.Size = new System.Drawing.Size(482, 588);
            this.PanelEdit.TabIndex = 19;
            this.PanelEdit.Visible = false;
            this.PanelEdit.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelEdit_Paint);
            // 
            // btncloseedit
            // 
            this.btncloseedit.BackColor = System.Drawing.Color.DarkRed;
            this.btncloseedit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncloseedit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btncloseedit.Location = new System.Drawing.Point(441, 0);
            this.btncloseedit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btncloseedit.Name = "btncloseedit";
            this.btncloseedit.Size = new System.Drawing.Size(44, 35);
            this.btncloseedit.TabIndex = 25;
            this.btncloseedit.Text = "X";
            this.btncloseedit.UseVisualStyleBackColor = false;
            this.btncloseedit.Click += new System.EventHandler(this.btncloseedit_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Courier New", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(88, 25);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(300, 36);
            this.label17.TabIndex = 20;
            this.label17.Text = "Edit Data Siswa";
            // 
            // btnedit
            // 
            this.btnedit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnedit.Location = new System.Drawing.Point(156, 537);
            this.btnedit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(300, 35);
            this.btnedit.TabIndex = 31;
            this.btnedit.Text = "Edit";
            this.btnedit.UseVisualStyleBackColor = false;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click);
            // 
            // editalasan
            // 
            this.editalasan.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.editalasan.Location = new System.Drawing.Point(156, 355);
            this.editalasan.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editalasan.Name = "editalasan";
            this.editalasan.Size = new System.Drawing.Size(298, 170);
            this.editalasan.TabIndex = 30;
            this.editalasan.Text = "";
            // 
            // editkehadiran
            // 
            this.editkehadiran.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.editkehadiran.FormattingEnabled = true;
            this.editkehadiran.Location = new System.Drawing.Point(156, 294);
            this.editkehadiran.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editkehadiran.Name = "editkehadiran";
            this.editkehadiran.Size = new System.Drawing.Size(298, 28);
            this.editkehadiran.TabIndex = 29;
            this.editkehadiran.SelectedIndexChanged += new System.EventHandler(this.editkehadiran_SelectedIndexChanged);
            // 
            // editabsen
            // 
            this.editabsen.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.editabsen.Location = new System.Drawing.Point(156, 237);
            this.editabsen.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editabsen.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.editabsen.Name = "editabsen";
            this.editabsen.Size = new System.Drawing.Size(300, 26);
            this.editabsen.TabIndex = 28;
            // 
            // editNIS
            // 
            this.editNIS.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.editNIS.Location = new System.Drawing.Point(156, 143);
            this.editNIS.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editNIS.Maximum = new decimal(new int[] {
            -1530494976,
            232830,
            0,
            0});
            this.editNIS.Name = "editNIS";
            this.editNIS.Size = new System.Drawing.Size(300, 26);
            this.editNIS.TabIndex = 27;
            // 
            // editkelas
            // 
            this.editkelas.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.editkelas.Location = new System.Drawing.Point(156, 191);
            this.editkelas.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editkelas.Name = "editkelas";
            this.editkelas.Size = new System.Drawing.Size(298, 26);
            this.editkelas.TabIndex = 26;
            // 
            // editnama
            // 
            this.editnama.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.editnama.Location = new System.Drawing.Point(156, 92);
            this.editnama.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.editnama.Name = "editnama";
            this.editnama.Size = new System.Drawing.Size(298, 26);
            this.editnama.TabIndex = 25;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(27, 355);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(66, 20);
            this.label11.TabIndex = 24;
            this.label11.Text = "Alasan :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(27, 298);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(89, 20);
            this.label12.TabIndex = 23;
            this.label12.Text = "Kehadiran :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(30, 240);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(63, 20);
            this.label13.TabIndex = 22;
            this.label13.Text = "Absen :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(28, 195);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(56, 20);
            this.label14.TabIndex = 21;
            this.label14.Text = "Kelas :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(28, 146);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(44, 20);
            this.label15.TabIndex = 20;
            this.label15.Text = "NIS :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(28, 97);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(105, 20);
            this.label16.TabIndex = 19;
            this.label16.Text = "Nama Siswa :";
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.SlateGray;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Idsiswa,
            this.NamaSiswaini,
            this.noNIS,
            this.Kelasini,
            this.noAbsen,
            this.hadir,
            this.alasansiswa,
            this.HariTanggalIni});
            this.dataGridView1.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dataGridView1.Location = new System.Drawing.Point(510, 20);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(1290, 620);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Idsiswa
            // 
            this.Idsiswa.HeaderText = "Idsiswa";
            this.Idsiswa.MinimumWidth = 8;
            this.Idsiswa.Name = "Idsiswa";
            this.Idsiswa.ReadOnly = true;
            this.Idsiswa.Width = 150;
            // 
            // NamaSiswaini
            // 
            this.NamaSiswaini.HeaderText = "Nama Siswa";
            this.NamaSiswaini.MinimumWidth = 8;
            this.NamaSiswaini.Name = "NamaSiswaini";
            this.NamaSiswaini.ReadOnly = true;
            this.NamaSiswaini.Width = 150;
            // 
            // noNIS
            // 
            this.noNIS.HeaderText = "NIS";
            this.noNIS.MinimumWidth = 8;
            this.noNIS.Name = "noNIS";
            this.noNIS.ReadOnly = true;
            this.noNIS.Width = 150;
            // 
            // Kelasini
            // 
            this.Kelasini.HeaderText = "Kelas";
            this.Kelasini.MinimumWidth = 8;
            this.Kelasini.Name = "Kelasini";
            this.Kelasini.ReadOnly = true;
            this.Kelasini.Width = 150;
            // 
            // noAbsen
            // 
            this.noAbsen.HeaderText = "Absen";
            this.noAbsen.MinimumWidth = 8;
            this.noAbsen.Name = "noAbsen";
            this.noAbsen.ReadOnly = true;
            this.noAbsen.Width = 150;
            // 
            // hadir
            // 
            this.hadir.HeaderText = "Kehadiran";
            this.hadir.MinimumWidth = 8;
            this.hadir.Name = "hadir";
            this.hadir.ReadOnly = true;
            this.hadir.Width = 150;
            // 
            // alasansiswa
            // 
            this.alasansiswa.HeaderText = "Alasan";
            this.alasansiswa.MinimumWidth = 8;
            this.alasansiswa.Name = "alasansiswa";
            this.alasansiswa.ReadOnly = true;
            this.alasansiswa.Width = 150;
            // 
            // HariTanggalIni
            // 
            this.HariTanggalIni.HeaderText = "Hari/Tanggal";
            this.HariTanggalIni.MinimumWidth = 8;
            this.HariTanggalIni.Name = "HariTanggalIni";
            this.HariTanggalIni.ReadOnly = true;
            this.HariTanggalIni.Width = 150;
            // 
            // chHADIR
            // 
            this.chHADIR.AutoSize = true;
            this.chHADIR.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chHADIR.Location = new System.Drawing.Point(510, 651);
            this.chHADIR.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chHADIR.Name = "chHADIR";
            this.chHADIR.Size = new System.Drawing.Size(122, 24);
            this.chHADIR.TabIndex = 20;
            this.chHADIR.Text = "Check Hadir";
            this.chHADIR.UseVisualStyleBackColor = true;
            this.chHADIR.CheckedChanged += new System.EventHandler(this.chHADIR_CheckedChanged);
            // 
            // chSAKIT
            // 
            this.chSAKIT.AutoSize = true;
            this.chSAKIT.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chSAKIT.Location = new System.Drawing.Point(646, 651);
            this.chSAKIT.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chSAKIT.Name = "chSAKIT";
            this.chSAKIT.Size = new System.Drawing.Size(120, 24);
            this.chSAKIT.TabIndex = 21;
            this.chSAKIT.Text = "Check Sakit";
            this.chSAKIT.UseVisualStyleBackColor = true;
            this.chSAKIT.CheckedChanged += new System.EventHandler(this.chSAKIT_CheckedChanged);
            // 
            // chIZIN
            // 
            this.chIZIN.AutoSize = true;
            this.chIZIN.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chIZIN.Location = new System.Drawing.Point(782, 651);
            this.chIZIN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chIZIN.Name = "chIZIN";
            this.chIZIN.Size = new System.Drawing.Size(109, 24);
            this.chIZIN.TabIndex = 22;
            this.chIZIN.Text = "Check Izin";
            this.chIZIN.UseVisualStyleBackColor = true;
            this.chIZIN.CheckedChanged += new System.EventHandler(this.chIZIN_CheckedChanged);
            // 
            // chALFA
            // 
            this.chALFA.AutoSize = true;
            this.chALFA.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.chALFA.Location = new System.Drawing.Point(904, 651);
            this.chALFA.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chALFA.Name = "chALFA";
            this.chALFA.Size = new System.Drawing.Size(216, 24);
            this.chALFA.TabIndex = 23;
            this.chALFA.Text = "Check Tanpa Keterangan";
            this.chALFA.UseVisualStyleBackColor = true;
            this.chALFA.CheckedChanged += new System.EventHandler(this.chALFA_CheckedChanged);
            // 
            // btnHapusData
            // 
            this.btnHapusData.BackColor = System.Drawing.Color.IndianRed;
            this.btnHapusData.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnHapusData.Location = new System.Drawing.Point(1500, 645);
            this.btnHapusData.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnHapusData.Name = "btnHapusData";
            this.btnHapusData.Size = new System.Drawing.Size(300, 35);
            this.btnHapusData.TabIndex = 24;
            this.btnHapusData.Text = "Hapus Data Siswa";
            this.btnHapusData.UseVisualStyleBackColor = false;
            this.btnHapusData.Click += new System.EventHandler(this.btnHapusData_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Courier New", 5.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 677);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(287, 14);
            this.label9.TabIndex = 25;
            this.label9.Text = "By Livia Noorafni Fadilah (21) XI PPLG 4";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1816, 692);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnHapusData);
            this.Controls.Add(this.chALFA);
            this.Controls.Add(this.chIZIN);
            this.Controls.Add(this.chSAKIT);
            this.Controls.Add(this.chHADIR);
            this.Controls.Add(this.PanelEdit);
            this.Controls.Add(this.btntambah);
            this.Controls.Add(this.rtbAlasan);
            this.Controls.Add(this.cbKehadiranSiswa);
            this.Controls.Add(this.nuAbsenSiswa);
            this.Controls.Add(this.nuNISSiswa);
            this.Controls.Add(this.txtKelasSiswa);
            this.Controls.Add(this.txtNamaSiswa);
            this.Controls.Add(this.dateHariTanggal);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Aplikasi Data Absen Siswa";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nuNISSiswa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuAbsenSiswa)).EndInit();
            this.PanelEdit.ResumeLayout(false);
            this.PanelEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.editabsen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.editNIS)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dateHariTanggal;
        private System.Windows.Forms.TextBox txtNamaSiswa;
        private System.Windows.Forms.TextBox txtKelasSiswa;
        private System.Windows.Forms.NumericUpDown nuNISSiswa;
        private System.Windows.Forms.NumericUpDown nuAbsenSiswa;
        private System.Windows.Forms.ComboBox cbKehadiranSiswa;
        private System.Windows.Forms.RichTextBox rtbAlasan;
        private System.Windows.Forms.Button btntambah;
        private System.Windows.Forms.Panel PanelEdit;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnedit;
        private System.Windows.Forms.RichTextBox editalasan;
        private System.Windows.Forms.ComboBox editkehadiran;
        private System.Windows.Forms.NumericUpDown editabsen;
        private System.Windows.Forms.NumericUpDown editNIS;
        private System.Windows.Forms.TextBox editkelas;
        private System.Windows.Forms.TextBox editnama;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.CheckBox chHADIR;
        private System.Windows.Forms.CheckBox chSAKIT;
        private System.Windows.Forms.CheckBox chIZIN;
        private System.Windows.Forms.CheckBox chALFA;
        private System.Windows.Forms.DataGridViewTextBoxColumn Idsiswa;
        private System.Windows.Forms.DataGridViewTextBoxColumn NamaSiswaini;
        private System.Windows.Forms.DataGridViewTextBoxColumn noNIS;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kelasini;
        private System.Windows.Forms.DataGridViewTextBoxColumn noAbsen;
        private System.Windows.Forms.DataGridViewTextBoxColumn hadir;
        private System.Windows.Forms.DataGridViewTextBoxColumn alasansiswa;
        private System.Windows.Forms.DataGridViewTextBoxColumn HariTanggalIni;
        private System.Windows.Forms.Button btnHapusData;
        private System.Windows.Forms.Button btncloseedit;
        private System.Windows.Forms.Label label9;
    }
}

