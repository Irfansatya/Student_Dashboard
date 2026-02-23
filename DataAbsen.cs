using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProjectUH_DataAbsen
{
    public class DataAbsen
    {
        private int Id;
        private string Nama;
        private int NIS;
        private string Kelas;
        private int Absen;
        private string Kehadiran;
        private String Alasan;
        private DateTime Haritanggal;

        public int ID { get => Id;}
        public string NAMA { get => Nama;}
        public int NISS { get => NIS;}
        public string KELAS { get => Kelas;}
        public int ABSEN { get => Absen;}
        public string KEHADIRAN { get => Kehadiran; }
        public string ALASAN { get => Alasan;   }
        public DateTime HARITANGGAL { get => Haritanggal; }

        public void CheckMasuk()
        {
            throw new System.NotImplementedException();
        }

        public void CheckIzin()
        {
            throw new System.NotImplementedException();
        }

        public void CheckSakit()
        {
            throw new System.NotImplementedException();
        }

        public void CheckAlfa()
        {
            throw new System.NotImplementedException();
        }

        public void EditData(string nama, int nis, string kelas, int absen, string kehadiran, string alasan)
        {
            this.Nama = nama;
            this.NIS = nis;
            this.Kelas = kelas;
            this.Absen = absen;
            this.Kehadiran = kehadiran;
            this.Alasan = alasan;
        }

        public void IsiData(int siswaID, string nama, int nis, string kelas, int absen, string kehadiran, string alasan, DateTime tanggal)
        {
            this.Id = siswaID;
            this.Nama = nama;
            this.NIS = nis;
            this.Kelas = kelas;
            this.Absen = absen;
            this.Kehadiran = kehadiran;
            this.Alasan = alasan;
            this.Haritanggal = tanggal;

        }
    }
}