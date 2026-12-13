using System.Globalization;
using Logika;

namespace Aplikasi.Layar;

public class HasilEvaluasiEventArgs(HasilEvaluasi hasil, Soal soal) : EventArgs
{
    public HasilEvaluasi Hasil { get; } = hasil;
    public Soal Soal { get; } = soal;
}

public class UcLayarBelajar : UserControl
{
    private static readonly Font FontKartu = new("Segoe UI", 16F, FontStyle.Bold);

    private readonly string _mode;
    private readonly TingkatKesulitan _level;
    private readonly List<Soal> _daftarSoal;
    private readonly int _indeksSoal;
    private readonly Soal _soalAktif;
    private readonly Func<string, HasilEvaluasi> _pengirimJawaban;
    private readonly EquationSolver? _equationSolver;
    private readonly TableLayoutPanel _panelLangkah;
    private readonly Panel? _panelRuasKiri;
    private readonly Panel? _panelRuasKanan;
    private readonly Panel? _isiRuasKiri;
    private readonly Panel? _isiRuasKanan;
    private readonly FlowLayoutPanel? _panelPilihanOperasi;
    private readonly Label? _lblJudulPilihan;
    private readonly Button? _btnOpsiTambah;
    private readonly Button? _btnOpsiKurang;
    private readonly Button? _btnOpsiKali;
    private readonly Button? _btnOpsiBagi;
    private readonly Label? _lblPotensiPoin;
    private readonly FlowLayoutPanel? _panelTugasPenyederhanaan;
    private readonly Label? _lblPromptTugas;
    private readonly Label? _lblInputTugas1;
    private readonly TextBox? _txtTugas1;
    private readonly Label? _lblInputTugas2;
    private readonly TextBox? _txtTugas2;
    private readonly Label? _lblStatusLangkah;
    private readonly Button _btnPeriksa;
    private readonly List<Panel> _kartuLangkah = [];

    private int? _langkahDipilih;
    private string _persamaanSaatIni;
    private int _barisLangkahBerikutnya;
    private int _nomorLangkahRuas;
    private bool _ruasKiriTargetAktif;
    private bool _ruasKananTargetAktif;
    private bool _sedangDrag;
    private Point _titikMulaiDrag;
    private PayloadSeret? _pilihanTertunda;
    private TugasPenyederhanaan? _tugasAktif;
    private Control? _kartuBayanganDrag;
    private Panel? _panelBayanganAktif;

    public event EventHandler<HasilEvaluasiEventArgs>? JawabanDiperiksa;
    public event EventHandler? SoalDilewati;
    public event EventHandler? KeluarDiklik;

    public UcLayarBelajar(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int indeksSoal,
        int? totalSoalSesi,
        bool modeEndless,
        Func<string, HasilEvaluasi> pengirimJawaban,
        EquationSolver? equationSolver = null)
    {
        if (string.IsNullOrWhiteSpace(mode))
            throw new ArgumentException("Mode wajib diisi.", nameof(mode));
        ArgumentNullException.ThrowIfNull(daftarSoal);
        if (daftarSoal.Count == 0)
            throw new ArgumentException("Daftar soal tidak boleh kosong.", nameof(daftarSoal));
        if (indeksSoal < 0)
            throw new ArgumentOutOfRangeException(nameof(indeksSoal));
        ArgumentNullException.ThrowIfNull(pengirimJawaban);

        _mode = mode;
        _level = level;
        _daftarSoal = daftarSoal;
        _indeksSoal = indeksSoal;
        _soalAktif = daftarSoal[indeksSoal % daftarSoal.Count];
        _pengirimJawaban = pengirimJawaban;
        _equationSolver = equationSolver;
        _persamaanSaatIni = _soalAktif.Langkah[0].Ekspresi;
        _nomorLangkahRuas = 1;

        TemaAlgequest.TerapkanLatar(this);
        Dock = DockStyle.Fill;
        DoubleBuffered = true;

        bool adalahDetektif = _mode == "Detektif Persamaan";
        bool adalahSolverInteraktif = !adalahDetektif && _equationSolver is not null;

        var layoutUtama = new TableLayoutPanelHalus
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 6,
            Padding = new Padding(48, 18, 48, 18),
            BackColor = Color.Transparent,
        };
        layoutUtama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(adalahSolverInteraktif
            ? new RowStyle(SizeType.Percent, 66F)
            : new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, adalahSolverInteraktif ? 34F : 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var panelHeaderBar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };
        panelHeaderBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        panelHeaderBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

        var panelJudulKiri = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0),
        };

        var lblHeader = new Label
        {
            Text = $"{_mode} | Level: {_level}",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = TemaAlgequest.Tinta,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4),
        };

        var panelProgres = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0),
            BackColor = Color.Transparent,
        };

        int totalTampil = totalSoalSesi ?? _daftarSoal.Count;

        var lblNomorSoal = new Label
        {
            Text = modeEndless
                ? $"Soal {_indeksSoal + 1} (Mode Endless)"
                : $"Soal {_indeksSoal + 1} dari {totalTampil}",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = TemaAlgequest.TeksLembut,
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
                Size = new Size(320, 18),
                Style = ProgressBarStyle.Continuous,
                Margin = new Padding(0, 4, 0, 0),
            };
            panelProgres.Controls.Add(progressBar);
        }

        panelJudulKiri.Controls.Add(lblHeader);
        panelJudulKiri.Controls.Add(panelProgres);
        panelHeaderBar.Controls.Add(panelJudulKiri, 0, 0);

        if (adalahSolverInteraktif)
        {
            _lblPotensiPoin = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
                Margin = new Padding(12, 0, 0, 4),
            };
            PerbaruiPotensiPoin();
            panelHeaderBar.Controls.Add(_lblPotensiPoin, 1, 0);
        }

        Control bagianPanduan = new Panel { Height = 0, Margin = new Padding(0), Visible = false };
        Control bagianAtasWorkspace;
        Control bagianKonteksSolver = new Panel { Height = 0, Margin = new Padding(0), Visible = false };
        if (adalahSolverInteraktif)
        {
            bagianPanduan = new Label
            {
                Text = "Seret suku atau koefisien melewati '=' lalu pilih tanda/operasi barunya (atau tekan Enter pada kartu).",
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8),
            };

            var papanPersamaan = new TableLayoutPanelHalus
            {
                ColumnCount = 3,
                RowCount = 1,
                Dock = DockStyle.Fill,
                MinimumSize = new Size(0, 210),
                BackColor = Color.White,
                Padding = new Padding(18, 16, 18, 16),
                Margin = new Padding(0, 0, 0, 8),
            };
            papanPersamaan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47F));
            papanPersamaan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            papanPersamaan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47F));
            papanPersamaan.Paint += (_, e) =>
            {
                using var pena = new Pen(Color.FromArgb(203, 213, 225), 1);
                e.Graphics.DrawRectangle(pena, 0, 0, papanPersamaan.Width - 1, papanPersamaan.Height - 1);
            };

            (_panelRuasKiri, _isiRuasKiri) = BuatPanelRuas(adalahKiri: true);
            (_panelRuasKanan, _isiRuasKanan) = BuatPanelRuas(adalahKiri: false);

            var lblSamaDengan = new Label
            {
                Text = "=",
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Dock = DockStyle.Fill,
                Padding = new Padding(0),
                Margin = new Padding(0),
                TextAlign = ContentAlignment.MiddleCenter,
            };

            papanPersamaan.Controls.Add(_panelRuasKiri, 0, 0);
            papanPersamaan.Controls.Add(lblSamaDengan, 1, 0);
            papanPersamaan.Controls.Add(_panelRuasKanan, 2, 0);

            _panelPilihanOperasi = new FlowLayoutPanelHalus
            {
                AutoSize = true,
                WrapContents = true,
                MaximumSize = new Size(1230, 0),
                BackColor = Color.FromArgb(239, 246, 255),
                Padding = new Padding(16, 10, 16, 10),
                Margin = new Padding(0, 0, 0, 8),
                Visible = false,
            };
            _panelPilihanOperasi.Paint += (_, e) =>
            {
                using var pena = new Pen(Color.FromArgb(37, 99, 235), 2);
                e.Graphics.DrawRectangle(pena, 0, 0, _panelPilihanOperasi.Width - 1, _panelPilihanOperasi.Height - 1);
            };

            _lblJudulPilihan = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Margin = new Padding(0, 10, 16, 0),
            };

            _btnOpsiTambah = BuatTombolOpsiPilihan();
            _btnOpsiTambah.Click += (_, _) => JalankanPilihanOperasi('+');

            _btnOpsiKurang = BuatTombolOpsiPilihan();
            _btnOpsiKurang.Click += (_, _) => JalankanPilihanOperasi('-');

            _btnOpsiKali = BuatTombolOpsiPilihan();
            _btnOpsiKali.Click += (_, _) => JalankanPilihanOperasi('*');

            _btnOpsiBagi = BuatTombolOpsiPilihan();
            _btnOpsiBagi.Click += (_, _) => JalankanPilihanOperasi('/');

            var btnBatalPilihan = new Button
            {
                Text = "Batal",
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(71, 85, 105),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(100, 44),
                Cursor = Cursors.Hand,
            };
            btnBatalPilihan.FlatAppearance.BorderSize = 1;
            btnBatalPilihan.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            btnBatalPilihan.Click += (_, _) => TutupPilihanOperasi();

            _panelPilihanOperasi.Controls.Add(_lblJudulPilihan);
            _panelPilihanOperasi.Controls.Add(_btnOpsiTambah);
            _panelPilihanOperasi.Controls.Add(_btnOpsiKurang);
            _panelPilihanOperasi.Controls.Add(_btnOpsiKali);
            _panelPilihanOperasi.Controls.Add(_btnOpsiBagi);
            _panelPilihanOperasi.Controls.Add(btnBatalPilihan);

            _panelTugasPenyederhanaan = new FlowLayoutPanelHalus
            {
                AutoSize = true,
                WrapContents = true,
                MaximumSize = new Size(1220, 0),
                BackColor = Color.FromArgb(240, 253, 244),
                Padding = new Padding(16, 10, 16, 10),
                Margin = new Padding(0, 0, 0, 8),
                Visible = false,
            };
            _panelTugasPenyederhanaan.Paint += (_, e) =>
            {
                using var pena = new Pen(Color.FromArgb(15, 118, 110), 2);
                e.Graphics.DrawRectangle(pena, 0, 0, _panelTugasPenyederhanaan.Width - 1, _panelTugasPenyederhanaan.Height - 1);
            };

            _lblPromptTugas = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Margin = new Padding(0, 10, 14, 0),
            };

            _lblInputTugas1 = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 118, 110),
                AutoSize = true,
                Margin = new Padding(0, 10, 8, 0),
            };

            _txtTugas1 = new TextBox
            {
                Font = new Font("Segoe UI", 15F, FontStyle.Regular),
                Size = new Size(120, 40),
                Margin = new Padding(0, 4, 14, 0),
            };
            _txtTugas1.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    if (_txtTugas2 is { Visible: true })
                        _txtTugas2.Focus();
                    else
                        KirimTugasPenyederhanaan();
                }
            };

            _lblInputTugas2 = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 118, 110),
                AutoSize = true,
                Margin = new Padding(0, 10, 8, 0),
                Visible = false,
            };

            _txtTugas2 = new TextBox
            {
                Font = new Font("Segoe UI", 15F, FontStyle.Regular),
                Size = new Size(120, 40),
                Margin = new Padding(0, 4, 14, 0),
                Visible = false,
            };
            _txtTugas2.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    KirimTugasPenyederhanaan();
                }
            };

            var btnTerapkanTugas = new Button
            {
                Text = "Hitung",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.FromArgb(15, 118, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(120, 44),
                Cursor = Cursors.Hand,
            };
            btnTerapkanTugas.Click += (_, _) => KirimTugasPenyederhanaan();

            _panelTugasPenyederhanaan.Controls.Add(_lblPromptTugas);
            _panelTugasPenyederhanaan.Controls.Add(_lblInputTugas1);
            _panelTugasPenyederhanaan.Controls.Add(_txtTugas1);
            _panelTugasPenyederhanaan.Controls.Add(_lblInputTugas2);
            _panelTugasPenyederhanaan.Controls.Add(_txtTugas2);
            _panelTugasPenyederhanaan.Controls.Add(btnTerapkanTugas);

            _lblStatusLangkah = new Label
            {
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                AutoSize = true,
                MaximumSize = new Size(1230, 0),
                Margin = new Padding(0, 0, 0, 4),
                Visible = false,
            };

            var panelKonteksSolver = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = false,
                Margin = new Padding(0),
            };
            panelKonteksSolver.Controls.Add(_panelPilihanOperasi);
            panelKonteksSolver.Controls.Add(_panelTugasPenyederhanaan);
            panelKonteksSolver.Controls.Add(_lblStatusLangkah);

            bagianAtasWorkspace = papanPersamaan;
            bagianKonteksSolver = panelKonteksSolver;
        }
        else
        {
            bagianAtasWorkspace = new PanelEkspresiMatematika(
                _soalAktif.Pertanyaan,
                new Font("Segoe UI", 20F, FontStyle.Bold),
                Color.FromArgb(15, 23, 42),
                1200)
            {
                Margin = new Padding(0, 0, 0, 20),
                Visible = !adalahDetektif,
            };
        }

        var panelWadahLangkah = new TableLayoutPanelHalus
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(16, 12, 16, 12),
            Margin = new Padding(0, 4, 0, 10),
        };
        panelWadahLangkah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelWadahLangkah.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelWadahLangkah.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelWadahLangkah.Paint += (_, e) =>
        {
            using var pena = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawRectangle(pena, 0, 0, panelWadahLangkah.Width - 1, panelWadahLangkah.Height - 1);
        };

        var lblJudulLangkah = new Label
        {
            Text = adalahDetektif
                ? "Langkah Penyelesaian (klik langkah yang salah):"
                : "Riwayat Langkah Pindah Ruas:",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TemaAlgequest.Tinta,
            AutoSize = true,
            Anchor = adalahDetektif ? AnchorStyles.None : AnchorStyles.Left,
            Margin = new Padding(0, 0, 0, 8),
        };
        panelWadahLangkah.Controls.Add(lblJudulLangkah, 0, 0);

        _panelLangkah = new TableLayoutPanelHalus
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(0, 0, 4, 0),
            Margin = new Padding(0),
        };
        _panelLangkah.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelWadahLangkah.Controls.Add(_panelLangkah, 0, 1);

        _barisLangkahBerikutnya = 0;
        if (adalahDetektif)
        {
            BangunKartuDetektif();
        }
        else
        {
            TambahBarisLangkahSolver(1, _persamaanSaatIni, tebal: true, "Persamaan awal");
            if (adalahSolverInteraktif)
                SegarkanPapanPersamaan();
        }

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
        };

        _btnPeriksa = new Button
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
        _btnPeriksa.Click += (_, _) => PeriksaJawaban();
        panelAksi.Controls.Add(_btnPeriksa);

        if (adalahSolverInteraktif)
        {
            var btnReset = new Button
            {
                Text = "Ulangi Langkah",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(185, 54),
                Margin = new Padding(0, 0, 16, 0),
                Cursor = Cursors.Hand,
            };
            btnReset.FlatAppearance.BorderSize = 1;
            btnReset.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
            btnReset.Click += (_, _) => ResetLangkahSolver();
            panelAksi.Controls.Add(btnReset);
        }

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

        layoutUtama.Controls.Add(panelHeaderBar, 0, 0);
        layoutUtama.Controls.Add(bagianPanduan, 0, 1);
        layoutUtama.Controls.Add(bagianAtasWorkspace, 0, 2);
        layoutUtama.Controls.Add(bagianKonteksSolver, 0, 3);
        layoutUtama.Controls.Add(panelWadahLangkah, 0, 4);
        layoutUtama.Controls.Add(panelAksi, 0, 5);

        Controls.Add(layoutUtama);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape && _panelPilihanOperasi is { Visible: true })
        {
            TutupPilihanOperasi();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private (Panel panelLuar, Panel isi) BuatPanelRuas(bool adalahKiri)
    {
        var panel = new PanelHalus
        {
            Dock = DockStyle.Fill,
            AllowDrop = true,
            AutoScroll = false,
            BackColor = Color.FromArgb(248, 250, 252),
            Padding = new Padding(0),
            Margin = new Padding(0),
        };

        var isi = new PanelHalus
        {
            Dock = DockStyle.Fill,
            AllowDrop = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0),
        };

        bool sedangTata = false;
        void TataKartuRuas()
        {
            if (sedangTata || isi.Controls.Count == 0 || isi.ClientSize.Width <= 0 || isi.ClientSize.Height <= 0)
                return;

            sedangTata = true;
            try
            {
                const int marginSamping = 14;
                const int gapX = 12;
                const int gapY = 10;
                int lebarMaks = Math.Max(140, isi.ClientSize.Width - marginSamping * 2);

                var barisList = new List<(List<Control> Kontrol, int Lebar, int Tinggi)>();
                var barisSaatIni = new List<Control>();
                int lebarBaris = 0;
                int tinggiBaris = 0;

                foreach (Control kartu in isi.Controls)
                {
                    if (kartu.AutoSize)
                    {
                        var ukuranIdeal = kartu.GetPreferredSize(Size.Empty);
                        if (ukuranIdeal.Width > 0 && ukuranIdeal.Height > 0 && kartu.Size != ukuranIdeal)
                            kartu.Size = ukuranIdeal;
                    }

                    int lebarTambah = barisSaatIni.Count == 0 ? kartu.Width : gapX + kartu.Width;
                    if (barisSaatIni.Count > 0 && lebarBaris + lebarTambah > lebarMaks)
                    {
                        barisList.Add((barisSaatIni, lebarBaris, tinggiBaris));
                        barisSaatIni = [];
                        lebarBaris = 0;
                        tinggiBaris = 0;
                        lebarTambah = kartu.Width;
                    }

                    barisSaatIni.Add(kartu);
                    lebarBaris += lebarTambah;
                    tinggiBaris = Math.Max(tinggiBaris, kartu.Height);
                }

                if (barisSaatIni.Count > 0)
                    barisList.Add((barisSaatIni, lebarBaris, tinggiBaris));

                int totalTinggi = 0;
                for (int i = 0; i < barisList.Count; i++)
                {
                    totalTinggi += barisList[i].Tinggi;
                    if (i > 0)
                        totalTinggi += gapY;
                }

                int ySaatIni = Math.Max(10, (isi.ClientSize.Height - totalTinggi) / 2);

                foreach (var (kontrolBaris, lebarTotalBaris, tinggiMaksBaris) in barisList)
                {
                    int xSaatIni = Math.Max(marginSamping, (isi.ClientSize.Width - lebarTotalBaris) / 2);
                    foreach (var kartu in kontrolBaris)
                    {
                        int yKartu = ySaatIni + (tinggiMaksBaris - kartu.Height) / 2;
                        kartu.Location = new Point(xSaatIni, yKartu);
                        xSaatIni += kartu.Width + gapX;
                    }

                    ySaatIni += tinggiMaksBaris + gapY;
                }
            }
            finally
            {
                sedangTata = false;
            }
        }

        panel.Controls.Add(isi);
        isi.Layout += (_, _) => TataKartuRuas();
        isi.SizeChanged += (_, _) => TataKartuRuas();

        isi.Paint += (_, e) =>
        {
            bool aktif = adalahKiri ? _ruasKiriTargetAktif : _ruasKananTargetAktif;
            var warna = aktif ? Color.FromArgb(37, 99, 235) : Color.FromArgb(226, 232, 240);
            using var pena = new Pen(warna, aktif ? 2 : 1);
            e.Graphics.DrawRectangle(pena, 0, 0, isi.Width - 1, isi.Height - 1);
        };

        KaitkanTargetDrop(panel, adalahKiri);
        KaitkanTargetDrop(isi, adalahKiri);
        return (panel, isi);
    }

    private void KaitkanTargetDrop(Control kontrol, bool targetAdalahKiri)
    {
        kontrol.AllowDrop = true;
        kontrol.DragEnter += (_, e) =>
        {
            if (e.Data?.GetData(typeof(PayloadSeret)) is PayloadSeret payload && payload.DariRuasKiri != targetAdalahKiri)
            {
                e.Effect = DragDropEffects.Move;
                AturSorotanTarget(targetAdalahKiri, true);
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        };
        kontrol.DragDrop += (_, e) =>
        {
            AturSorotanTarget(targetAdalahKiri, false);
            if (e.Data?.GetData(typeof(PayloadSeret)) is PayloadSeret payload && payload.DariRuasKiri != targetAdalahKiri)
                BukaPilihanOperasi(payload);
        };
    }

    private void AturSorotanTarget(bool adalahKiri, bool aktif)
    {
        if ((adalahKiri ? _ruasKiriTargetAktif : _ruasKananTargetAktif) == aktif)
            return;

        if (adalahKiri)
        {
            _ruasKiriTargetAktif = aktif;
            _isiRuasKiri?.Invalidate();
        }
        else
        {
            _ruasKananTargetAktif = aktif;
            _isiRuasKanan?.Invalidate();
        }
    }

    private void TampilkanBayanganTarget(PayloadSeret payload)
    {
        HapusBayanganTarget();

        bool targetKiri = !payload.DariRuasKiri;
        var panelTujuan = targetKiri ? _isiRuasKiri : _isiRuasKanan;
        if (panelTujuan is null)
            return;

        string teksBayangan;
        if (payload.AdalahFaktor)
        {
            int faktor = payload.Blok.NilaiFaktorDiseret;
            string teksFaktor = faktor < 0 ? $"({faktor})" : faktor.ToString(CultureInfo.InvariantCulture);
            teksBayangan = $"? {teksFaktor}";
        }
        else
        {
            string ringkas = payload.Blok.TeksTampil.TrimStart('+', '-', ' ');
            teksBayangan = $"? {ringkas}";
        }

        var kartuBayangan = new TableLayoutPanelHalus
        {
            ColumnCount = 1,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(52, 46),
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(10, 5, 10, 5),
            Margin = new Padding(0),
        };
        kartuBayangan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kartuBayangan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblBayangan = new Label
        {
            Text = teksBayangan,
            Font = FontKartu,
            ForeColor = Color.FromArgb(100, 116, 139),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0),
        };
        kartuBayangan.Controls.Add(lblBayangan, 0, 0);
        kartuBayangan.Paint += (_, e) =>
        {
            using var pena = new Pen(Color.FromArgb(100, 116, 139), 1.5F)
            {
                DashStyle = System.Drawing.Drawing2D.DashStyle.Dash,
            };
            e.Graphics.DrawRectangle(pena, 1, 1, Math.Max(0, kartuBayangan.Width - 3), Math.Max(0, kartuBayangan.Height - 3));
        };

        KaitkanTargetDrop(kartuBayangan, targetKiri);
        KaitkanTargetDrop(lblBayangan, targetKiri);

        _kartuBayanganDrag = kartuBayangan;
        _panelBayanganAktif = panelTujuan;
        panelTujuan.SuspendLayout();
        panelTujuan.Controls.Add(kartuBayangan);
        panelTujuan.ResumeLayout(performLayout: true);
    }

    private void HapusBayanganTarget()
    {
        if (_kartuBayanganDrag is null)
            return;

        var bayangan = _kartuBayanganDrag;
        var panel = _panelBayanganAktif;
        _kartuBayanganDrag = null;
        _panelBayanganAktif = null;

        if (panel is not null && !panel.IsDisposed && panel.Controls.Contains(bayangan))
        {
            panel.SuspendLayout();
            panel.Controls.Remove(bayangan);
            panel.ResumeLayout(performLayout: true);
        }

        if (!bayangan.IsDisposed)
            bayangan.Dispose();
    }

    private KeadaanPersamaan? SegarkanPapanPersamaan()
    {
        if (_equationSolver is null || _isiRuasKiri is null || _isiRuasKanan is null)
            return null;

        var keadaan = _equationSolver.UraiKeadaanPersamaan(_persamaanSaatIni);
        IsiPanelRuas(_isiRuasKiri, keadaan.RuasKiri, adalahKiri: true);
        IsiPanelRuas(_isiRuasKanan, keadaan.RuasKanan, adalahKiri: false);
        return keadaan;
    }

    private void IsiPanelRuas(Panel panelRuas, IReadOnlyList<BlokPersamaan> daftarBlok, bool adalahKiri)
    {
        if (ReferenceEquals(_panelBayanganAktif, panelRuas))
        {
            _kartuBayanganDrag = null;
            _panelBayanganAktif = null;
        }

        panelRuas.SuspendLayout();
        for (int i = panelRuas.Controls.Count - 1; i >= 0; i--)
            panelRuas.Controls[i].Dispose();

        if (daftarBlok.Count == 0)
        {
            var lblNol = new Label
            {
                Text = "0",
                Font = FontKartu,
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Margin = new Padding(0),
            };
            KaitkanTargetDrop(lblNol, adalahKiri);
            panelRuas.Controls.Add(lblNol);
            panelRuas.ResumeLayout(performLayout: true);
            return;
        }

        foreach (var blok in daftarBlok)
        {
            var kartu = BuatKartuBlok(blok, adalahKiri);
            panelRuas.Controls.Add(kartu);
        }

        panelRuas.ResumeLayout(performLayout: true);
    }

    private Control BuatKartuBlok(BlokPersamaan blok, bool adalahKiri)
    {
        if (blok.BisaBukaKurung)
        {
            return BuatKartuKurungDistributif(blok, adalahKiri);
        }

        if (blok.SukuPembilang.Count > 0)
        {
            return BuatKartuPecahanTerpisah(blok, adalahKiri);
        }

        if (blok.PunyaFaktorDiseret)
        {
            var kartuFaktor = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 46),
                BackColor = Color.White,
                Padding = new Padding(8, 4, 10, 4),
                Margin = new Padding(0),
            };
            kartuFaktor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            kartuFaktor.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            kartuFaktor.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            kartuFaktor.Paint += (_, e) =>
            {
                using var pena = new Pen(Color.FromArgb(100, 116, 139), 1);
                e.Graphics.DrawRectangle(pena, 0, 0, kartuFaktor.Width - 1, kartuFaktor.Height - 1);
            };

            var chipFaktor = BuatKartuSeret(
                blok.NilaiFaktorDiseret.ToString(CultureInfo.InvariantCulture),
                new PayloadSeret(blok, adalahKiri, AdalahFaktor: true),
                adalahKiri,
                warnaLatar: Color.White,
                warnaTeks: Color.FromArgb(30, 41, 59),
                warnaBorder: Color.FromArgb(100, 116, 139),
                fontUkuran: 16F,
                ukuranMinimal: new Size(44, 38),
                paddingKartu: new Padding(8, 3, 8, 3));
            chipFaktor.Anchor = AnchorStyles.None;
            chipFaktor.Margin = new Padding(0, 0, 6, 0);

            var lblX = new Label
            {
                Text = "x",
                Font = FontKartu,
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = true,
                Anchor = AnchorStyles.None,
                Margin = new Padding(0),
            };

            KaitkanTargetDrop(kartuFaktor, adalahKiri);
            KaitkanTargetDrop(lblX, adalahKiri);
            kartuFaktor.Controls.Add(chipFaktor, 0, 0);
            kartuFaktor.Controls.Add(lblX, 1, 0);
            return kartuFaktor;
        }

        return BuatKartuSeret(
            blok.TeksTampil,
            new PayloadSeret(blok, adalahKiri, AdalahFaktor: false),
            adalahKiri,
            warnaLatar: Color.White,
            warnaTeks: Color.FromArgb(30, 41, 59),
            warnaBorder: Color.FromArgb(100, 116, 139),
            fontUkuran: 16F);
    }

    private Control BuatKartuKurungDistributif(BlokPersamaan blok, bool adalahKiri)
    {
        var wadah = new TableLayoutPanel
        {
            ColumnCount = 2,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0),
        };
        wadah.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        wadah.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        wadah.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var payloadDistribusi = new PayloadDistribusi(blok, adalahKiri);
        var chipPengali = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(52, 46),
            BackColor = Color.White,
            Padding = new Padding(10, 5, 10, 5),
            Margin = new Padding(0, 0, 6, 0),
            Anchor = AnchorStyles.None,
            Cursor = Cursors.Hand,
            TabStop = true,
        };
        chipPengali.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chipPengali.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var lblPengali = new Label
        {
            Text = blok.NilaiFaktorDiseret.ToString(CultureInfo.InvariantCulture),
            Font = FontKartu,
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Cursor = Cursors.Hand,
        };
        chipPengali.Controls.Add(lblPengali, 0, 0);
        chipPengali.Paint += (_, e) =>
        {
            var warna = chipPengali.Focused ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
            using var pena = new Pen(warna, chipPengali.Focused ? 2 : 1);
            e.Graphics.DrawRectangle(pena, 0, 0, chipPengali.Width - 1, chipPengali.Height - 1);
        };
        chipPengali.GotFocus += (_, _) => chipPengali.Invalidate();
        chipPengali.LostFocus += (_, _) => chipPengali.Invalidate();
        chipPengali.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
            {
                e.SuppressKeyPress = true;
                JalankanMulaiDistribusi(payloadDistribusi);
            }
        };

        bool sorotKurung = false;
        var grupKurung = new TableLayoutPanelHalus
        {
            ColumnCount = blok.SukuDalamKurung.Count + 2,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            AllowDrop = true,
            BackColor = Color.White,
            Padding = new Padding(8, 4, 8, 4),
            Margin = new Padding(2),
            Anchor = AnchorStyles.None,
        };
        for (int i = 0; i < grupKurung.ColumnCount; i++)
            grupKurung.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grupKurung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        grupKurung.Paint += (_, e) =>
        {
            if (sorotKurung)
            {
                using var kuasBayangan = new SolidBrush(Color.FromArgb(44, 30, 41, 59));
                e.Graphics.FillRectangle(kuasBayangan, 0, 0, grupKurung.Width, grupKurung.Height);
            }
            var warna = sorotKurung ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
            using var pena = new Pen(warna, sorotKurung ? 2 : 1);
            e.Graphics.DrawRectangle(pena, 0, 0, grupKurung.Width - 1, grupKurung.Height - 1);
        };

        void KaitkanSeretPengali(Control c)
        {
            c.MouseDown += (_, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                _titikMulaiDrag = e.Location;
                _sedangDrag = false;
            };
            c.MouseMove += (_, e) =>
            {
                if (e.Button != MouseButtons.Left || _sedangDrag) return;
                if (Math.Abs(e.X - _titikMulaiDrag.X) >= SystemInformation.DragSize.Width
                    || Math.Abs(e.Y - _titikMulaiDrag.Y) >= SystemInformation.DragSize.Height)
                {
                    _sedangDrag = true;
                    sorotKurung = true;
                    grupKurung.Invalidate();
                    try
                    {
                        c.DoDragDrop(payloadDistribusi, DragDropEffects.Move);
                    }
                    finally
                    {
                        sorotKurung = false;
                        grupKurung.Invalidate();
                        _sedangDrag = false;
                    }
                }
            };
            c.Click += (_, _) =>
            {
                if (!_sedangDrag)
                    JalankanMulaiDistribusi(payloadDistribusi);
            };
        }

        KaitkanSeretPengali(chipPengali);
        KaitkanSeretPengali(lblPengali);

        void KaitkanTargetKurung(Control c)
        {
            c.AllowDrop = true;
            c.DragEnter += (_, e) =>
            {
                if (e.Data?.GetData(typeof(PayloadDistribusi)) is PayloadDistribusi pd
                    && (ReferenceEquals(pd.Blok, blok) || pd.Blok.EkspresiSuku == blok.EkspresiSuku))
                {
                    e.Effect = DragDropEffects.Move;
                    sorotKurung = true;
                    grupKurung.Invalidate();
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            };
            c.DragLeave += (_, _) =>
            {
                sorotKurung = false;
                grupKurung.Invalidate();
            };
            c.DragDrop += (_, e) =>
            {
                sorotKurung = false;
                grupKurung.Invalidate();
                if (e.Data?.GetData(typeof(PayloadDistribusi)) is PayloadDistribusi pd
                    && (ReferenceEquals(pd.Blok, blok) || pd.Blok.EkspresiSuku == blok.EkspresiSuku))
                {
                    JalankanMulaiDistribusi(pd);
                }
            };
        }

        var lblBuka = BuatLabelKurung("(");
        var lblTutup = BuatLabelKurung(")");
        KaitkanTargetKurung(grupKurung);
        KaitkanTargetKurung(lblBuka);
        KaitkanTargetKurung(lblTutup);

        grupKurung.Controls.Add(lblBuka, 0, 0);
        int kolomKurung = 1;
        foreach (var suku in blok.SukuDalamKurung)
        {
            var kartuDalam = BuatKartuDalamKurung(suku, blok.NilaiFaktorDiseret);
            kartuDalam.Anchor = AnchorStyles.None;
            KaitkanTargetKurung(kartuDalam);
            foreach (Control anak in kartuDalam.Controls)
                KaitkanTargetKurung(anak);
            grupKurung.Controls.Add(kartuDalam, kolomKurung++, 0);
        }
        grupKurung.Controls.Add(lblTutup, kolomKurung, 0);

        KaitkanTargetDrop(wadah, adalahKiri);

        wadah.Controls.Add(chipPengali, 0, 0);
        wadah.Controls.Add(grupKurung, 1, 0);
        return wadah;
    }

    private static Label BuatLabelKurung(string teks) => new()
    {
        Text = teks,
        Font = FontKartu,
        ForeColor = Color.FromArgb(30, 41, 59),
        AutoSize = true,
        Anchor = AnchorStyles.None,
        Margin = new Padding(2, 0, 2, 2),
    };

    private Panel BuatKartuDalamKurung(BlokPersamaan suku, int pengali)
    {
        var kartu = new Panel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(52, 46),
            BackColor = Color.White,
            Padding = new Padding(10, 5, 10, 5),
            Margin = new Padding(3),
            Cursor = Cursors.Hand,
        };
        var lblSuku = new Label
        {
            Text = suku.TeksTampil,
            Font = FontKartu,
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Cursor = Cursors.Hand,
        };
        kartu.Controls.Add(lblSuku);
        kartu.Layout += (_, _) =>
        {
            lblSuku.Location = new Point(
                Math.Max(8, (kartu.ClientSize.Width - lblSuku.Width) / 2),
                Math.Max(4, (kartu.ClientSize.Height - lblSuku.Height) / 2));
        };
        kartu.Paint += (_, e) =>
        {
            using var pena = new Pen(Color.FromArgb(100, 116, 139), 1);
            e.Graphics.DrawRectangle(pena, 0, 0, kartu.Width - 1, kartu.Height - 1);
        };

        void BeriPetunjukKurung()
        {
            TutupPilihanOperasi();
            TampilkanStatusLangkah(
                $"Suku '{suku.TeksTampil.Trim()}' masih berada di dalam kurung. Seret angka pengali {pengali} masuk ke dalam '( ... )' terlebih dahulu.",
                sukses: false);
        }

        kartu.Click += (_, _) => BeriPetunjukKurung();
        lblSuku.Click += (_, _) => BeriPetunjukKurung();
        return kartu;
    }

    private Control BuatKartuPecahanTerpisah(BlokPersamaan blok, bool adalahKiri)
    {
        var kartuPecahan = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 3,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.White,
            Padding = new Padding(10, 4, 10, 4),
            Margin = new Padding(0),
        };
        kartuPecahan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        kartuPecahan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kartuPecahan.RowStyles.Add(new RowStyle(SizeType.Absolute, 6));
        kartuPecahan.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        kartuPecahan.Paint += (_, e) =>
        {
            using var pena = new Pen(Color.FromArgb(100, 116, 139), 1);
            e.Graphics.DrawRectangle(pena, 0, 0, kartuPecahan.Width - 1, kartuPecahan.Height - 1);
        };

        var panelPembilang = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0),
        };
        foreach (var suku in blok.SukuPembilang)
            panelPembilang.Controls.Add(BuatKartuPembilang(suku, blok.Penyebut, adalahKiri));

        var garisPecahan = new Panel
        {
            Height = 2,
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(30, 41, 59),
            Margin = new Padding(4, 2, 4, 2),
        };

        var kartuPenyebut = BuatKartuSeret(
            blok.Penyebut.ToString(CultureInfo.InvariantCulture),
            new PayloadSeret(blok, adalahKiri, AdalahFaktor: true),
            adalahKiri,
            warnaLatar: Color.White,
            warnaTeks: Color.FromArgb(30, 41, 59),
            warnaBorder: Color.FromArgb(100, 116, 139),
            fontUkuran: 16F,
            ukuranMinimal: new Size(52, 46));
        kartuPenyebut.Anchor = AnchorStyles.None;

        KaitkanTargetDrop(kartuPecahan, adalahKiri);
        KaitkanTargetDrop(panelPembilang, adalahKiri);
        KaitkanTargetDrop(garisPecahan, adalahKiri);

        kartuPecahan.Controls.Add(panelPembilang, 0, 0);
        kartuPecahan.Controls.Add(garisPecahan, 0, 1);
        kartuPecahan.Controls.Add(kartuPenyebut, 0, 2);
        return kartuPecahan;
    }

    private Panel BuatKartuPembilang(BlokPersamaan suku, int penyebut, bool adalahKiri)
    {
        var kartu = new Panel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(52, 46),
            BackColor = Color.White,
            Padding = new Padding(10, 5, 10, 5),
            Margin = new Padding(3),
            Cursor = Cursors.Hand,
            TabStop = true,
        };

        var lblSuku = new Label
        {
            Text = suku.TeksTampil,
            Font = FontKartu,
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Cursor = Cursors.Hand,
        };

        kartu.Controls.Add(lblSuku);
        kartu.Layout += (_, _) =>
        {
            lblSuku.Location = new Point(
                Math.Max(8, (kartu.ClientSize.Width - lblSuku.Width) / 2),
                Math.Max(4, (kartu.ClientSize.Height - lblSuku.Height) / 2));
        };

        kartu.Paint += (_, e) =>
        {
            var warna = kartu.Focused ? Color.FromArgb(37, 99, 235) : Color.FromArgb(100, 116, 139);
            using var pena = new Pen(warna, kartu.Focused ? 2 : 1);
            e.Graphics.DrawRectangle(pena, 0, 0, kartu.Width - 1, kartu.Height - 1);
        };
        kartu.GotFocus += (_, _) => kartu.Invalidate();
        kartu.LostFocus += (_, _) => kartu.Invalidate();

        void BeriPetunjukPembilang()
        {
            TutupPilihanOperasi();
            TampilkanStatusLangkah(
                $"Suku '{suku.TeksTampil.Trim()}' masih berada di pembilang (di atas garis '/ {penyebut}'). Seret penyebut {penyebut} melewati '=' terlebih dahulu.",
                sukses: false);
        }

        kartu.Click += (_, _) => BeriPetunjukPembilang();
        lblSuku.Click += (_, _) => BeriPetunjukPembilang();
        kartu.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
            {
                e.SuppressKeyPress = true;
                BeriPetunjukPembilang();
            }
        };

        KaitkanTargetDrop(kartu, adalahKiri);
        KaitkanTargetDrop(lblSuku, adalahKiri);
        return kartu;
    }

    private Control BuatKartuSeret(
        string teks,
        PayloadSeret payload,
        bool adalahKiri,
        Color warnaLatar,
        Color warnaTeks,
        Color warnaBorder,
        float fontUkuran,
        Size? ukuranMinimal = null,
        Padding? paddingKartu = null)
    {
        var kartu = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = ukuranMinimal ?? new Size(52, 46),
            BackColor = warnaLatar,
            Padding = paddingKartu ?? new Padding(10, 5, 10, 5),
            Margin = new Padding(0),
            Cursor = Cursors.Hand,
            TabStop = true,
        };
        kartu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        kartu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var font = Math.Abs(fontUkuran - 16F) < 0.01F
            ? FontKartu
            : new Font("Segoe UI", fontUkuran, FontStyle.Bold);

        Control ekspresi = teks.Contains('/')
            ? new PanelEkspresiMatematika(teks, font, warnaTeks, 480)
            {
                Anchor = AnchorStyles.None,
                Margin = new Padding(0),
                Cursor = Cursors.Hand,
            }
            : new Label
            {
                Text = teks,
                Font = font,
                ForeColor = warnaTeks,
                AutoSize = true,
                Anchor = AnchorStyles.None,
                Margin = new Padding(0),
                Cursor = Cursors.Hand,
            };

        kartu.Controls.Add(ekspresi, 0, 0);

        kartu.Paint += (_, e) =>
        {
            var warna = kartu.Focused ? Color.FromArgb(37, 99, 235) : warnaBorder;
            using var pena = new Pen(warna, kartu.Focused ? 2 : 1);
            e.Graphics.DrawRectangle(pena, 0, 0, kartu.Width - 1, kartu.Height - 1);
        };
        kartu.GotFocus += (_, _) => kartu.Invalidate();
        kartu.LostFocus += (_, _) => kartu.Invalidate();
        kartu.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Space)
            {
                e.SuppressKeyPress = true;
                BukaPilihanOperasi(payload);
            }
        };

        KaitkanSumberSeret(kartu, payload);
        KaitkanSumberSeret(ekspresi, payload);
        KaitkanTargetDrop(kartu, adalahKiri);
        KaitkanTargetDrop(ekspresi, adalahKiri);
        return kartu;
    }

    private void KaitkanSumberSeret(Control kontrol, PayloadSeret payload)
    {
        kontrol.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left)
                return;

            _titikMulaiDrag = e.Location;
            _sedangDrag = false;
        };

        kontrol.MouseMove += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || _sedangDrag)
                return;

            var deltaX = Math.Abs(e.X - _titikMulaiDrag.X);
            var deltaY = Math.Abs(e.Y - _titikMulaiDrag.Y);
            if (deltaX >= SystemInformation.DragSize.Width || deltaY >= SystemInformation.DragSize.Height)
            {
                _sedangDrag = true;
                bool targetKiri = !payload.DariRuasKiri;
                AturSorotanTarget(targetKiri, true);
                TampilkanBayanganTarget(payload);
                try
                {
                    kontrol.DoDragDrop(payload, DragDropEffects.Move);
                }
                finally
                {
                    HapusBayanganTarget();
                    AturSorotanTarget(targetKiri, false);
                    _sedangDrag = false;
                }
            }
        };

        kontrol.Click += (_, _) =>
        {
            if (!_sedangDrag)
                BukaPilihanOperasi(payload);
        };
    }

    private static Button BuatTombolOpsiPilihan()
    {
        var btn = new Button
        {
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(116, 44),
            Margin = new Padding(0, 0, 10, 0),
            Cursor = Cursors.Hand,
        };
        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
        return btn;
    }

    private void BukaPilihanOperasi(PayloadSeret payload)
    {
        if (_panelPilihanOperasi is null
            || _lblJudulPilihan is null
            || _btnOpsiTambah is null
            || _btnOpsiKurang is null
            || _btnOpsiKali is null
            || _btnOpsiBagi is null)
            return;

        if (_tugasAktif is not null)
        {
            TampilkanStatusLangkah("Selesaikan hitungan langkah saat ini terlebih dahulu.", sukses: false);
            _txtTugas1?.Focus();
            return;
        }

        _pilihanTertunda = payload;
        string tujuan = payload.DariRuasKiri ? "ruas kanan" : "ruas kiri";

        string teksKomponen;
        if (payload.AdalahFaktor)
        {
            int faktor = payload.Blok.NilaiFaktorDiseret;
            teksKomponen = faktor < 0 ? $"({faktor})" : faktor.ToString(CultureInfo.InvariantCulture);
            _lblJudulPilihan.Text = $"Pindahkan faktor {faktor} ke {tujuan}. Pilih operasi barunya:";
        }
        else
        {
            teksKomponen = payload.Blok.TeksTampil.TrimStart('+', '-', ' ');
            _lblJudulPilihan.Text = $"Pindahkan '{payload.Blok.TeksTampil.Trim()}' ke {tujuan}. Pilih operasi barunya:";
        }

        _btnOpsiTambah.Text = $"+ {teksKomponen}";
        _btnOpsiKurang.Text = $"- {teksKomponen}";
        _btnOpsiKali.Text = $"× {teksKomponen}";
        _btnOpsiBagi.Text = $"÷ {teksKomponen}";

        _panelPilihanOperasi.Visible = true;
        _btnOpsiTambah.Focus();
    }

    private void TutupPilihanOperasi()
    {
        _pilihanTertunda = null;
        if (_panelPilihanOperasi is not null)
            _panelPilihanOperasi.Visible = false;
    }

    private void JalankanPilihanOperasi(char operasi)
    {
        if (_equationSolver is null || _pilihanTertunda is null)
            return;

        var payload = _pilihanTertunda;
        SuspendLayout();
        try
        {
            TutupPilihanOperasi();

            try
            {
                var hasil = _equationSolver.ProsesPindahKomponen(
                    _persamaanSaatIni,
                    payload.Blok,
                    payload.DariRuasKiri,
                    payload.AdalahFaktor,
                    operasi);

                TerapkanHasilAksi(hasil);
            }
            catch (JawabanEquationSolverTidakValidException ex)
            {
                TampilkanStatusLangkah(ex.Message, sukses: false);
            }
        }
        finally
        {
            ResumeLayout(performLayout: true);
        }
    }

    private void JalankanMulaiDistribusi(PayloadDistribusi payload)
    {
        if (_equationSolver is null)
            return;

        if (_tugasAktif is not null)
        {
            TampilkanStatusLangkah("Selesaikan hitungan langkah saat ini terlebih dahulu.", sukses: false);
            _txtTugas1?.Focus();
            return;
        }

        SuspendLayout();
        try
        {
            TutupPilihanOperasi();
            try
            {
                var hasil = _equationSolver.MulaiDistribusiKurung(_persamaanSaatIni, payload.Blok, payload.DariRuasKiri);
                TerapkanHasilAksi(hasil);
            }
            catch (JawabanEquationSolverTidakValidException ex)
            {
                TampilkanStatusLangkah(ex.Message, sukses: false);
            }
        }
        finally
        {
            ResumeLayout(performLayout: true);
        }
    }

    private void TampilkanTugasPenyederhanaan(TugasPenyederhanaan? tugas)
    {
        _tugasAktif = tugas;
        if (_panelTugasPenyederhanaan is null || _lblPromptTugas is null || _lblInputTugas1 is null || _txtTugas1 is null || _lblInputTugas2 is null || _txtTugas2 is null)
            return;

        if (tugas is null)
        {
            _panelTugasPenyederhanaan.Visible = false;
            return;
        }

        _lblPromptTugas.Text = tugas.PromptUtama;
        _lblInputTugas1.Text = tugas.LabelInputPertama;
        _txtTugas1.Clear();

        bool duaInput = !string.IsNullOrWhiteSpace(tugas.LabelInputKedua);
        _lblInputTugas2.Text = tugas.LabelInputKedua ?? string.Empty;
        _lblInputTugas2.Visible = duaInput;
        _txtTugas2.Clear();
        _txtTugas2.Visible = duaInput;

        _panelTugasPenyederhanaan.Visible = true;
        _txtTugas1.Focus();
    }

    private void KirimTugasPenyederhanaan()
    {
        if (_equationSolver is null || _tugasAktif is null || _txtTugas1 is null)
            return;

        SuspendLayout();
        try
        {
            var hasil = _equationSolver.SelesaikanTugasPenyederhanaan(_tugasAktif, _txtTugas1.Text, _txtTugas2?.Text);
            TerapkanHasilAksi(hasil);
        }
        catch (JawabanEquationSolverTidakValidException ex)
        {
            TampilkanStatusLangkah(ex.Message, sukses: false);
            _txtTugas1.Focus();
        }
        finally
        {
            ResumeLayout(performLayout: true);
        }
    }

    private void TerapkanHasilAksi(HasilAksiPindahRuas hasil)
    {
        SuspendLayout();
        try
        {
            PerbaruiPotensiPoin();

            if (!hasil.Berhasil)
            {
                TampilkanStatusLangkah(hasil.UmpanBalik, sukses: false);
                return;
            }

            bool persamaanBerubah = !string.Equals(_persamaanSaatIni, hasil.PersamaanBaru, StringComparison.Ordinal);
            _persamaanSaatIni = hasil.PersamaanBaru;
            KeadaanPersamaan? keadaan = null;
            if (persamaanBerubah)
            {
                _nomorLangkahRuas++;
                TambahBarisLangkahSolver(_nomorLangkahRuas, hasil.LangkahTercatat, tebal: false);
                keadaan = SegarkanPapanPersamaan();
            }

            TampilkanTugasPenyederhanaan(hasil.TugasBerikutnya);
            if (hasil.TugasBerikutnya is not null)
            {
                TampilkanStatusLangkah(hasil.UmpanBalik, sukses: true);
                return;
            }

            keadaan ??= _equationSolver!.UraiKeadaanPersamaan(_persamaanSaatIni);
            if (keadaan.SudahSelesai)
            {
                TampilkanStatusLangkah($"Berhasil! x sudah terisolasi ({_persamaanSaatIni}). Tekan 'Periksa Jawaban' untuk lanjut.", sukses: true);
                _btnPeriksa.Focus();
            }
            else
            {
                TampilkanStatusLangkah(hasil.UmpanBalik, sukses: true);
            }
        }
        finally
        {
            ResumeLayout(performLayout: true);
        }
    }

    private void ResetLangkahSolver()
    {
        TutupPilihanOperasi();
        TampilkanTugasPenyederhanaan(null);
        _persamaanSaatIni = _soalAktif.Langkah[0].Ekspresi;
        _nomorLangkahRuas = 1;

        while (_panelLangkah.Controls.Count > 0)
            _panelLangkah.Controls[^1].Dispose();
        _panelLangkah.RowStyles.Clear();

        _barisLangkahBerikutnya = 0;
        TambahBarisLangkahSolver(1, _persamaanSaatIni, tebal: true, "Persamaan awal");
        SegarkanPapanPersamaan();

        if (_lblStatusLangkah is not null)
            _lblStatusLangkah.Visible = false;
    }

    private void BangunKartuDetektif()
    {
        foreach (var langkah in _soalAktif.Langkah)
        {
            bool bisaDipilih = langkah.NomorLangkah > 1;
            bool adalahSoalAwalDetektif = langkah.NomorLangkah == 1;
            string teksLangkah = adalahSoalAwalDetektif
                ? langkah.Ekspresi
                : $"{langkah.NomorLangkah - 1}: {langkah.Ekspresi}";

            var ekspresi = new PanelEkspresiMatematika(
                teksLangkah,
                new Font("Segoe UI", adalahSoalAwalDetektif ? 16F : 13.5F, adalahSoalAwalDetektif ? FontStyle.Bold : FontStyle.Regular),
                TemaAlgequest.Tinta,
                1040);

            _panelLangkah.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            if (!bisaDipilih)
            {
                ekspresi.Anchor = AnchorStyles.None;
                ekspresi.Margin = new Padding(4, 2, 4, 10);
                _panelLangkah.Controls.Add(ekspresi, 0, _barisLangkahBerikutnya++);
                continue;
            }

            int nomor = langkah.NomorLangkah;
            var kartu = new KartuAlgequest(Color.White)
            {
                AutoSize = true,
                MinimumSize = new Size(0, 50),
                BackColor = Color.White,
                Padding = new Padding(16, 10, 16, 10),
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
                    ? TemaAlgequest.Ungu
                    : (kartu.Focused ? TemaAlgequest.Tinta : TemaAlgequest.Garis);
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
            _panelLangkah.Controls.Add(kartu, 0, _barisLangkahBerikutnya++);
        }

        _panelLangkah.RowCount = _barisLangkahBerikutnya + 1;
        _panelLangkah.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
    }

    private void TambahBarisLangkahSolver(int nomorLangkah, string catatanLangkah, bool tebal, string? penjelasanDefault = null)
    {
        var (persamaan, penjelasan) = PisahCatatanLangkah(catatanLangkah, penjelasanDefault);

        var baris = new TableLayoutPanel
        {
            ColumnCount = 3,
            RowCount = 1,
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = nomorLangkah % 2 == 1 ? Color.White : Color.FromArgb(248, 250, 252),
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(0, 0, 0, 2),
        };
        baris.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
        baris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        baris.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        baris.Paint += (_, e) =>
        {
            using var pena = new Pen(Color.FromArgb(226, 232, 240), 1);
            e.Graphics.DrawLine(pena, 0, baris.Height - 1, baris.Width - 1, baris.Height - 1);
            int[] lebarKolom = baris.GetColumnWidths();
            if (lebarKolom.Length >= 2)
            {
                int xPemisah = lebarKolom[0] + lebarKolom[1];
                e.Graphics.DrawLine(pena, xPemisah, 6, xPemisah, baris.Height - 7);
            }
        };

        var lblNomor = new Label
        {
            Text = $"{nomorLangkah}.",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 2, 4, 2),
        };

        var ekspresi = new PanelEkspresiMatematika(
            persamaan,
            new Font("Segoe UI", tebal ? 15F : 14F, tebal ? FontStyle.Bold : FontStyle.Regular),
            Color.FromArgb(30, 41, 59),
            560)
        {
            Anchor = AnchorStyles.Left,
            Margin = new Padding(4, 2, 12, 2),
        };

        var lblPenjelasan = new Label
        {
            Text = penjelasan,
            Font = new Font("Segoe UI", 14F, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(16, 2, 4, 2),
        };

        baris.SizeChanged += (_, _) =>
        {
            int maksLebar = Math.Max(200, (baris.ClientSize.Width - 64) * 44 / 100);
            if (lblPenjelasan.MaximumSize.Width != maksLebar)
                lblPenjelasan.MaximumSize = new Size(maksLebar, 0);
        };

        baris.Controls.Add(lblNomor, 0, 0);
        baris.Controls.Add(ekspresi, 1, 0);
        baris.Controls.Add(lblPenjelasan, 2, 0);

        _panelLangkah.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _panelLangkah.Controls.Add(baris, 0, _barisLangkahBerikutnya++);
        _panelLangkah.RowCount = _barisLangkahBerikutnya;
        _panelLangkah.ScrollControlIntoView(baris);
    }

    private static (string Persamaan, string Penjelasan) PisahCatatanLangkah(string catatan, string? penjelasanDefault)
    {
        int idxPemisah = catatan.IndexOf("   (", StringComparison.Ordinal);
        if (idxPemisah >= 0 && catatan.EndsWith(')'))
        {
            string persamaan = catatan[..idxPemisah].Trim();
            string penjelasan = catatan[(idxPemisah + 4)..^1].Trim();
            return (persamaan, penjelasan);
        }

        return (catatan.Trim(), penjelasanDefault ?? string.Empty);
    }

    private void PerbaruiPotensiPoin()
    {
        if (_equationSolver is null || _lblPotensiPoin is null)
            return;

        int poinDasar = _equationSolver.HitungPoinDasar(_level);
        int kesalahan = _equationSolver.JumlahKesalahanLangkah;
        int potensi = Math.Max(0, poinDasar - kesalahan * 5);
        _lblPotensiPoin.Text = kesalahan > 0
            ? $"Potensi poin: {potensi} (-{kesalahan * 5})"
            : $"Potensi poin: {potensi}";
        _lblPotensiPoin.ForeColor = kesalahan > 0 ? Color.FromArgb(185, 28, 28) : Color.FromArgb(21, 128, 61);
    }

    private void TampilkanStatusLangkah(string pesan, bool sukses)
    {
        if (_lblStatusLangkah is null)
            return;

        _lblStatusLangkah.Text = pesan;
        _lblStatusLangkah.ForeColor = sukses ? Color.FromArgb(21, 128, 61) : Color.FromArgb(185, 28, 28);
        _lblStatusLangkah.Visible = true;
    }

    private void PilihLangkah(int nomorLangkah)
    {
        _langkahDipilih = nomorLangkah;
        foreach (var kartu in _kartuLangkah)
        {
            bool terpilih = kartu.Tag is int n && n == nomorLangkah;
            kartu.BackColor = terpilih ? TemaAlgequest.Lavender : Color.White;
            if (kartu.Controls.Count > 0)
                kartu.Controls[0].ForeColor = terpilih ? TemaAlgequest.Ungu : TemaAlgequest.Tinta;
            kartu.Invalidate();
        }
    }

    private void PeriksaJawaban()
    {
        if (_mode == "Detektif Persamaan")
        {
            if (!_langkahDipilih.HasValue)
            {
                MessageBox.Show("Pilih salah satu langkah terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var hasilDetektif = _pengirimJawaban(_langkahDipilih.Value.ToString());
            JawabanDiperiksa?.Invoke(this, new HasilEvaluasiEventArgs(hasilDetektif, _soalAktif));
            return;
        }

        if (_tugasAktif is not null)
        {
            TampilkanStatusLangkah("Selesaikan hitungan langkah saat ini terlebih dahulu.", sukses: false);
            _txtTugas1?.Focus();
            return;
        }

        if (_equationSolver is not null && !_equationSolver.UraiKeadaanPersamaan(_persamaanSaatIni).SudahSelesai)
        {
            TampilkanStatusLangkah(
                "Isolasikan x terlebih dahulu hingga berbentuk 'x = nilai' sebelum memeriksa jawaban.",
                sukses: false);
            return;
        }

        try
        {
            var hasilSolver = _pengirimJawaban(_persamaanSaatIni);
            JawabanDiperiksa?.Invoke(this, new HasilEvaluasiEventArgs(hasilSolver, _soalAktif));
        }
        catch (JawabanEquationSolverTidakValidException ex)
        {
            TampilkanStatusLangkah(ex.Message, sukses: false);
        }
    }

    private sealed record PayloadSeret(BlokPersamaan Blok, bool DariRuasKiri, bool AdalahFaktor);

    private sealed record PayloadDistribusi(BlokPersamaan Blok, bool DariRuasKiri);

    private sealed class PanelHalus : Panel
    {
        public PanelHalus()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    private sealed class TableLayoutPanelHalus : TableLayoutPanel
    {
        public TableLayoutPanelHalus()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }

    private sealed class FlowLayoutPanelHalus : FlowLayoutPanel
    {
        public FlowLayoutPanelHalus()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }
    }
}
