using System;

namespace Solution.Shipping
{
    public class Reguler : Pengiriman
    {
        public Reguler(string resi, decimal beratKg) : base (resi, beratKg)
        {
        }
        public override decimal HitungBiaya()
        {
            return 10000 + (BeratKg * 3000);
        }
    }
}