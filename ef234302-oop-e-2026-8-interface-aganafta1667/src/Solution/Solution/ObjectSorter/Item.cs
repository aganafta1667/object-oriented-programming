using System;

namespace Solution.ObjectSorter
{
    public abstract class Item
    {
        private string _nama;
        public string Nama { get{return _nama;} }
        public Item (string nama)
        {
            _nama = nama;   
        }
        public override string ToString()
        {
            return Nama;
        }        
    }
}