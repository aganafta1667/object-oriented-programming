using System;

namespace Solution.PaymentSystem
{
    public class Kartu : MetodePembayaran
    {
        public string NamaBank { get; set; }
        public Kartu (string nama, string namaBank) : base (nama)
        {
            NamaBank = namaBank;
        }
        public override string Bayar(decimal nominal)
        {
            return "Bayar kartu " + NamaBank + " sebesar " + nominal;
        }
    }
}