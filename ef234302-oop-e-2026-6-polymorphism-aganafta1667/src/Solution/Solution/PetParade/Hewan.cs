using System;
using System.Diagnostics.Contracts;

namespace Solution.PetParade
{
    public class Hewan
    {
        private string _nama;
        public string Nama { 
            get{return _nama;} 
            set{_nama = value;} 
        }
        public Hewan (string nama) 
        {
            _nama = nama;
        }
        public virtual string Bersuara()
        {
            return "Tidak diketahui";
        }
    }
}