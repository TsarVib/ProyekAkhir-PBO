using Aplikasi.Dummy;
using Aplikasi.Layar;
using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel panelUtama;

    public FormUtama()
    {
        Text = "Algequest";
        Size = new Size(1366, 768);
        MinimumSize = new Size(1366, 768);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = true;
        Opacity = 1;

        panelUtama = new Panel
        {
            Name = "panelUtama",
            Dock = DockStyle.Fill,
        };

        Controls.Add(panelUtama);
        TampilkanLayarAwal();
    }

    public void TampilkanLayar(UserControl layar)
    {
        ArgumentNullException.ThrowIfNull(layar);

        foreach (Control kontrolLama in panelUtama.Controls)
        {
            kontrolLama.Dispose();
        }

        panelUtama.Controls.Clear();
        layar.Dock = DockStyle.Fill;
        panelUtama.Controls.Add(layar);
    }

    private void TampilkanLayarAwal()
    {
        var layarAwal = new UcLayarAwal();
        layarAwal.MulaiBelajarDiklik += (_, _) => TampilkanPemilihanMode();
        layarAwal.RiwayatDiklik += (_, _) => TampilkanHistory();
        TampilkanLayar(layarAwal);
    }

    private void TampilkanHistory()
    {
        var history = new UcHistory(RiwayatPalsu.Ambil());
        history.KembaliDiklik += (_, _) => TampilkanLayarAwal();
        TampilkanLayar(history);
    }

    private void TampilkanPemilihanMode()
    {
        var pemilihanMode = new UcPemilihanMode();
        pemilihanMode.KembaliDiklik += (_, _) => TampilkanLayarAwal();
        pemilihanMode.MulaiDiklik += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(pemilihanMode.ModeTerpilih) || !pemilihanMode.LevelTerpilih.HasValue)
                return;

            var daftarSoal = DataSoalPalsu.Ambil(pemilihanMode.LevelTerpilih.Value);
            TampilkanLayarBelajar(pemilihanMode.ModeTerpilih, pemilihanMode.LevelTerpilih.Value, daftarSoal, 0, 0, 0);
        };
        TampilkanLayar(pemilihanMode);
    }

    private void TampilkanLayarBelajar(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int indeksSoal,
        int skorSesi,
        int jumlahBenar)
    {
        if (indeksSoal >= daftarSoal.Count)
        {
            var hasilSesi = new HasilSesiPalsu(DateTime.Now, mode, level, skorSesi, jumlahBenar, daftarSoal.Count);
            TampilkanLayarHasil(hasilSesi);
            return;
        }

        var layarBelajar = new UcLayarBelajar(mode, level, daftarSoal, indeksSoal);
        layarBelajar.JawabanDiperiksa += (_, e) =>
        {
            int skorBaru = skorSesi + e.Hasil.PoinDiperoleh;
            int benarBaru = jumlahBenar + (e.Hasil.Benar ? 1 : 0);
            TampilkanUmpanBalik(mode, level, daftarSoal, indeksSoal, skorBaru, benarBaru, e.Hasil, e.Soal);
        };
        layarBelajar.SoalDilewati += (_, _) =>
            TampilkanLayarBelajar(mode, level, daftarSoal, indeksSoal + 1, skorSesi, jumlahBenar);
        TampilkanLayar(layarBelajar);
    }

    private void TampilkanUmpanBalik(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int indeksSoal,
        int skorSesi,
        int jumlahBenar,
        HasilEvaluasi hasil,
        Soal soal)
    {
        var umpanBalik = new UcUmpanBalik(hasil, soal);
        umpanBalik.LanjutDiklik += (_, _) =>
            TampilkanLayarBelajar(mode, level, daftarSoal, indeksSoal + 1, skorSesi, jumlahBenar);
        TampilkanLayar(umpanBalik);
    }

    private void TampilkanLayarHasil(HasilSesiPalsu hasilSesi)
    {
        var layarHasil = new UcLayarHasil(hasilSesi);
        layarHasil.UlangiDiklik += (_, _) => TampilkanPemilihanMode();
        layarHasil.KembaliKeMenuDiklik += (_, _) => TampilkanLayarAwal();
        TampilkanLayar(layarHasil);
    }
}
