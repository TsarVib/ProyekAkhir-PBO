using Logika;

namespace Aplikasi.Dummy;

// TODO: ganti dengan HasilSesi dan DataProgres asli (#9)
public static class RiwayatPalsu
{
    public static List<HasilSesiPalsu> Ambil() =>
    [
        new HasilSesiPalsu(DateTime.Now.AddDays(-4), "Detektif Persamaan", TingkatKesulitan.Mudah, 30, 3, 3),
        new HasilSesiPalsu(DateTime.Now.AddDays(-3), "Equation Solver", TingkatKesulitan.Mudah, 20, 2, 3),
        new HasilSesiPalsu(DateTime.Now.AddDays(-2), "Detektif Persamaan", TingkatKesulitan.Sedang, 20, 2, 3),
        new HasilSesiPalsu(DateTime.Now.AddDays(-1), "Equation Solver", TingkatKesulitan.Sedang, 30, 3, 3),
        new HasilSesiPalsu(DateTime.Now.AddHours(-5), "Detektif Persamaan", TingkatKesulitan.Sulit, 10, 1, 3),
    ];
}
