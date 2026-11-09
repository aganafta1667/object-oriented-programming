using System;

namespace Solution.GradingSystem
{
    public abstract class Penilaian
    {
        private string _nama;
        public string Nama { 
            get{return _nama;}
            set{_nama = value;}    
        }
        public Penilaian(string nama)
        {
            _nama = nama;
        }
        public abstract decimal NilaiUtama();
        public abstract decimal NilaiBonus();
        public decimal NilaiAkhir()
        {
            return 0.6m * NilaiUtama() + 0.4m * NilaiBonus();
        }
    }
}