namespace Logika;

public abstract class ModePembelajaran
{
    protected ISumberAcak SumberAcak { get; }
    public string NamaMode { get; private set; }
    public string PanduanSingkat { get; private set; }

    protected ModePembelajaran(string namaMode, string panduanSingkat, ISumberAcak sumberAcak)
    {
        NamaMode = ValidasiArgumen.WajibDiisi(namaMode, nameof(namaMode), "Nama mode wajib diisi.");
        PanduanSingkat = ValidasiArgumen.WajibDiisi(panduanSingkat, nameof(panduanSingkat), "Panduan singkat wajib diisi.");
        SumberAcak = sumberAcak ?? throw new ArgumentNullException(nameof(sumberAcak));
    }

    public abstract Soal BuatSoalAcak(TingkatKesulitan level);
    public abstract HasilEvaluasi EvaluasiJawaban(Soal soal, string jawabanPengguna);

    public virtual int HitungPoinDasar(TingkatKesulitan level) => level switch
    {
        TingkatKesulitan.Mudah => 10,
        TingkatKesulitan.Sedang => 20,
        TingkatKesulitan.Sulit => 30,
        _ => throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.")
    };

    public override string ToString() => $"{NamaMode} - {PanduanSingkat}";
}
