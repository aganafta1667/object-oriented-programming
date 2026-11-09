using System;
using System.Dynamic;

namespace Solution.OnlineCourse
{
    public class Peserta
    {
        private string _nama;
        private int _usia;
        private string _tingkatPendidikan;
        public string Nama { get{return _nama;} }
        public int Usia { get{return _usia;} }
        public string TingkatPendidikan { get{return _tingkatPendidikan;} }
        public Peserta(string nama, int usia, string tingkatPendidikan)
        {
            _nama = nama;
            _usia = usia;
            _tingkatPendidikan = tingkatPendidikan;
        }
        public void CekKelayakan()
        {
            if (_usia < 18)
            {
                throw new UsiaTidakMemenuhiSyaratException();
            }
            if (_tingkatPendidikan != "Sarjana" && _tingkatPendidikan != "Magister")
            {
                throw new PendidikanTidakMemenuhiSyaratException();
            }
        }
    }
}