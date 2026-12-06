using Aplikasi.Dummy;

namespace Aplikasi.Layar;

public class UcLayarAwal : UserControl
{
    public event EventHandler? MulaiBelajarDiklik;
    public event EventHandler? RiwayatDiklik;

    public UcLayarAwal()
    {
        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(40),
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

        var lblJudul = new Label
        {
            Text = "Algequest",
            Font = new Font("Segoe UI", 36F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 12),
        };

        var lblSubjudul = new Label
        {
            Text = "Belajar Aljabar Jadi Lebih Seru!",
            Font = new Font("Segoe UI", 16F, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 24),
        };

        // Dashboard progres (tampilan saja dari data palsu)
        var riwayat = RiwayatPalsu.Ambil();
        int totalSkor = riwayat.Sum(r => r.Skor);
        int totalBintang = riwayat.Sum(r => r.Bintang);
        int levelSelesai = riwayat.Select(r => r.Level).Distinct().Count();

        var panelDashboard = new FlowLayoutPanel
        {
            AutoSize = true,
            Anchor = AnchorStyles.None,
            BackColor = Color.White,
            Padding = new Padding(24, 14, 24, 14),
            Margin = new Padding(0, 0, 0, 28),
        };

        panelDashboard.Controls.Add(BuatKartuStat($"Total Skor: {totalSkor}"));
        panelDashboard.Controls.Add(BuatKartuStat($"Total Bintang: {totalBintang} ★"));
        panelDashboard.Controls.Add(BuatKartuStat($"Level Selesai: {levelSelesai}/3"));

        var panelTombol = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            WrapContents = false,
        };

        var btnMulaiBelajar = BuatTombol("Mulai Belajar", Color.FromArgb(37, 99, 235), Color.White);
        btnMulaiBelajar.Click += (_, _) => MulaiBelajarDiklik?.Invoke(this, EventArgs.Empty);

        var btnRiwayat = BuatTombol("Riwayat", Color.FromArgb(15, 118, 110), Color.White);
        btnRiwayat.Click += (_, _) => RiwayatDiklik?.Invoke(this, EventArgs.Empty);

        var btnPanduan = BuatTombol("Panduan", Color.White, Color.FromArgb(30, 41, 59));
        btnPanduan.FlatAppearance.BorderSize = 1;
        btnPanduan.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnPanduan.Click += (_, _) => TampilkanPanduan();

        panelTombol.Controls.Add(btnMulaiBelajar);
        panelTombol.Controls.Add(btnRiwayat);
        panelTombol.Controls.Add(btnPanduan);

        layoutUtama.Controls.Add(lblJudul, 0, 1);
        layoutUtama.Controls.Add(lblSubjudul, 0, 2);
        layoutUtama.Controls.Add(panelDashboard, 0, 3);
        layoutUtama.Controls.Add(panelTombol, 0, 4);

        Controls.Add(layoutUtama);
    }

    private static Label BuatKartuStat(string teks) => new()
    {
        Text = teks,
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = Color.FromArgb(30, 41, 59),
        AutoSize = true,
        Margin = new Padding(12, 0, 12, 0),
    };

    private static Button BuatTombol(string teks, Color warnaLatar, Color warnaTeks)
    {
        return new Button
        {
            Text = teks,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            BackColor = warnaLatar,
            ForeColor = warnaTeks,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(320, 58),
            Margin = new Padding(0, 0, 0, 16),
            Cursor = Cursors.Hand,
        };
    }

    private static void TampilkanPanduan()
    {
        const string panduan =
            "Selamat datang di Algequest!\n\n" +
            "1. Klik 'Mulai Belajar' untuk memilih mode dan tingkat kesulitan.\n" +
            "2. Mode Detektif Persamaan: temukan langkah yang salah pada penyelesaian aljabar.\n" +
            "3. Mode Equation Solver: selesaikan persamaan dan temukan nilai variabel yang benar.\n" +
            "4. Klik 'Riwayat' untuk melihat progres dan catatan latihanmu.";

        MessageBox.Show(panduan, "Panduan Bermain Algequest", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
