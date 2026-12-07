using Logika;

namespace Aplikasi.Dummy;

// TODO: ganti dengan implementasi asli (ModePembelajaran / DetektifPersamaan / EquationSolver)
public static class EvaluasiPalsu
{
    public static HasilEvaluasi Periksa(Soal soal, string jawaban)
    {
        ArgumentNullException.ThrowIfNull(soal);

        if (int.TryParse(jawaban?.Trim(), out int nilai) && nilai == soal.NilaiVariabelBenar)
        {
            return new HasilEvaluasi(true, 10, "Jawabanmu tepat!");
        }

        return new HasilEvaluasi(
            false,
            0,
            $"Belum tepat. Nilai variabel yang benar adalah {soal.NilaiVariabelBenar}.");
    }
}
