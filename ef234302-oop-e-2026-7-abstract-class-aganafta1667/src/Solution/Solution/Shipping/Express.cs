using System;

namespace Solution.Shipping
{
    public class Express : Pengiriman
    {
        public Express(string resi, decimal beratKg) : base (resi, beratKg)
        {
        }
        public override decimal HitungBiaya()
        {
            return 20000 + (BeratKg * 5000);
        }
    }
}