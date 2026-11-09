using Microsoft.VisualStudio.TestTools.UnitTesting;
using Solution.Shipping;

namespace Solution.Tests.Shipping;

[TestClass]
public class ShippingTests
{
    [TestMethod]
    public void Reguler_HitungBiaya_SesuaiRumus()
    {
        // 10000 + (2 * 3000) = 16000
        var p = new Reguler("R001", 2m);
        Assert.AreEqual(16000m, p.HitungBiaya());
    }

    [TestMethod]
    public void Express_HitungBiaya_SesuaiRumus()
    {
        // 20000 + (1.5 * 5000) = 27500
        var p = new Express("E001", 1.5m);
        Assert.AreEqual(27500m, p.HitungBiaya());
    }

    [TestMethod]
    public void AplikasiKurir_Tambah_MenambahKeList()
    {
        var app = new AplikasiKurir();
        app.Tambah(new Reguler("R001", 1m));

        Assert.AreEqual(1, app.ListPengiriman.Count);
        Assert.AreEqual("R001", app.ListPengiriman[0].Resi);
    }

    [TestMethod]
    public void AplikasiKurir_TotalBiaya_MenjumlahkanSemuaBiaya()
    {
        var app = new AplikasiKurir();
        app.Tambah(new Reguler("R001", 2m));   // 16000
        app.Tambah(new Express("E001", 1.5m)); // 27500

        Assert.AreEqual(43500m, app.TotalBiaya());
    }

    [TestMethod]
    public void AplikasiKurir_TotalBiaya_ListKosong_0()
    {
        var app = new AplikasiKurir();
        Assert.AreEqual(0m, app.TotalBiaya());
    }

    [TestMethod]
    public void AplikasiKurir_CariByResi_MengembalikanObjekYangBenar()
    {
        var app = new AplikasiKurir();
        var r = new Reguler("R001", 2m);
        var e = new Express("E001", 1.5m);

        app.Tambah(r);
        app.Tambah(e);

        var found = app.CariByResi("E001");

        Assert.IsNotNull(found);
        Assert.AreEqual("E001", found!.Resi);
        Assert.AreEqual(27500m, found.HitungBiaya());
    }

    [TestMethod]
    public void AplikasiKurir_CariByResi_TidakDitemukan_MengembalikanNull()
    {
        var app = new AplikasiKurir();
        app.Tambah(new Reguler("R001", 1m));

        var found = app.CariByResi("X999");
        Assert.IsNull(found);
    }

    [TestMethod]
    public void Pengiriman_PropertiResiDanBeratKg_BisaDiubah()
    {
        var p = new Reguler("R001", 2m);

        p.Resi = "R002";
        p.BeratKg = 3m;

        Assert.AreEqual("R002", p.Resi);
        Assert.AreEqual(3m, p.BeratKg);
        // biaya baru: 10000 + 3*3000 = 19000
        Assert.AreEqual(19000m, p.HitungBiaya());
    }
}