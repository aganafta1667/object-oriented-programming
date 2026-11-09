using System;

namespace Solution.PaymentSystem
{
    public class MetodePembayaran
    {
        private string _nama;
        public string  Nama { 
            get{return _nama;} 
            set{_nama = value;}     
        }
        public MetodePembayaran(string nama)
        {
            _nama = nama;
        }
        public virtual string Bayar (decimal nominal)
        {
            return "Pembayaran diproses";
        }
    }
}