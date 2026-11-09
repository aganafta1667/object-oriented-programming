using Solution.Arts;
using Solution.Finance;
using Solution.GradingSystem;
using Solution.Library;
using Solution.Shipping;

namespace Solution;

internal class Program
{
    static void Main(string[] args)
    {
        // Arts
        StudioSeni studio = new StudioSeni();

        studio.TambahKaryaSeni(new Lukisan("Pemandangan Alam"));
        studio.TambahKaryaSeni(new Patung("Patung Singa"));

        Console.WriteLine(studio.TampilkanSemuaKarya());
        Console.WriteLine();


        // Finance
        LaporanKeuangan laporan = new LaporanKeuangan();

        laporan.TambahTransaksi(new TransaksiTunai("TR001", 15000000));
        laporan.TambahTransaksi(new TransaksiCicilan("TR002", 2000000, 10));

        Console.WriteLine(laporan.Ringkas());
        Console.WriteLine();


        // Grading System
        RekapNilai rekap = new RekapNilai();

        rekap.Tambah(new PenilaianCoding("Aga", 90, 80));
        rekap.Tambah(new PenilaianPresentasi("Nafta", 85, 95));

        Console.WriteLine(rekap.CetakNilai());
        Console.WriteLine();


        // Shipping
        AplikasiKurir aplikasi = new AplikasiKurir();

        aplikasi.Tambah(new Reguler("REG001", 2));
        aplikasi.Tambah(new Express("EXP001", 3));

        Console.WriteLine("Total biaya: Rp" + aplikasi.TotalBiaya());

        Pengiriman? hasil = aplikasi.CariByResi("EXP001");

        if (hasil != null)
        {
            Console.WriteLine("Resi: " + hasil.Resi);
            Console.WriteLine("Berat: " + hasil.BeratKg + " kg");
            Console.WriteLine("Biaya: Rp" + hasil.HitungBiaya());
        }
        else Console.WriteLine("Pengiriman tidak ditemukan");
        Console.WriteLine();


        // Library
        Perpustakaan perpustakaan = new Perpustakaan();

        perpustakaan.TambahItem(new Buku("B001", "Pemrograman C#"));
        perpustakaan.TambahItem(new Majalah("M001", "Majalah Bobo"));
        perpustakaan.TambahItem(new Buku("B002", "Pemrograman C++"));

        Console.WriteLine(perpustakaan.InfoSemua());
        Console.WriteLine();
    }
}
