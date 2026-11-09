using Solution.MusicStudio;
using Solution.NotificationCenter;
using Solution.PaymentSystem;
using Solution.PetParade;
using Solution.Workshop;

namespace Solution;

internal class Program
{
    static void Main(string[] args)
    {
        // PetParade
        ParadeHewan parade = new ParadeHewan();

        Kucing kucing1 = new Kucing("Rana", "Putih");
        Kucing kucing2 = new Kucing("Rani", "Hitam");
        Anjing anjing1 = new Anjing("Sem", 5);
        Anjing anjing2 = new Anjing("Sam", 4);

        parade.TambahHewan(kucing1);
        parade.TambahHewan(kucing2);
        parade.TambahHewan(anjing1);
        parade.TambahHewan(anjing2);

        parade.MulaiParade(2);
        Console.WriteLine();

        // MusicStudio
        StudioMusik studio = new StudioMusik();

        Gitar gitar1 = new Gitar("Akustik", 6);
        Gitar gitar2 = new Gitar("Bass", 4);
        Piano piano1 = new Piano("Piano", 88);

        studio.TambahInstrumen(gitar1);
        studio.TambahInstrumen(gitar2);
        studio.TambahInstrumen(piano1);

        Console.WriteLine(studio.MainkanInstrumen());
        Console.WriteLine();


        // Workshop
        Bengkel bengkel = new Bengkel();

        Mobil mobil1 = new Mobil("A 1234 QW");
        Mobil mobil2 = new Mobil("B 5678 AS");
        Motor motor1 = new Motor("C 1234 ZX");
        Motor motor2 = new Motor("D 5678 SD");

        bengkel.Tambah(mobil1);
        bengkel.Tambah(mobil2);
        bengkel.Tambah(motor1);
        bengkel.Tambah(motor2);

        Console.WriteLine(bengkel.ProsesServis(2));
        Console.WriteLine();
        

        // NotificationCenter
        PusatNotifikasi pusat = new PusatNotifikasi();

        EmailNotifikasi email1 = new EmailNotifikasi("contoh1@email.com","Info Lomba");
        EmailNotifikasi email2 = new EmailNotifikasi("contoh2@email.com","Jadwal Kuliah");
        SmsNotifikasi sms1 = new SmsNotifikasi("081234567890","Telkomsel");
        SmsNotifikasi sms2 = new SmsNotifikasi("089876543210","Indosat");

        pusat.Tambah(email1);
        pusat.Tambah(email2);
        pusat.Tambah(sms1);
        pusat.Tambah(sms2);

        Console.WriteLine(pusat.KirimSemua());
        Console.WriteLine(pusat.DetailSemua());
        Console.WriteLine();


        // Payment Methods
        Kasir kasir = new Kasir();

        Cash cash = new Cash("Tunai");
        Qris qris1 = new Qris("QRIS", "Q001");
        Qris qris2 = new Qris("QRIS", "Q002");
        Kartu kartu = new Kartu("Kartu Debit", "BCA");

        kasir.Tambah(cash);
        kasir.Tambah(qris1);
        kasir.Tambah(qris2);
        kasir.Tambah(kartu);

        Console.WriteLine(kasir.Proses(50000));
        Console.WriteLine(kasir.RingkasanQris());
    }
}
