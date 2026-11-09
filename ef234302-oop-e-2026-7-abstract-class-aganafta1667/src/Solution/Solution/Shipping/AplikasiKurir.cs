using System;

namespace Solution.Shipping
{
    public class AplikasiKurir
    {
        private List<Pengiriman> _daftarPengiriman;
        public List<Pengiriman> ListPengiriman { get{return _daftarPengiriman;} }
        public AplikasiKurir()
        {
            _daftarPengiriman = new List<Pengiriman>();
        }
        public void Tambah(Pengiriman pengiriman)
        {
            _daftarPengiriman.Add(pengiriman);
        }
        public decimal TotalBiaya()
        {
            decimal total = 0;
            foreach (Pengiriman pengiriman in _daftarPengiriman)
            {
                total += pengiriman.HitungBiaya();
            }
            return total;
        }
        public Pengiriman? CariByResi(string resi)
        {
            foreach (Pengiriman pengiriman in _daftarPengiriman)
            {
                if (pengiriman.Resi == resi) return pengiriman;
            }
            return null;
        }
    }
}