using System;

namespace Solution.Workshop
{
    public class Motor : Kendaraan
    {
        public Motor(string nama) : base(nama){}
        public override string Servis()
        {
            return "Ganti oli + cek rantai";
        }
    }
}