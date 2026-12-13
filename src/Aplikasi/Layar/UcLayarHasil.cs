using Logika;

namespace Aplikasi.Layar;

public class UcLayarHasil : UserControl
{
    public event EventHandler? UlangiDiklik;
    public event EventHandler? KembaliKeMenuDiklik;

    public UcLayarHasil(HasilSesi hasil)
    {
        ArgumentNullException.ThrowIfNull(hasil);

        TemaAlgequest.TerapkanLatar(this);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(54, 28, 54, 28),
            BackColor = Color.Transparent,
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJudul = new Label
        {
            Text = "Hasil Sesi Belajar",
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            ForeColor = TemaAlgequest.Tinta,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var lblPetunjuk = new Label
        {
            Text = "Sesi selesai! Ini progres kecil yang berhasil kamu kumpulkan.",
            Font = new Font("Segoe UI", 13F, FontStyle.Regular),
            ForeColor = TemaAlgequest.TeksLembut,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 28),
        };

        var kartuRingkasan = TemaAlgequest.BuatKartu();
        kartuRingkasan.AutoSize = true;
        kartuRingkasan.Padding = new Padding(26, 22, 26, 14);
        kartuRingkasan.Margin = new Padding(0, 0, 0, 12);

        var panelKartu = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
        };
        kartuRingkasan.Controls.Add(panelKartu);

        int bintang = hasil.HitungBintang();
        string teksBintang = new string('★', bintang) + new string('☆', 3 - bintang);

        panelKartu.Controls.Add(BuatBarisInfo($"Mode  ·  {hasil.NamaMode}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Level  ·  {hasil.Level}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Skor  ·  {hasil.Skor}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Jawaban benar  ·  {hasil.JumlahBenar} dari {hasil.TotalSoal}"));
        panelKartu.Controls.Add(BuatBarisInfo($"Bintang  ·  {teksBintang}  ({bintang}/3)", Color.FromArgb(190, 135, 14)));

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
        };

        var btnUlangi = TemaAlgequest.BuatTombol("Main lagi", TemaAlgequest.Ungu, Color.White, new Size(190, 52));
        btnUlangi.Click += (_, _) => UlangiDiklik?.Invoke(this, EventArgs.Empty);

        var btnMenu = TemaAlgequest.BuatTombol("Ke menu utama", Color.White, TemaAlgequest.Tinta, new Size(210, 52));
        btnMenu.Click += (_, _) => KembaliKeMenuDiklik?.Invoke(this, EventArgs.Empty);

        panelAksi.Controls.Add(btnUlangi);
        panelAksi.Controls.Add(btnMenu);

        layoutUtama.Controls.Add(lblJudul, 0, 0);
        layoutUtama.Controls.Add(lblPetunjuk, 0, 1);
        layoutUtama.Controls.Add(kartuRingkasan, 0, 2);
        layoutUtama.Controls.Add(new MaskotAlgequest
        {
            Size = new Size(132, 132),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 8, 0, 8),
        }, 0, 3);
        layoutUtama.Controls.Add(panelAksi, 0, 4);

        Controls.Add(layoutUtama);
    }

    private static Label BuatBarisInfo(string teks, Color? warna = null) => new()
    {
        Text = teks,
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = warna ?? TemaAlgequest.Tinta,
        AutoSize = true,
        Margin = new Padding(0, 0, 0, 14),
    };
}
