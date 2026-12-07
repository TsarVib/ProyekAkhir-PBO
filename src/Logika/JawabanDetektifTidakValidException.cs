namespace Logika;

/// <summary>
/// Exception yang dilempar ketika jawaban pengguna atau struktur soal pada mode Detektif Persamaan tidak valid.
/// </summary>
public class JawabanDetektifTidakValidException : Exception
{
    public JawabanDetektifTidakValidException(string pesan)
        : base(pesan)
    {
    }

    public JawabanDetektifTidakValidException(string pesan, Exception innerException)
        : base(pesan, innerException)
    {
    }
}
