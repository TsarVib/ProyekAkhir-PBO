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
        layarAwal.RiwayatDiklik += (_, _) => TampilkanLayar(new UcHistory());
        TampilkanLayar(layarAwal);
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
            TampilkanLayarBelajar(pemilihanMode.ModeTerpilih, pemilihanMode.LevelTerpilih.Value, daftarSoal, 0);
        };
        TampilkanLayar(pemilihanMode);
    }

    private void TampilkanLayarBelajar(string mode, TingkatKesulitan level, List<Soal> daftarSoal, int indeksSoal)
    {
        if (indeksSoal >= daftarSoal.Count)
        {
            MessageBox.Show("Semua soal pada sesi ini telah selesai!", "Sesi Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TampilkanLayarAwal();
            return;
        }

        var layarBelajar = new UcLayarBelajar(mode, level, daftarSoal, indeksSoal);
        layarBelajar.JawabanDiperiksa += (_, e) => TampilkanUmpanBalik(mode, level, daftarSoal, indeksSoal, e.Hasil, e.Soal);
        layarBelajar.SoalDilewati += (_, _) => TampilkanLayarBelajar(mode, level, daftarSoal, indeksSoal + 1);
        TampilkanLayar(layarBelajar);
    }

    private void TampilkanUmpanBalik(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int indeksSoal,
        HasilEvaluasi hasil,
        Soal soal)
    {
        var umpanBalik = new UcUmpanBalik(hasil, soal);
        umpanBalik.LanjutDiklik += (_, _) => TampilkanLayarBelajar(mode, level, daftarSoal, indeksSoal + 1);
        TampilkanLayar(umpanBalik);
    }
}
