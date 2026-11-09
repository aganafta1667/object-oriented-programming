using System;

namespace Solution.MusicStudio
{
    public class StudioMusik
    {
        private List<Instrumen> _daftarInstrumen = new List<Instrumen>();
        public List<Instrumen> ListInstrumen { get{return _daftarInstrumen;} }
        public void TambahInstrumen(Instrumen instrumen)
        {
            _daftarInstrumen.Add(instrumen);
        }
        public string MainkanInstrumen()
        {
            string hasil = "";
            foreach (Instrumen instrumen in _daftarInstrumen)
            {
                hasil += $"{instrumen.Nama} berbunyi: {instrumen.Mainkan()}{Environment.NewLine}";
            }
            return hasil.TrimEnd();
        }
    }
}