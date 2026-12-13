namespace Logika;

public class PengelolaSesi : IDisposable
{
    private const int MaksPercobaanSoalUnik = 10;

    private readonly ModePembelajaran _modeAktif;
    private readonly int? _targetJumlahSoal;
    private readonly List<Soal> _daftarSoalSesi = new();
    private bool _sudahDibuang;

    public TingkatKesulitan LevelAktif { get; private set; }
    public bool ModeEndless => _targetJumlahSoal is null;
    public int? TotalSoalSesi => _targetJumlahSoal;
    public Soal? SoalSaatIni { get; private set; }
    public int NomorSoalAktif => _daftarSoalSesi.Count;
    public int JumlahSoalDijawab { get; private set; }
    public int SkorSesi { get; private set; }
    public int JumlahBenar { get; private set; }
    public bool SesiSelesai { get; private set; }

    public PengelolaSesi(ModePembelajaran mode, TingkatKesulitan level)
        : this(mode, level, null)
    {
    }

    public PengelolaSesi(ModePembelajaran mode, TingkatKesulitan level, int? jumlahSoal)
    {
        _modeAktif = mode ?? throw new ArgumentNullException(nameof(mode));

        if (!Enum.IsDefined(level))
            throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.");

        if (jumlahSoal is <= 0)
            throw new ArgumentOutOfRangeException(nameof(jumlahSoal), "Jumlah soal harus lebih dari nol atau null untuk mode endless.");

        LevelAktif = level;
        _targetJumlahSoal = jumlahSoal;
    }

    public void MulaiSesi()
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
        _daftarSoalSesi.Clear();
        JumlahSoalDijawab = 0;
        SkorSesi = 0;
        JumlahBenar = 0;
        SesiSelesai = false;
        SoalSaatIni = BuatSoalBerikutnya();
    }

    public HasilEvaluasi KirimJawaban(string jawaban)
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
        if (SesiSelesai)
            throw new InvalidOperationException("Sesi sudah selesai.");
        if (SoalSaatIni is null)
            throw new InvalidOperationException("Sesi belum dimulai. Panggil MulaiSesi() terlebih dahulu.");

        var hasil = _modeAktif.EvaluasiJawaban(SoalSaatIni, jawaban);
        JumlahSoalDijawab++;
        SkorSesi += hasil.PoinDiperoleh;
        if (hasil.Benar)
            JumlahBenar++;

        if (!ModeEndless && JumlahSoalDijawab >= _targetJumlahSoal)
        {
            SesiSelesai = true;
            SoalSaatIni = null;
        }
        else
        {
            SoalSaatIni = BuatSoalBerikutnya();
        }

        return hasil;
    }

    public void LewatiSoal()
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
        if (SesiSelesai)
            throw new InvalidOperationException("Sesi sudah selesai.");
        if (SoalSaatIni is null)
            throw new InvalidOperationException("Sesi belum dimulai. Panggil MulaiSesi() terlebih dahulu.");

        SoalSaatIni = BuatSoalBerikutnya();
    }

    public void SelesaikanSesi()
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
        if (SoalSaatIni is null && JumlahSoalDijawab == 0)
            throw new InvalidOperationException("Sesi belum dimulai.");

        SesiSelesai = true;
        SoalSaatIni = null;
    }

    private Soal BuatSoalBerikutnya()
    {
        string? pertanyaanSebelumnya = _daftarSoalSesi.Count > 0 ? _daftarSoalSesi[^1].Pertanyaan : null;
        Soal kandidat = _modeAktif.BuatSoalAcak(LevelAktif);

        // Batasi percobaan agar tidak infinite loop bila mode uji hanya punya satu variasi soal
        for (int i = 1; i < MaksPercobaanSoalUnik && kandidat.Pertanyaan == pertanyaanSebelumnya; i++)
            kandidat = _modeAktif.BuatSoalAcak(LevelAktif);

        _daftarSoalSesi.Add(kandidat);
        return kandidat;
    }

    public void Dispose()
    {
        if (_sudahDibuang)
            return;

        _sudahDibuang = true;
        _daftarSoalSesi.Clear();
        SoalSaatIni = null;
    }
}
