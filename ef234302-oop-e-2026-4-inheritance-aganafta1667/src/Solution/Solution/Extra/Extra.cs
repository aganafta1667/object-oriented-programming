using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solution.Extra;

/*
 * Sistem Tiket Transportasi / Event
 *
 * Buatlah sebuah kelas publik bernama Tiket yang memiliki atribut
 * protected berupa _nomorTiket dan _hargaDasar. Kelas Tiket memiliki
 * method HitungHargaAkhir() untuk menghitung harga tiket.
 *
 * Dari kelas Tiket, turunkan kelas TiketEkonomi dan TiketVIP.
 * TiketEkonomi memiliki tambahan atribut _fasilitasStandar.
 * TiketVIP memiliki tambahan atribut _aksesLounge dan _makananGratis.
 *
 * Setiap kelas harus memiliki constructor dan property public
 * dengan method get untuk atributnya.
 *
 * TiketEkonomi memiliki harga akhir sebesar harga dasar.
 * TiketVIP memiliki tambahan biaya VIP sebesar 50000.
 */

// Implementasi kelas Tiket
public class Tiket
{
    protected string _nomorTiket;
    protected float _hargaDasar;

    public Tiket(string nomorTiket, float hargaDasar)
    {
        _nomorTiket = nomorTiket;
        _hargaDasar = hargaDasar;
    }

    public string NomorTiket { get { return _nomorTiket; } }

    public float HargaDasar { get { return _hargaDasar; } }

    public float HitungHargaAkhir()
    {
        return HargaDasar;
    }
}
public class TiketEkonomi : Tiket
{
    protected string _fasilitasStandar;

    public TiketEkonomi(string nomorTiket,float hargaDasar,string fasilitasStandar)
        : base(nomorTiket, hargaDasar)
    {
        _fasilitasStandar = fasilitasStandar;
    }

    public string FasilitasStandar
    {
        get { return _fasilitasStandar; }
    }

    public float HargaEkonomi()
    {
        return HargaDasar;
    }
}

public class TiketVIP : Tiket
{
    protected bool _aksesLounge;
    protected bool _makananGratis;

    public TiketVIP(string nomorTiket,float hargaDasar,bool aksesLounge,bool makananGratis)
        : base(nomorTiket, hargaDasar)
    {
        _aksesLounge = aksesLounge;
        _makananGratis = makananGratis;
    }

    public bool AksesLounge
    {
        get { return _aksesLounge; }
    }

    public bool MakananGratis
    {
        get { return _makananGratis; }
    }

    public float HargaVIP()
    {
        return HargaDasar + 50000;
    }
}