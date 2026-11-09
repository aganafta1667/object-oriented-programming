using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solution.Extra;
public class Makanan
{
    private string _nama;
    private double _harga;
    public Makanan(string nama, double harga)
    {
        _nama = nama;
        _harga = harga;
    }
    public string Nama
    {
        get { return _nama; }
        set { _nama = value;}
    }
    public double Harga
    {
        get { return _harga; }
        set {_harga = value;}
    }
    public string GetInfo()
    {
        return $"Nama: {Nama}, Harga: {Harga}";
    }
}

public class Pesanan
{
    private List<Makanan> _daftarMakanan;
    public Pesanan()
    {
        _daftarMakanan = new List<Makanan>();
    }
    public List<Makanan> DaftarMakanan
    {
        get { return _daftarMakanan; }
        set { _daftarMakanan = value; }
    }
    public void TambahMakanan(Makanan makanan)
    {
        _daftarMakanan.Add(makanan);
    }
    public bool HapusMakanan(string nama)
    {
        foreach (Makanan makanan in _daftarMakanan)
        {
            if (makanan.Nama == nama)
            {
                _daftarMakanan.Remove(makanan);
                return true;
            }
        }
        return false;
    }
    public double HitungTotal()
    {
        double total = 0;

        foreach (Makanan makanan in _daftarMakanan)
        {
            total += makanan.Harga;
        }
        return total;
    }
    public void GetInfo()
    {
        foreach (Makanan makanan in _daftarMakanan)
        {
            Console.WriteLine(makanan.GetInfo());
        }
        Console.WriteLine($"Total: {HitungTotal()}");
    }
}
