using ClassAndObject.Perpustakaan;
using ClassAndObject.Kendaraan;
using ClassAndObject.TokoLaptop;
using ClassAndObject.TokoSepeda;
using ClassAndObject.OperasiMatematika;

namespace ClassAndObject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Buku
            Buku buku = new Buku("C# 6 for Programmers", "Paul J. Deitel dan Harvey M. Deitel", 2016);
            buku.TampilkanInfo();

            // Kendaraan
            Mobil mobil = new Mobil("Toyota", "Innova", 2025);
            mobil.TampilkanSpesifikasi();

            // Laptop
            Laptop laptop = new Laptop("Lenovo", "Intel Core i9", 32, 1024);
            laptop.TampilkanSpesifikasi();           
           
            // Sepeda
            Sepeda sepeda = new Sepeda("Polygon", "Sepeda Gunung", 13.3);
            sepeda.TampilkanInformasi();

            // Kalkulator
            Kalkulator kalkulator = new Kalkulator();
            Console.WriteLine(kalkulator.Kurang(6,4));
            Console.WriteLine(kalkulator.Tambah(2,3));
            Console.WriteLine(kalkulator.Kali(7,9));
            Console.WriteLine(kalkulator.Bagi(8,3));
        }
    }
}
