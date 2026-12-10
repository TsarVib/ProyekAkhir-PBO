namespace Logika;

internal static class ValidasiArgumen
{
    public static string WajibDiisi(string? nilai, string namaParameter, string pesan)
    {
        if (string.IsNullOrWhiteSpace(nilai))
            throw new ArgumentException(pesan, namaParameter);

        return nilai.Trim();
    }
}
