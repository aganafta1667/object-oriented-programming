using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Solution.Library;

namespace Solution.Tests.Library;

[TestClass]
public class LibraryTests
{
    [TestMethod]
    public void Buku_BatasPinjamHari_14()
    {
        var b = new Buku("B001", "Pemrograman C# Dasar");
        Assert.AreEqual(14, b.BatasPinjamHari());
    }

    [TestMethod]
    public void Majalah_BatasPinjamHari_7()
    {
        var m = new Majalah("M001", "Majalah Teknologi");
        Assert.AreEqual(7, m.BatasPinjamHari());
    }

    [TestMethod]
    public void Perpustakaan_TambahItem_MenambahKeList()
    {
        var p = new Perpustakaan();
        p.TambahItem(new Buku("B001", "Pemrograman C# Dasar"));

        Assert.AreEqual(1, p.ListItem.Count);
        Assert.AreEqual("B001", p.ListItem[0].Id);
        Assert.AreEqual("Pemrograman C# Dasar", p.ListItem[0].Judul);
    }

    [TestMethod]
    public void Perpustakaan_InfoSemua_MenghasilkanFormatYangBenar_DanUrutanSesuaiInput()
    {
        var p = new Perpustakaan();
        p.TambahItem(new Buku("B001", "Pemrograman C# Dasar"));
        p.TambahItem(new Majalah("M001", "Majalah Teknologi"));

        var result = p.InfoSemua();

        var expected =
            "Pemrograman C# Dasar batas: 14 hari" + Environment.NewLine +
            "Majalah Teknologi batas: 7 hari";

        Assert.AreEqual(expected, result);
    }

    [TestMethod]
    public void Perpustakaan_InfoSemua_ListKosong_MengembalikanStringKosong()
    {
        var p = new Perpustakaan();
        Assert.AreEqual(string.Empty, p.InfoSemua());
    }

    [TestMethod]
    public void ItemPerpustakaan_PropertiIdDanJudul_BisaDiubah()
    {
        var b = new Buku("B001", "Judul Lama");

        b.Id = "B009";
        b.Judul = "Judul Baru";

        Assert.AreEqual("B009", b.Id);
        Assert.AreEqual("Judul Baru", b.Judul);
        Assert.AreEqual(14, b.BatasPinjamHari());
    }
}