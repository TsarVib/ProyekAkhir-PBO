namespace Logika;

public class HasilEvaluasi
{
    public bool Benar { get; private set; }
    public int PoinDiperoleh { get; private set; }
    public string UmpanBalik { get; private set; }

    public HasilEvaluasi(bool benar, int poinDiperoleh, string umpanBalik)
    {
        if (poinDiperoleh < 0)
            throw new ArgumentOutOfRangeException(
                nameof(poinDiperoleh),
                "Poin diperoleh tidak boleh negatif.");

        Benar = benar;
        PoinDiperoleh = poinDiperoleh;
        UmpanBalik = ValidasiArgumen.WajibDiisi(umpanBalik, nameof(umpanBalik), "Umpan balik wajib diisi.");
    }

    public override string ToString()
        => $"{(Benar ? "Benar" : "Salah")} (+{PoinDiperoleh} poin): {UmpanBalik}";
}
