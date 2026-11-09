using System;

namespace Solution.Arts
{
    public class StudioSeni
    {
        private List<KaryaSeni> _daftarKarya;
        public List<KaryaSeni> ListKarya { get{return _daftarKarya;} }
        public StudioSeni()
        {
            _daftarKarya = new List<KaryaSeni>();
        }
        public void TambahKaryaSeni(KaryaSeni karya)
        {
            _daftarKarya.Add(karya);
        }
        public string TampilkanSemuaKarya()
        {
            string hasil = "";
            foreach (KaryaSeni karya in _daftarKarya)
            {
                hasil += karya.Info() + Environment.NewLine;
            }
            return hasil.TrimEnd();
        }
    }
}