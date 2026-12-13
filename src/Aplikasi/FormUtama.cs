using Aplikasi.Layar;
using Aplikasi.Services;
using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel panelUtama;
    private readonly IPenyimpanan _penyimpanan;
    private readonly ProgresBelajar _progresBelajar;

    public FormUtama()
    {
        Text = "Algequest";
        BackColor = TemaAlgequest.Latar;
        Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        Size = new Size(1366, 768);
        MinimumSize = new Size(1366, 768);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = true;
        Opacity = 1;

        _penyimpanan = BuatPenyimpanan();
        _progresBelajar = new ProgresBelajar(_penyimpanan);
        _progresBelajar.ProgresBerubah += TanganiProgresBerubah;
        MuatProgresAwal();

        panelUtama = new Panel
        {
            Name = "panelUtama",
            Dock = DockStyle.Fill,
        };

        Controls.Add(panelUtama);
        TampilkanLayarAwal();
    }

    private static IPenyimpanan BuatPenyimpanan()
    {
        try
        {
            return new PenyimpananJson("Algequest");
        }
        catch (PenyimpananException ex)
        {
            MessageBox.Show(
                $"{ex.Message}\nAplikasi berjalan dengan penyimpanan sementara.",
                "Peringatan Penyimpanan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return new PenyimpananMemori();
        }
    }

    private void MuatProgresAwal()
    {
        try
        {
            _progresBelajar.MuatProgres();
        }
        catch (DataProgresTidakValidException ex)
        {
            MessageBox.Show(
                $"{ex.Message}\nProgres dimulai dari awal.",
                "Data Progres Tidak Valid",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    public void TampilkanLayar(UserControl layar)
    {
        ArgumentNullException.ThrowIfNull(layar);

        while (panelUtama.Controls.Count > 0)
        {
            panelUtama.Controls[0].Dispose();
        }

        layar.Dock = DockStyle.Fill;
        panelUtama.Controls.Add(layar);
    }

    private void TampilkanLayarAwal()
    {
        var layarAwal = new UcLayarAwal(_progresBelajar.Data);
        layarAwal.MulaiBelajarDiklik += (_, _) => TampilkanPemilihanMode();
        layarAwal.RiwayatDiklik += (_, _) => TampilkanHistory();
        TampilkanLayar(layarAwal);
    }

    private void TampilkanHistory()
    {
        var history = new UcHistory(_progresBelajar.Data.RiwayatSesi);
        history.KembaliDiklik += (_, _) => TampilkanLayarAwal();
        TampilkanLayar(history);
    }

    private void TampilkanPemilihanMode()
    {
        var pemilihanMode = new UcPemilihanMode();
        pemilihanMode.KembaliDiklik += (_, _) => TampilkanLayarAwal();
        pemilihanMode.MulaiDiklik += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(pemilihanMode.ModeTerpilih) || !pemilihanMode.LevelTerpilih.HasValue)
                return;

            ModePembelajaran mode;
            EquationSolver? solver = null;

            if (pemilihanMode.ModeTerpilih == "Equation Solver")
            {
                solver = new EquationSolver(new SumberAcakSistem());
                mode = solver;
            }
            else
            {
                mode = new DetektifPersamaan(new SumberAcakSistem());
            }

            var sesi = new PengelolaSesi(mode, pemilihanMode.LevelTerpilih.Value, pemilihanMode.JumlahSoalTerpilih);
            sesi.MulaiSesi();
            TampilkanLayarBelajarSesi(sesi, mode.NamaMode, solver);
        };
        TampilkanLayar(pemilihanMode);
    }

    private void TampilkanLayarBelajarSesi(
        PengelolaSesi sesi,
        string namaMode,
        EquationSolver? equationSolver = null)
    {
        if (sesi.SesiSelesai || sesi.SoalSaatIni is null)
        {
            if (sesi.JumlahSoalDijawab <= 0)
            {
                TampilkanLayarAwal();
                return;
            }

            var hasilSesi = new HasilSesi(
                namaMode,
                sesi.LevelAktif,
                sesi.SkorSesi,
                sesi.JumlahBenar,
                sesi.JumlahSoalDijawab,
                DateTime.Now);
            TampilkanLayarHasil(hasilSesi);
            return;
        }

        var soalAktif = sesi.SoalSaatIni;
        var layarBelajar = new UcLayarBelajar(
            namaMode,
            sesi.LevelAktif,
            [soalAktif],
            sesi.JumlahSoalDijawab,
            sesi.TotalSoalSesi,
            sesi.ModeEndless,
            sesi.KirimJawaban,
            equationSolver);

        layarBelajar.JawabanDiperiksa += (_, e) =>
        {
            var umpanBalik = new UcUmpanBalik(e.Hasil, e.Soal, sesi.ModeEndless);
            umpanBalik.LanjutDiklik += (_, _) => TampilkanLayarBelajarSesi(sesi, namaMode, equationSolver);
            umpanBalik.KeluarDiklik += (_, _) =>
            {
                if (!sesi.SesiSelesai)
                    sesi.SelesaikanSesi();
                TampilkanLayarBelajarSesi(sesi, namaMode, equationSolver);
            };
            TampilkanLayar(umpanBalik);
        };

        layarBelajar.SoalDilewati += (_, _) =>
        {
            sesi.LewatiSoal();
            TampilkanLayarBelajarSesi(sesi, namaMode, equationSolver);
        };

        layarBelajar.KeluarDiklik += (_, _) =>
        {
            if (!sesi.SesiSelesai)
                sesi.SelesaikanSesi();
            TampilkanLayarBelajarSesi(sesi, namaMode, equationSolver);
        };

        TampilkanLayar(layarBelajar);
    }

    private void TampilkanLayarHasil(HasilSesi hasilSesi)
    {
        try
        {
            _progresBelajar.CatatHasilSesi(hasilSesi);
        }
        catch (PenyimpananException ex)
        {
            MessageBox.Show(ex.Message, "Gagal Menyimpan Progres", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        var layarHasil = new UcLayarHasil(hasilSesi);
        layarHasil.UlangiDiklik += (_, _) => TampilkanPemilihanMode();
        layarHasil.KembaliKeMenuDiklik += (_, _) => TampilkanLayarAwal();
        TampilkanLayar(layarHasil);
    }

    private void TanganiProgresBerubah(object? sender, ProgresBerubahEventArgs e)
    {
        Text = $"Algequest | Skor: {e.Progres.TotalSkor} | Bintang: {e.Progres.TotalBintang}";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _progresBelajar.ProgresBerubah -= TanganiProgresBerubah;
            if (_penyimpanan is IDisposable disposable)
                disposable.Dispose();
        }
        base.Dispose(disposing);
    }
}
