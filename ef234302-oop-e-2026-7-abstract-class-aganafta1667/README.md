# oop-abstract-class-csharp

## Sub Capaian Pembelajaran

1. Mahasiswa mampu mengidentifikasi kebutuhan penggunaan abstract class dalam suatu studi kasus untuk merepresentasikan konsep umum yang tidak dapat diinstansiasi secara langsung.
2. Mahasiswa mampu merancang dan mengimplementasikan abstract class beserta method abstract yang tepat, serta memastikan seluruh kelas turunan mengimplementasikan kontrak yang telah ditentukan.
3. Mahasiswa mampu menggunakan abstract class sebagai tipe data (atribut, parameter, dan return type).

## Lingkungan Pengembangan

1. Platform: .NET 10
2. Bahasa: C# 14
3. IDE: Visual Studio 2026 atau VSCode

## Cara membuka project menggunakan Visual Studio

1. Clone repositori project `oop-abstract-class-csharp` ke direktori lokal git Anda.
2. Buka Visual Studio, pilih menu File > Open > Project/Solution > Pilih file *.sln.
3. Tekan tombol Open untuk  untuk membuka solusi.
4. Baca soal dengan seksama. Buat implementasi kode sesuai dengan petunjuk.
6. Jalankan unit test di project *.Tests

> PERINGATAN: Push kode program ke remote repository jika hanya seluruh test case sudah lolos/passed (bertanda hijau).

## Soal-soal

### Studio Seni

Buat solusi dari soal ini di project `Solution` folder `Arts` dengan namespace `Solution.Arts`.

Sebuah studio seni memiliki berbagai jenis karya seni yang dipamerkan kepada pengunjung. Setiap karya seni memiliki judul, deskripsi, serta cara penampilan yang khas. Meskipun jenisnya berbeda, seluruh karya seni memiliki karakteristik umum yang sama.

Buatlah sebuah kelas publik abstrak bernama `KaryaSeni` yang merepresentasikan konsep umum dari sebuah karya seni. Kelas ini memiliki field private `_judul` bertipe string dan properti publik `Judul`. Sediakan konstruktor untuk menginisialisasi judul saat objek dibuat.

Tambahkan dua metode abstrak dalam kelas ini, yaitu:

* `Deskripsi()` yang mengembalikan string berisi penjelasan tentang karya seni tersebut.
* `Tampilkan()` yang mengembalikan string berisi cara karya tersebut ditampilkan.

Tambahkan juga sebuah metode publik non-abstract bernama `Info()` yang menggabungkan judul, deskripsi, dan cara penampilan dalam satu string. Metode ini harus memanggil metode abstrak yang diimplementasikan oleh kelas turunan.

Selanjutnya, buat dua kelas turunan dari `KaryaSeni`, yaitu `Lukisan` dan `Patung`.

* Kelas `Lukisan` mengimplementasikan:

  * `Deskripsi()` → `"Sebuah gambar yang dilukis di atas kanvas"`
  * `Tampilkan()` → `"Digantung di dinding"`

* Kelas `Patung` mengimplementasikan:

  * `Deskripsi()` → `"Sebuah objek tiga dimensi yang dibentuk"`
  * `Tampilkan()` → `"Diletakkan di atas meja atau lantai"`

Buat kelas `StudioSeni` yang memiliki atribut private berupa `List<KaryaSeni>` untuk menyimpan berbagai karya seni. Sediakan metode `TambahKaryaSeni` untuk menambahkan karya ke dalam daftar.

Tambahkan metode `TampilkanSemuaKarya()` yang mengembalikan informasi seluruh karya seni dengan memanggil metode `Info()` dari masing-masing objek.

Buat kelas `Program` dengan metode `Main` untuk menguji sistem ini.

---

### Laporan Keuangan

Buat solusi dari soal ini di project `Solution` folder `Finance` dengan namespace `Solution.Finance`.

Sebuah perusahaan ingin membuat sistem sederhana untuk mencatat berbagai jenis transaksi. Setiap transaksi memiliki kode unik dan cara perhitungan total yang berbeda.

Buatlah sebuah kelas publik abstrak bernama `Transaksi` yang memiliki field private `_kode` bertipe string dan properti publik `Kode`. Sediakan konstruktor untuk menginisialisasi kode transaksi.

Tambahkan metode abstrak bernama `HitungTotal()` yang mengembalikan nilai bertipe `decimal`. Metode ini wajib diimplementasikan oleh setiap jenis transaksi karena cara perhitungannya berbeda-beda.

Buat dua kelas turunan:

* `TransaksiTunai`, yang memiliki field `_nominal` dan mengembalikan nilai nominal sebagai total.
* `TransaksiCicilan`, yang memiliki field `_nominal` dan `_bungaPersen`, serta menghitung total dengan menambahkan bunga terhadap nominal.

Buat kelas `LaporanKeuangan` yang menyimpan daftar transaksi dalam `List<Transaksi>`. Sediakan metode `TambahTransaksi` untuk menambahkan transaksi.

Tambahkan metode `Ringkas()` yang mengembalikan daftar ringkasan transaksi dalam format:

```id="vssu8o"
{Kode} total: {HitungTotal()}
```

Buat kelas `Program` untuk menguji implementasi ini.

---

### Sistem Penilaian Akademik

Buat solusi dari soal ini di project `Solution` folder `GradingSystem` dengan namespace `Solution.GradingSystem`.

Sebuah institusi pendidikan memiliki berbagai jenis sistem penilaian, seperti penilaian coding dan penilaian presentasi. Meskipun komponen penilaiannya berbeda, setiap jenis penilaian memiliki rumus nilai akhir yang sama.

Buatlah sebuah kelas publik abstrak bernama `Penilaian` yang memiliki field private `_nama` bertipe string dan properti publik `Nama`. Sediakan konstruktor untuk menginisialisasi nama.

Tambahkan dua metode abstrak:

* `NilaiUtama()`
* `NilaiBonus()`

Tambahkan metode non-abstract bernama `NilaiAkhir()` yang menghitung nilai akhir dengan rumus:

```
0.6 * NilaiUtama() + 0.4 * NilaiBonus()
```

Metode ini harus memanggil metode abstrak yang diimplementasikan oleh kelas turunan.

Buat dua kelas turunan:

* `PenilaianCoding`
* `PenilaianPresentasi`

Masing-masing kelas harus mengimplementasikan `NilaiUtama()` dan `NilaiBonus()` sesuai data yang diberikan melalui konstruktor.

Buat kelas `RekapNilai` yang menyimpan daftar penilaian dalam `List<Penilaian>`. Sediakan metode `Tambah` dan `CetakNilai()` untuk menampilkan nilai akhir seluruh peserta.

Buat kelas `Program` untuk menguji sistem ini.

---

### Sistem Pengiriman Paket

Buat solusi dari soal ini di project `Solution` folder `Shipping` dengan namespace `Solution.Shipping`.

Sebuah perusahaan ekspedisi memiliki berbagai jenis layanan pengiriman, seperti reguler dan express. Setiap layanan memiliki perhitungan biaya yang berbeda, namun seluruh layanan memiliki nomor resi dan berat paket.

Buatlah sebuah kelas publik abstrak bernama `Pengiriman` yang memiliki field private `_resi` dan `_beratKg`, serta properti publik untuk keduanya. Sediakan konstruktor untuk menginisialisasi nilai tersebut.

Tambahkan metode abstrak `HitungBiaya()` yang mengembalikan nilai bertipe `decimal`.

Buat dua kelas turunan:

* `Reguler`, dengan biaya:

  ```
  10000 + (beratKg * 3000)
  ```
* `Express`, dengan biaya:

  ```
  20000 + (beratKg * 5000)
  ```

Buat kelas `AplikasiKurir` yang menyimpan daftar pengiriman dalam `List<Pengiriman>`. Sediakan metode `Tambah` dan `TotalBiaya()` untuk menghitung total seluruh biaya pengiriman.

Tambahkan metode `CariByResi(string resi)` yang mengembalikan objek bertipe `Pengiriman`.

Buat kelas `Program` untuk menguji implementasi ini.

---

### Sistem Perpustakaan

Buat solusi dari soal ini di project `Solution` folder `Library` dengan namespace `Solution.Library`.

Sebuah perpustakaan memiliki berbagai jenis item yang dapat dipinjam, seperti buku dan majalah. Setiap item memiliki batas waktu peminjaman yang berbeda tergantung jenisnya.

Buatlah sebuah kelas publik abstrak bernama `ItemPerpustakaan` yang memiliki field private `_id` dan `_judul`, serta properti publik untuk keduanya. Sediakan konstruktor untuk menginisialisasi nilai tersebut.

Tambahkan metode abstrak bernama `BatasPinjamHari()` yang mengembalikan jumlah hari maksimal peminjaman.

Buat dua kelas turunan:

* `Buku` dengan batas pinjam 14 hari.
* `Majalah` dengan batas pinjam 7 hari.

Buat kelas `Perpustakaan` yang menyimpan daftar item dalam `List<ItemPerpustakaan>`. Sediakan metode `TambahItem` untuk menambahkan item.

Tambahkan metode `InfoSemua()` yang mengembalikan daftar informasi seluruh item dalam format:

```id="bg4nrt"
{Judul} batas: {BatasPinjamHari()} hari
```

Buat kelas `Program` untuk menguji sistem ini.

=== Selesai ===


