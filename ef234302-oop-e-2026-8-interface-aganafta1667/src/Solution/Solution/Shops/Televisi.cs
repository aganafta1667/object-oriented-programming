using System;

namespace Solution.Shops
{
    public class Televisi : Barang, IElectrifiable
    {
        public Televisi(string merk) : base(merk)
        {
        }
        public string PowerOn()
        {
            return "Televisi dinyalakan";
        }
        public string PowerOff()
        {
            return "Televisi dimatikan";
        }
    }
}