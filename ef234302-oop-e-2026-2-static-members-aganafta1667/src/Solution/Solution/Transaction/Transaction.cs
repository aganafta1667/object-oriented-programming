using System;

namespace Solution.Transaction
{
    public class Transaksi {
        private static int _counter;
        private int _transakiID;
        private int _jumlah;

        public Transaksi (int jumlah)
        {
            _jumlah = jumlah;
            _counter ++;
            _transakiID = _counter;
        }
        public int GetTransaksiID()
        {
            return _transakiID;
        } 
        public static int GetTotalTransaksi()
        {
            return _counter;
        }
        public static void ResetCounter()
        {
            _counter = 0;
        }
    }
}