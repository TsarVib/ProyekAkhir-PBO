namespace Aplikasi.Layar;

internal static class GayaTombol
{
    public static void AturPilihan(Button tombol, bool terpilih)
    {
        tombol.BackColor = terpilih ? TemaAlgequest.Lavender : Color.White;
        tombol.ForeColor = terpilih ? TemaAlgequest.Ungu : TemaAlgequest.Tinta;
        tombol.FlatAppearance.BorderColor = terpilih ? TemaAlgequest.Ungu : TemaAlgequest.Garis;
        tombol.FlatAppearance.BorderSize = terpilih ? 2 : 1;
        tombol.Invalidate();
    }
}
