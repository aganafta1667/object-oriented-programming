using System;
using System.Runtime.CompilerServices;

namespace Solution.PetParade
{
    public class Anjing : Hewan
    {
        public int LevelPatuh { get; set; }
        public Anjing (string nama, int levelPatuh)
            : base (nama)
        {
            LevelPatuh = levelPatuh;
        }
        public override string Bersuara()
        {
            return "Guk";
        }
    }
}