namespace Logika;

public class KeadaanPersamaan
{
    private readonly List<BlokPersamaan> _ruasKiri;
    private readonly List<BlokPersamaan> _ruasKanan;

    public string EkspresiSaatIni { get; private set; }
    public IReadOnlyList<BlokPersamaan> RuasKiri => _ruasKiri.AsReadOnly();
    public IReadOnlyList<BlokPersamaan> RuasKanan => _ruasKanan.AsReadOnly();
    public bool SudahSelesai { get; private set; }
    public int? NilaiSolusi { get; private set; }

    public KeadaanPersamaan(
        string ekspresiSaatIni,
        IEnumerable<BlokPersamaan> ruasKiri,
        IEnumerable<BlokPersamaan> ruasKanan,
        bool sudahSelesai,
        int? nilaiSolusi)
    {
        EkspresiSaatIni = ValidasiArgumen.WajibDiisi(ekspresiSaatIni, nameof(ekspresiSaatIni), "Ekspresi saat ini wajib diisi.");
        ArgumentNullException.ThrowIfNull(ruasKiri);
        ArgumentNullException.ThrowIfNull(ruasKanan);

        _ruasKiri = ruasKiri.ToList();
        _ruasKanan = ruasKanan.ToList();
        if (_ruasKiri.Any(b => b is null) || _ruasKanan.Any(b => b is null))
            throw new ArgumentException("Daftar blok ruas tidak boleh memuat null.");

        SudahSelesai = sudahSelesai;
        NilaiSolusi = nilaiSolusi;
    }

    public override string ToString() => EkspresiSaatIni;
}
