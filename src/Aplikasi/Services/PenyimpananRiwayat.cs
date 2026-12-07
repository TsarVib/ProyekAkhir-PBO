using System.Text.Json;
using Aplikasi.Dummy;
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// Membantu memuat dan menyimpan daftar hasil sesi belajar menggunakan <see cref="IPenyimpanan"/>.
/// </summary>
public static class PenyimpananRiwayat
{
    private const string KunciRiwayat = "riwayat.sesi";

    public static List<HasilSesiPalsu> Muat(IPenyimpanan penyimpanan)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);

        string? json = penyimpanan.Muat(KunciRiwayat);
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<HasilSesiPalsu>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static void Tambah(IPenyimpanan penyimpanan, HasilSesiPalsu hasil)
    {
        ArgumentNullException.ThrowIfNull(penyimpanan);
        ArgumentNullException.ThrowIfNull(hasil);

        var daftar = Muat(penyimpanan);
        daftar.Insert(0, hasil);
        penyimpanan.Simpan(KunciRiwayat, JsonSerializer.Serialize(daftar));
    }
}
