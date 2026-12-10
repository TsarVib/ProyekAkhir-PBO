namespace Logika;

public class SumberAcakDeterministik : SumberAcakDasar
{
    public SumberAcakDeterministik(int seed) : base(new Random(seed)) { }
}
