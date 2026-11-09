using System;

namespace Solution.ElectronicStore
{
    public class Produk
    {
        private string _nama;
        private double _harga;
        public Produk(string nama, double harga) {
            _nama = nama;
            _harga = harga;
        }
        public string Nama
        {
            get {return _nama;}
            set {_nama = value;}
        }
        public double Harga
        {
            get {return _harga;}
            set {_harga = value;}
        }
    }
}