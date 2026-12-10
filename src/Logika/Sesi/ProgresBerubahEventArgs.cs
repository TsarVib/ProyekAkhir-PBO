namespace Logika;

public class ProgresBerubahEventArgs : EventArgs
{
    public DataProgres Progres { get; }

    public ProgresBerubahEventArgs(DataProgres progres)
    {
        Progres = progres ?? throw new ArgumentNullException(nameof(progres));
    }
}