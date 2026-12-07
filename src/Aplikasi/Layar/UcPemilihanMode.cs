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
        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 9,
            Padding = new Padding(60, 32, 60, 32),
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJudul = new Label
        {
            Text = "Pilih Mode & Tingkat Kesulitan",
            UseMnemonic = false,
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 28),
        };

        var lblMode = new Label
        {
            Text = "1. Pilih Mode Pembelajaran:",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        };

        var panelMode = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 28),
        };

        _btnDetektif = BuatTombolPilihan("Detektif Persamaan", 300);
        _btnDetektif.Click += (_, _) => PilihMode("Detektif Persamaan");

        _btnSolver = BuatTombolPilihan("Equation Solver", 300);
        _btnSolver.Click += (_, _) => PilihMode("Equation Solver");

        panelMode.Controls.Add(_btnDetektif);
        panelMode.Controls.Add(_btnSolver);

        var lblLevel = new Label
        {
            Text = "2. Pilih Tingkat Kesulitan:",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        };

        var panelLevel = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 28),
        };

        _btnLevel1 = BuatTombolPilihan("Level 1 (Dasar)", 250);
        _btnLevel1.Click += (_, _) => PilihLevel(TingkatKesulitan.Mudah);

        _btnLevel2 = BuatTombolPilihan("Level 2 (Menengah)", 250);
        _btnLevel2.Click += (_, _) => PilihLevel(TingkatKesulitan.Sedang);

        _btnLevel3 = BuatTombolPilihan("Level 3 (Lanjutan)", 250);
        _btnLevel3.Click += (_, _) => PilihLevel(TingkatKesulitan.Sulit);

        panelLevel.Controls.Add(_btnLevel1);
        panelLevel.Controls.Add(_btnLevel2);
        panelLevel.Controls.Add(_btnLevel3);

        var lblJumlah = new Label
        {
            Text = "3. Pilih Jumlah Soal:",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12),
        };

        var panelJumlah = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Margin = new Padding(0, 0, 0, 20),
        };

        _btnKurang5 = BuatTombolPilihan("- 5", 80);
        _btnKurang5.Margin = new Padding(0, 0, 8, 12);
        _btnKurang5.Click += (_, _) => UbahJumlahSoal(-5);

        _txtJumlahSoal = new TextBox
        {
            Text = "5",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Center,
            BackColor = Color.FromArgb(219, 234, 254),
            ForeColor = Color.FromArgb(30, 64, 175),
            BorderStyle = BorderStyle.FixedSingle,
            Size = new Size(110, 64),
            Margin = new Padding(0, 10, 8, 12),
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

        _btnTambah5 = BuatTombolPilihan("+ 5", 80);
        _btnTambah5.Margin = new Padding(0, 0, 24, 12);
        _btnTambah5.Click += (_, _) => UbahJumlahSoal(5);

        _btnEndless = BuatTombolPilihan("Endless", 190);
        _btnEndless.Click += (_, _) => PilihEndless();

        panelJumlah.Controls.Add(_btnKurang5);
        panelJumlah.Controls.Add(_txtJumlahSoal);
        panelJumlah.Controls.Add(_btnTambah5);
        panelJumlah.Controls.Add(_btnEndless);

        var panelAksi = new FlowLayoutPanel
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
        };

        var btnKembali = new Button
        {
            Text = "Kembali",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(160, 54),
            Margin = new Padding(0, 0, 16, 0),
            Cursor = Cursors.Hand,
        };
        btnKembali.FlatAppearance.BorderSize = 1;
        btnKembali.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
        btnKembali.Click += (_, _) => KembaliDiklik?.Invoke(this, EventArgs.Empty);

        _btnMulai = new Button
        {
            Text = "Mulai",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Size = new Size(200, 54),
            Enabled = false,
            Cursor = Cursors.Hand,
        };
        _btnMulai.Click += (_, _) => MulaiDiklik?.Invoke(this, EventArgs.Empty);

        panelAksi.Controls.Add(btnKembali);
        panelAksi.Controls.Add(_btnMulai);

        layoutUtama.Controls.Add(lblJudul, 0, 0);
        layoutUtama.Controls.Add(lblMode, 0, 1);
        layoutUtama.Controls.Add(panelMode, 0, 2);
        layoutUtama.Controls.Add(lblLevel, 0, 3);
        layoutUtama.Controls.Add(panelLevel, 0, 4);
        layoutUtama.Controls.Add(lblJumlah, 0, 5);
        layoutUtama.Controls.Add(panelJumlah, 0, 6);
        layoutUtama.Controls.Add(panelAksi, 0, 8);

        Controls.Add(layoutUtama);
    }

    private static Button BuatTombolPilihan(string teks, int lebar)
    {
        var tombol = new Button
        {
            Text = teks,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(lebar, 64),
            Margin = new Padding(0, 0, 16, 12),
            Cursor = Cursors.Hand,
        };
        tombol.FlatAppearance.BorderSize = 1;
        tombol.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
        return tombol;
    }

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
        _txtJumlahSoal.BackColor = aktif ? Color.FromArgb(219, 234, 254) : Color.White;
        _txtJumlahSoal.ForeColor = aktif ? Color.FromArgb(30, 64, 175) : Color.FromArgb(100, 116, 139);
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
