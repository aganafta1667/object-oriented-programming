using System;
using System.Diagnostics;

namespace Solution.NotificationCenter
{
    public class PusatNotifikasi
    {
        private List<Notifikasi> _daftarNotifikasi = new List<Notifikasi>();
        public List<Notifikasi> ListNotifikasi { get{return _daftarNotifikasi;} }
        public void Tambah(Notifikasi notifikasi)
        {
            _daftarNotifikasi.Add(notifikasi);
        }
        public string KirimSemua()
        {
            string hasil = "";
            foreach (Notifikasi notifikasi in _daftarNotifikasi)
            {
                hasil += $"{notifikasi.Tujuan}: {notifikasi.Kirim()}{Environment.NewLine}";
            }
            return hasil.TrimEnd();
        }
        public string DetailSemua()
        {
            string hasil = "";
            foreach (Notifikasi notifikasi in _daftarNotifikasi)
            {
                if (notifikasi is EmailNotifikasi)
                {
                    EmailNotifikasi email = (EmailNotifikasi)notifikasi;
                    hasil += $"{email.Tujuan}: subjek={email.Subjek}{Environment.NewLine}";
                }
                else if (notifikasi is SmsNotifikasi)
                {
                    SmsNotifikasi sms = (SmsNotifikasi)notifikasi;
                    hasil += $"{sms.Tujuan}: provider={sms.Provider}{Environment.NewLine}";
                }
                else
                {
                    Notifikasi notif = (Notifikasi)notifikasi;
                    hasil += $"{notif.Tujuan}: (tanpa detail){Environment.NewLine}";
                }
            }
            return hasil.TrimEnd();
        }
    }
}