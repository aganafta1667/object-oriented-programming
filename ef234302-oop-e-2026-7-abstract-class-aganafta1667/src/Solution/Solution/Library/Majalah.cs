using System;

namespace Solution.Library
{
    public class Majalah : ItemPerpustakaan
    {
        public Majalah(string id, string judul) : base (id, judul)
        {
        }
        public override int BatasPinjamHari()
        {
            return 7;
        }
    }
}