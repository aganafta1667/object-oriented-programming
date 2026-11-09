using System;

namespace Solution.MedicalRecord
{
    public class DataTidakLengkapException : ApplicationException
    {
        public DataTidakLengkapException() : base("Data pasien tidak lengkap.")
        {            
        }
        public DataTidakLengkapException(string message) : base(message)
        {            
        }
    }
    public class DataTidakValidException : ApplicationException
    {
        public DataTidakValidException() : base("Data yang dimasukkan tidak valid.")
        {
        }
        public DataTidakValidException(string message) : base(message)
        {
        }
    }
}