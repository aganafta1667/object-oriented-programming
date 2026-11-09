using System;

namespace Solution.ObjectSorter
{
    public class Buku : Item, ISortable
    {
        private int _jumlahHalaman;
        public Buku(string nama, int jumlahHalaman) : base (nama)
        {
            _jumlahHalaman = jumlahHalaman;
        }
        public int Compare(ISortable other)
        {
            Buku otherBuku = (Buku)other;

            if (_jumlahHalaman < otherBuku._jumlahHalaman)
                return -1;
            else if (_jumlahHalaman > otherBuku._jumlahHalaman)
                return 1;
            else
                return 0;
        }
    }
}