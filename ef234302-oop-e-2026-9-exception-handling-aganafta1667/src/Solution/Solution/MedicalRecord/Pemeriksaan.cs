using System;

namespace Solution.MedicalRecord
{
    public class Pemeriksaan
    {
        public void PeriksaData(Pasien pasien)
        {
            try
            {
                pasien.ValidasiData();
            }
            catch (DataTidakLengkapException ex)
            {
                throw new DataTidakLengkapException(
                    "Pemeriksaan gagal: " + ex.Message);
            }
            catch (DataTidakValidException ex)
            {
                throw new DataTidakValidException(
                    "Pemeriksaan gagal: " + ex.Message);
            }
        }
    }
}