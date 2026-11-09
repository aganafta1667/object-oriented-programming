using System;

namespace Solution.PaymentSystem
{
    public class Qris : MetodePembayaran
    {
        public string MerchantId { get; set; }
        public Qris (string nama, string merchantId) : base (nama)
        {
            MerchantId = merchantId;
        }
        public override string Bayar(decimal nominal)
        {
            return "Bayar QRIS ke " + MerchantId + " sebesar " + nominal;
        }
    }
}