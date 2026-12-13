using Logika;

namespace Aplikasi.Layar;

public class UcLayarAwal : UserControl
{
    public event EventHandler? MulaiBelajarDiklik;
    public event EventHandler? RiwayatDiklik;

    public UcLayarAwal(DataProgres? progres = null)
    {
        TemaAlgequest.TerapkanLatar(this);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(54, 30, 54, 30),
            BackColor = Color.Transparent,
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var panelBrand = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 18),
            BackColor = Color.Transparent,
        };
        var lblLogo = TemaAlgequest.BuatLabel("Algequest", 18F, FontStyle.Bold);
        lblLogo.Margin = new Padding(0, 4, 14, 0);
        var lblTag = TemaAlgequest.BuatLabel("BELAJAR ALJABAR, TANPA DRAMA", 9.5F, FontStyle.Bold, TemaAlgequest.Ungu);
        lblTag.BackColor = TemaAlgequest.Lavender;
        lblTag.Padding = new Padding(12, 8, 12, 7);
        lblTag.Margin = new Padding(0, 3, 0, 0);
        panelBrand.Controls.Add(lblLogo);
        panelBrand.Controls.Add(lblTag);

        var panelHero = TemaAlgequest.BuatKartu();
        panelHero.Dock = DockStyle.Fill;
        panelHero.Padding = new Padding(42, 34, 34, 34);

        var layoutHero = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
        };
        layoutHero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        layoutHero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

        var panelHeroKiri = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(8, 16, 8, 8),
        };
        var lblEyebrow = TemaAlgequest.BuatLabel("MISI KECIL, PROGRES BESAR", 10F, FontStyle.Bold, TemaAlgequest.Coral);
        lblEyebrow.Margin = new Padding(0, 0, 0, 10);
        var lblJudul = TemaAlgequest.BuatLabel("Yuk, taklukkan\nsi Alge bareng-bareng.", 34F, FontStyle.Bold);
        lblJudul.Margin = new Padding(0, 0, 0, 10);
        var lblSubjudul = TemaAlgequest.BuatLabel(
            "Latihan aljabar santai, satu langkah setiap kali.",
            13F,
            FontStyle.Regular,
            TemaAlgequest.TeksLembut);
        lblSubjudul.Margin = new Padding(0, 0, 0, 24);

        var panelTombol = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 0),
        };
        var btnMulaiBelajar = TemaAlgequest.BuatTombol(
            "Mulai belajar",
            TemaAlgequest.Ungu,
            Color.White,
            new Size(190, 54));
        btnMulaiBelajar.Click += (_, _) => MulaiBelajarDiklik?.Invoke(this, EventArgs.Empty);

        var btnRiwayat = TemaAlgequest.BuatTombol(
            "Riwayat",
            TemaAlgequest.Lavender,
            TemaAlgequest.Ungu,
            new Size(126, 54));
        btnRiwayat.Click += (_, _) => RiwayatDiklik?.Invoke(this, EventArgs.Empty);
        panelTombol.Controls.Add(btnMulaiBelajar);
        panelTombol.Controls.Add(btnRiwayat);

        var btnPanduan = TemaAlgequest.BuatTombol(
            "Cara main",
            Color.White,
            TemaAlgequest.TeksLembut,
            new Size(126, 42));
        btnPanduan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPanduan.Margin = new Padding(0, 4, 0, 0);
        btnPanduan.Click += (_, _) => TampilkanPanduan();

        panelHeroKiri.Controls.Add(lblEyebrow);
        panelHeroKiri.Controls.Add(lblJudul);
        panelHeroKiri.Controls.Add(lblSubjudul);
        panelHeroKiri.Controls.Add(panelTombol);
        panelHeroKiri.Controls.Add(btnPanduan);

        var panelMaskot = TemaAlgequest.BuatKartu(TemaAlgequest.Lavender);
        panelMaskot.Dock = DockStyle.Fill;
        panelMaskot.Padding = new Padding(18);
        var layoutMaskot = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
        };
        layoutMaskot.RowStyles.Add(new RowStyle(SizeType.Percent, 78F));
        layoutMaskot.RowStyles.Add(new RowStyle(SizeType.Percent, 22F));
        layoutMaskot.Controls.Add(new MaskotAlgequest { Dock = DockStyle.Fill, Margin = new Padding(0, 4, 0, 0) }, 0, 0);
        var lblMaskot = TemaAlgequest.BuatLabel("Si Alge nggak gigit, kok.", 12F, FontStyle.Bold, TemaAlgequest.Ungu);
        lblMaskot.Anchor = AnchorStyles.None;
        layoutMaskot.Controls.Add(lblMaskot, 0, 1);
        panelMaskot.Controls.Add(layoutMaskot);

        layoutHero.Controls.Add(panelHeroKiri, 0, 0);
        layoutHero.Controls.Add(panelMaskot, 1, 0);
        panelHero.Controls.Add(layoutHero);

        layoutUtama.Controls.Add(panelBrand, 0, 0);
        layoutUtama.Controls.Add(panelHero, 0, 1);
        Controls.Add(layoutUtama);
    }

    private static void TampilkanPanduan()
    {
        const string panduan =
            "Selamat datang di Algequest!\n\n" +
            "1. Klik 'Mulai belajar' untuk memilih mode dan tingkat kesulitan.\n" +
            "2. Mode Detektif Persamaan: temukan langkah yang salah pada penyelesaian aljabar.\n" +
            "3. Mode Equation Solver: selesaikan persamaan dan temukan nilai variabel yang benar.\n" +
            "4. Klik 'Riwayat' untuk melihat progres dan catatan latihanmu.";

        MessageBox.Show(panduan, "Cara main Algequest", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
