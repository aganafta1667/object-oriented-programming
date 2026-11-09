using System;

namespace Solution.Zoo
{
    public class KebunBinatang
    {
        private List<Hewan> _daftarHewan;
        public KebunBinatang()
        {
            _daftarHewan = new List<Hewan>();
        }
        public void TambahHewan (Hewan hewan)
        {
            _daftarHewan.Add(hewan);
        }
        public void DengarkanHewanBersuara()
        {
            foreach (Hewan hewan in _daftarHewan)
            {   
                if (hewan is IBersuara)
                {
                    IBersuara hewanBersuara = (IBersuara)hewan;
                    Console.WriteLine ($"{hewan.GetType().Name} bernama {hewan.Nama} bersuara {hewanBersuara.Suara()}");
                }
            }

        }
    }
}