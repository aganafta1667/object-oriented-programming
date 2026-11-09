using System;

namespace Solution.Computers
{
    public class Processor
    {
        private string _brand;
        private double _speed;
        public Processor (string brand, double speed) {
            _brand = brand;
            _speed = speed;
        }
        public string Brand
        {
            get {return _brand;}
            set {_brand = value;}
        }
        public double Speed
        {
            get {return _speed;}
            set {_speed = value;}
        }
    }
}