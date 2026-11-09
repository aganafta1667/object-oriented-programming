using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Solution.Finance;

namespace Solution.Tests.Finance;

[TestClass]
public class FinanceTests
{
    [TestMethod]
    public void TransaksiTunai_HitungTotal_SamaDenganNominal()
    {
        var t = new TransaksiTunai("T001", 100000m);
        Assert.AreEqual(100000m, t.HitungTotal());
    }

    [TestMethod]
    public void TransaksiCicilan_HitungTotal_MenambahkanBungaPersen()
    {
        // nominal 200000, bunga 10% => 220000
        var t = new TransaksiCicilan("T002", 200000m, 10m);
        Assert.AreEqual(220000m, t.HitungTotal());
    }

    [TestMethod]
    public void LaporanKeuangan_TambahTransaksi_MenambahKeList()
    {
        var laporan = new LaporanKeuangan();
        laporan.TambahTransaksi(new TransaksiTunai("T001", 100000m));

        Assert.AreEqual(1, laporan.ListTransaksi.Count);
        Assert.AreEqual("T001", laporan.ListTransaksi[0].Kode);
    }

    [TestMethod]
    public void LaporanKeuangan_Ringkas_MenghasilkanFormatYangBenar_DanUrutanSesuaiInput()
    {
        var laporan = new LaporanKeuangan();
        laporan.TambahTransaksi(new TransaksiTunai("T001", 100000m));
        laporan.TambahTransaksi(new TransaksiCicilan("T002", 200000m, 10m));

        var result = laporan.Ringkas();

        var expected =
            "T001 total: 100000" + Environment.NewLine +
            "T002 total: 220000";

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void LaporanKeuangan_Ringkas_ListKosong_MengembalikanStringKosong()
    {
        var laporan = new LaporanKeuangan();
        Assert.AreEqual(string.Empty, laporan.Ringkas());
    }

    [TestMethod]
    public void Transaksi_Kode_PropertiBisaDiubah()
    {
        var t = new TransaksiTunai("T001", 100000m);
        t.Kode = "T009";
        Assert.AreEqual("T009", t.Kode);
    }

    [TestMethod]
    public void TransaksiCicilan_BungaPersen_0_Persen_TotalSamaDenganNominal()
    {
        var t = new TransaksiCicilan("T003", 150000m, 0m);
        Assert.AreEqual(150000m, t.HitungTotal());
    }
}