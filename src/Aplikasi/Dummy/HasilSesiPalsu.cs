using Logika;

namespace Aplikasi.Dummy;

// TODO: ganti dengan HasilSesi dan DataProgres asli (#9)
public class HasilSesiPalsu
{
    public DateTime Tanggal { get; }
    public string Mode { get; }
    public TingkatKesulitan Level { get; }
    public int Skor { get; }
    public int JumlahBenar { get; }
    public int JumlahSoal { get; }
    public int Bintang { get; }

    public HasilSesiPalsu(
        DateTime tanggal,
        string mode,
        TingkatKesulitan level,
        int skor,
        int jumlahBenar,
        int jumlahSoal)
    {
        Tanggal = tanggal;
        Mode = mode;
        Level = level;
        Skor = skor;
        JumlahBenar = jumlahBenar;
        JumlahSoal = jumlahSoal;
        Bintang = HitungBintang(jumlahBenar, jumlahSoal);
    }

    private static int HitungBintang(int benar, int total)
    {
        if (total <= 0 || benar <= 0)
            return 0;

        double persen = (double)benar / total * 100.0;
        if (persen >= 80.0) return 3;
        if (persen >= 50.0) return 2;
        return 1;
    }
}
