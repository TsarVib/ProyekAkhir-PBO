using Aplikasi.Dummy;
using Aplikasi.Layar;
using Aplikasi.Services;
using Logika;

namespace Aplikasi;

public class FormUtama : Form
{
    private readonly Panel panelUtama;
    private readonly IPenyimpanan _penyimpanan = new PenyimpananBerkas("Algequest");

    public FormUtama()
    {
        Text = "Algequest";
        Size = new Size(1366, 768);
        MinimumSize = new Size(1366, 768);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = true;
        Opacity = 1;

        panelUtama = new Panel
        {
            Name = "panelUtama",
            Dock = DockStyle.Fill,
        };

        Controls.Add(panelUtama);
        TampilkanLayarAwal();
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
        var riwayat = PenyimpananRiwayat.Muat(_penyimpanan);
        var layarAwal = new UcLayarAwal(riwayat);
        layarAwal.MulaiBelajarDiklik += (_, _) => TampilkanPemilihanMode();
        layarAwal.RiwayatDiklik += (_, _) => TampilkanHistory();
        TampilkanLayar(layarAwal);
    }

    private void TampilkanHistory()
    {
        var riwayat = PenyimpananRiwayat.Muat(_penyimpanan);
        var history = new UcHistory(riwayat);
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
            var hasilSesi = new HasilSesiPalsu(
                DateTime.Now,
                namaMode,
                sesi.LevelAktif,
                sesi.SkorSesi,
                sesi.JumlahBenar,
                sesi.JumlahSoalDijawab);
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
            var hasilSesi = new HasilSesiPalsu(DateTime.Now, mode, level, skorSesi, jumlahBenar, targetJumlahSoal.Value);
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
            var hasilSesi = new HasilSesiPalsu(DateTime.Now, mode, level, skorSesi, jumlahBenar, jumlahDijawab);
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
            var hasilSesi = new HasilSesiPalsu(DateTime.Now, mode, level, skorSesi, jumlahBenar, jumlahDijawab);
            TampilkanLayarHasil(hasilSesi);
        };
        TampilkanLayar(umpanBalik);
    }

    private void TampilkanLayarHasil(HasilSesiPalsu hasilSesi)
    {
        if (hasilSesi.JumlahSoal > 0)
            PenyimpananRiwayat.Tambah(_penyimpanan, hasilSesi);
        var layarHasil = new UcLayarHasil(hasilSesi);
        layarHasil.UlangiDiklik += (_, _) => TampilkanPemilihanMode();
        layarHasil.KembaliKeMenuDiklik += (_, _) => TampilkanLayarAwal();
        TampilkanLayar(layarHasil);
    }
}
