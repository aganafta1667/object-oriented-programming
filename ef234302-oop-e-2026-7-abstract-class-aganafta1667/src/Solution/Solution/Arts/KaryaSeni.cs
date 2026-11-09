using System;

namespace Solution.Arts
{
    public abstract class KaryaSeni
    {
        private string _judul;
        public string Judul { 
            get{return _judul;} 
            set{_judul = value;}
        }
        public KaryaSeni(string judul)
        {
            _judul = judul;
        }
        public abstract string Deskripsi();
        public abstract string Tampilkan();
        public string Info()
        {
            return $"{Judul} - {Deskripsi()} - {Tampilkan()}";
        }
    }
}