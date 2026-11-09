using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Solution.Arts;

namespace Solution.Tests.Arts
{
    [TestClass]
    public class ArtsTests
    {
        [TestMethod]
        public void Lukisan_Deskripsi_And_Tampilkan_SesuaiSpesifikasi()
        {
            var l = new Lukisan("Lukisan A");

            Assert.AreEqual("Sebuah gambar yang dilukis di atas kanvas", l.Deskripsi());
            Assert.AreEqual("Digantung di dinding", l.Tampilkan());
        }

        [TestMethod]
        public void Patung_Deskripsi_And_Tampilkan_SesuaiSpesifikasi()
        {
            var p = new Patung("Patung A");

            Assert.AreEqual("Sebuah objek tiga dimensi yang dibentuk", p.Deskripsi());
            Assert.AreEqual("Diletakkan di atas meja atau lantai", p.Tampilkan());
        }

        [TestMethod]
        public void KaryaSeni_Info_MenggabungkanJudulDeskripsiTampilkan_DanMemanggilMethodTurunan()
        {
            KaryaSeni karya1 = new Lukisan("Pagi di Kanvas");
            KaryaSeni karya2 = new Patung("Patung Pahlawan");

            var expected1 = "Pagi di Kanvas - Sebuah gambar yang dilukis di atas kanvas - Digantung di dinding";
            var expected2 = "Patung Pahlawan - Sebuah objek tiga dimensi yang dibentuk - Diletakkan di atas meja atau lantai";

            Assert.AreEqual(expected1, karya1.Info());
            Assert.AreEqual(expected2, karya2.Info());
        }

        [TestMethod]
        public void StudioSeni_TambahKaryaSeni_MenambahKeList()
        {
            var studio = new StudioSeni();
            studio.TambahKaryaSeni(new Lukisan("L1"));

            Assert.AreEqual(1, studio.ListKarya.Count);
            Assert.AreEqual("L1", studio.ListKarya[0].Judul);
        }

        [TestMethod]
        public void StudioSeni_TampilkanSemuaKarya_MengembalikanInfoSemuaKarya_SesuaiUrutan()
        {
            var studio = new StudioSeni();
            studio.TambahKaryaSeni(new Lukisan("Pagi di Kanvas"));
            studio.TambahKaryaSeni(new Patung("Patung Pahlawan"));

            var result = studio.TampilkanSemuaKarya();

            var expected =
                "Pagi di Kanvas - Sebuah gambar yang dilukis di atas kanvas - Digantung di dinding" + Environment.NewLine +
                "Patung Pahlawan - Sebuah objek tiga dimensi yang dibentuk - Diletakkan di atas meja atau lantai";

            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void StudioSeni_TampilkanSemuaKarya_ListKosong_MengembalikanStringKosong()
        {
            var studio = new StudioSeni();
            Assert.AreEqual(string.Empty, studio.TampilkanSemuaKarya());
        }
    }
}