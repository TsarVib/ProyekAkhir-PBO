using Logika;

namespace Aplikasi.Layar;

public class UcPemilihanMode : UserControl
{
    private readonly Button _btnDetektif;
    private readonly Button _btnSolver;
    private readonly Button _btnLevel1;
    private readonly Button _btnLevel2;
    private readonly Button _btnLevel3;
    private readonly Button _btnKurang5;
    private readonly TextBox _txtJumlahSoal;
    private readonly Button _btnTambah5;
    private readonly Button _btnEndless;
    private readonly Button _btnMulai;
    private bool _jumlahDipilih = true;
    private bool _sedangUbahTeks;

    public string? ModeTerpilih { get; private set; }
    public TingkatKesulitan? LevelTerpilih { get; private set; }
    public int? JumlahSoalTerpilih { get; private set; } = 5;

    public event EventHandler? MulaiDiklik;
    public event EventHandler? KembaliDiklik;

    public UcPemilihanMode()
    {
        TemaAlgequest.TerapkanLatar(this);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(48, 28, 48, 28),
            BackColor = Color.Transparent,
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var panelJudul = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 18),
        };
        var lblJudul = TemaAlgequest.BuatLabel("Atur sesi belajar", 27F, FontStyle.Bold);
        lblJudul.Margin = new Padding(0, 0, 0, 2);
        var lblSubjudul = TemaAlgequest.BuatLabel(
            "Pilih mode, level, dan jumlah soal. Gas pelan-pelan!",
            12F,
            FontStyle.Regular,
            TemaAlgequest.TeksLembut);
        panelJudul.Controls.Add(lblJudul);
        panelJudul.Controls.Add(lblSubjudul);

        var panelKonten = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
        };
        panelKonten.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
        panelKonten.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));

        var kartuPilihan = TemaAlgequest.BuatKartu();
        kartuPilihan.Dock = DockStyle.Fill;
        kartuPilihan.Margin = new Padding(0, 0, 16, 0);

        var isiPilihan = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            AutoScroll = true,
        };

        var lblMode = BuatLabelBagian("1", "Mode belajar");
        var panelMode = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 8, 0, 18),
            BackColor = Color.Transparent,
        };
        _btnDetektif = BuatTombolPilihan("Detektif Persamaan", 278);
        _btnDetektif.Click += (_, _) => PilihMode("Detektif Persamaan");
        _btnSolver = BuatTombolPilihan("Equation Solver", 278);
        _btnSolver.Click += (_, _) => PilihMode("Equation Solver");
        panelMode.Controls.Add(_btnDetektif);
        panelMode.Controls.Add(_btnSolver);

        var lblLevel = BuatLabelBagian("2", "Tingkat kesulitan");
        var panelLevel = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 8, 0, 0),
            BackColor = Color.Transparent,
        };
        _btnLevel1 = BuatTombolPilihan("Level 1 · Dasar", 205);
        _btnLevel1.Click += (_, _) => PilihLevel(TingkatKesulitan.Mudah);
        _btnLevel2 = BuatTombolPilihan("Level 2 · Menengah", 205);
        _btnLevel2.Click += (_, _) => PilihLevel(TingkatKesulitan.Sedang);
        _btnLevel3 = BuatTombolPilihan("Level 3 · Lanjutan", 205);
        _btnLevel3.Click += (_, _) => PilihLevel(TingkatKesulitan.Sulit);
        panelLevel.Controls.Add(_btnLevel1);
        panelLevel.Controls.Add(_btnLevel2);
        panelLevel.Controls.Add(_btnLevel3);

        isiPilihan.Controls.Add(lblMode);
        isiPilihan.Controls.Add(panelMode);
        isiPilihan.Controls.Add(lblLevel);
        isiPilihan.Controls.Add(panelLevel);
        kartuPilihan.Controls.Add(isiPilihan);

        var kartuJumlah = TemaAlgequest.BuatKartu(TemaAlgequest.Lavender);
        kartuJumlah.Dock = DockStyle.Fill;
        kartuJumlah.Padding = new Padding(24);

        var layoutJumlah = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = Color.Transparent,
        };
        layoutJumlah.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutJumlah.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutJumlah.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutJumlah.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutJumlah.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJumlah = BuatLabelBagian("3", "Jumlah soal");
        lblJumlah.Margin = new Padding(0, 0, 0, 18);

        var panelJumlah = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 12),
            BackColor = Color.Transparent,
        };
        _btnKurang5 = TemaAlgequest.BuatTombol("- 5", Color.White, TemaAlgequest.Tinta, new Size(58, 48));
        _btnKurang5.Margin = new Padding(0, 0, 8, 0);
        _btnKurang5.Click += (_, _) => UbahJumlahSoal(-5);

        _txtJumlahSoal = new TextBox
        {
            Text = "5",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Center,
            BackColor = Color.White,
            ForeColor = TemaAlgequest.Ungu,
            BorderStyle = BorderStyle.FixedSingle,
            Size = new Size(96, 48),
            Margin = new Padding(0, 0, 8, 0),
        };
        _txtJumlahSoal.KeyPress += (_, e) =>
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        };
        _txtJumlahSoal.TextChanged += (_, _) => PerbaruiDariTextBox();
        _txtJumlahSoal.Enter += (_, _) =>
        {
            if (JumlahSoalTerpilih is null)
                PerbaruiDariTextBox();
        };

        _btnTambah5 = TemaAlgequest.BuatTombol("+ 5", Color.White, TemaAlgequest.Tinta, new Size(58, 48));
        _btnTambah5.Margin = new Padding(0);
        _btnTambah5.Click += (_, _) => UbahJumlahSoal(5);
        panelJumlah.Controls.Add(_btnKurang5);
        panelJumlah.Controls.Add(_txtJumlahSoal);
        panelJumlah.Controls.Add(_btnTambah5);

        _btnEndless = TemaAlgequest.BuatTombol("Mode endless", Color.White, TemaAlgequest.Ungu, new Size(220, 48));
        _btnEndless.Margin = new Padding(0, 0, 0, 0);
        _btnEndless.Click += (_, _) => PilihEndless();

        var lblCatatan = TemaAlgequest.BuatLabel(
            "Pilih angka atau lanjut terus sampai puas. Nggak ada timer kok.",
            11F,
            FontStyle.Regular,
            TemaAlgequest.TeksLembut);
        lblCatatan.MaximumSize = new Size(260, 0);
        lblCatatan.Margin = new Padding(0, 16, 0, 0);

        var maskot = new MaskotAlgequest
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 10, 0, 0),
            MinimumSize = new Size(120, 100),
        };
        layoutJumlah.Controls.Add(lblJumlah, 0, 0);
        layoutJumlah.Controls.Add(panelJumlah, 0, 1);
        layoutJumlah.Controls.Add(_btnEndless, 0, 2);
        layoutJumlah.Controls.Add(maskot, 0, 3);
        layoutJumlah.Controls.Add(lblCatatan, 0, 4);
        kartuJumlah.Controls.Add(layoutJumlah);

        panelKonten.Controls.Add(kartuPilihan, 0, 0);
        panelKonten.Controls.Add(kartuJumlah, 1, 0);

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft,
            Anchor = AnchorStyles.Right,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 18, 0, 0),
        };
        var btnKembali = TemaAlgequest.BuatTombol("Kembali", Color.White, TemaAlgequest.Tinta, new Size(140, 50));
        btnKembali.Click += (_, _) => KembaliDiklik?.Invoke(this, EventArgs.Empty);

        _btnMulai = TemaAlgequest.BuatTombol("Mulai sesi", TemaAlgequest.Ungu, Color.White, new Size(180, 50));
        _btnMulai.Enabled = false;
        _btnMulai.Click += (_, _) => MulaiDiklik?.Invoke(this, EventArgs.Empty);

        panelAksi.Controls.Add(_btnMulai);
        panelAksi.Controls.Add(btnKembali);
        layoutUtama.Controls.Add(panelJudul, 0, 0);
        layoutUtama.Controls.Add(panelKonten, 0, 1);
        layoutUtama.Controls.Add(panelAksi, 0, 2);
        Controls.Add(layoutUtama);
    }

    private static Label BuatLabelBagian(string nomor, string teks)
    {
        var lbl = TemaAlgequest.BuatLabel($"{nomor}   {teks}", 15F, FontStyle.Bold);
        lbl.Margin = new Padding(0, 0, 0, 0);
        return lbl;
    }

    private static Button BuatTombolPilihan(string teks, int lebar)
        => TemaAlgequest.BuatTombol(teks, Color.White, TemaAlgequest.Tinta, new Size(lebar, 58));

    private void PilihMode(string mode)
    {
        ModeTerpilih = mode;
        AturGayaPilihan(_btnDetektif, mode == "Detektif Persamaan");
        AturGayaPilihan(_btnSolver, mode == "Equation Solver");
        PerbaruiStatusMulai();
    }

    private void PilihLevel(TingkatKesulitan level)
    {
        LevelTerpilih = level;
        AturGayaPilihan(_btnLevel1, level == TingkatKesulitan.Mudah);
        AturGayaPilihan(_btnLevel2, level == TingkatKesulitan.Sedang);
        AturGayaPilihan(_btnLevel3, level == TingkatKesulitan.Sulit);
        PerbaruiStatusMulai();
    }

    private void UbahJumlahSoal(int delta)
    {
        int nilaiSaatIni = int.TryParse(_txtJumlahSoal.Text.Trim(), out int parsed) && parsed > 0
            ? parsed
            : 5;

        int nilaiBaru = JumlahSoalTerpilih is null
            ? nilaiSaatIni
            : Math.Max(5, nilaiSaatIni + delta);

        _sedangUbahTeks = true;
        _txtJumlahSoal.Text = nilaiBaru.ToString();
        _sedangUbahTeks = false;

        SetJumlahTetap(nilaiBaru);
    }

    private void PerbaruiDariTextBox()
    {
        if (_sedangUbahTeks)
            return;

        if (int.TryParse(_txtJumlahSoal.Text.Trim(), out int jumlah) && jumlah > 0)
        {
            SetJumlahTetap(jumlah);
        }
        else
        {
            _jumlahDipilih = false;
            JumlahSoalTerpilih = null;
            AturGayaPilihan(_btnEndless, false);
            AturGayaTextBox(false);
            PerbaruiStatusMulai();
        }
    }

    private void SetJumlahTetap(int jumlah)
    {
        _jumlahDipilih = true;
        JumlahSoalTerpilih = jumlah;
        AturGayaPilihan(_btnEndless, false);
        AturGayaTextBox(true);
        PerbaruiStatusMulai();
    }

    private void PilihEndless()
    {
        _jumlahDipilih = true;
        JumlahSoalTerpilih = null;
        AturGayaPilihan(_btnEndless, true);
        AturGayaTextBox(false);
        PerbaruiStatusMulai();
    }

    private void AturGayaTextBox(bool aktif)
    {
        _txtJumlahSoal.BackColor = aktif ? Color.White : TemaAlgequest.Lavender;
        _txtJumlahSoal.ForeColor = aktif ? TemaAlgequest.Ungu : TemaAlgequest.TeksLembut;
    }

    private static void AturGayaPilihan(Button tombol, bool terpilih)
        => GayaTombol.AturPilihan(tombol, terpilih);

    private void PerbaruiStatusMulai()
    {
        _btnMulai.Enabled = !string.IsNullOrWhiteSpace(ModeTerpilih)
            && LevelTerpilih.HasValue
            && _jumlahDipilih;
    }
}
