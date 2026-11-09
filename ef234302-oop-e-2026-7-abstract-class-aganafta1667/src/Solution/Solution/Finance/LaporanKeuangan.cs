using System;

namespace Solution.Finance
{
    public class LaporanKeuangan
    {
        private List<Transaksi> _daftarTransaksi;
        public List<Transaksi> ListTransaksi { get{return _daftarTransaksi;} }
        public LaporanKeuangan()
        {
            _daftarTransaksi = new List<Transaksi>();
        }
        public void TambahTransaksi(Transaksi transaksi)
        {
            _daftarTransaksi.Add(transaksi);
        }
        public string Ringkas()
        {
            string hasil = "";
            foreach (Transaksi transaksi in _daftarTransaksi)
            {
                hasil += transaksi.Kode + " total: " + transaksi.HitungTotal() + Environment.NewLine;
            }
            return hasil.TrimEnd();
        }
    }
}