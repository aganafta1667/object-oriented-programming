using System;

namespace Solution.ElectronicStore
{
    public class KeranjangBelanja
    {
        private List<ItemBelanja> _items;
        public KeranjangBelanja ()
        {
            _items = new List<ItemBelanja>();
        }
        public List<ItemBelanja> Items {get{return _items;}}
        public void TambahItemBelanja(Produk produk, int kuantitas)
        {
            ItemBelanja item = new ItemBelanja(produk, kuantitas);
            _items.Add(item);
        }
        public double HitungTotalBelanja()
        {
            double total = 0;
            foreach (ItemBelanja item in _items)
            {
                total += item.HitungTotal();
            }
            return total;
        }
    }
}