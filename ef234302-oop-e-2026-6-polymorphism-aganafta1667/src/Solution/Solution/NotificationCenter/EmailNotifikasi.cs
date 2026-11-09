using System;

namespace Solution.NotificationCenter
{
    public class EmailNotifikasi : Notifikasi
    {
        public string Subjek { get; set; }
        public EmailNotifikasi (string tujuan, string subjek)
            : base (tujuan)
        {
            Subjek = subjek;
        }
        public override string Kirim()
        {
            return "Email terkirim";
        }
    }
}