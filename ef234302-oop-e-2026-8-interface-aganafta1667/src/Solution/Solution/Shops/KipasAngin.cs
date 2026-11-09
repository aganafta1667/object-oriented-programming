using System;

namespace Solution.Shops
{
    public class KipasAngin : Barang, IElectrifiable
    {
        public KipasAngin(string merk) : base(merk)
        {
        }
        public string PowerOn()
        {
            return "Kipas Angin dinyalakan";
        }
        public string PowerOff()
        {
            return "Kipas Angin dimatikan";
        }
    }
}