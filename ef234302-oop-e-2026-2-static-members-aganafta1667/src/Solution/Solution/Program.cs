using System;
using Solution.Registration;
using Solution.StockManager;
using Solution.Transaction;

namespace Solution;

internal class Program
{
    static void Main(string[] args)
    {
        //Soal: Transaction
        Transaksi transaksi1 = new Transaksi(1500000);
        Transaksi transaksi2 = new Transaksi(3000000);
        Transaksi transaksi3 = new Transaksi(7000000);

        Console.WriteLine(transaksi1.GetTransaksiID());
        Console.WriteLine(transaksi2.GetTransaksiID());
        Console.WriteLine(transaksi3.GetTransaksiID());

        Console.WriteLine(Transaksi.GetTotalTransaksi());
        Transaksi.ResetCounter();
        Console.WriteLine(Transaksi.GetTotalTransaksi());

        //Soal: Pendaftaran Mahasiswa
        Mahasiswa mhs1 = new Mahasiswa("Aga");
        Mahasiswa mhs2 = new Mahasiswa("Nafta");
        Mahasiswa mhs3 = new Mahasiswa("Filadelfiano");

        Console.WriteLine(mhs1.GetNomorPendaftaran());
        Console.WriteLine(mhs3.GetNomorPendaftaran());
        Console.WriteLine(mhs3.GetNomorPendaftaran());

        Console.WriteLine(Mahasiswa.GetTotalRegistrant());
        Mahasiswa.ResetRegistrantCounter();
        Console.WriteLine(Mahasiswa.GetTotalRegistrant());        

        //Soal: Stock Manager
        Barang box1 = new Barang(30);
        Barang box2 = new Barang(20);
        
        Barang.JualBarang(20);
        Barang.Restok(30);
        Barang.JualBarang(70);
    }
}
