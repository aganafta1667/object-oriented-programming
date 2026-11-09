using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation.Extra;

/*
 * Product
 *
 * Buatlah sebuah kelas publik yang bernama Product yang digunakan untuk
 * merepresentasikan sebuah produk yang dijual di toko.
 *
 * Kelas Product memiliki tiga atribut private yaitu _productName
 * (tipe String), _price (double), dan _stock (int).
 *
 * Sediakan properti publik dengan metode set dan metode get untuk masing-
 * masing atribut ProductName, Price, dan Stock.
 *
 * Jika inputan ProductName adalah null atau string kosong, maka nilai
 * ProductName diatur menjadi "Unknown".
 *
 * Jika inputan Price bernilai negatif, maka nilai Price diatur menjadi 0,0.
 *
 * Jika inputan Stock bernilai negatif, maka nilai Stock diatur menjadi 0.
 *
 * Sediakan sebuah konstruktor yang menginisialisasi ketiga atribut tersebut
 * dan pastikan parameter input divalidasi sesuai dengan aturan yang telah
 * ditentukan.
 *
 * Buat sebuah metode publik AddStock dengan parameter amount (tipe int)
 * yang digunakan untuk menambahkan jumlah stok. Jika amount tidak positif,
 * maka tidak ada perubahan pada jumlah stok.
 *
 * Buat sebuah metode publik SellProduct dengan parameter amount (tipe int)
 * yang digunakan untuk mengurangi jumlah stok. Jika amount tidak positif
 * atau jumlah yang dijual lebih besar dari stok yang tersedia, maka tidak
 * ada perubahan pada jumlah stok.
 *
 * Buat sebuah metode publik GetTotalValue yang mengembalikan total nilai
 * seluruh stok bertipe double. Total nilai dihitung dengan mengalikan
 * harga produk dengan jumlah stok yang tersedia.
 *
 * Tulis sebuah kelas publik bernama Program yang berisi metode statik Main
 * yang mendemonstrasikan kemampuan dari kelas Product. Buat sebuah objek
 * Product, tampilkan informasi produk dan stok awal, kemudian lakukan
 * penambahan stok dan penjualan produk. Setelah itu, tampilkan jumlah stok
 * akhir dan total nilai seluruh stok.
 */


public class Product
{
    private string _productName = "";
    private double _price;
    private int _stock;

    public string ProductName
    {
        get {return _productName;}
        set
        {
            if (string.IsNullOrEmpty(value)) _productName = "Unknown";
            else _productName = value;
        }
    }

    public double Price
    {
        get {return _price;}
        set
        {
            if (value < 0) _price = 0.0;
            else _price = value;
        }
    }

    public int Stock
    {
        get {return _stock;}
        set
        {
            if (value < 0) _stock = 0;
            else _stock = value;
        }
    }

    public Product(string productName, double price, int stock)
    {
        ProductName = productName;
        Price = price;
        Stock = stock;
    }

    public void AddStock(int amount)
    {
        if (amount > 0)
        {
            Stock = Stock + amount;
        }
    }

    public void SellProduct(int amount)
    {
        if (amount > 0 && amount <= _stock)
        {
            Stock = Stock - amount;
        }
    }

    public double GetTotalValue()
    {
        return Price * Stock;
    }
}