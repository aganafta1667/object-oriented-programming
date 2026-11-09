using System;

/*
Soal: Sistem Pembayaran

1. Interface IPembayaran
   Memiliki metode Bayar() yang mengembalikan pesan pembayaran bertipe string.

2. Kelas abstrak Pembayaran
   Memiliki atribut _jumlah bertipe double dan properti getter Jumlah.

3. Kelas PembayaranTunai
   Mewarisi Pembayaran dan mengimplementasikan IPembayaran.
   Metode Bayar() mengembalikan pesan "Pembayaran tunai sebesar [jumlah]".

4. Kelas PembayaranDigital
   Mewarisi Pembayaran dan mengimplementasikan IPembayaran.
   Metode Bayar() mengembalikan pesan "Pembayaran digital sebesar [jumlah]".

5. Kelas Kasir
   Memiliki metode static ProsesPembayaran() yang menerima parameter
   bertipe IPembayaran dan menampilkan hasil pembayaran.
*/


namespace Solution.Extra
{
    public interface IPembayaran
    {
        string Bayar();
    }

    public abstract class Pembayaran
    {
        private double _jumlah;
        public double Jumlah {get { return _jumlah; }}
        public Pembayaran(double jumlah)
        {
            _jumlah = jumlah;
        }
    }
    public class PembayaranTunai : Pembayaran, IPembayaran
    {
        public PembayaranTunai(double jumlah) : base(jumlah)
        {
        }
        public string Bayar()
        {
            return "Pembayaran tunai sebesar " + Jumlah;
        }
    }
    public class PembayaranDigital : Pembayaran, IPembayaran
    {
        public PembayaranDigital(double jumlah) : base(jumlah)
        {
        }
        public string Bayar()
        {
            return "Pembayaran digital sebesar " + Jumlah;
        }
    }
    public class Kasir
    {
        public static void ProsesPembayaran(IPembayaran pembayaran)
        {
            Console.WriteLine(pembayaran.Bayar());
        }
    }
}
