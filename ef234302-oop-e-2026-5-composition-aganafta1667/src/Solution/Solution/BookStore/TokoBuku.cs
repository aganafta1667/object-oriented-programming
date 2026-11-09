using System;
using System.Runtime.CompilerServices;

namespace Solution.BookStore
{
    public class TokoBuku
    {
        private List<Buku> _daftarBuku;
        public TokoBuku ()
        {
            _daftarBuku = new List<Buku>();
        }
        public List<Buku> DaftarBuku  
        { 
            get {return _daftarBuku;}
            set{_daftarBuku = value;} 
        }
        public void TambahBuku (Buku buku)
        {
            _daftarBuku.Add(buku);
        }
        public Buku CariBuku (string isbn)
        {
            foreach (Buku buku in _daftarBuku)
            {
                if (buku.IsIsbnMatch(isbn)) return buku;
            }
            return null;
        }
        public bool HapusBuku(string isbn)
        {
            Buku buku = CariBuku(isbn);

            if (buku != null)
            {
                _daftarBuku.Remove(buku);
                return true;
            }

            return false;
        }
        public void GetDaftarBuku ()
        {
            foreach (Buku buku in _daftarBuku)
            {
                Console.WriteLine(buku.GetInfo());
            }
        }
     }
}