using System;

namespace Solution.Zoo
{
    public abstract class Hewan
    {
        private string _nama;
        public string Nama { get{return _nama;} }
        public Hewan(string nama)
        {
            _nama = nama;
        }
    }
}