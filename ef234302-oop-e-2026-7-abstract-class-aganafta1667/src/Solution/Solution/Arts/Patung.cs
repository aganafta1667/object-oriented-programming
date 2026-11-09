using System;

namespace Solution.Arts
{
    public class Patung : KaryaSeni
    {
        public Patung(string judul) : base(judul)
        {
        }
        public override string Deskripsi()
        {
            return "Sebuah objek tiga dimensi yang dibentuk";
        }
        public override string Tampilkan()
        {
            return "Diletakkan di atas meja atau lantai";
        }
    }
}