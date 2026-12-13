namespace Logika;

public class HasilAksiPindahRuas
{
    public bool Berhasil { get; private set; }
    public string PersamaanBaru { get; private set; }
    public string LangkahTercatat { get; private set; }
    public string UmpanBalik { get; private set; }
    public TugasPenyederhanaan? TugasBerikutnya { get; private set; }

    public HasilAksiPindahRuas(
        bool berhasil,
        string persamaanBaru,
        string langkahTercatat,
        string umpanBalik,
        TugasPenyederhanaan? tugasBerikutnya = null)
    {
        Berhasil = berhasil;
        PersamaanBaru = ValidasiArgumen.WajibDiisi(persamaanBaru, nameof(persamaanBaru), "Persamaan baru wajib diisi.");
        LangkahTercatat = ValidasiArgumen.WajibDiisi(langkahTercatat, nameof(langkahTercatat), "Keterangan langkah wajib diisi.");
        UmpanBalik = ValidasiArgumen.WajibDiisi(umpanBalik, nameof(umpanBalik), "Umpan balik wajib diisi.");
        TugasBerikutnya = tugasBerikutnya;
    }

    public override string ToString() => $"{PersamaanBaru}: {UmpanBalik}";
}
