namespace Aplikasi.Layar;

internal static class GayaTombol
{
    public static void AturPilihan(Button tombol, bool terpilih)
    {
        tombol.BackColor = terpilih ? Color.FromArgb(219, 234, 254) : Color.White;
        tombol.ForeColor = terpilih ? Color.FromArgb(30, 64, 175) : Color.FromArgb(30, 41, 59);
        tombol.FlatAppearance.BorderColor = terpilih ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
        tombol.FlatAppearance.BorderSize = terpilih ? 2 : 1;
    }
}
