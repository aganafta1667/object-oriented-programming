using System;

namespace Solution.Shops
{
    public abstract class Barang
    {
        private string _merk;
        public string Merk { get{return _merk;} }
        public Barang(string merk)
        {
            _merk = merk;
        }

    }
}