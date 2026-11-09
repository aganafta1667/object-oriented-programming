using System;

namespace Solution.Workshop
{
    public class Mobil : Kendaraan
    {
        public Mobil(string nama) : base(nama){}
        public override string Servis()
        {
            return "Ganti oli + cek rem";
        }
    }
}