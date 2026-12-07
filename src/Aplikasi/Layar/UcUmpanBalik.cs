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
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblStatus = new Label
        {
            Text = hasil.Benar ? "Benar!" : "Belum Tepat",
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            ForeColor = hasil.Benar ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var lblPoin = new Label
        {
            Text = $"Poin diperoleh: +{hasil.PoinDiperoleh}",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20),
        };

        var lblUmpanBalik = new PanelEkspresiMatematika(
            hasil.UmpanBalik,
            new Font("Segoe UI", 15F, FontStyle.Regular),
            Color.FromArgb(51, 65, 85),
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
                BackColor = Color.FromArgb(254, 242, 242),
                Padding = new Padding(20),
                Margin = new Padding(0, 0, 0, 20),
            };

            bool sudahAdaPenjelasan = hasil.UmpanBalik.Contains(soal.Penjelasan, StringComparison.Ordinal);
            if (!sudahAdaPenjelasan)
            {
                var lblJudulPenjelasan = new Label
                {
                    Text = "Penjelasan:",
                    Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(153, 27, 27),
                    AutoSize = true,
                    Margin = new Padding(0, 0, 0, 8),
                };

                var lblPenjelasan = new PanelEkspresiMatematika(
                    soal.Penjelasan,
                    new Font("Segoe UI", 14F, FontStyle.Regular),
                    Color.FromArgb(30, 41, 59),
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
                    ForeColor = Color.FromArgb(153, 27, 27),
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
                        Color.FromArgb(30, 41, 59),
                        1140)
                    {
                        Margin = new Padding(0, 0, 0, 6),
                    };
                    panelPenjelasan.Controls.Add(lblLangkah);
                }
            }

            layoutUtama.Controls.Add(panelPenjelasan, 0, 3);
        }

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
        };

        var btnLanjut = new Button
        {
            Text = "Lanjut",
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(220, 56),
            Cursor = Cursors.Hand,
        };
        btnLanjut.Click += (_, _) => LanjutDiklik?.Invoke(this, EventArgs.Empty);
        panelAksi.Controls.Add(btnLanjut);

        if (modeEndless)
        {
            var btnKeluar = new Button
            {
                Text = "Keluar Sesi",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(185, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(190, 56),
                Margin = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand,
            };
            btnKeluar.FlatAppearance.BorderSize = 1;
            btnKeluar.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnKeluar.Click += (_, _) => KeluarDiklik?.Invoke(this, EventArgs.Empty);
            panelAksi.Controls.Add(btnKeluar);
        }

        layoutUtama.Controls.Add(panelAksi, 0, 5);
        Controls.Add(layoutUtama);
    }
}
