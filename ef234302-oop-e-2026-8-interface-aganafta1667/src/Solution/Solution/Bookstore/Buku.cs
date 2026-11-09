using System;

namespace Solution.Bookstore
{
    public abstract class Buku
    {
        private string _judul;
        private string _penulis;
        public string Judul { get{return _judul;} }
        public string Penulis { get{return _penulis;} }
        public Buku(string judul, string penulis) 
        {
            _judul = judul;
            _penulis = penulis;
        }
    }
}