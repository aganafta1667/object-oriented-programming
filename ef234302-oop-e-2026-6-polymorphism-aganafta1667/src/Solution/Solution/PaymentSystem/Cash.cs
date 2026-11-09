using System;

namespace Solution.PaymentSystem
{
    public class Cash : MetodePembayaran
    {
        public Cash (string nama) : base (nama) {}
        public override string Bayar(decimal nominal)
        {
            return "Bayar tunai sebesar " + nominal;
        }
    }
}