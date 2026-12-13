using System.Text.Json;

namespace Logika;

public class ProgresBelajar
{
    private const string KunciProgres = "progres";

    private readonly IPenyimpanan _penyimpanan;
    private DataProgres _data = new();

    public DataProgres Data => _data;

    public event EventHandler<ProgresBerubahEventArgs>? ProgresBerubah;

    public ProgresBelajar(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
    }

    public void MuatProgres()
    {
        string? json = _penyimpanan.Muat(KunciProgres);

        if (string.IsNullOrWhiteSpace(json))
        {
            _data = new DataProgres();
            OnProgresBerubah();
            return;
        }

        try
        {
            var riwayat = JsonSerializer.Deserialize<List<HasilSesi>>(json);
            if (riwayat is null || riwayat.Any(h => h is null))
                throw new DataProgresTidakValidException("Isi data progres tidak valid.");

            var baru = new DataProgres();
            foreach (var hasil in riwayat)
                baru.TambahHasilSesi(hasil);

            _data = baru;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new DataProgresTidakValidException("Data progres rusak dan tidak bisa dibaca.", ex);
        }

        OnProgresBerubah();
    }

    public void CatatHasilSesi(HasilSesi hasil)
    {
        ArgumentNullException.ThrowIfNull(hasil);

        _data.TambahHasilSesi(hasil);
        _penyimpanan.Simpan(KunciProgres, JsonSerializer.Serialize(_data.RiwayatSesi));
        OnProgresBerubah();
    }

    protected virtual void OnProgresBerubah()
    {
        ProgresBerubah?.Invoke(this, new ProgresBerubahEventArgs(_data));
    }
}