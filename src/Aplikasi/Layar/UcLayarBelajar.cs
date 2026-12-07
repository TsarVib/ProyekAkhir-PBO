using Aplikasi.Dummy;
using Logika;

namespace Aplikasi.Layar;

public class HasilEvaluasiEventArgs(HasilEvaluasi hasil, Soal soal) : EventArgs
{
    public HasilEvaluasi Hasil { get; } = hasil;
    public Soal Soal { get; } = soal;
}

public class UcLayarBelajar : UserControl
{
    private readonly string _mode;
    private readonly TingkatKesulitan _level;
    private readonly List<Soal> _daftarSoal;
    private readonly int _indeksSoal;
    private readonly Soal _soalAktif;
    private readonly Func<string, HasilEvaluasi>? _pengirimJawaban;
    private readonly TextBox? _txtJawaban;
    private readonly List<Panel> _kartuLangkah = [];
    private int? _langkahDipilih;

    public event EventHandler<HasilEvaluasiEventArgs>? JawabanDiperiksa;
    public event EventHandler? SoalDilewati;
    public event EventHandler? KeluarDiklik;

    public UcLayarBelajar(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int indeksSoal = 0,
        int? totalSoalSesi = null,
        bool modeEndless = false,
        Func<string, HasilEvaluasi>? pengirimJawaban = null)
    {
        if (string.IsNullOrWhiteSpace(mode))
            throw new ArgumentException("Mode wajib diisi.", nameof(mode));
        ArgumentNullException.ThrowIfNull(daftarSoal);
        if (daftarSoal.Count == 0)
            throw new ArgumentException("Daftar soal tidak boleh kosong.", nameof(daftarSoal));
        if (indeksSoal < 0)
            throw new ArgumentOutOfRangeException(nameof(indeksSoal));

        _mode = mode;
        _level = level;
        _daftarSoal = daftarSoal;
        _indeksSoal = indeksSoal;
        _soalAktif = daftarSoal[indeksSoal % daftarSoal.Count];
        _pengirimJawaban = pengirimJawaban;

        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(60, 28, 60, 28),
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblHeader = new Label
        {
            Text = $"{_mode} | Level: {_level}",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10),
        };

        var panelProgres = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 20),
        };

        int totalTampil = totalSoalSesi ?? _daftarSoal.Count;

        var lblNomorSoal = new Label
        {
            Text = modeEndless
                ? $"Soal {_indeksSoal + 1} (Mode Endless)"
                : $"Soal {_indeksSoal + 1} dari {totalTampil}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 4, 20, 0),
        };

        panelProgres.Controls.Add(lblNomorSoal);

        if (!modeEndless)
        {
            var progressBar = new ProgressBar
            {
                Minimum = 0,
                Maximum = totalTampil,
                Value = Math.Min(_indeksSoal + 1, totalTampil),
                Size = new Size(320, 28),
            };
            panelProgres.Controls.Add(progressBar);
        }

        var lblPertanyaan = new PanelEkspresiMatematika(
            _soalAktif.Pertanyaan,
            new Font("Segoe UI", 20F, FontStyle.Bold),
            Color.FromArgb(15, 23, 42),
            1200)
        {
            Margin = new Padding(0, 0, 0, 20),
            Visible = _mode != "Detektif Persamaan",
        };

        var panelLangkah = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(20),
            Margin = new Padding(0, 0, 0, 16),
        };
        panelLangkah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var lblJudulLangkah = new Label
        {
            Text = _mode == "Detektif Persamaan"
                ? "Langkah Penyelesaian (klik langkah yang salah):"
                : "Langkah Penyelesaian:",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0, 0, 0, 10),
        };
        panelLangkah.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelLangkah.Controls.Add(lblJudulLangkah, 0, 0);

        int barisLangkah = 1;
        foreach (var langkah in _soalAktif.Langkah)
        {
            bool bisaDipilih = _mode == "Detektif Persamaan" && langkah.NomorLangkah > 1;
            bool adalahSoalAwalDetektif = _mode == "Detektif Persamaan" && langkah.NomorLangkah == 1;
            string teksLangkah = _mode == "Detektif Persamaan"
                ? (adalahSoalAwalDetektif ? langkah.Ekspresi : $"{langkah.NomorLangkah - 1}: {langkah.Ekspresi}")
                : $"{langkah.NomorLangkah}: {langkah.Ekspresi}";

            var ekspresi = new PanelEkspresiMatematika(
                teksLangkah,
                new Font("Segoe UI", adalahSoalAwalDetektif ? 16F : 13.5F, adalahSoalAwalDetektif ? FontStyle.Bold : FontStyle.Regular),
                Color.FromArgb(30, 41, 59),
                1040);

            panelLangkah.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            if (!bisaDipilih)
            {
                ekspresi.Anchor = AnchorStyles.None;
                ekspresi.Margin = new Padding(4, 2, 4, 10);
                panelLangkah.Controls.Add(ekspresi, 0, barisLangkah++);
                continue;
            }

            int nomor = langkah.NomorLangkah;
            var kartu = new Panel
            {
                AutoSize = true,
                MinimumSize = new Size(920, 44),
                BackColor = Color.White,
                Padding = new Padding(16, 8, 16, 8),
                Margin = new Padding(0, 0, 0, 8),
                Anchor = AnchorStyles.None,
                Cursor = Cursors.Hand,
                TabStop = true,
                Tag = nomor,
            };
            ekspresi.Cursor = Cursors.Hand;
            kartu.Controls.Add(ekspresi);
            kartu.Layout += (_, _) =>
            {
                ekspresi.Location = new Point(
                    Math.Max(16, (kartu.ClientSize.Width - ekspresi.Width) / 2),
                    Math.Max(8, (kartu.ClientSize.Height - ekspresi.Height) / 2));
            };

            kartu.Paint += (_, e) =>
            {
                bool terpilih = kartu.Tag is int n && _langkahDipilih == n;
                var warnaBorder = terpilih
                    ? Color.FromArgb(37, 99, 235)
                    : (kartu.Focused ? Color.FromArgb(30, 41, 59) : Color.FromArgb(100, 116, 139));
                int tebal = terpilih || kartu.Focused ? 2 : 1;
                using var pena = new Pen(warnaBorder, tebal);
                e.Graphics.DrawRectangle(pena, 0, 0, kartu.Width - 1, kartu.Height - 1);
            };
            kartu.GotFocus += (_, _) => kartu.Invalidate();
            kartu.LostFocus += (_, _) => kartu.Invalidate();
            kartu.KeyDown += (_, e) =>
            {
                if (e.KeyCode is Keys.Enter or Keys.Space)
                {
                    e.SuppressKeyPress = true;
                    PilihLangkah(nomor);
                }
            };

            EventHandler klikHandler = (_, _) => PilihLangkah(nomor);
            kartu.Click += klikHandler;
            ekspresi.Click += klikHandler;

            _kartuLangkah.Add(kartu);
            panelLangkah.Controls.Add(kartu, 0, barisLangkah++);
        }

        panelLangkah.RowCount = barisLangkah + 1;
        panelLangkah.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var panelInput = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 16),
            Visible = _mode != "Detektif Persamaan",
        };

        if (_mode != "Detektif Persamaan")
        {
            var lblInput = new Label
            {
                Text = "Masukkan nilai x:",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Margin = new Padding(0, 8, 16, 0),
            };

            _txtJawaban = new TextBox
            {
                Font = new Font("Segoe UI", 15F, FontStyle.Regular),
                Size = new Size(220, 40),
            };
            _txtJawaban.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    PeriksaJawaban();
                }
            };

            panelInput.Controls.Add(lblInput);
            panelInput.Controls.Add(_txtJawaban);
        }

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
        };

        var btnPeriksa = new Button
        {
            Text = "Periksa Jawaban",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(220, 54),
            Margin = new Padding(0, 0, 16, 0),
            Cursor = Cursors.Hand,
        };
        btnPeriksa.Click += (_, _) => PeriksaJawaban();

        var btnLewati = new Button
        {
            Text = "Lewati",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(160, 54),
            Cursor = Cursors.Hand,
        };
        btnLewati.FlatAppearance.BorderSize = 1;
        btnLewati.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
        btnLewati.Click += (_, _) => SoalDilewati?.Invoke(this, EventArgs.Empty);

        panelAksi.Controls.Add(btnPeriksa);
        panelAksi.Controls.Add(btnLewati);

        if (modeEndless)
        {
            var btnKeluar = new Button
            {
                Text = "Keluar Sesi",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(185, 28, 28),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(170, 54),
                Margin = new Padding(16, 0, 0, 0),
                Cursor = Cursors.Hand,
            };
            btnKeluar.FlatAppearance.BorderSize = 1;
            btnKeluar.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnKeluar.Click += (_, _) => KeluarDiklik?.Invoke(this, EventArgs.Empty);
            panelAksi.Controls.Add(btnKeluar);
        }

        layoutUtama.Controls.Add(lblHeader, 0, 0);
        layoutUtama.Controls.Add(panelProgres, 0, 1);
        layoutUtama.Controls.Add(lblPertanyaan, 0, 2);
        layoutUtama.Controls.Add(panelLangkah, 0, 3);
        layoutUtama.Controls.Add(panelInput, 0, 4);
        layoutUtama.Controls.Add(panelAksi, 0, 5);

        Controls.Add(layoutUtama);
    }

    private void PilihLangkah(int nomorLangkah)
    {
        _langkahDipilih = nomorLangkah;
        foreach (var kartu in _kartuLangkah)
        {
            bool terpilih = kartu.Tag is int n && n == nomorLangkah;
            kartu.BackColor = terpilih ? Color.FromArgb(219, 234, 254) : Color.White;
            if (kartu.Controls.Count > 0)
                kartu.Controls[0].ForeColor = terpilih ? Color.FromArgb(30, 64, 175) : Color.FromArgb(30, 41, 59);
            kartu.Invalidate();
        }
    }

    private void PeriksaJawaban()
    {
        string jawaban;
        if (_mode == "Detektif Persamaan")
        {
            if (!_langkahDipilih.HasValue)
            {
                MessageBox.Show("Pilih salah satu langkah terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_pengirimJawaban is not null)
            {
                var hasilDetektif = _pengirimJawaban(_langkahDipilih.Value.ToString());
                JawabanDiperiksa?.Invoke(this, new HasilEvaluasiEventArgs(hasilDetektif, _soalAktif));
                return;
            }

            var langkahSalah = _soalAktif.Langkah.FirstOrDefault(l => l.AdalahSalah);
            bool benar = langkahSalah is not null && langkahSalah.NomorLangkah == _langkahDipilih.Value;
            jawaban = benar ? _soalAktif.NilaiVariabelBenar.ToString() : string.Empty;
        }
        else
        {
            jawaban = _txtJawaban?.Text ?? string.Empty;
        }

        var hasil = EvaluasiPalsu.Periksa(_soalAktif, jawaban);
        JawabanDiperiksa?.Invoke(this, new HasilEvaluasiEventArgs(hasil, _soalAktif));
    }
}
