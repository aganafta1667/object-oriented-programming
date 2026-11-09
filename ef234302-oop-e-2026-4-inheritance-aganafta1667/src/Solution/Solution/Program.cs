using Solution.Books;
using Solution.ElectronicDevices;
using Solution.SportsEquipment;
using Solution.Vehicles;
using Solution.Extra;

namespace Solution;

internal class Program
{
    static void Main(string[] args)
    {
        // Books
        BukuFiksi fiksi = new BukuFiksi("Judul Fiksi", "Pengarang Fiksi", "Fantasi"); 
        BukuPelajaran pel = new BukuPelajaran("Judul Pelajaran", "Pengarang", "Matematika");

        Console.WriteLine($"Judul : {fiksi.Judul}");
        Console.WriteLine($"Pengarang : {fiksi.Pengarang}");
        Console.WriteLine($"Genre : {fiksi.Genre}");
        Console.WriteLine();
        Console.WriteLine($"Judul : {pel.Judul}");
        Console.WriteLine($"Pengarang : {pel.Pengarang}");
        Console.WriteLine($"Subjek : {pel.Subjek}");
        Console.WriteLine();


        // Vehicles
        Mobil mobil = new Mobil("Merk", "Model", "Sedan");
        Motor motor = new Motor("Merk", "Model", "2 Stroke");

        Console.WriteLine($"Merk : {mobil.Merk}");
        Console.WriteLine($"Model : {mobil.Model}");
        Console.WriteLine($"Tipe Bodi : {mobil.TipeBodi}");
        Console.WriteLine();
        Console.WriteLine($"Merk : {motor.Merk}");
        Console.WriteLine($"Model : {motor.Model}");
        Console.WriteLine($"Tipe Mesin : {motor.TipeMesin}");
        Console.WriteLine();


        // Electronic Devices
        FlagshipPhone phone1 = new FlagshipPhone("Brand", "Model", "Android", "LCD", "Camera Telephoto");
        BudgetPhone phone2 = new BudgetPhone("Brand", "Model", "IOS", "RAM", 24000000);

        phone1.TampilkanIdentitas();
        phone1.TampilkanFiturDasar();
        phone1.TampilkanFiturPremium();
        Console.WriteLine();
        phone2.TampilkanIdentitas();
        phone2.TampilkanFiturDasar();
        Console.WriteLine($"Harga: {phone2.Harga}");
        Console.WriteLine();
        

        // SportsEquipment
        BolaProfesional bolaProfesional = new BolaProfesional("Bola", "Nike", "Sepak Bola", "Kulit", true);
        BolaLatihan bolaLatihan = new BolaLatihan("Bola", "Adidas", "Sepak Bola", "Kulit", 1000000);
        
        bolaProfesional.TampilkanInformasi();
        bolaProfesional.TampilkanSpesifikasi();
        bolaProfesional.TampilkanStandar();
        Console.WriteLine();
        bolaLatihan.TampilkanInformasi();
        bolaLatihan.TampilkanSpesifikasi();
        Console.WriteLine($"Harga: {bolaLatihan.Harga}");
        Console.WriteLine();

        // Extras
        TiketEkonomi tiketEkonomi = new TiketEkonomi("ECO001", 100000, "Kursi standar");
        TiketVIP tiketVIP = new TiketVIP("VIP001", 200000, true, true);

        Console.WriteLine($"Nomor Tiket: {tiketEkonomi.NomorTiket}");
        Console.WriteLine($"Harga Dasar: {tiketEkonomi.HargaDasar}");
        Console.WriteLine($"Fasilitas: {tiketEkonomi.FasilitasStandar}");
        Console.WriteLine($"Harga Akhir: {tiketEkonomi.HargaEkonomi()}");
        Console.WriteLine();
        Console.WriteLine($"Nomor Tiket: {tiketVIP.NomorTiket}");
        Console.WriteLine($"Harga Dasar: {tiketVIP.HargaDasar}");
        Console.WriteLine($"Akses Lounge: {(tiketVIP.AksesLounge ? "Ya" : "Tidak")}");
        Console.WriteLine($"Makanan Gratis: {(tiketVIP.MakananGratis ? "Ya" : "Tidak")}");
        Console.WriteLine($"Harga Akhir: {tiketVIP.HargaVIP()}");
    }
}
