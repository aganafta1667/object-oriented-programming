using System;

namespace Solution.GradingSystem
{
    public class RekapNilai
    {
        private List<Penilaian> _daftarPenilaian;
        public List<Penilaian> ListPenilaian { get{return _daftarPenilaian;} }
        public RekapNilai() 
        {
            _daftarPenilaian = new List<Penilaian>();
        }
        public void Tambah(Penilaian penilaian)
        {
            _daftarPenilaian.Add(penilaian);
        }
        public string CetakNilai()
        {
            string hasil ="";
            foreach (Penilaian penilaian in _daftarPenilaian)
            {
                hasil += penilaian.Nama + " nilai akhir: " + penilaian.NilaiAkhir().ToString("F0") + Environment.NewLine;
            }
            return hasil.TrimEnd();
        }
    }
}