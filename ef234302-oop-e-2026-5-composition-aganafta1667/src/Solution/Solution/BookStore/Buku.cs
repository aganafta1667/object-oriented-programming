using System;

namespace Solution.BookStore
{
    public class Buku
    {
        private string _isbn;
        private string _judul;
        private double _harga;
        public Buku (string isbn, string judul, double harga)
        {
            _isbn = isbn;
            _judul = judul;
            _harga = harga;
        }
        public string Isbn { get{return _isbn;} }
        public string Judul { get{return _judul;} }
        public double Harga { get{return _harga;} }
        public bool IsIsbnMatch (string isbn)
        {
            return _isbn == isbn;
        }
        public string GetInfo()
        {
            return $"ISBN: {Isbn}, Judul: {Judul}, Harga: {Harga}";
        }
    }
}