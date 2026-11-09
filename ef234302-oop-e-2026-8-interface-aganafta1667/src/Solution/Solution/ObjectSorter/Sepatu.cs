using System;

namespace Solution.ObjectSorter
{
    public class Sepatu : Item, ISortable
    {
        private int _ukuran;
        public Sepatu(string nama, int ukuran) : base (nama)
        {
            _ukuran = ukuran;
        }
        public int Compare(ISortable other)
        {
            Sepatu otherSepatu = (Sepatu)other;

            if (_ukuran < otherSepatu._ukuran)
                return -1;
            else if (_ukuran > otherSepatu._ukuran)
                return 1;
            else
                return 0;
        }
    }
}