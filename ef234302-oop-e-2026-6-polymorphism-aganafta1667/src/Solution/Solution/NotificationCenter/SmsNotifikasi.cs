using System;

namespace Solution.NotificationCenter
{
    public class SmsNotifikasi : Notifikasi
    {
        public string Provider { get; set; }
        public SmsNotifikasi (string tujuan, string provider)
            : base (tujuan)
        {
            Provider = provider;
        }
        public override string Kirim()
        {
            return "SMS terkirim";
        }
    }
}