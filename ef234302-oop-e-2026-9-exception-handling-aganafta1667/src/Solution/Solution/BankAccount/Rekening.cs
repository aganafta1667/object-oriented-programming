using System;
using System.Security.Cryptography;

namespace Solution.BankAccount
{
    public class Rekening
    {
        private string _nomor;
        private double _saldo;
        public Rekening(string nomor, double saldo)
        {
            _nomor = nomor;
            _saldo = saldo;
        }
        public void Penarikan (double jumlah)
        {
            if(jumlah > 100000)
            {
                throw new BatasPenarikanException();
            }
            else if (jumlah > _saldo)
            {
                throw new SaldoTidakCukupException();
            }
            else
            {
                _saldo -= jumlah;
            }
        }
        public double GetSaldo()
        {
            return _saldo;
        }
        public string GetNomorRekening()
        {
            return _nomor;
        }
    }
}