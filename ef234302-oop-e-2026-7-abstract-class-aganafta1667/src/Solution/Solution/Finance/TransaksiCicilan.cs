using System;

namespace Solution.Finance
{
    public class TransaksiCicilan : Transaksi
    {
        private decimal _nominal;
        private decimal _bungaPersen;
        public TransaksiCicilan(string kode, decimal nominal, decimal bungaPersen) : base(kode)
        {
            _nominal = nominal;
            _bungaPersen = bungaPersen;
        }
        public override decimal HitungTotal()
        {
            return _nominal + (_bungaPersen * _nominal / 100);
        }
    }
}