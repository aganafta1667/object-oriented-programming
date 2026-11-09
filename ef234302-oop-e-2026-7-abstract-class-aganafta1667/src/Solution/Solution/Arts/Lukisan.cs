using System;

namespace Solution.Arts
{
    public class Lukisan : KaryaSeni
    {
        public Lukisan(string judul) : base(judul)
        {
        }
        public override string Deskripsi()
        {
            return "Sebuah gambar yang dilukis di atas kanvas";
        }
        public override string Tampilkan()
        {
            return "Digantung di dinding";
        }
    }
}