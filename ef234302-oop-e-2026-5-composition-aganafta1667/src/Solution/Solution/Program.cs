using Solution.BookStore;
using Solution.Computers;
using Solution.ElectronicStore;
using Solution.Extra;

namespace Solution;

internal class Program
{
    static void Main(string[] args)
    {
        // Computer
        Processor processor = new Processor("Intel Core i9", 4.4);
        Memory memory = new Memory(32, "DDR5");
        Computer computer = new Computer(processor, memory);
        Console.WriteLine(computer.GetInfo());
        Console.WriteLine();


        // BookStore
        TokoBuku tokoBuku = new TokoBuku();
        Buku buku1 = new Buku("978-602-8519-93-9", "Judul Buku 1", 120000);
        Buku buku2 = new Buku("972-603-4319-63-1", "Judul Buku 2", 143000);
        Buku buku3 = new Buku("932-788-1362-86-3", "Judul Buku 3", 172000);

        tokoBuku.TambahBuku(buku1);
        tokoBuku.TambahBuku(buku2);
        tokoBuku.TambahBuku(buku3);

        tokoBuku.HapusBuku("972-603-4319-63-1");
        
        tokoBuku.GetDaftarBuku();
        Console.WriteLine();

                
        // ElectronicStore
        KeranjangBelanja keranjang = new KeranjangBelanja();

        Produk produk1 = new Produk("Produk 1", 12000000);
        Produk produk2 = new Produk("Produk 2", 5000000);
        Produk produk3 = new Produk("Produk 3", 67100000);

        keranjang.TambahItemBelanja(produk1, 2);
        keranjang.TambahItemBelanja(produk2, 4);
        keranjang.TambahItemBelanja(produk3, 1);

        Console.WriteLine($"Total belanja: {keranjang.HitungTotalBelanja()}");
        Console.WriteLine();

        
        // Extra
        Pesanan pesanan = new Pesanan();

        Makanan makan1 = new Makanan("Nasi Goreng", 15000);
        Makanan makan2 = new Makanan("Ayam Goreng", 12000);
        Makanan minum = new Makanan("Es Teh", 5000);

        pesanan.TambahMakanan(makan1);
        pesanan.TambahMakanan(makan2);
        pesanan.TambahMakanan(minum);

        pesanan.HapusMakanan("Es Teh");
        pesanan.GetInfo();

    }
}
