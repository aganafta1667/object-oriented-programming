using System;

namespace Solution.Registration
{
    public class Mahasiswa
    {
        private static int _registrantCounter;
        private int _nomorPendaftaran;
        private string _nama;
        public Mahasiswa (string nama)
        {
            _nama = nama;
            _registrantCounter ++;
            _nomorPendaftaran = _registrantCounter;
        }
        public int GetNomorPendaftaran()
        {
            return _nomorPendaftaran;
        }
        public static int GetTotalRegistrant()
        {
            return _registrantCounter;
        }
        public static void ResetRegistrantCounter()
        {
            _registrantCounter = 0;
        }
    }
}