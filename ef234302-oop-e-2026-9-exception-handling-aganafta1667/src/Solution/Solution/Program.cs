namespace Solution;
using Solution.BankAccount;
using Solution.OnlineCourse;
using Solution.MedicalRecord;

internal class Program
{
    static void Main(string[] args)
    {
        // Soal: Bank Account
        Bank bank = new Bank();

        Rekening rekening1 = new Rekening("001", 500000);
        Rekening rekening2 = new Rekening("002", 1000000);
        Rekening rekening3 = new Rekening("003", 2000000);

        bank.TambahRekening(rekening1);
        bank.TambahRekening(rekening2);
        bank.TambahRekening(rekening3);

        try
        {
            Rekening rekening = bank.CariRekening("001");

            Console.WriteLine("Nomor rekening: " + rekening.GetNomorRekening());
            Console.WriteLine("Saldo awal: " + rekening.GetSaldo());

            rekening.Penarikan(50000);

            Console.WriteLine("Penarikan berhasil!");
            Console.WriteLine("Saldo akhir: " + rekening.GetSaldo());
        }
        catch (SaldoTidakCukupException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (BatasPenarikanException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (RekeningTidakDitemukanException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex.Message);
        }
        Console.WriteLine();
        
        // Soal: Online Course
        KursusOnline kursus = new KursusOnline();

        Peserta peserta1 = new Peserta("Nama 1", 18, "Sarjana");
        Peserta peserta2 = new Peserta("Nama 2", 21, "Magister");
        Peserta peserta3 = new Peserta("Nama 3", 14, "Sarjana");

        try
        {
            kursus.DaftarPeserta(peserta1);
            kursus.DaftarPeserta(peserta2);
            kursus.DaftarPeserta(peserta3);
        }
        catch (UsiaTidakMemenuhiSyaratException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (PendidikanTidakMemenuhiSyaratException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Proses Pendaftaran Selesai.");
        }
        foreach (Peserta peserta in kursus.GetDaftarPeserta())
        {
            Console.WriteLine($"Nama: {peserta.Nama}, Usia: {peserta.Usia}, Tingkat Pendidikan: {peserta.TingkatPendidikan}");
        }
        Console.WriteLine();


        // Soal: Pemeriksaan Data Pasien
        Pemeriksaan pemeriksaan = new Pemeriksaan();

        Pasien pasien1 = new Pasien("Pasien 1", 25, "Surabaya");
        Pasien pasien2 = new Pasien("", 30, "Jakarta");
        Pasien pasien3 = new Pasien("Pasien 3", 150, "Madiun");
        Pasien pasien4 = new Pasien("Pasien 4", 20, "");

        Pasien[] daftarPasien = {pasien1, pasien2, pasien3, pasien4};

        foreach (Pasien pasien in daftarPasien)
        {
            try
            {
                pemeriksaan.PeriksaData(pasien);
            }
            catch (DataTidakLengkapException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (DataTidakValidException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
