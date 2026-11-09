using System;

namespace Solution.Workshop
{
    public class Bengkel
    {
        private List<Kendaraan> _daftarKendaraan = new List<Kendaraan>();
        public List<Kendaraan> ListKendaraan {get{return _daftarKendaraan;}}
        public void Tambah(Kendaraan kendaraan)
        {
            _daftarKendaraan.Add(kendaraan);
        }
        public string ProsesServis(int putaran)
        {   
            if (putaran <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(putaran));
            }
            string hasil = "";
            for (int i=0; i<putaran; i++)
            {
                foreach (Kendaraan kendaraan in _daftarKendaraan)
                {
                    hasil += $"{kendaraan.Plat} servis: {kendaraan.Servis()}{Environment.NewLine}";
                }
            }
            return hasil.TrimEnd();
        }
    }
}