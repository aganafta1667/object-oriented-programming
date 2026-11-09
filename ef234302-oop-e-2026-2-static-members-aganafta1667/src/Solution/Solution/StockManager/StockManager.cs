using System;

namespace Solution.StockManager
{
    public class Barang
    {
        public static int TotalStok { get; set; }
        public Barang (int jumlahBarang)
        {
            TotalStok += jumlahBarang;
        }
        public static void JualBarang(int jumlahTerjual)
        {            
            if (jumlahTerjual > TotalStok)
            {
                Console.WriteLine($"Percobaan menjual {jumlahTerjual} unit: Gagal, stok tidak mencukupi.");
            }
            else
            {
                TotalStok -= jumlahTerjual;
                Console.WriteLine($"Menjual {jumlahTerjual} unit.");
            }
            TampilkanStok();
        }
        public static void Restok (int jumlahBarang)
        {
            TotalStok += jumlahBarang;
            Console.WriteLine($"Restok {jumlahBarang} unit.");
            TampilkanStok();
        }
        public static void ResetStok()
        {
            TotalStok = 0;
        }
        public static void TampilkanStok()
        {
            Console.WriteLine($"Stok saat ini: {TotalStok}");
        }
    }
}