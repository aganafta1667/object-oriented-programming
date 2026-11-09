using System;

namespace Solution.ElectronicStore
{
    public class ItemBelanja
    {
        private Produk _produk;
        private int _kuantitas;
        public ItemBelanja (Produk produk, int kuantitas)
        {
            _produk = produk;
            _kuantitas = kuantitas;
        }
        public double HitungTotal()
        {
            return _produk.Harga * _kuantitas;
        }
    }
}