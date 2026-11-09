using System;

namespace Solution.NotificationCenter
{
    public class Notifikasi
    {
        private string _tujuan;
        public string Tujuan { 
            get{return _tujuan;} 
            set{_tujuan = value;} 
        }
        public Notifikasi (string tujuan)
        {
            _tujuan = tujuan;
        }
        public virtual string Kirim()
        {
            return "Notifikasi terkirim";
        }
    }
}