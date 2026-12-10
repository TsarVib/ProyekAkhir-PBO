namespace Logika;

public enum JenisBlokPersamaan
{
    SukuVariabel,
    SukuKonstanta,
    KurungDistributif,
    PecahanMajemuk
}

public class BlokPersamaan
{
    private readonly List<BlokPersamaan> _sukuPembilang;
    private readonly List<BlokPersamaan> _sukuDalamKurung;

    public JenisBlokPersamaan Jenis { get; private set; }
    public string TeksTampil { get; private set; }
    public string EkspresiSuku { get; private set; }
    public int KoefisienAtauNilai { get; private set; }
    public int Penyebut { get; private set; }
    public bool PunyaFaktorDiseret { get; private set; }
    public int NilaiFaktorDiseret { get; private set; }
    public bool FaktorAdalahPembagi { get; private set; }
    public IReadOnlyList<BlokPersamaan> SukuPembilang => _sukuPembilang.AsReadOnly();
    public IReadOnlyList<BlokPersamaan> SukuDalamKurung => _sukuDalamKurung.AsReadOnly();

    public bool BisaDiseretSebagaiSuku
        => Jenis is JenisBlokPersamaan.SukuVariabel or JenisBlokPersamaan.SukuKonstanta;

    public bool BisaBukaKurung => Jenis == JenisBlokPersamaan.KurungDistributif;

    public BlokPersamaan(
        JenisBlokPersamaan jenis,
        string teksTampil,
        string ekspresiSuku,
        int koefisienAtauNilai,
        int penyebut = 1,
        bool punyaFaktorDiseret = false,
        int nilaiFaktorDiseret = 0,
        bool faktorAdalahPembagi = false,
        IEnumerable<BlokPersamaan>? sukuPembilang = null,
        IEnumerable<BlokPersamaan>? sukuDalamKurung = null)
    {
        if (!Enum.IsDefined(jenis))
            throw new ArgumentOutOfRangeException(nameof(jenis), "Jenis blok persamaan tidak valid.");
        if (penyebut <= 0)
            throw new ArgumentOutOfRangeException(nameof(penyebut), "Penyebut harus lebih dari nol.");

        var daftarPembilang = sukuPembilang?.ToList() ?? [];
        var daftarDalamKurung = sukuDalamKurung?.ToList() ?? [];
        if (daftarPembilang.Any(item => item is null) || daftarDalamKurung.Any(item => item is null))
            throw new ArgumentException("Daftar sub-blok tidak boleh memuat null.");

        Jenis = jenis;
        TeksTampil = ValidasiArgumen.WajibDiisi(teksTampil, nameof(teksTampil), "Teks tampil blok wajib diisi.");
        EkspresiSuku = ValidasiArgumen.WajibDiisi(ekspresiSuku, nameof(ekspresiSuku), "Ekspresi suku blok wajib diisi.");
        KoefisienAtauNilai = koefisienAtauNilai;
        Penyebut = penyebut;
        PunyaFaktorDiseret = punyaFaktorDiseret;
        NilaiFaktorDiseret = nilaiFaktorDiseret;
        FaktorAdalahPembagi = faktorAdalahPembagi;
        _sukuPembilang = daftarPembilang;
        _sukuDalamKurung = daftarDalamKurung;
    }

    public override string ToString() => TeksTampil;
}
