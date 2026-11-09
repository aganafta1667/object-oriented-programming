using System;

namespace Solution.Zoo
{
    public class Singa : Hewan, IBersuara
    {
        public Singa(string nama) : base(nama)
        {
        }
        public string Suara()
        {
            return "Roar";
        }
    }
}