using System;

namespace Solution.Shipping
{
    public abstract class Pengiriman
    {
        private string _resi;
        private decimal _beratKg;
        public string Resi { 
            get{return _resi;}
            set{_resi = value;} 
        }
        public decimal BeratKg { 
            get{return _beratKg;} 
            set{_beratKg = value;}
        }
        public Pengiriman(string resi, decimal beratKg)
        {
            _resi = resi;
            _beratKg = beratKg;
        }
        public abstract decimal HitungBiaya();
    }
}