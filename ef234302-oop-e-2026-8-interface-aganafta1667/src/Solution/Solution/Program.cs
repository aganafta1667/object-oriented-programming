using Solution.Bookstore;
using Solution.ObjectSorter;
using Solution.Shops;
using Solution.Zoo;
using Buku = Solution.ObjectSorter.Buku;
using Solution.Extra;

namespace Solution;

internal class Program
{
    static void Main(string[] args)
    {
        // Zoo
        KebunBinatang kebunBinatang = new KebunBinatang();

        kebunBinatang.TambahHewan(new Singa("Simba"));
        kebunBinatang.TambahHewan(new Kuda("Woody"));
        kebunBinatang.TambahHewan(new Ular("Sanca"));

        kebunBinatang.DengarkanHewanBersuara();
        Console.WriteLine();


        // Shops
        Televisi televisi = new Televisi("Samsung");
        KipasAngin kipas = new KipasAngin("Miyako");
        MobilListrik mobil = new MobilListrik("Tesla");

        ElectricityProvider.SupplyPower(televisi);
        ElectricityProvider.SupplyPower(kipas);
        ElectricityProvider.SupplyPower(mobil);
        Console.WriteLine();


        // ObjectSorter
        ISortable[] buku =
        {
            new Buku("Dasar Pemrograman", 300),
            new Buku("Struktur Data", 200),
            new Buku("PBO", 150)
        };

        ISortable[] sepatu =
        {
            new Sepatu("Sneakers", 42),
            new Sepatu("Running Shoes", 39),
            new Sepatu("Boots", 44)
        };

        ISortable[] hasilBuku = Sorter.SortItems(buku);
        ISortable[] hasilSepatu = Sorter.SortItems(sepatu);

        foreach (ISortable item in hasilBuku)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine();

        foreach (ISortable item in hasilSepatu)
        {
            Console.WriteLine(((Item)item).Nama);
        }
        Console.WriteLine();


        // Bookstore
        BukuFisik bukuFisik = new BukuFisik("Laskar Pelangi", "Andrea Hirata");
        BukuDigital bukuDigital = new BukuDigital("Bumi", "Tere Liye");

        Console.WriteLine(bukuFisik.PrintInfo());
        Console.WriteLine(bukuDigital.PrintInfo());

        DigitalLibrary.ProvideAccess(bukuDigital);
        Console.WriteLine();

        // Extra
        PembayaranTunai tunai = new PembayaranTunai(50000);
        PembayaranDigital digital = new PembayaranDigital(75000);

        Kasir.ProsesPembayaran(tunai);
        Kasir.ProsesPembayaran(digital);
    }
}
