using System;

namespace Solution.Bookstore
{
    public class BukuFisik : Buku
    {
        public BukuFisik(string judul, string penulis) : base(judul, penulis)
        {
        }
        public string PrintInfo()
        {
            return $"Buku fisik: {Judul} oleh {Penulis}";
        }
    }
}