using System;

namespace Solution.BankAccount
{
    public class Bank
    {
        private List<Rekening> _daftarRekening = new List<Rekening>();
        public void TambahRekening(Rekening rekening)
        {
            _daftarRekening.Add(rekening);
        }
        public Rekening CariRekening(string nomor)
        {
            foreach (Rekening  rekening in _daftarRekening)
            {
                if (rekening.GetNomorRekening() == nomor)
                {
                    return rekening;
                }
            }
            throw new RekeningTidakDitemukanException();
        }
    }
}