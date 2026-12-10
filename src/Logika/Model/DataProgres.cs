namespace Logika;

public class DataProgres
{
    private int _totalSkor;
    private int _totalBintang;
    private readonly List<TingkatKesulitan> _levelSelesai = new();
    private readonly List<HasilSesi> _riwayatSesi = new();

    public int TotalSkor => _totalSkor;
    public int TotalBintang => _totalBintang;
    public IReadOnlyList<TingkatKesulitan> LevelSelesai => _levelSelesai.AsReadOnly();
    public IReadOnlyList<HasilSesi> RiwayatSesi => _riwayatSesi.AsReadOnly();

    public DataProgres()
    {
    }

    public void TambahHasilSesi(HasilSesi hasil)
    {
        ArgumentNullException.ThrowIfNull(hasil);

        
        int bintang = hasil.HitungBintang();

        _riwayatSesi.Add(hasil);
        _totalSkor += hasil.Skor;
        _totalBintang += bintang;

        if (!_levelSelesai.Contains(hasil.Level)
            && HitungSoalBenar(hasil.Level) >= TargetSoalBenar(hasil.Level))
        {
            _levelSelesai.Add(hasil.Level);
        }
    }

    public int HitungSoalBenar(TingkatKesulitan level)
    {
        return _riwayatSesi
            .Where(sesi => sesi.Level == level)
            .Sum(sesi => sesi.JumlahBenar);
    }

    public static int TargetSoalBenar(TingkatKesulitan level) => level switch
    {
        TingkatKesulitan.Mudah => 10,
        TingkatKesulitan.Sedang => 20,
        TingkatKesulitan.Sulit => 30,
        _ => throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.")
    };
}