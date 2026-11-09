using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Solution.GradingSystem;

namespace Solution.Tests.GradingSystem;

[TestClass]
public class GradingSystemTests
{
    [TestMethod]
    public void PenilaianCoding_NilaiUtamaDanBonus_SesuaiDataKonstruktor()
    {
        var p = new PenilaianCoding("Andi", 90m, 80m);

        Assert.AreEqual(90m, p.NilaiUtama());
        Assert.AreEqual(80m, p.NilaiBonus());
    }

    [TestMethod]
    public void PenilaianPresentasi_NilaiUtamaDanBonus_SesuaiDataKonstruktor()
    {
        var p = new PenilaianPresentasi("Budi", 85m, 95m);

        Assert.AreEqual(85m, p.NilaiUtama());
        Assert.AreEqual(95m, p.NilaiBonus());
    }

    [TestMethod]
    public void NilaiAkhir_MengikutiRumus_06Utama_04Bonus()
    {
        // 0.6*90 + 0.4*80 = 54 + 32 = 86
        var p = new PenilaianCoding("Andi", 90m, 80m);

        Assert.AreEqual(86m, p.NilaiAkhir());
    }

    [TestMethod]
    public void RekapNilai_Tambah_MenambahKeList()
    {
        var rekap = new RekapNilai();
        rekap.Tambah(new PenilaianCoding("Andi", 90m, 80m));

        Assert.AreEqual(1, rekap.ListPenilaian.Count);
        Assert.AreEqual("Andi", rekap.ListPenilaian[0].Nama);
    }

    [TestMethod]
    public void RekapNilai_CetakNilai_MenghasilkanOutput_SesuaiUrutan_DanFormat()
    {
        var rekap = new RekapNilai();
        rekap.Tambah(new PenilaianCoding("Andi", 90m, 80m));       // 86
        rekap.Tambah(new PenilaianPresentasi("Budi", 85m, 95m));  // 0.6*85 + 0.4*95 = 51 + 38 = 89

        var result = rekap.CetakNilai();

        var expected =
            "Andi nilai akhir: 86" + Environment.NewLine +
            "Budi nilai akhir: 89";

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void RekapNilai_CetakNilai_ListKosong_MengembalikanStringKosong()
    {
        var rekap = new RekapNilai();
        Assert.AreEqual(string.Empty, rekap.CetakNilai());
    }

    [TestMethod]
    public void Penilaian_Nama_PropertiBisaDiubah()
    {
        var p = new PenilaianCoding("Andi", 90m, 80m);
        p.Nama = "Andi Update";

        Assert.AreEqual("Andi Update", p.Nama);
    }
}