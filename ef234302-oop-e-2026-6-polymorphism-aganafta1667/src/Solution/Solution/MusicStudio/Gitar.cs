using System;

namespace Solution.MusicStudio
{
    public class Gitar : Instrumen
    {
        public int JumlahSenar { get; set; }
        public Gitar (string nama, int jumlahSenar) 
            : base(nama)
        {
            JumlahSenar = jumlahSenar;
        }
        public override string Mainkan()
        {
            return "tring tring";
        }
    }
}