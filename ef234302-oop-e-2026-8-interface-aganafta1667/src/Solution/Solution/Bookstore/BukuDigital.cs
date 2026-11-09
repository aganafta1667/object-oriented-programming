using System;

namespace Solution.Bookstore
{
    public class BukuDigital : Buku, IDigitalAccessible
    {
        public BukuDigital(string judul, string penulis) : base(judul, penulis)
        {
        }
        public string PrintInfo()
        {
            return $"Buku digital: {Judul} oleh {Penulis}";
        }
        public string AccessDigitalCopy()
        {
            return $"Mengakses salinan digital buku {Judul}";
        }
    }
}