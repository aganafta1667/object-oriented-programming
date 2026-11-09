using System;

namespace Solution.Library
{
    public class Buku : ItemPerpustakaan
    {
        public Buku(string id, string judul) : base (id, judul)
        {
        }
        public override int BatasPinjamHari()
        {
            return 14;
        }
    }
}