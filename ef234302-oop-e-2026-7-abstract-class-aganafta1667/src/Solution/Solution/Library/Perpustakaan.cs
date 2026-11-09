using System;

namespace Solution.Library
{
    public class Perpustakaan
    {
        private List<ItemPerpustakaan> _daftarItem;
        public List<ItemPerpustakaan> ListItem { get{return _daftarItem;} }
        public Perpustakaan()
        {
            _daftarItem = new List<ItemPerpustakaan>();
        }
        public void TambahItem(ItemPerpustakaan item)
        {
            _daftarItem.Add(item);
        }
        public string InfoSemua()
        {
            string hasil = "";
            foreach (ItemPerpustakaan item in _daftarItem)
            {
                hasil += item.Judul + " batas: " + item.BatasPinjamHari() + " hari" + Environment.NewLine;
            }
            return hasil.TrimEnd();
        }
    }
}