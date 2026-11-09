using System;

namespace Solution.Shops
{
    public class ElectricityProvider
    {
        public static void SupplyPower(IElectrifiable barang)
        {
            Console.WriteLine(barang.PowerOn());
        }
    }
}