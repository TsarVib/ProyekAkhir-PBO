namespace Logika;

public class LangkahPersamaan
{
    public int NomorLangkah { get; private set; }
    public string Ekspresi { get; private set; }
    public string Keterangan { get; private set; }
    public bool AdalahSalah { get; private set; }

    public LangkahPersamaan(int nomorLangkah, string ekspresi, string keterangan, bool adalahSalah)
    {
        if (nomorLangkah <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(nomorLangkah),
                "Nomor langkah harus lebih dari nol.");

        NomorLangkah = nomorLangkah;
        Ekspresi = ValidasiArgumen.WajibDiisi(ekspresi, nameof(ekspresi), "Ekspresi langkah wajib diisi.");
        Keterangan = ValidasiArgumen.WajibDiisi(keterangan, nameof(keterangan), "Keterangan langkah wajib diisi.");
        AdalahSalah = adalahSalah;
    }

    public override string ToString()
        => $"Langkah {NomorLangkah}: {Ekspresi} ({Keterangan})";
}
