namespace Logika;

public class Soal
{
    private readonly List<LangkahPersamaan> _langkah;

    public string Id { get; private set; }
    public TingkatKesulitan Level { get; private set; }
    public string Pertanyaan { get; private set; }
    public int NilaiVariabelBenar { get; private set; }
    public IReadOnlyList<LangkahPersamaan> Langkah => _langkah.AsReadOnly();
    public string Penjelasan { get; private set; }

    public Soal(
        string id,
        TingkatKesulitan level,
        string pertanyaan,
        int nilaiVariabelBenar,
        IEnumerable<LangkahPersamaan> langkah,
        string penjelasan)
    {
        Id = ValidasiArgumen.WajibDiisi(id, nameof(id), "Id soal wajib diisi.");

        if (!Enum.IsDefined(level))
            throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.");

        ArgumentNullException.ThrowIfNull(langkah);
        var daftarLangkah = langkah.ToList();
        if (daftarLangkah.Count == 0 || daftarLangkah.Any(item => item is null))
            throw new ArgumentException("Soal harus memiliki minimal satu langkah yang valid.", nameof(langkah));

        Level = level;
        Pertanyaan = ValidasiArgumen.WajibDiisi(pertanyaan, nameof(pertanyaan), "Pertanyaan soal wajib diisi.");
        NilaiVariabelBenar = nilaiVariabelBenar;
        _langkah = daftarLangkah;
        Penjelasan = ValidasiArgumen.WajibDiisi(penjelasan, nameof(penjelasan), "Penjelasan soal wajib diisi.");
    }

    public override string ToString() => $"[{Level}] {Pertanyaan}";
}
