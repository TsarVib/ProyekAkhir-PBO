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
    private readonly TextBox? _txtJawaban;
    private readonly List<Button> _tombolLangkah = [];
    private int? _langkahDipilih;

    public event EventHandler<HasilEvaluasiEventArgs>? JawabanDiperiksa;
    public event EventHandler? SoalDilewati;

    public UcLayarBelajar(string mode, TingkatKesulitan level, List<Soal> daftarSoal, int indeksSoal = 0)
    {
        if (string.IsNullOrWhiteSpace(mode))
            throw new ArgumentException("Mode wajib diisi.", nameof(mode));
        ArgumentNullException.ThrowIfNull(daftarSoal);
        if (daftarSoal.Count == 0)
            throw new ArgumentException("Daftar soal tidak boleh kosong.", nameof(daftarSoal));
        if (indeksSoal < 0 || indeksSoal >= daftarSoal.Count)
            throw new ArgumentOutOfRangeException(nameof(indeksSoal));

        _mode = mode;
        _level = level;
        _daftarSoal = daftarSoal;
        _indeksSoal = indeksSoal;
        _soalAktif = daftarSoal[indeksSoal];

        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7,
            Padding = new Padding(60, 32, 60, 32),
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblHeader = new Label
        {
            Text = $"{_mode} — Level: {_level}",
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

        var lblNomorSoal = new Label
        {
            Text = $"Soal {_indeksSoal + 1} dari {_daftarSoal.Count}",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Margin = new Padding(0, 4, 20, 0),
        };

        var progressBar = new ProgressBar
        {
            Minimum = 0,
            Maximum = _daftarSoal.Count,
            Value = _indeksSoal + 1,
            Size = new Size(320, 28),
        };

        panelProgres.Controls.Add(lblNomorSoal);
        panelProgres.Controls.Add(progressBar);

        var lblPertanyaan = new Label
        {
            Text = _soalAktif.Pertanyaan,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            AutoSize = true,
            MaximumSize = new Size(1200, 0),
            Margin = new Padding(0, 0, 0, 20),
        };

        var panelLangkah = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.White,
            Padding = new Padding(20),
            Margin = new Padding(0, 0, 0, 20),
        };

        var lblJudulLangkah = new Label
        {
            Text = "Langkah Penyelesaian:",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10),
        };
        panelLangkah.Controls.Add(lblJudulLangkah);

        foreach (var langkah in _soalAktif.Langkah)
        {
            var lblItem = new Label
            {
                Text = $"Langkah {langkah.NomorLangkah}: {langkah.Ekspresi}  —  {langkah.Keterangan}",
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                MaximumSize = new Size(1140, 0),
                Margin = new Padding(0, 0, 0, 8),
            };
            panelLangkah.Controls.Add(lblItem);
        }

        var panelInput = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 20),
        };

        if (_mode == "Detektif Persamaan")
        {
            var lblPilih = new Label
            {
                Text = "Pilih langkah yang salah:",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Margin = new Padding(0, 10, 16, 0),
            };
            panelInput.Controls.Add(lblPilih);

            foreach (var langkah in _soalAktif.Langkah)
            {
                int nomor = langkah.NomorLangkah;
                var btnLangkah = new Button
                {
                    Text = $"Langkah {nomor}",
                    Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(30, 41, 59),
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(150, 48),
                    Margin = new Padding(0, 0, 12, 8),
                    Cursor = Cursors.Hand,
                    Tag = nomor,
                };
                btnLangkah.FlatAppearance.BorderSize = 1;
                btnLangkah.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btnLangkah.Click += (_, _) => PilihLangkah(nomor);

                _tombolLangkah.Add(btnLangkah);
                panelInput.Controls.Add(btnLangkah);
            }
        }
        else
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

            panelInput.Controls.Add(lblInput);
            panelInput.Controls.Add(_txtJawaban);
        }

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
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
        btnLewati.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        btnLewati.Click += (_, _) => SoalDilewati?.Invoke(this, EventArgs.Empty);

        panelAksi.Controls.Add(btnPeriksa);
        panelAksi.Controls.Add(btnLewati);

        layoutUtama.Controls.Add(lblHeader, 0, 0);
        layoutUtama.Controls.Add(panelProgres, 0, 1);
        layoutUtama.Controls.Add(lblPertanyaan, 0, 2);
        layoutUtama.Controls.Add(panelLangkah, 0, 3);
        layoutUtama.Controls.Add(panelInput, 0, 5);
        layoutUtama.Controls.Add(panelAksi, 0, 6);

        Controls.Add(layoutUtama);
    }

    private void PilihLangkah(int nomorLangkah)
    {
        _langkahDipilih = nomorLangkah;
        foreach (var tombol in _tombolLangkah)
        {
            bool terpilih = tombol.Tag is int n && n == nomorLangkah;
            tombol.BackColor = terpilih ? Color.FromArgb(219, 234, 254) : Color.White;
            tombol.ForeColor = terpilih ? Color.FromArgb(30, 64, 175) : Color.FromArgb(30, 41, 59);
            tombol.FlatAppearance.BorderColor = terpilih ? Color.FromArgb(37, 99, 235) : Color.FromArgb(203, 213, 225);
            tombol.FlatAppearance.BorderSize = terpilih ? 2 : 1;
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
