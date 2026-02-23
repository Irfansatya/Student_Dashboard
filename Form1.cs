using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectUH_DataAbsen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            cbKehadiranSiswa.Items.Add("None");
            cbKehadiranSiswa.Items.Add("Hadir");
            cbKehadiranSiswa.Items.Add("Sakit");
            cbKehadiranSiswa.Items.Add("Izin");
            cbKehadiranSiswa.Items.Add("Tanpa Keterangan");

            editkehadiran.Items.Add("None");
            editkehadiran.Items.Add("Hadir");
            editkehadiran.Items.Add("Sakit");
            editkehadiran.Items.Add("Izin");
            editkehadiran.Items.Add("Tanpa Keterangan");
        }

        List<DataAbsen> ListSiswa = new List<DataAbsen>();
        public int siswaID = 0;

        private int IDBeda()
        {
            int nowID = 1;
            while (true)
            {
                bool IDsama = false;
                foreach (DataAbsen checkData in ListSiswa)
                {
                    if (checkData.ID == nowID)
                        IDsama = true;
                }

                if (IDsama)
                    nowID += 1;
                else
                    break;
            }
            return nowID;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            RefreshDataGrid();
        }

        private void btntambah_Click(object sender, EventArgs e)
        {
            DataAbsen databaru = new DataAbsen();
            siswaID = IDBeda();
            if (txtNamaSiswa.Text == "")
            {
                MessageBox.Show("Isi terlebih dahulu nama siswa");
            } 
            else if (nuNISSiswa.Value == 0){
                MessageBox.Show("Isi terlebih dahulu NIS siswa");
            } 
            else if (txtKelasSiswa.Text == "")
            {
                MessageBox.Show("Isi terlebih dahulu Kelas siswa");
            }
            else if (nuAbsenSiswa.Value == 0)
            {
                MessageBox.Show("Isi terlebih dahulu Absen siswa");
            }
            else if (cbKehadiranSiswa.Text == "none" || cbKehadiranSiswa.Text == "")
            {
                MessageBox.Show("Check Kehadiran siswa terlebih dahulu");
            }
            else 
            {
                databaru.IsiData(siswaID, txtNamaSiswa.Text, (int)nuNISSiswa.Value,
                txtKelasSiswa.Text, (int)nuAbsenSiswa.Value, cbKehadiranSiswa.Text,
                rtbAlasan.Text, dateHariTanggal.Value);

                ListSiswa.Add(databaru);
                RefreshDataGrid();

                txtNamaSiswa.Text = "";
                nuNISSiswa.Value = 0;
                txtKelasSiswa.Text = "";
                nuAbsenSiswa.Value = 0;
                cbKehadiranSiswa.Text = "none";
                rtbAlasan.Text = "";

                SaveData();
            }
            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (DataAbsen getdata in ListSiswa)
            {
                string[] newRow = { "", "", "", "", "", "", "", "" };
                newRow[0] = getdata.ID.ToString();
                newRow[1] = getdata.NAMA;
                newRow[2] = getdata.NISS.ToString();
                newRow[3] = getdata.KELAS;
                newRow[4] = getdata.ABSEN.ToString();
                newRow[5] = getdata.KEHADIRAN;
                newRow[6] = getdata.ALASAN;
                newRow[7] = getdata.HARITANGGAL.ToString();
                dataGridView1.Rows.Add(newRow);
            }
        }

        private DataAbsen PilihData()
        {
            int intID = 0;
            for (int i = 0; i < dataGridView1.Rows.Count; i += 1)
            {
                if (dataGridView1.Rows[i].Selected)
                {
                    intID = int.Parse(dataGridView1.Rows[i].Cells[0].Value.ToString());
                    break;
                }
            }
            DataAbsen getdata = new DataAbsen();
            foreach (DataAbsen checkData in ListSiswa)
            {
                if (checkData.ID == intID)
                    getdata = checkData;
            }
            return getdata;
        }

        private void btnHapusData_Click(object sender, EventArgs e)
        {
            DataAbsen getdata = PilihData();
            if (ListSiswa.Contains(getdata))
                ListSiswa.Remove(getdata);
            RefreshDataGrid();
            PanelEdit.Visible = false;
            SaveData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataAbsen getdata = PilihData();
            PanelEdit.Visible = true;
            editnama.Text = getdata.NAMA;
            editNIS.Value = getdata.NISS;
            editkelas.Text = getdata.KELAS;
            editabsen.Value = getdata.ABSEN;
            editkehadiran.Text = getdata.KEHADIRAN;
            editalasan.Text = getdata.ALASAN;
        }

        private void btncloseedit_Click(object sender, EventArgs e)
        {
            PanelEdit.Visible = false;
        }

        private void btnedit_Click(object sender, EventArgs e)
        {
            DataAbsen getdata = PilihData();
            getdata.EditData
                (editnama.Text, (int)editNIS.Value,
                editkelas.Text, (int)editabsen.Value, editkehadiran.Text,
                editalasan.Text);
            RefreshDataGrid();
            PanelEdit.Visible = false;
            SaveData();
        }

        private void RefreshDataHadir()
        {
            dataGridView1.Rows.Clear();
            foreach (DataAbsen getdata in ListSiswa)
            {
                if (getdata.KEHADIRAN == "Hadir")
                {
                    string[] newRow = { "", "", "", "", "", "", "", "" };
                    newRow[0] = getdata.ID.ToString();
                    newRow[1] = getdata.NAMA;
                    newRow[2] = getdata.NISS.ToString();
                    newRow[3] = getdata.KELAS;
                    newRow[4] = getdata.ABSEN.ToString();
                    newRow[5] = getdata.KEHADIRAN;
                    newRow[6] = getdata.ALASAN;
                    newRow[7] = getdata.HARITANGGAL.ToString();
                    dataGridView1.Rows.Add(newRow);
                }
            }
        }

        private void chHADIR_CheckedChanged(object sender, EventArgs e)
        {
            if (chHADIR.Checked)
                RefreshDataHadir();
            else
                RefreshDataGrid();
        }

        private void RefreshDataSakit()
        {
            dataGridView1.Rows.Clear();
            foreach (DataAbsen getdata in ListSiswa)
            {
                if (getdata.KEHADIRAN == "Sakit")
                {
                    string[] newRow = { "", "", "", "", "", "", "", "" };
                    newRow[0] = getdata.ID.ToString();
                    newRow[1] = getdata.NAMA;
                    newRow[2] = getdata.NISS.ToString();
                    newRow[3] = getdata.KELAS;
                    newRow[4] = getdata.ABSEN.ToString();
                    newRow[5] = getdata.KEHADIRAN;
                    newRow[6] = getdata.ALASAN;
                    newRow[7] = getdata.HARITANGGAL.ToString();
                    dataGridView1.Rows.Add(newRow);
                }
            }
        }

        private void chSAKIT_CheckedChanged(object sender, EventArgs e)
        {
            if (chSAKIT.Checked)
                RefreshDataSakit();
            else
                RefreshDataGrid();
        }

        private void RefreshDataIzin()
        {
            dataGridView1.Rows.Clear();
            foreach (DataAbsen getdata in ListSiswa)
            {
                if (getdata.KEHADIRAN == "Izin")
                {
                    string[] newRow = { "", "", "", "", "", "", "", "" };
                    newRow[0] = getdata.ID.ToString();
                    newRow[1] = getdata.NAMA;
                    newRow[2] = getdata.NISS.ToString();
                    newRow[3] = getdata.KELAS;
                    newRow[4] = getdata.ABSEN.ToString();
                    newRow[5] = getdata.KEHADIRAN;
                    newRow[6] = getdata.ALASAN;
                    newRow[7] = getdata.HARITANGGAL.ToString();
                    dataGridView1.Rows.Add(newRow);
                }
            }
        }

        private void chIZIN_CheckedChanged(object sender, EventArgs e)
        {
            if (chIZIN.Checked)
                RefreshDataIzin();
            else
                RefreshDataGrid();
        }

        private void RefreshDataAlfa()
        {
            dataGridView1.Rows.Clear();
            foreach (DataAbsen getdata in ListSiswa)
            {
                if (getdata.KEHADIRAN == "Tanpa Keterangan")
                {
                    string[] newRow = { "", "", "", "", "", "", "", "" };
                    newRow[0] = getdata.ID.ToString();
                    newRow[1] = getdata.NAMA;
                    newRow[2] = getdata.NISS.ToString();
                    newRow[3] = getdata.KELAS;
                    newRow[4] = getdata.ABSEN.ToString();
                    newRow[5] = getdata.KEHADIRAN;
                    newRow[6] = getdata.ALASAN;
                    newRow[7] = getdata.HARITANGGAL.ToString();
                    dataGridView1.Rows.Add(newRow);
                }
            }
        }

        private void chALFA_CheckedChanged(object sender, EventArgs e)
        {
            if (chALFA.Checked)
                RefreshDataAlfa();
            else
                RefreshDataGrid();
        }

        private void SaveData()
        {
            if (File.Exists("data.csv"))
                File.Delete("data.csv");
            StreamWriter sw = new StreamWriter("data.csv");
            foreach (DataAbsen getdata in ListSiswa)
                sw.WriteLine(getdata.ID.ToString() + "," +
                    getdata.NAMA.ToString() + "," +
                    getdata.NISS.ToString() + "," +
                    getdata.KELAS.ToString() + "," +
                    getdata.ABSEN.ToString() + "," +
                    getdata.KEHADIRAN.ToString() + "," +
                    getdata.ALASAN.ToString() + "," +
                    getdata.HARITANGGAL.ToString() + "");
            sw.Close();
        }

        private void LoadData()
        {
            if (File.Exists("data.csv"))
            {
                StreamReader sr = new StreamReader("data.csv");
                string line = sr.ReadLine();
                while (line != null)
                {
                    if (!line.Contains("#"))
                    {
                        string[] strSplit = line.Split(',');
                        int Idsiswa = int.Parse(strSplit[0]);
                        string NamaSiswaini = strSplit[1];
                        int noNIS = int.Parse(strSplit[2]);
                        string Kelasini = strSplit[3];
                        int noAbsen = int.Parse(strSplit[4]);
                        string hadir = strSplit[5];
                        string alasansiswa = strSplit[6];
                        DateTime HariTanggalini = DateTime.Parse(strSplit[7]);
                        DataAbsen dataBaru = new DataAbsen();
                        dataBaru.IsiData(Idsiswa, NamaSiswaini, noNIS, Kelasini, noAbsen, hadir, alasansiswa, HariTanggalini);
                        ListSiswa.Add(dataBaru);
                    }
                    line = sr.ReadLine();
                }
                sr.Close();
            }
        }

        private void cbKehadiranSiswa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbKehadiranSiswa.Text == "Hadir")
            {
                rtbAlasan.Enabled = false;
            }
            else if (cbKehadiranSiswa.Text == "Tanpa Keterangan")
            {
                rtbAlasan.Enabled = false;
            }
            else if (cbKehadiranSiswa.Text == "Izin")
            {
                rtbAlasan.Enabled = true;
            }
            else if (cbKehadiranSiswa.Text == "Sakit")
            {
                rtbAlasan.Enabled = true;
            }
            else
            {
                rtbAlasan.Enabled = false;
            }
        }

        private void txtNamaSiswa_TextChanged(object sender, EventArgs e)
        {
            if (txtNamaSiswa.Text == "")
            {
                nuNISSiswa.Enabled = false;
                txtKelasSiswa.Enabled = false;
                nuAbsenSiswa.Enabled = false;
                cbKehadiranSiswa.Enabled = false;
                rtbAlasan.Enabled = false;
            }
            else
            {
                nuNISSiswa.Enabled = true;
                txtKelasSiswa.Enabled = true;
                nuAbsenSiswa.Enabled = true;
                cbKehadiranSiswa.Enabled = true;
            }
        }

        private void editkehadiran_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PanelEdit_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
