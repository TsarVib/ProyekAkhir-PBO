using Aplikasi.Dummy;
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

            if (pemilihanMode.ModeTerpilih == "Detektif Persamaan")
            {
                var mode = new DetektifPersamaan(new SumberAcakSistem());
                var sesi = new PengelolaSesi(mode, pemilihanMode.LevelTerpilih.Value, pemilihanMode.JumlahSoalTerpilih);
                sesi.MulaiSesi();
                TampilkanLayarBelajarSesi(sesi, mode.NamaMode);
                return;
            }

            var daftarSoal = DataSoalPalsu.Ambil(pemilihanMode.LevelTerpilih.Value);
            TampilkanLayarBelajar(
                pemilihanMode.ModeTerpilih,
                pemilihanMode.LevelTerpilih.Value,
                daftarSoal,
                pemilihanMode.JumlahSoalTerpilih,
                0,
                0,
                0,
                0);
        };
        TampilkanLayar(pemilihanMode);
    }

    private void TampilkanLayarBelajarSesi(PengelolaSesi sesi, string namaMode)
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
            sesi.KirimJawaban);

        layarBelajar.JawabanDiperiksa += (_, e) =>
        {
            var umpanBalik = new UcUmpanBalik(e.Hasil, e.Soal, sesi.ModeEndless);
            umpanBalik.LanjutDiklik += (_, _) => TampilkanLayarBelajarSesi(sesi, namaMode);
            umpanBalik.KeluarDiklik += (_, _) =>
            {
                if (!sesi.SesiSelesai)
                    sesi.SelesaikanSesi();
                TampilkanLayarBelajarSesi(sesi, namaMode);
            };
            TampilkanLayar(umpanBalik);
        };

        layarBelajar.SoalDilewati += (_, _) =>
        {
            sesi.LewatiSoal();
            TampilkanLayarBelajarSesi(sesi, namaMode);
        };

        layarBelajar.KeluarDiklik += (_, _) =>
        {
            if (!sesi.SesiSelesai)
                sesi.SelesaikanSesi();
            TampilkanLayarBelajarSesi(sesi, namaMode);
        };

        TampilkanLayar(layarBelajar);
    }

    private void TampilkanLayarBelajar(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int? targetJumlahSoal,
        int indeksSoal,
        int jumlahDijawab,
        int skorSesi,
        int jumlahBenar)
    {
        bool modeEndless = !targetJumlahSoal.HasValue;

        if (!modeEndless && jumlahDijawab >= targetJumlahSoal!.Value)
        {
            var hasilSesi = new HasilSesi(mode, level, skorSesi, jumlahBenar, targetJumlahSoal.Value, DateTime.Now);
            TampilkanLayarHasil(hasilSesi);
            return;
        }

        var layarBelajar = new UcLayarBelajar(mode, level, daftarSoal, indeksSoal, targetJumlahSoal, modeEndless);
        layarBelajar.JawabanDiperiksa += (_, e) =>
        {
            int dijawabBaru = jumlahDijawab + 1;
            int skorBaru = skorSesi + e.Hasil.PoinDiperoleh;
            int benarBaru = jumlahBenar + (e.Hasil.Benar ? 1 : 0);
            TampilkanUmpanBalik(mode, level, daftarSoal, targetJumlahSoal, indeksSoal, dijawabBaru, skorBaru, benarBaru, e.Hasil, e.Soal);
        };
        layarBelajar.SoalDilewati += (_, _) =>
            TampilkanLayarBelajar(mode, level, daftarSoal, targetJumlahSoal, indeksSoal + 1, jumlahDijawab, skorSesi, jumlahBenar);
        layarBelajar.KeluarDiklik += (_, _) =>
        {
            if (jumlahDijawab <= 0)
            {
                TampilkanLayarAwal();
                return;
            }

            var hasilSesi = new HasilSesi(mode, level, skorSesi, jumlahBenar, jumlahDijawab, DateTime.Now);
            TampilkanLayarHasil(hasilSesi);
        };
        TampilkanLayar(layarBelajar);
    }

    private void TampilkanUmpanBalik(
        string mode,
        TingkatKesulitan level,
        List<Soal> daftarSoal,
        int? targetJumlahSoal,
        int indeksSoal,
        int jumlahDijawab,
        int skorSesi,
        int jumlahBenar,
        HasilEvaluasi hasil,
        Soal soal)
    {
        bool modeEndless = !targetJumlahSoal.HasValue;
        var umpanBalik = new UcUmpanBalik(hasil, soal, modeEndless);
        umpanBalik.LanjutDiklik += (_, _) =>
            TampilkanLayarBelajar(mode, level, daftarSoal, targetJumlahSoal, indeksSoal + 1, jumlahDijawab, skorSesi, jumlahBenar);
        umpanBalik.KeluarDiklik += (_, _) =>
        {
            if (jumlahDijawab <= 0)
            {
                TampilkanLayarAwal();
                return;
            }

            var hasilSesi = new HasilSesi(mode, level, skorSesi, jumlahBenar, jumlahDijawab, DateTime.Now);
            TampilkanLayarHasil(hasilSesi);
        };
        TampilkanLayar(umpanBalik);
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

    protected override void Dispose(bool disposing)
    {
        if (disposing && _penyimpanan is IDisposable disposable)
            disposable.Dispose();
        base.Dispose(disposing);
    }
}
