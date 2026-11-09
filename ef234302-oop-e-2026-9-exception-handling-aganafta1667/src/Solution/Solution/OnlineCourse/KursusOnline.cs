using System;

namespace Solution.OnlineCourse
{
    public class KursusOnline
    {
        private List<Peserta> _daftarPeserta = new List<Peserta>();
        public void DaftarPeserta(Peserta peserta)
        {
            peserta.CekKelayakan();
            _daftarPeserta.Add(peserta);
        }
        public List<Peserta> GetDaftarPeserta()
        {
            return _daftarPeserta;
        }
    }
}