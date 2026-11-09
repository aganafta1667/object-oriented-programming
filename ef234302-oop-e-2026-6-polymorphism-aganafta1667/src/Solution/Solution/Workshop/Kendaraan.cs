using System;

namespace Solution.Workshop
{
    public class Kendaraan
    {
        private string _plat;
        public string Plat { 
            get{return _plat;} 
            set{_plat = value;} 
        }
        public Kendaraan (string plat)
        {
            _plat = plat;
        }
        public virtual string Servis()
        {
            return "Servis umum";
        }
    }
}