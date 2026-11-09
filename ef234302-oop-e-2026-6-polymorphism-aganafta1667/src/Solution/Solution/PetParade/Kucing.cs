using System;
using System.Runtime.CompilerServices;

namespace Solution.PetParade
{
    public class Kucing : Hewan
    {
        public string WarnaBulu { get; set; }
        public Kucing (string nama, string warnaBulu)
            : base (nama)
        {
            WarnaBulu = warnaBulu;
        }
        public override string Bersuara()
        {
            return "Meong";
        }
    }
}