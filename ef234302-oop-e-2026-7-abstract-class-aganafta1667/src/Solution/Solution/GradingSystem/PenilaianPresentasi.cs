using System;

namespace Solution.GradingSystem
{
    public class PenilaianPresentasi : Penilaian
    {
        private decimal _nilaiUtama;
        private decimal _nilaiBonus;
        public PenilaianPresentasi(string nama, decimal nilaiUtama, decimal nilaiBonus) : base (nama)
        {
            _nilaiUtama = nilaiUtama;
            _nilaiBonus = nilaiBonus;
        }
        public override decimal NilaiUtama()
        {
            return _nilaiUtama;
        }
        public override decimal NilaiBonus()
        {
            return _nilaiBonus;
        }
    }
}