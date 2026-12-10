namespace Logika;

public class DataProgresTidakValidException : Exception
{
    public DataProgresTidakValidException(string pesan)
        : base(pesan)
    {
    }

    public DataProgresTidakValidException(string pesan, Exception inner)
        : base(pesan, inner)
    {
    }
}