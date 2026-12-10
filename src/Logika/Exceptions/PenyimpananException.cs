namespace Logika;

public class PenyimpananException : Exception
{
    public PenyimpananException(string pesan)
        : base(pesan)
    {
    }

    public PenyimpananException(string pesan, Exception inner)
        : base(pesan, inner)
    {
    }
}