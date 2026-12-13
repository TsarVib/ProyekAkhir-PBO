namespace Logika;

public enum JenisTugasPenyederhanaan
{
    HitungKonstanta,
    SederhanakanVariabel,
    DistributifKurung
}

public class TugasPenyederhanaan
{
    public JenisTugasPenyederhanaan Jenis { get; private set; }
    public string PromptUtama { get; private set; }
    public string LabelInputPertama { get; private set; }
    public string? LabelInputKedua { get; private set; }
    public int TargetNilaiPertama { get; private set; }
    public int TargetNilaiKedua { get; private set; }
    public string PersamaanSetelahSelesai { get; private set; }
    public string CatatanLangkah { get; private set; }

    public TugasPenyederhanaan(
        JenisTugasPenyederhanaan jenis,
        string promptUtama,
        string labelInputPertama,
        string? labelInputKedua,
        int targetNilaiPertama,
        int targetNilaiKedua,
        string persamaanSetelahSelesai,
        string catatanLangkah)
    {
        if (!Enum.IsDefined(jenis))
            throw new ArgumentOutOfRangeException(nameof(jenis), "Jenis tugas penyederhanaan tidak valid.");

        Jenis = jenis;
        PromptUtama = ValidasiArgumen.WajibDiisi(promptUtama, nameof(promptUtama), "Prompt utama wajib diisi.");
        LabelInputPertama = ValidasiArgumen.WajibDiisi(labelInputPertama, nameof(labelInputPertama), "Label input pertama wajib diisi.");
        LabelInputKedua = string.IsNullOrWhiteSpace(labelInputKedua) ? null : labelInputKedua.Trim();
        TargetNilaiPertama = targetNilaiPertama;
        TargetNilaiKedua = targetNilaiKedua;
        PersamaanSetelahSelesai = ValidasiArgumen.WajibDiisi(persamaanSetelahSelesai, nameof(persamaanSetelahSelesai), "Persamaan hasil wajib diisi.");
        CatatanLangkah = ValidasiArgumen.WajibDiisi(catatanLangkah, nameof(catatanLangkah), "Catatan langkah wajib diisi.");
    }

    public override string ToString() => PromptUtama;
}
