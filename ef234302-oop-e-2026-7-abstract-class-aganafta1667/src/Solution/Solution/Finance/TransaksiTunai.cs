using System;

namespace Solution.Finance
{
    public class TransaksiTunai : Transaksi
    {
        private decimal _nominal;
        public TransaksiTunai(string kode, decimal nominal) : base(kode)
        {
            _nominal = nominal;
        }
        public override decimal HitungTotal()
        {
            return _nominal;
        }
    }
}