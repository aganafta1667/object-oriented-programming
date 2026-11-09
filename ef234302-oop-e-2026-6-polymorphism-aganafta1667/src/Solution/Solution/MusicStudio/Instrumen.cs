using System;

namespace Solution.MusicStudio
{
    public class Instrumen
    {
        private string _nama;
        public string Nama { 
            get{return _nama;} 
            set{_nama = value;} 
        }
        public Instrumen (string nama)
        {
            _nama = nama;
        }
        public virtual string Mainkan()
        {
            return "Tidak ada suara";
        }
    }
}