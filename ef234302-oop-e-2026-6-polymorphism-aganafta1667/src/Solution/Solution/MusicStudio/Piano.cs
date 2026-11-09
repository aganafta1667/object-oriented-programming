using System;

namespace Solution.MusicStudio
{
    public class Piano : Instrumen
    {
        public int JumlahTuts { get; set; }
        public Piano (string nama, int jumlahTuts) 
            : base(nama)
        {
            JumlahTuts = jumlahTuts;
        }
        public override string Mainkan()
        {
            return "tink tink";
        }
    }
}