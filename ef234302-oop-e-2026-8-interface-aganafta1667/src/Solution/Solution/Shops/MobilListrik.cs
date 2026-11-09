using System;

namespace Solution.Shops
{
    public class MobilListrik : Barang, IElectrifiable
    {
        public MobilListrik(string merk) : base(merk)
        {
        }
        public string PowerOn()
        {
            return "Mobil Listrik siap berjalan";
        }
        public string PowerOff()
        {
            return "Mobil Listrik berhenti";
        }
    }
}