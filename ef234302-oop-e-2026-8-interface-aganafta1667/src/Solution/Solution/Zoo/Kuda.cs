using System;

namespace Solution.Zoo
{
    public class Kuda : Hewan, IBersuara
    {
        public Kuda(string nama) : base(nama)
        {
        }
        public string Suara()
        {
            return "Neigh";
        }
    }
}