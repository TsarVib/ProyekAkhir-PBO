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

        _riwayatSesi.Add(hasil);
        _totalSkor += hasil.Skor;
        _totalBintang += hasil.HitungBintang();

        // TODO: aturan level dianggap selesai belum ditemukan. 
        
    }
}