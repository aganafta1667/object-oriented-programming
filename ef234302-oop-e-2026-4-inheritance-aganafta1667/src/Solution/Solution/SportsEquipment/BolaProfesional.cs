using System;

namespace Solution.SportsEquipment
{
    public class BolaProfesional : Bola
    {
        protected bool _standarInternasional;
        public BolaProfesional(string jenis, string merek, string jenisOlahraga, string bahan, bool standarInternasional)
            : base(jenis, merek, jenisOlahraga, bahan)
        {
            _standarInternasional = standarInternasional;
        }
        public bool StandarInternasional { get{return _standarInternasional;} }
        public void TampilkanStandar() {
            Console.Write($"Jenis Olahraga: {JenisOlahraga}, Bahan: {Bahan}, Standar Internasional: ");
            if (StandarInternasional) {
                Console.WriteLine("Ya");
            } else {
                Console.WriteLine("Tidak");
            }
        }
    }
}