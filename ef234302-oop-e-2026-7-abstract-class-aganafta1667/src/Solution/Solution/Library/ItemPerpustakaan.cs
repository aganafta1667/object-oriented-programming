using System;

namespace Solution.Library
{
    public abstract class ItemPerpustakaan
    {
        private string _id;
        private string _judul;
        public string Id { 
            get{return _id;} 
            set{_id = value;}
        }
        public string Judul { 
            get{return _judul;}
            set{_judul = value;}
        }
        public ItemPerpustakaan(string id, string judul)
        {
            _id = id;
            _judul = judul;
        }
        public abstract int BatasPinjamHari();
    }
}