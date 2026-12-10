namespace Logika;

public abstract class SumberAcakDasar : ISumberAcak
{
    private readonly Random _random;

    protected SumberAcakDasar(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public int Berikutnya(int minInklusif, int maksEksklusif)
    {
        if (minInklusif >= maksEksklusif)
            throw new ArgumentOutOfRangeException(
                nameof(maksEksklusif),
                "Batas maksimum harus lebih besar dari batas minimum.");

        return _random.Next(minInklusif, maksEksklusif);
    }

    public void AcakUrutan<T>(IList<T> daftar)
    {
        ArgumentNullException.ThrowIfNull(daftar);

        // Fisher-Yates shuffle dari belakang agar setiap permutasi berpeluang sama
        for (int i = daftar.Count - 1; i > 0; i--)
        {
            int j = _random.Next(0, i + 1);
            (daftar[i], daftar[j]) = (daftar[j], daftar[i]);
        }
    }
}
