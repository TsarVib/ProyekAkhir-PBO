using Logika;

namespace Aplikasi.Layar;

public class UcUmpanBalik : UserControl
{
    public event EventHandler? LanjutDiklik;
    public event EventHandler? KeluarDiklik;

    public UcUmpanBalik(HasilEvaluasi hasil, Soal soal, bool modeEndless = false)
    {
        ArgumentNullException.ThrowIfNull(hasil);
        ArgumentNullException.ThrowIfNull(soal);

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
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblStatus = new Label
        {
            Text = hasil.Benar ? "Nice, benar!" : "Belum pas—coba lagi!",
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            ForeColor = hasil.Benar ? Color.FromArgb(34, 151, 117) : Color.FromArgb(205, 83, 89),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var lblPoin = new Label
        {
            Text = $"Poin diperoleh: +{hasil.PoinDiperoleh}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAlgequest.Tinta,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20),
        };

        var lblUmpanBalik = new PanelEkspresiMatematika(
            hasil.UmpanBalik,
            new Font("Segoe UI", 14F, FontStyle.Regular),
            TemaAlgequest.Tinta,
            1200)
        {
            Margin = new Padding(0, 0, 0, 24),
        };

        layoutUtama.Controls.Add(lblStatus, 0, 0);
        layoutUtama.Controls.Add(lblPoin, 0, 1);
        layoutUtama.Controls.Add(lblUmpanBalik, 0, 2);

        if (!hasil.Benar)
        {
            var panelPenjelasan = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.FromArgb(255, 242, 239),
                Padding = new Padding(22),
                Margin = new Padding(0, 0, 0, 20),
            };

            bool sudahAdaPenjelasan = hasil.UmpanBalik.Contains(soal.Penjelasan, StringComparison.Ordinal);
            if (!sudahAdaPenjelasan)
            {
                var lblJudulPenjelasan = new Label
                {
                    Text = "Penjelasan:",
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 77, 78),
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 8),
                };

                var lblPenjelasan = new PanelEkspresiMatematika(
                    soal.Penjelasan,
                    new Font("Segoe UI", 14F, FontStyle.Regular),
                    TemaAlgequest.Tinta,
                    1140)
                {
                    Margin = new Padding(0, 0, 0, 12),
                };

                panelPenjelasan.Controls.Add(lblJudulPenjelasan);
                panelPenjelasan.Controls.Add(lblPenjelasan);
            }

            var langkahSalah = soal.Langkah.Where(l => l.AdalahSalah).ToList();
            if (langkahSalah.Count > 0)
            {
                var lblJudulSalah = new Label
                {
                    Text = "Langkah yang perlu diperhatikan (salah):",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 77, 78),
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 6),
                };
                panelPenjelasan.Controls.Add(lblJudulSalah);

                foreach (var langkah in langkahSalah)
                {
                    int nomorTampil = Math.Max(1, langkah.NomorLangkah - 1);
                    var lblLangkah = new PanelEkspresiMatematika(
                        $"• Langkah {nomorTampil}: {langkah.Ekspresi} ({langkah.Keterangan})",
                        new Font("Segoe UI", 14F, FontStyle.Regular),
                        TemaAlgequest.Tinta,
                        1140)
                    {
                        Margin = new Padding(0, 0, 0, 6),
                    };
                    panelPenjelasan.Controls.Add(lblLangkah);
                }
            }

            layoutUtama.Controls.Add(panelPenjelasan, 0, 3);
        }

        var maskot = new MaskotAlgequest
        {
            Size = new Size(144, 144),
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 8, 0, 8),
        };
        layoutUtama.Controls.Add(maskot, 0, 4);

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
        };

        var btnLanjut = TemaAlgequest.BuatTombol("Lanjut", TemaAlgequest.Ungu, Color.White, new Size(220, 54));
        btnLanjut.Click += (_, _) => LanjutDiklik?.Invoke(this, EventArgs.Empty);
        panelAksi.Controls.Add(btnLanjut);

        if (modeEndless)
        {
            var btnKeluar = TemaAlgequest.BuatTombol(
                "Keluar sesi",
                Color.FromArgb(255, 235, 235),
                Color.FromArgb(185, 55, 55),
                new Size(180, 54));
            btnKeluar.Click += (_, _) => KeluarDiklik?.Invoke(this, EventArgs.Empty);
            panelAksi.Controls.Add(btnKeluar);
        }

        layoutUtama.Controls.Add(panelAksi, 0, 5);
        Controls.Add(layoutUtama);
    }
}
