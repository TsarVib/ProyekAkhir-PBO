using Aplikasi.Layar;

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
            MessageBox.Show(
                $"Mode: {pemilihanMode.ModeTerpilih}\nLevel: {pemilihanMode.LevelTerpilih}",
                "Siap Memulai",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        };
        TampilkanLayar(pemilihanMode);
    }
}
