using System;

namespace Solution.PetParade
{
    public class ParadeHewan
    {
        private List<Hewan> _daftarHewan = new List<Hewan>();
        public List<Hewan> ListHewan { get{return _daftarHewan;} }
        public void TambahHewan (Hewan hewan)
        {
            _daftarHewan.Add(hewan);
        }
        public void HapusHewan (Hewan hewan)
        {
            _daftarHewan.Remove(hewan);
        }
        public void MulaiParade (int putaran)
        {
            if (putaran<=0)
            {
                throw new ArgumentOutOfRangeException(nameof(putaran));
            }
            for(int i=0; i<putaran; i++)
            {   
                foreach (Hewan hewan in _daftarHewan)
                {
                    Console.WriteLine($"{hewan.Nama} bersuara: {hewan.Bersuara()}");
                }
            }
        }
    }
}