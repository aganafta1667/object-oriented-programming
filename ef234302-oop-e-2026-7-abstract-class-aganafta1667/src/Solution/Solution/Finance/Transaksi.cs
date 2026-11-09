using  System;

namespace Solution.Finance
{
    public abstract class Transaksi
    {
        private string _kode;
        public string Kode { 
            get{return _kode;}
            set{_kode = value;}
        }
        public Transaksi(string kode)
        {
            _kode = kode;
        }
        public abstract decimal HitungTotal();
    }
}