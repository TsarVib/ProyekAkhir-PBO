using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

public class PenyimpananJson : IPenyimpanan, IDisposable
{
    private readonly string _jalur;
    private readonly Dictionary<string, string> _data;
    private bool _sudahDibuang;

    public PenyimpananJson()
        : this("Algequest")
    {
    }

    public PenyimpananJson(string namaAplikasi)
        : this(namaAplikasi, Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData))
    {
    }

    public PenyimpananJson(string namaAplikasi, string folderDasar)
    {
        if (string.IsNullOrWhiteSpace(namaAplikasi))
            throw new ArgumentException("Nama aplikasi wajib diisi.", nameof(namaAplikasi));
        if (string.IsNullOrWhiteSpace(folderDasar))
            throw new ArgumentException("Folder dasar wajib diisi.", nameof(folderDasar));

        string folder = Path.Combine(folderDasar, namaAplikasi.Trim());
        _jalur = Path.Combine(folder, "progres.json");

        try
        {
            Directory.CreateDirectory(folder);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PenyimpananException($"Gagal menyiapkan folder penyimpanan '{folder}'.", ex);
        }

        _data = Baca();
    }

    public string? Muat(string kunci)
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);
        return _data.TryGetValue(kunci, out var nilai) ? nilai : null;
    }

    public void Simpan(string kunci, string nilai)
    {
        ObjectDisposedException.ThrowIf(_sudahDibuang, this);

        var salinan = new Dictionary<string, string>(_data) { [kunci] = nilai };
        Tulis(salinan);
        _data[kunci] = nilai;
    }

    private Dictionary<string, string> Baca()
    {
        if (!File.Exists(_jalur))
            return new Dictionary<string, string>();

        try
        {
            string isi = File.ReadAllText(_jalur);
            if (string.IsNullOrWhiteSpace(isi))
                return new Dictionary<string, string>();

            return JsonSerializer.Deserialize<Dictionary<string, string>>(isi)
                   ?? new Dictionary<string, string>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new PenyimpananException($"Berkas progres '{_jalur}' rusak atau tidak dapat dibaca.", ex);
        }
    }

    private void Tulis(Dictionary<string, string> data)
    {
        string? berkasSementara = null;

        try
        {
            berkasSementara = _jalur + ".tmp";
            File.WriteAllText(berkasSementara, JsonSerializer.Serialize(data));
            File.Move(berkasSementara, _jalur, overwrite: true);
            berkasSementara = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new PenyimpananException($"Gagal menyimpan data ke '{_jalur}'.", ex);
        }
        finally
        {
            if (berkasSementara is not null && File.Exists(berkasSementara))
                File.Delete(berkasSementara);
        }
    }

    public void Dispose()
    {
        _sudahDibuang = true;
    }
}