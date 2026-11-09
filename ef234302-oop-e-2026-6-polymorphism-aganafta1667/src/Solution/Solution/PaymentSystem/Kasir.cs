using System;

namespace Solution.PaymentSystem
{
    public class Kasir
    {
        private List<MetodePembayaran> _daftarMetodePembayaran = new List<MetodePembayaran>();
        public List<MetodePembayaran> ListMetode {get{return _daftarMetodePembayaran;}}
        public void Tambah(MetodePembayaran metodePembayaran)
        {
            _daftarMetodePembayaran.Add(metodePembayaran);
        }
    public string Proses(decimal nominal)
    {
        string hasil = "";
        foreach (MetodePembayaran metodePembayaran in _daftarMetodePembayaran)
        {
            hasil += $"{metodePembayaran.Nama}: {metodePembayaran.Bayar(nominal)}{Environment.NewLine}";
        }
        return hasil.TrimEnd();
    }

    public string RingkasanQris()
    {
        string hasil = "";
        foreach (MetodePembayaran metodePembayaran in _daftarMetodePembayaran)
        {
            if (metodePembayaran is Qris qris)
            {
                hasil += $"{qris.Nama}: merchant={qris.MerchantId}{Environment.NewLine}";
            }
        }
        return hasil.TrimEnd();
    }
    }
}