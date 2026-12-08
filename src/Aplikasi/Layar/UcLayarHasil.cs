using Logika;

namespace Aplikasi.Layar;

public class UcLayarHasil : UserControl
{
    public event EventHandler? UlangiDiklik;
    public event EventHandler? KembaliKeMenuDiklik;

    public UcLayarHasil(HasilSesi hasil)
    {
        ArgumentNullException.ThrowIfNull(hasil);

        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(60, 40, 60, 40),
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJudul = new Label
        {
            Text = "Hasil Sesi Belajar",
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var lblPetunjuk = new Label
        {
            Text = "Berikut ringkasan pencapaianmu pada sesi ini. Pilih 'Ulangi Permainan' untuk berlatih lagi.",
            Font = new Font("Segoe UI", 14F, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 28),
        };

        var panelKartu = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.White,
            Padding = new Padding(28),
            Margin = new Padding(0, 0, 0, 28),
        };

        int bintang = hasil.HitungBintang();
        string teksBintang = new string('★', bintang) + new string('☆', 3 - bintang);

        panelKartu.Controls.Add(BuatBarisInfo($"Mode: {hasil.NamaMode}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Level: {hasil.Level}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Total Skor: {hasil.Skor}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Jawaban Benar: {hasil.JumlahBenar} dari {hasil.TotalSoal} soal"));
        panelKartu.Controls.Add(BuatBarisInfo($"Bintang: {teksBintang} ({bintang}/3)", Color.FromArgb(146, 64, 14)));

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
        };

        var btnUlangi = new Button
        {
            Text = "Ulangi Permainan",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(240, 56),
            Margin = new Padding(0, 0, 16, 0),
            Cursor = Cursors.Hand,
        };
        btnUlangi.Click += (_, _) => UlangiDiklik?.Invoke(this, EventArgs.Empty);

        var btnMenu = new Button
        {
            Text = "Kembali ke Menu Utama",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(270, 56),
            Cursor = Cursors.Hand,
        };
        btnMenu.FlatAppearance.BorderSize = 1;
        btnMenu.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
        btnMenu.Click += (_, _) => KembaliKeMenuDiklik?.Invoke(this, EventArgs.Empty);

        panelAksi.Controls.Add(btnUlangi);
        panelAksi.Controls.Add(btnMenu);

        layoutUtama.Controls.Add(lblJudul, 0, 0);
        layoutUtama.Controls.Add(lblPetunjuk, 0, 1);
        layoutUtama.Controls.Add(panelKartu, 0, 2);
        layoutUtama.Controls.Add(panelAksi, 0, 4);

        Controls.Add(layoutUtama);
    }

    private static Label BuatBarisInfo(string teks, Color? warna = null) => new()
    {
        Text = teks,
        Font = new Font("Segoe UI", 16F, FontStyle.Bold),
        ForeColor = warna ?? Color.FromArgb(30, 41, 59),
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 12),
    };
}
