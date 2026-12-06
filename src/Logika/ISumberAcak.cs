namespace Logika;

public interface ISumberAcak
{
    int Berikutnya(int minInklusif, int maksEksklusif);
    void AcakUrutan<T>(IList<T> daftar);
}
