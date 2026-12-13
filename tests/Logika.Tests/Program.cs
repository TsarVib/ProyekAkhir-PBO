using Logika;
using Aplikasi.Services;

int lulus = 0;

void Pastikan(bool kondisi, string pesan)
{
    if (!kondisi)
        throw new InvalidOperationException($"Gagal: {pesan}");
}

void PastikanMelempar<TException>(Action aksi, string pesan) where TException : Exception
{
    try
    {
        aksi();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException($"Gagal: {pesan} (diharapkan {typeof(TException).Name})");
}

void Uji(string nama, Action aksi)
{
    aksi();
    lulus++;
    Console.WriteLine($"PASS: {nama}");
}

bool Dekat(double a, double b) => Math.Abs(a - b) < 0.0001;

HasilSesi Buat(TingkatKesulitan level, int skor, int benar, int total)
    => new HasilSesi("Dummy", level, skor, benar, total, new DateTime(2026, 12, 7));

Uji("SumberAcakDeterministik_SeedSamaIdentik", () =>
{
    var a = new SumberAcakDeterministik(42);
    var b = new SumberAcakDeterministik(42);
    for (int i = 0; i < 10; i++)
        Pastikan(a.Berikutnya(1, 100) == b.Berikutnya(1, 100), "Urutan seed sama harus identik.");
});

Uji("SumberAcak_ValidasiBatasDanNull", () =>
{
    var acak = new SumberAcakDeterministik(1);
    PastikanMelempar<ArgumentOutOfRangeException>(() => acak.Berikutnya(5, 5), "min == max harus ditolak.");
    PastikanMelempar<ArgumentOutOfRangeException>(() => acak.Berikutnya(10, 5), "min > max harus ditolak.");
    PastikanMelempar<ArgumentNullException>(() => acak.AcakUrutan<int>(null!), "daftar null harus ditolak.");

    var daftar = new List<int> { 1, 2, 3, 4, 5 };
    acak.AcakUrutan(daftar);
    Pastikan(daftar.Count == 5 && daftar.OrderBy(x => x).SequenceEqual(new[] { 1, 2, 3, 4, 5 }), "Elemen harus tetap utuh.");
});

Uji("ModelSoal_ValidasiKonstruktor", () =>
{
    var langkah = new[] { new LangkahPersamaan(1, "x + 2 = 5", "Awal", false) };
    PastikanMelempar<ArgumentOutOfRangeException>(() => new LangkahPersamaan(0, "x", "Awal", false), "nomor <= 0");
    PastikanMelempar<ArgumentException>(() => new LangkahPersamaan(1, " ", "Awal", false), "ekspresi kosong");
    PastikanMelempar<ArgumentException>(() => new Soal("", TingkatKesulitan.Mudah, "Q", 3, langkah, "P"), "id kosong");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new Soal("S1", (TingkatKesulitan)99, "Q", 3, langkah, "P"), "level invalid");
    PastikanMelempar<ArgumentException>(() => new Soal("S1", TingkatKesulitan.Mudah, "Q", 3, Array.Empty<LangkahPersamaan>(), "P"), "langkah kosong");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new HasilEvaluasi(false, -1, "Salah"), "poin negatif");
    PastikanMelempar<ArgumentException>(() => new HasilEvaluasi(true, 10, " "), "umpan balik kosong");
});

Uji("ModePembelajaran_HitungPoinDasar", () =>
{
    var mode = new ModeDummy(new SumberAcakDeterministik(5));
    Pastikan(mode.HitungPoinDasar(TingkatKesulitan.Mudah) == 10, "Mudah = 10");
    Pastikan(mode.HitungPoinDasar(TingkatKesulitan.Sedang) == 20, "Sedang = 20");
    Pastikan(mode.HitungPoinDasar(TingkatKesulitan.Sulit) == 30, "Sulit = 30");
    PastikanMelempar<ArgumentOutOfRangeException>(() => mode.HitungPoinDasar((TingkatKesulitan)99), "level invalid");
});

Uji("PengelolaSesi_FixedDanTanpaDuplikatBerurutan", () =>
{
    var mode = new ModeDummy(new SumberAcakDeterministik(9));
    var sesi = new PengelolaSesi(mode, TingkatKesulitan.Sedang, jumlahSoal: 3);

    Pastikan(!sesi.ModeEndless && sesi.TotalSoalSesi == 3, "Harus mode tetap 3 soal.");
    sesi.MulaiSesi();
    string? sebelumnya = null;

    for (int i = 0; i < 3; i++)
    {
        Pastikan(sesi.SoalSaatIni is not null, "SoalSaatIni harus ada.");
        Pastikan(sesi.SoalSaatIni!.Pertanyaan != sebelumnya, "Tidak boleh ada soal identik berturut-turut.");
        sebelumnya = sesi.SoalSaatIni.Pertanyaan;

        var hasil = sesi.KirimJawaban("benar");
        Pastikan(hasil.Benar && hasil.PoinDiperoleh == 20, "Poin Sedang harus 20.");
    }

    Pastikan(sesi.SesiSelesai && sesi.SkorSesi == 60 && sesi.JumlahBenar == 3, "Ringkasan akhir sesi tetap salah.");
    PastikanMelempar<InvalidOperationException>(() => sesi.KirimJawaban("benar"), "Kirim setelah selesai harus ditolak.");
});

Uji("PengelolaSesi_ModeEndless", () =>
{
    var mode = new ModeDummy(new SumberAcakDeterministik(12));
    var sesi = new PengelolaSesi(mode, TingkatKesulitan.Mudah);

    Pastikan(sesi.ModeEndless && sesi.TotalSoalSesi is null, "Harus mode endless.");
    sesi.MulaiSesi();

    for (int i = 0; i < 5; i++)
        sesi.KirimJawaban(i % 2 == 0 ? "benar" : "salah");

    Pastikan(!sesi.SesiSelesai && sesi.JumlahSoalDijawab == 5 && sesi.JumlahBenar == 3, "Endless harus terus berjalan sampai diakhiri.");
    sesi.SelesaikanSesi();
    Pastikan(sesi.SesiSelesai && sesi.SoalSaatIni is null, "SelesaikanSesi harus mengakhiri sesi.");
});

// Pengujian DetektifPersamaan

Uji("DetektifPersamaan_BuatSoalAcakSemuaLevel_TepatSatuLangkahSalah", () =>
{
    var mode = new DetektifPersamaan(new SumberAcakDeterministik(123));

    foreach (var level in new[] { TingkatKesulitan.Mudah, TingkatKesulitan.Sedang, TingkatKesulitan.Sulit })
    {
        var posisiSalahTeramati = new HashSet<int>();
        for (int i = 0; i < 15; i++)
        {
            var soal = mode.BuatSoalAcak(level);
            Pastikan(soal.Level == level, $"Level soal harus {level}.");
            Pastikan(soal.Langkah.Count >= (level == TingkatKesulitan.Sedang ? 4 : 3),
                $"Jumlah langkah level {level} tidak memenuhi batas minimum.");
            Pastikan(soal.Langkah.Count(l => l.AdalahSalah) == 1, "Harus ada tepat 1 langkah salah.");

            for (int idx = 0; idx < soal.Langkah.Count; idx++)
                Pastikan(soal.Langkah[idx].NomorLangkah == idx + 1, "Nomor langkah harus urut 1..N.");

            posisiSalahTeramati.Add(soal.Langkah.Single(l => l.AdalahSalah).NomorLangkah);
        }

        Pastikan(posisiSalahTeramati.Count >= 2, $"Posisi langkah salah pada {level} harus bervariasi.");
    }
});

Uji("DetektifPersamaan_EvaluasiJawaban_BenarDanSalah", () =>
{
    var mode = new DetektifPersamaan(new SumberAcakDeterministik(77));
    var soal = mode.BuatSoalAcak(TingkatKesulitan.Sedang);
    var langkahSalah = soal.Langkah.Single(l => l.AdalahSalah);
    var langkahBenar = soal.Langkah.First(l => !l.AdalahSalah);

    var hasilBenar = mode.EvaluasiJawaban(soal, langkahSalah.NomorLangkah.ToString());
    Pastikan(hasilBenar.Benar && hasilBenar.PoinDiperoleh == 20, "Jawaban benar Sedang harus dapat 20 poin.");
    Pastikan(hasilBenar.UmpanBalik.Contains($"Langkah {langkahSalah.NomorLangkah - 1}"), "Umpan balik harus menyebut nomor langkah salah.");
    Pastikan(hasilBenar.UmpanBalik.Contains(soal.Penjelasan), "Umpan balik harus memuat penjelasan matematis.");

    var hasilSalah = mode.EvaluasiJawaban(soal, langkahBenar.NomorLangkah.ToString());
    Pastikan(!hasilSalah.Benar && hasilSalah.PoinDiperoleh == 0, "Jawaban salah harus dapat 0 poin.");
    Pastikan(hasilSalah.UmpanBalik.Contains($"Langkah {Math.Max(1, langkahBenar.NomorLangkah - 1)}"), "Umpan balik harus menyebut langkah yang dipilih.");
    Pastikan(hasilSalah.UmpanBalik.Contains($"Langkah {langkahSalah.NomorLangkah - 1}"), "Umpan balik harus menunjukkan letak langkah salah.");
});

Uji("DetektifPersamaan_ValidasiInputDanToString", () =>
{
    var mode = new DetektifPersamaan(new SumberAcakDeterministik(5));
    var soal = mode.BuatSoalAcak(TingkatKesulitan.Mudah);

    Pastikan(mode.ToString().Contains("DetektifPersamaan"), "ToString harus memuat nama kelas/mode.");
    PastikanMelempar<ArgumentNullException>(() => mode.EvaluasiJawaban(null!, "1"), "Soal null harus ditolak.");
    PastikanMelempar<JawabanDetektifTidakValidException>(() => mode.EvaluasiJawaban(soal, " "), "Jawaban kosong harus ditolak.");
    PastikanMelempar<JawabanDetektifTidakValidException>(() => mode.EvaluasiJawaban(soal, "abc"), "Jawaban non-angka harus ditolak.");
    PastikanMelempar<JawabanDetektifTidakValidException>(() => mode.EvaluasiJawaban(soal, "0"), "Langkah <= 0 harus ditolak.");
    PastikanMelempar<JawabanDetektifTidakValidException>(() => mode.EvaluasiJawaban(soal, (soal.Langkah.Count + 1).ToString()), "Langkah di luar rentang harus ditolak.");
    PastikanMelempar<ArgumentOutOfRangeException>(() => mode.BuatSoalAcak((TingkatKesulitan)99), "Level tidak valid harus ditolak.");
});

Uji("Integrasi_PengelolaSesi_DenganDetektifPersamaan_DanLewatiSoal", () =>
{
    var mode = new DetektifPersamaan(new SumberAcakDeterministik(2026));
    var sesi = new PengelolaSesi(mode, TingkatKesulitan.Sulit, jumlahSoal: 2);
    sesi.MulaiSesi();

    var soalAwal = sesi.SoalSaatIni!;
    sesi.LewatiSoal();
    Pastikan(sesi.JumlahSoalDijawab == 0 && !sesi.SesiSelesai, "LewatiSoal tidak boleh menambah JumlahSoalDijawab.");
    Pastikan(sesi.SoalSaatIni is not null && sesi.SoalSaatIni.Id != soalAwal.Id, "LewatiSoal harus mengganti soal aktif.");

    var salah1 = sesi.SoalSaatIni!.Langkah.Single(l => l.AdalahSalah);
    var hasil1 = sesi.KirimJawaban(salah1.NomorLangkah.ToString());
    Pastikan(hasil1.Benar && hasil1.PoinDiperoleh == 30, "Jawaban benar Sulit harus 30 poin.");

    var benar2 = sesi.SoalSaatIni!.Langkah.First(l => !l.AdalahSalah);
    var hasil2 = sesi.KirimJawaban(benar2.NomorLangkah.ToString());
    Pastikan(!hasil2.Benar && hasil2.PoinDiperoleh == 0, "Jawaban salah harus 0 poin.");

    Pastikan(sesi.SesiSelesai && sesi.JumlahSoalDijawab == 2 && sesi.JumlahBenar == 1 && sesi.SkorSesi == 30,
        "Ringkasan akhir PengelolaSesi dengan DetektifPersamaan tidak sesuai.");
});

// Pengujian HasilSesi, DataProgres, dan ProgresBelajar

Uji("HasilSesi_HitungKetelitianPersen", () =>
{
    var tanggal = new DateTime(2026, 12, 7);

    var delapanDariSepuluh = new HasilSesi("Dummy", TingkatKesulitan.Mudah, 80, 8, 10, tanggal);
    var nolDariSepuluh = new HasilSesi("Dummy", TingkatKesulitan.Mudah, 0, 0, 10, tanggal);
    var semuaBenar = new HasilSesi("Dummy", TingkatKesulitan.Mudah, 100, 10, 10, tanggal);
    var tigaDariTujuh = new HasilSesi("Dummy", TingkatKesulitan.Mudah, 30, 3, 7, tanggal);

    Pastikan(Dekat(delapanDariSepuluh.HitungKetelitianPersen(), 80.0), "8 dari 10 harus 80%.");
    Pastikan(Dekat(nolDariSepuluh.HitungKetelitianPersen(), 0.0), "0 dari 10 harus 0%.");
    Pastikan(Dekat(semuaBenar.HitungKetelitianPersen(), 100.0), "10 dari 10 harus 100%.");
    Pastikan(Dekat(tigaDariTujuh.HitungKetelitianPersen(), 42.857142857), "3 dari 7 harus sekitar 42,857%.");
});

Uji("HasilSesi_ValidasiKonstruktor", () =>
{
    var tanggal = new DateTime(2026, 12, 7);

    PastikanMelempar<ArgumentException>(() => new HasilSesi(" ", TingkatKesulitan.Mudah, 10, 1, 2, tanggal), "nama mode kosong");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new HasilSesi("Dummy", (TingkatKesulitan)99, 10, 1, 2, tanggal), "level tidak valid");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new HasilSesi("Dummy", TingkatKesulitan.Mudah, -1, 1, 2, tanggal), "skor negatif");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new HasilSesi("Dummy", TingkatKesulitan.Mudah, 10, 0, 0, tanggal), "total soal nol");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new HasilSesi("Dummy", TingkatKesulitan.Mudah, 10, 11, 10, tanggal), "jumlah benar melebihi total soal");
    PastikanMelempar<ArgumentOutOfRangeException>(() => new HasilSesi("Dummy", TingkatKesulitan.Mudah, 10, -1, 10, tanggal), "jumlah benar negatif");
});

Uji("DataProgres_KeadaanAwalDanTolakNull", () =>
{
    var data = new DataProgres();
    Pastikan(data.TotalSkor == 0 && data.TotalBintang == 0, "Total awal harus 0.");
    Pastikan(data.LevelSelesai.Count == 0 && data.RiwayatSesi.Count == 0, "Daftar awal harus kosong.");
    PastikanMelempar<ArgumentNullException>(() => data.TambahHasilSesi(null!), "hasil null harus ditolak.");
});

Uji("ProgresBelajar_KonstruktorTolakNull", () =>
{
    PastikanMelempar<ArgumentNullException>(() => new ProgresBelajar(null!), "penyimpanan null harus ditolak.");
});

Uji("ProgresBelajar_MuatKosongMenjadiProgresAwal", () =>
{
    var progres = new ProgresBelajar(new PenyimpananMemori());
    int jumlahEvent = 0;
    progres.ProgresBerubah += (_, _) => jumlahEvent++;

    progres.MuatProgres();

    Pastikan(progres.Data.RiwayatSesi.Count == 0 && progres.Data.TotalSkor == 0, "Pemakaian pertama harus menghasilkan progres kosong.");
    Pastikan(jumlahEvent == 1, "Event ProgresBerubah harus terpicu satu kali.");
});

Uji("ProgresBelajar_DataKorupMelemparExceptionKhusus", () =>
{
    var isiKorup = new[]
    {
        "bukan json",
        "null",
        "[{\"NamaMode\":\"Dummy\",\"Level\":0,\"Skor\":10,\"JumlahBenar\":5,\"TotalSoal\":2,\"TanggalSelesai\":\"2026-12-07T00:00:00\"}]"
    };

    foreach (var isi in isiKorup)
    {
        var penyimpanan = new PenyimpananMemori();
        penyimpanan.Simpan("progres", isi);
        var progres = new ProgresBelajar(penyimpanan);
        PastikanMelempar<DataProgresTidakValidException>(() => progres.MuatProgres(), $"isi korup harus ditolak: {isi}");
    }
});

Uji("HasilSesi_HitungBintang", () =>
{
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 10, 10).HitungBintang() == 3, "100% harus 3 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 9, 10).HitungBintang() == 2, "90% harus 2 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 6, 10).HitungBintang() == 2, "60% harus 2 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 5, 10).HitungBintang() == 1, "tepat 50% harus 1 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 4, 7).HitungBintang() == 2, "57,1% harus 2 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 3, 7).HitungBintang() == 1, "42,9% harus 1 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 1, 2).HitungBintang() == 1, "1 dari 2 (50%) harus 1 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 1, 10).HitungBintang() == 1, "1 dari 10 harus 1 bintang.");
    Pastikan(Buat(TingkatKesulitan.Mudah, 0, 0, 10).HitungBintang() == 0, "0 benar harus 0 bintang.");
});

Uji("DataProgres_TambahHasilSesi_TotalDanRiwayat", () =>
{
    var data = new DataProgres();
    data.TambahHasilSesi(Buat(TingkatKesulitan.Mudah, 850, 8, 10));
    data.TambahHasilSesi(Buat(TingkatKesulitan.Mudah, 600, 5, 10));

    Pastikan(data.TotalSkor == 1450, "850 + 600 harus 1450.");
    Pastikan(data.TotalBintang == 3, "2 bintang + 1 bintang harus 3.");
    Pastikan(data.RiwayatSesi.Count == 2, "Riwayat harus berisi 2 sesi.");
});

Uji("DataProgres_LevelSelesaiDijumlahkanLintasSesi", () =>
{
    var data = new DataProgres();

    data.TambahHasilSesi(Buat(TingkatKesulitan.Mudah, 100, 6, 10));
    Pastikan(data.HitungSoalBenar(TingkatKesulitan.Mudah) == 6, "Total benar Mudah harus 6.");
    Pastikan(data.LevelSelesai.Count == 0, "6 benar belum cukup untuk Mudah.");

    data.TambahHasilSesi(Buat(TingkatKesulitan.Sedang, 100, 4, 10));
    Pastikan(data.LevelSelesai.Count == 0, "Soal benar di Sedang tidak boleh ikut dihitung ke Mudah.");

    data.TambahHasilSesi(Buat(TingkatKesulitan.Mudah, 100, 4, 10));
    Pastikan(data.LevelSelesai.Count == 1 && data.LevelSelesai[0] == TingkatKesulitan.Mudah, "6 + 4 benar di Mudah harus menyelesaikan Mudah.");

    data.TambahHasilSesi(Buat(TingkatKesulitan.Mudah, 100, 5, 10));
    Pastikan(data.LevelSelesai.Count == 1, "Level yang sama tidak boleh tercatat dua kali.");
});

Uji("DataProgres_TargetSoalBenarPerLevel", () =>
{
    Pastikan(DataProgres.TargetSoalBenar(TingkatKesulitan.Mudah) == 10, "Mudah = 10");
    Pastikan(DataProgres.TargetSoalBenar(TingkatKesulitan.Sedang) == 20, "Sedang = 20");
    Pastikan(DataProgres.TargetSoalBenar(TingkatKesulitan.Sulit) == 30, "Sulit = 30");
    PastikanMelempar<ArgumentOutOfRangeException>(() => DataProgres.TargetSoalBenar((TingkatKesulitan)99), "level tidak valid");
});

Uji("ProgresBelajar_SimpanLaluMuatUlangSama", () =>
{
    var penyimpanan = new PenyimpananMemori();
    var awal = new ProgresBelajar(penyimpanan);
    int jumlahEvent = 0;
    awal.ProgresBerubah += (_, _) => jumlahEvent++;

    awal.CatatHasilSesi(Buat(TingkatKesulitan.Mudah, 850, 8, 10));
    awal.CatatHasilSesi(Buat(TingkatKesulitan.Mudah, 600, 5, 10));
    Pastikan(jumlahEvent == 2, "Event harus terpicu sekali per sesi yang dicatat.");

    var baru = new ProgresBelajar(penyimpanan);
    baru.MuatProgres();

    Pastikan(baru.Data.RiwayatSesi.Count == 2, "Riwayat harus pulih 2 sesi.");
    Pastikan(baru.Data.TotalSkor == 1450, "Total skor harus pulih 1450.");
    Pastikan(baru.Data.TotalBintang == 3, "Total bintang harus pulih 3.");
    Pastikan(baru.Data.LevelSelesai.Count == 1 && baru.Data.LevelSelesai[0] == TingkatKesulitan.Mudah, "Level selesai harus pulih.");
    Pastikan(baru.Data.RiwayatSesi[0].TanggalSelesai == new DateTime(2026, 12, 7), "Tanggal harus pulih sama.");
});

// Pengujian EquationSolver

Uji("EquationSolver_BuatSoalAcakSemuaLevel_ValidDanVariasiPosisiX", () =>
{
    var mode = new EquationSolver(new SumberAcakDeterministik(2026));

    foreach (var level in new[] { TingkatKesulitan.Mudah, TingkatKesulitan.Sedang, TingkatKesulitan.Sulit })
    {
        bool adaXDiKiri = false;
        bool adaXDiKanan = false;

        for (int i = 0; i < 30; i++)
        {
            var soal = mode.BuatSoalAcak(level);
            Pastikan(soal.Level == level, $"Level soal harus {level}.");
            Pastikan(soal.Langkah.Count >= 3, $"Jumlah langkah {level} minimal 3.");
            Pastikan(soal.Langkah.All(l => !l.AdalahSalah), "Langkah EquationSolver tidak boleh bertanda salah.");

            for (int idx = 0; idx < soal.Langkah.Count; idx++)
                Pastikan(soal.Langkah[idx].NomorLangkah == idx + 1, "Nomor langkah harus urut 1..N.");

            string[] ruas = soal.Langkah[0].Ekspresi.Split('=');
            Pastikan(ruas.Length == 2, "Persamaan awal harus memuat tepat satu '='.");
            if (ruas[0].Contains('x', StringComparison.OrdinalIgnoreCase)) adaXDiKiri = true;
            if (ruas[1].Contains('x', StringComparison.OrdinalIgnoreCase)) adaXDiKanan = true;

            Pastikan(
                mode.ValidasiLangkahPindahRuas(soal.Langkah[0].Ekspresi, $"x = {soal.NilaiVariabelBenar}"),
                $"Solusi x = {soal.NilaiVariabelBenar} harus valid untuk '{soal.Langkah[0].Ekspresi}'.");

            if (level == TingkatKesulitan.Sulit && soal.Langkah[0].Ekspresi.Contains(") / "))
            {
                string penyebut = soal.Langkah[0].Ekspresi.Split(") / ")[1].Split(' ')[0];
                Pastikan(
                    mode.ValidasiLangkahPindahRuas(soal.Langkah[0].Ekspresi, $"* {penyebut}"),
                    $"Mengalikan dengan penyebut {penyebut} pada '{soal.Langkah[0].Ekspresi}' harus valid.");
            }
        }

        Pastikan(adaXDiKiri && adaXDiKanan, $"Level {level} harus memvariasikan posisi x di ruas kiri dan kanan.");
    }
});

Uji("EquationSolver_ValidasiDanTerapkanLangkahPindahRuas", () =>
{
    var mode = new EquationSolver(new SumberAcakDeterministik(15));

    Pastikan(mode.ValidasiLangkahPindahRuas("2x + 3 = 11", "- 3"), "Kurangi 3 pada 2x + 3 = 11 harus valid.");
    Pastikan(!mode.ValidasiLangkahPindahRuas("2x + 3 = 11", "+ 3"), "Tambah 3 pada 2x + 3 = 11 tidak menyederhanakan.");
    Pastikan(mode.ValidasiLangkahPindahRuas("2x = 8", "/ 2"), "Bagi 2 pada 2x = 8 harus valid.");
    Pastikan(!mode.ValidasiLangkahPindahRuas("2x = 8", "/ 4"), "Bagi 4 menghasilkan pecahan sehingga tidak valid.");
    Pastikan(mode.ValidasiLangkahPindahRuas("11 = 2x + 3", "kurangi 3"), "Operasi kata pada x di kanan harus valid.");
    Pastikan(mode.ValidasiLangkahPindahRuas("3x - 4 = 2x + 5", "- 2x"), "Kurangi 2x pada variabel dua ruas harus valid.");
    Pastikan(mode.ValidasiLangkahPindahRuas("x/3 = 3", "* 3"), "Kali 3 untuk menghilangkan penyebut harus valid.");
    Pastikan(mode.ValidasiLangkahPindahRuas("2x + 3 = 11", "2x = 11 - 3"), "Kandidat persamaan setara harus valid.");
    Pastikan(!mode.ValidasiLangkahPindahRuas("2x + 3 = 11", "2x = 11 + 3"), "Kandidat lupa ubah tanda harus ditolak.");
    Pastikan(mode.ValidasiLangkahPindahRuas("2x = 11 - 3", "2x = 8"), "Penyederhanaan aritmetika harus valid.");
    Pastikan(mode.ValidasiLangkahPindahRuas("2x = 11 - 3", "8 = 2x"), "Penyederhanaan disertai tukar ruas harus valid.");
    Pastikan(mode.ValidasiLangkahPindahRuas("4 = x", "x = 4"), "Tukar ruas akhir 4 = x menjadi x = 4 harus valid.");
    Pastikan(!mode.ValidasiLangkahPindahRuas("2x = 8", "4 + 4 = 2x"), "Tukar ruas yang belum sederhana harus ditolak.");
    Pastikan(!mode.ValidasiLangkahPindahRuas("x = 4", "- 4"), "Persamaan yang sudah selesai tidak perlu dikurangi 4.");

    Pastikan(mode.TerapkanLangkahPindahRuas("2x + 3 = 11", "- 3") == "2x = 8", "Hasil - 3 harus 2x = 8.");
    Pastikan(mode.TerapkanLangkahPindahRuas("2x = 8", "bagi 2") == "x = 4", "Hasil bagi 2 harus x = 4.");

    PastikanMelempar<JawabanEquationSolverTidakValidException>(
        () => mode.ValidasiLangkahPindahRuas("", "- 3"),
        "Ekspresi kosong harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(
        () => mode.ValidasiLangkahPindahRuas("3x - 4 = 2x + 5", "- 2x + 4"),
        "Operasi multi-suku harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(
        () => mode.ValidasiLangkahPindahRuas("2x = 8", "/ 0"),
        "Pembagian nol harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(
        () => mode.ValidasiLangkahPindahRuas("2x = 8", "bagi 0"),
        "Kata bagi 0 harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(
        () => mode.TerapkanLangkahPindahRuas("2x + 3 = 11", "+ 3"),
        "TerapkanLangkahPindahRuas dengan langkah tidak membantu harus melempar exception.");
});

Uji("EquationSolver_EvaluasiJawaban_BenarSalahDanValidasi", () =>
{
    var mode = new EquationSolver(new SumberAcakDeterministik(77));
    var soal = mode.BuatSoalAcak(TingkatKesulitan.Sedang);

    var hasilBenar = mode.EvaluasiJawaban(soal, soal.NilaiVariabelBenar.ToString());
    Pastikan(hasilBenar.Benar && hasilBenar.PoinDiperoleh == 20, "Jawaban benar Sedang harus dapat 20 poin.");
    Pastikan(hasilBenar.UmpanBalik.Contains(soal.Penjelasan), "Umpan balik harus memuat penjelasan matematis.");

    var hasilFormatPersamaan = mode.EvaluasiJawaban(soal, $"x = {soal.NilaiVariabelBenar}");
    Pastikan(hasilFormatPersamaan.Benar && hasilFormatPersamaan.PoinDiperoleh == 20, "Format x = nilai harus diterima.");

    var hasilFormatTerbalik = mode.EvaluasiJawaban(soal, $"{soal.NilaiVariabelBenar} = x");
    Pastikan(hasilFormatTerbalik.Benar && hasilFormatTerbalik.PoinDiperoleh == 20, "Format nilai = x harus diterima.");

    int jawabanSalahAngka = soal.NilaiVariabelBenar + 2;
    var hasilSalah = mode.EvaluasiJawaban(soal, jawabanSalahAngka.ToString());
    Pastikan(!hasilSalah.Benar && hasilSalah.PoinDiperoleh == 0, "Jawaban salah harus dapat 0 poin.");
    Pastikan(hasilSalah.UmpanBalik.Contains(soal.NilaiVariabelBenar.ToString()), "Umpan balik salah harus menyebut nilai benar.");
    Pastikan(hasilSalah.UmpanBalik.Contains(soal.Penjelasan), "Umpan balik salah harus memuat penjelasan.");

    // Uji penalti -5 per kesalahan langkah pada EquationSolver (minimal 0)
    var soalMudah = mode.BuatSoalAcak(TingkatKesulitan.Mudah);
    var blokSalah = new BlokPersamaan(JenisBlokPersamaan.SukuKonstanta, "+ 1", "+ 1", 1);
    mode.ProsesPindahSuku("x + 1 = 3", blokSalah, dariRuasKiri: true, pilihTambah: true);
    Pastikan(mode.JumlahKesalahanLangkah == 1, "Kesalahan tanda harus menambah JumlahKesalahanLangkah.");
    var hasilPenalti = mode.EvaluasiJawaban(soalMudah, soalMudah.NilaiVariabelBenar.ToString());
    Pastikan(hasilPenalti.Benar && hasilPenalti.PoinDiperoleh == 5, "Level Mudah (10) dengan 1 kesalahan (-5) harus memperoleh 5 poin.");
    Pastikan(mode.JumlahKesalahanLangkah == 0, "Setelah EvaluasiJawaban, penghitung kesalahan harus di-reset.");

    var soalMudah2 = mode.BuatSoalAcak(TingkatKesulitan.Mudah);
    for (int k = 0; k < 3; k++)
        mode.ProsesPindahSuku("x + 1 = 3", blokSalah, dariRuasKiri: true, pilihTambah: true);
    var hasilBatasNol = mode.EvaluasiJawaban(soalMudah2, soalMudah2.NilaiVariabelBenar.ToString());
    Pastikan(hasilBatasNol.Benar && hasilBatasNol.PoinDiperoleh == 0, "Penalti melebihi poin dasar harus berhenti di 0.");

    Pastikan(mode.ToString().Contains("EquationSolver"), "ToString harus memuat nama kelas.");
    PastikanMelempar<ArgumentNullException>(() => mode.EvaluasiJawaban(null!, "1"), "Soal null harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(() => mode.EvaluasiJawaban(soal, " "), "Jawaban kosong harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(() => mode.EvaluasiJawaban(soal, "abc"), "Jawaban non-angka harus ditolak.");
    PastikanMelempar<JawabanEquationSolverTidakValidException>(() => mode.EvaluasiJawaban(soal, "x = 999999999999"), "Nilai x di luar rentang int harus ditolak.");
    PastikanMelempar<ArgumentOutOfRangeException>(() => mode.BuatSoalAcak((TingkatKesulitan)99), "Level invalid harus ditolak.");
});

Uji("Integrasi_PengelolaSesi_DenganEquationSolver", () =>
{
    var mode = new EquationSolver(new SumberAcakDeterministik(99));
    var sesi = new PengelolaSesi(mode, TingkatKesulitan.Sulit, jumlahSoal: 2);
    sesi.MulaiSesi();

    var soalAwal = sesi.SoalSaatIni!;
    sesi.LewatiSoal();
    Pastikan(sesi.JumlahSoalDijawab == 0 && !sesi.SesiSelesai, "LewatiSoal tidak boleh menambah jumlah dijawab.");
    Pastikan(sesi.SoalSaatIni is not null && sesi.SoalSaatIni.Id != soalAwal.Id, "LewatiSoal harus mengganti soal.");

    var hasil1 = sesi.KirimJawaban(sesi.SoalSaatIni!.NilaiVariabelBenar.ToString());
    Pastikan(hasil1.Benar && hasil1.PoinDiperoleh == 30, "Jawaban benar Sulit harus 30 poin.");

    var hasil2 = sesi.KirimJawaban((sesi.SoalSaatIni!.NilaiVariabelBenar + 5).ToString());
    Pastikan(!hasil2.Benar && hasil2.PoinDiperoleh == 0, "Jawaban salah harus 0 poin.");

    Pastikan(sesi.SesiSelesai && sesi.JumlahSoalDijawab == 2 && sesi.JumlahBenar == 1 && sesi.SkorSesi == 30,
        "Ringkasan akhir PengelolaSesi dengan EquationSolver harus sesuai.");
});

Uji("EquationSolver_DragAndDrop_PindahSukuFaktorDanBukaKurung", () =>
{
    var solver = new EquationSolver(new SumberAcakDeterministik(42));

    var keadaan = solver.UraiKeadaanPersamaan("2x + 3 = 11");
    Pastikan(keadaan.RuasKiri.Count == 2 && keadaan.RuasKanan.Count == 1 && !keadaan.SudahSelesai, "Harus terurai 2 blok kiri dan 1 blok kanan.");

    var blokKonstanta = keadaan.RuasKiri[1];
    var salahTanda = solver.ProsesPindahSuku("2x + 3 = 11", blokKonstanta, dariRuasKiri: true, pilihTambah: true);
    Pastikan(!salahTanda.Berhasil && salahTanda.UmpanBalik.Contains("negatif (-)"), "Memilih tanda tetap + harus memberi umpan balik edukatif.");

    var salahOperasiSuku = solver.ProsesPindahKomponen("2x + 3 = 11", blokKonstanta, dariRuasKiri: true, adalahFaktor: false, operasi: '*');
    Pastikan(!salahOperasiSuku.Berhasil && salahOperasiSuku.UmpanBalik.Contains("pengurangan (-)"), "Memilih kali pada suku penjumlahan harus ditolak.");

    var pindahKonstanta = solver.ProsesPindahKomponen("2x + 3 = 11", blokKonstanta, dariRuasKiri: true, adalahFaktor: false, operasi: '-');
    Pastikan(pindahKonstanta.Berhasil && pindahKonstanta.PersamaanBaru == "2x = 11 - 3" && pindahKonstanta.TugasBerikutnya is not null,
        "2x + 3 = 11 pindah +3 tidak boleh auto-hitung; harus menghasilkan 2x = 11 - 3 dengan tugas hitungan.");
    var hitungKonstanta = solver.SelesaikanTugasPenyederhanaan(pindahKonstanta.TugasBerikutnya!, "8");
    Pastikan(hitungKonstanta.Berhasil && hitungKonstanta.PersamaanBaru == "2x = 8", "Hitung 11 - 3 = 8 harus menghasilkan 2x = 8.");

    var keadaanFaktor = solver.UraiKeadaanPersamaan("2x = 8");
    var blokKoef = keadaanFaktor.RuasKiri[0];
    Pastikan(blokKoef.PunyaFaktorDiseret && !blokKoef.FaktorAdalahPembagi && blokKoef.NilaiFaktorDiseret == 2, "2x tunggal harus punya faktor 2.");

    var salahFaktor = solver.ProsesPindahFaktor("2x = 8", blokKoef, pilihKali: true);
    Pastikan(!salahFaktor.Berhasil && salahFaktor.UmpanBalik.Contains("pembagian"), "Memilih kali pada koefisien harus ditolak dengan penjelasan.");

    var salahOperasiFaktor = solver.ProsesPindahKomponen("2x = 8", blokKoef, dariRuasKiri: true, adalahFaktor: true, operasi: '+');
    Pastikan(!salahOperasiFaktor.Berhasil && salahOperasiFaktor.UmpanBalik.Contains("pembagian"), "Memilih tambah pada faktor koefisien harus ditolak.");

    var bagiKoef = solver.ProsesPindahKomponen("2x = 8", blokKoef, dariRuasKiri: true, adalahFaktor: true, operasi: '/');
    Pastikan(bagiKoef.Berhasil && bagiKoef.PersamaanBaru == "x = 8 / 2" && bagiKoef.TugasBerikutnya is not null,
        "2x = 8 dibagi 2 harus menghasilkan x = 8 / 2 dengan tugas hitungan.");
    var hitungBagi = solver.SelesaikanTugasPenyederhanaan(bagiKoef.TugasBerikutnya!, "4");
    Pastikan(hitungBagi.Berhasil && hitungBagi.PersamaanBaru == "x = 4", "Hitung 8 / 2 = 4 harus menghasilkan x = 4.");

    var akhir = solver.UraiKeadaanPersamaan("x = 4");
    Pastikan(akhir.SudahSelesai && akhir.NilaiSolusi == 4, "x = 4 harus terdeteksi selesai dengan solusi 4.");

    var keadaanKurung = solver.UraiKeadaanPersamaan("3(x + 2) - x = 14");
    var blokKurung = keadaanKurung.RuasKiri[0];
    Pastikan(blokKurung.BisaBukaKurung && blokKurung.NilaiFaktorDiseret == 3 && blokKurung.SukuDalamKurung.Count == 2,
        "3(x + 2) harus terurai dengan pengali 3 dan 2 suku dalam kurung.");
    var mulaiDistribusi = solver.MulaiDistribusiKurung("3(x + 2) - x = 14", blokKurung, dariRuasKiri: true);
    Pastikan(mulaiDistribusi.Berhasil && mulaiDistribusi.TugasBerikutnya is not null, "MulaiDistribusiKurung harus memunculkan tugas 2 perkalian.");
    var salahDist = solver.SelesaikanTugasPenyederhanaan(mulaiDistribusi.TugasBerikutnya!, "3x", "2");
    Pastikan(!salahDist.Berhasil && solver.JumlahKesalahanLangkah > 0, "Lupa mengalikan konstanta dalam kurung harus ditolak dan kena penalti.");
    var selesaiDist = solver.SelesaikanTugasPenyederhanaan(mulaiDistribusi.TugasBerikutnya!, "3x", "6");
    Pastikan(selesaiDist.Berhasil && selesaiDist.PersamaanBaru == "3x + 6 - x = 14" && selesaiDist.TugasBerikutnya is not null,
        "Hasil distribusi harus menjadi 3x + 6 - x = 14 lalu meminta gabung suku sejenis.");
    var gabungVar = solver.SelesaikanTugasPenyederhanaan(selesaiDist.TugasBerikutnya!, "2x");
    Pastikan(gabungVar.Berhasil && gabungVar.PersamaanBaru == "2x + 6 = 14", "Gabung 3x - x harus menghasilkan 2x + 6 = 14.");

    var keadaanPecahan = solver.UraiKeadaanPersamaan("(5x + 1) / 3 = x + 3");
    var blokPecahan = keadaanPecahan.RuasKiri[0];
    Pastikan(blokPecahan.PunyaFaktorDiseret && blokPecahan.FaktorAdalahPembagi && blokPecahan.NilaiFaktorDiseret == 3, "Pecahan majemuk harus punya penyebut 3.");
    Pastikan(blokPecahan.SukuPembilang.Count == 2 && blokPecahan.SukuPembilang[0].TeksTampil == "5x" && blokPecahan.SukuPembilang[1].TeksTampil == "+ 1",
        "Pembilang (5x + 1)/3 harus terurai menjadi objek terpisah '5x' dan '+ 1'.");

    var keadaanXPlus4 = solver.UraiKeadaanPersamaan("(x + 4) / 5 = 3");
    var blokXPlus4 = keadaanXPlus4.RuasKiri[0];
    Pastikan(blokXPlus4.Penyebut == 5 && blokXPlus4.SukuPembilang.Count == 2 && blokXPlus4.SukuPembilang[0].TeksTampil == "x" && blokXPlus4.SukuPembilang[1].TeksTampil == "+ 4",
        "(x + 4)/5 harus memisahkan x, + 4, dan penyebut 5.");

    var keadaanPecahanSederhana = solver.UraiKeadaanPersamaan("x/4 + 2 = 5");
    Pastikan(keadaanPecahanSederhana.RuasKiri[0].Penyebut == 4 && keadaanPecahanSederhana.RuasKiri[0].SukuPembilang.Count == 1 && keadaanPecahanSederhana.RuasKiri[0].SukuPembilang[0].TeksTampil == "x",
        "x/4 harus memisahkan pembilang x dan penyebut 4.");

    var kaliPenyebut = solver.ProsesPindahFaktor("(5x + 1) / 3 = x + 3", blokPecahan, pilihKali: true);
    Pastikan(kaliPenyebut.Berhasil && kaliPenyebut.PersamaanBaru == "5x + 1 = 3(x + 3)",
        "Kali 3 harus membentuk grouping 5x + 1 = 3(x + 3).");

    var keadaanNegatif = solver.UraiKeadaanPersamaan("-x = -4");
    var blokNegatif = keadaanNegatif.RuasKiri[0];
    var kaliMinSatu = solver.ProsesPindahFaktor("-x = -4", blokNegatif, pilihKali: true);
    var hasilMinSatu = solver.SelesaikanTugasPenyederhanaan(kaliMinSatu.TugasBerikutnya!, "4");
    Pastikan(hasilMinSatu.Berhasil && hasilMinSatu.PersamaanBaru == "x = 4", "Koefisien -1 harus dapat diselesaikan menjadi x = 4.");
});

Uji("EquationSolver_DragAndDrop_SemuaSoalTerselesaikanBertahap", () =>
{
    var solver = new EquationSolver(new SumberAcakDeterministik(2026));

    static string SelesaikanJikaAdaTugas(EquationSolver s, HasilAksiPindahRuas aksi)
    {
        var saatIni = aksi;
        while (saatIni.TugasBerikutnya is not null)
        {
            var t = saatIni.TugasBerikutnya;
            if (t.Jenis == JenisTugasPenyederhanaan.HitungKonstanta)
                saatIni = s.SelesaikanTugasPenyederhanaan(t, t.TargetNilaiPertama.ToString());
            else if (t.Jenis == JenisTugasPenyederhanaan.SederhanakanVariabel)
                saatIni = s.SelesaikanTugasPenyederhanaan(t, t.TargetNilaiPertama == 1 ? "x" : $"{t.TargetNilaiPertama}x");
            else
                saatIni = s.SelesaikanTugasPenyederhanaan(t, t.TargetNilaiPertama == 1 ? "x" : $"{t.TargetNilaiPertama}x", t.TargetNilaiKedua.ToString());
        }
        return saatIni.PersamaanBaru;
    }

    foreach (var level in new[] { TingkatKesulitan.Mudah, TingkatKesulitan.Sedang, TingkatKesulitan.Sulit })
    {
        for (int i = 0; i < 30; i++)
        {
            var soal = solver.BuatSoalAcak(level);
            string saatIni = soal.Langkah[0].Ekspresi;
            KeadaanPersamaan k = solver.UraiKeadaanPersamaan(saatIni);

            for (int langkah = 0; langkah < 12 && !k.SudahSelesai; langkah++)
            {
                HasilAksiPindahRuas aksi;
                if (k.RuasKiri.Any(b => b.BisaBukaKurung))
                {
                    aksi = solver.MulaiDistribusiKurung(saatIni, k.RuasKiri.First(b => b.BisaBukaKurung), dariRuasKiri: true);
                }
                else if (k.RuasKanan.Any(b => b.BisaBukaKurung))
                {
                    aksi = solver.MulaiDistribusiKurung(saatIni, k.RuasKanan.First(b => b.BisaBukaKurung), dariRuasKiri: false);
                }
                else if (k.RuasKiri.Count == 1 && k.RuasKiri[0].Jenis == JenisBlokPersamaan.PecahanMajemuk)
                {
                    aksi = solver.ProsesPindahFaktor(saatIni, k.RuasKiri[0], pilihKali: true);
                }
                else if (k.RuasKanan.Count == 1 && k.RuasKanan[0].Jenis == JenisBlokPersamaan.PecahanMajemuk)
                {
                    aksi = solver.ProsesPindahFaktor(saatIni, k.RuasKanan[0], pilihKali: true);
                }
                else if (k.RuasKiri.Any(b => b.Jenis == JenisBlokPersamaan.SukuVariabel)
                      && k.RuasKanan.Any(b => b.Jenis == JenisBlokPersamaan.SukuVariabel))
                {
                    var varKanan = k.RuasKanan.First(b => b.Jenis == JenisBlokPersamaan.SukuVariabel);
                    bool tambah = varKanan.KoefisienAtauNilai < 0;
                    aksi = solver.ProsesPindahSuku(saatIni, varKanan, dariRuasKiri: false, pilihTambah: tambah);
                }
                else if (k.RuasKiri.Any(b => b.Jenis == JenisBlokPersamaan.SukuVariabel)
                      && k.RuasKiri.Any(b => b.Jenis == JenisBlokPersamaan.SukuKonstanta))
                {
                    var konKiri = k.RuasKiri.First(b => b.Jenis == JenisBlokPersamaan.SukuKonstanta);
                    bool tambah = konKiri.KoefisienAtauNilai < 0;
                    aksi = solver.ProsesPindahSuku(saatIni, konKiri, dariRuasKiri: true, pilihTambah: tambah);
                }
                else if (k.RuasKanan.Any(b => b.Jenis == JenisBlokPersamaan.SukuVariabel)
                      && k.RuasKanan.Any(b => b.Jenis == JenisBlokPersamaan.SukuKonstanta))
                {
                    var konKanan = k.RuasKanan.First(b => b.Jenis == JenisBlokPersamaan.SukuKonstanta);
                    bool tambah = konKanan.KoefisienAtauNilai < 0;
                    aksi = solver.ProsesPindahSuku(saatIni, konKanan, dariRuasKiri: false, pilihTambah: tambah);
                }
                else if (k.RuasKiri.Count == 1 && k.RuasKiri[0].PunyaFaktorDiseret)
                {
                    var blok = k.RuasKiri[0];
                    aksi = solver.ProsesPindahFaktor(saatIni, blok, pilihKali: blok.FaktorAdalahPembagi);
                }
                else if (k.RuasKanan.Count == 1 && k.RuasKanan[0].PunyaFaktorDiseret)
                {
                    var blok = k.RuasKanan[0];
                    aksi = solver.ProsesPindahFaktor(saatIni, blok, pilihKali: blok.FaktorAdalahPembagi);
                }
                else
                {
                    throw new InvalidOperationException($"Tidak ada langkah drag-and-drop lanjutan untuk '{saatIni}'.");
                }

                saatIni = SelesaikanJikaAdaTugas(solver, aksi);
                k = solver.UraiKeadaanPersamaan(saatIni);
            }

            Pastikan(k.SudahSelesai && k.NilaiSolusi == soal.NilaiVariabelBenar,
                $"Soal '{soal.Langkah[0].Ekspresi}' harus selesai dengan x = {soal.NilaiVariabelBenar} (akhir: '{saatIni}').");
        }
    }
});

Uji("ProgresBelajar_EventProgresBerubahTerpicu", () =>
{
    var progres = new ProgresBelajar(new PenyimpananMemori());
    int jumlahEvent = 0;
    DataProgres? dataTerakhir = null;

    progres.ProgresBerubah += (_, e) =>
    {
        jumlahEvent++;
        dataTerakhir = e.Progres;
    };

    progres.MuatProgres();
    Pastikan(jumlahEvent == 1 && dataTerakhir is not null && dataTerakhir.TotalSkor == 0,
        "Event ProgresBerubah harus terpicu saat MuatProgres.");

    progres.CatatHasilSesi(Buat(TingkatKesulitan.Mudah, 40, 4, 4));
    Pastikan(jumlahEvent == 2 && dataTerakhir!.TotalSkor == 40,
        "Event ProgresBerubah harus terpicu saat CatatHasilSesi.");
});

Uji("PengelolaSesi_KonstruktorBerantaiDanIDisposable", () =>
{
    var mode = new ModeDummy(new SumberAcakDeterministik(7));
    PengelolaSesi sesiReferensi;

    using (var sesi = new PengelolaSesi(mode, TingkatKesulitan.Mudah))
    {
        sesiReferensi = sesi;
        Pastikan(sesi.ModeEndless, "Konstruktor 2 parameter harus mengarah ke mode endless.");
        sesi.MulaiSesi();
        Pastikan(sesi.SoalSaatIni is not null, "Soal harus tersedia sebelum Dispose.");
    }

    Pastikan(sesiReferensi.SoalSaatIni is null, "SoalSaatIni harus dibersihkan setelah Dispose.");
    PastikanMelempar<ObjectDisposedException>(() => sesiReferensi.MulaiSesi(),
        "PengelolaSesi yang sudah di-Dispose harus menolak operasi baru.");
});

string folderUji = Path.Combine(
    Path.GetTempPath(),
    "AlgequestTest_" + Guid.NewGuid().ToString("N")
);

Directory.CreateDirectory(folderUji);

try
{
    // UT-01 Validasi nama aplikasi kosong
    Uji("PenyimpananJson_NamaAplikasiKosong", () =>
    {
        PastikanMelempar<ArgumentException>(
            () => new PenyimpananJson("", folderUji),
            "Nama aplikasi kosong harus ditolak."
        );
    });

    // UT-02 Validasi folder dasar kosong
    Uji("PenyimpananJson_FolderDasarKosong", () =>
    {
        PastikanMelempar<ArgumentException>(
            () => new PenyimpananJson("TestApp", ""),
            "Folder dasar kosong harus ditolak."
        );
    });

    // UT-03 Data belum tersedia
    Uji("PenyimpananJson_DataBelumTersedia", () =>
    {
        using var penyimpanan =
            new PenyimpananJson("Test03", folderUji);

        var hasil = penyimpanan.Muat("skor");

        Pastikan(hasil == null,
            "Data yang belum tersedia harus null.");
    });

    // UT-04 Menyimpan dan memuat data
    Uji("PenyimpananJson_SimpanDanMuat", () =>
    {
        using var penyimpanan =
            new PenyimpananJson("Test04", folderUji);

        penyimpanan.Simpan("skor", "100");

        var hasil = penyimpanan.Muat("skor");

        Pastikan(hasil == "100",
            "Data yang dimuat harus sesuai.");
    });

    // UT-05 Menimpa data lama
    Uji("PenyimpananJson_TimpaDataLama", () =>
    {
        using var penyimpanan =
            new PenyimpananJson("Test05", folderUji);

        penyimpanan.Simpan("skor", "100");
        penyimpanan.Simpan("skor", "200");

        Pastikan(penyimpanan.Muat("skor") == "200",
            "Data lama harus diperbarui.");
    });

    // UT-06 Data tetap tersimpan
    Uji("PenyimpananJson_DataTetapTersimpan", () =>
    {
        using (var penyimpanan =
            new PenyimpananJson("Test06", folderUji))
        {
            penyimpanan.Simpan("level", "Sulit");
        }

        using var penyimpananBaru =
            new PenyimpananJson("Test06", folderUji);

        Pastikan(
            penyimpananBaru.Muat("level") == "Sulit",
            "Data harus tetap ada setelah dibuka ulang."
        );
    });

    // UT-07 File JSON rusak
    Uji("PenyimpananJson_JsonRusak", () =>
    {
        string folder =
            Path.Combine(folderUji, "Test07");

        Directory.CreateDirectory(folder);

        File.WriteAllText(
            Path.Combine(folder, "progres.json"),
            "{ JSON RUSAK !!!"
        );

        PastikanMelempar<PenyimpananException>(
            () => new PenyimpananJson(
                "Test07", folderUji),
            "JSON rusak harus menghasilkan exception."
        );
    });

    // UT-08 File JSON kosong
    Uji("PenyimpananJson_JsonKosong", () =>
    {
        string folder =
            Path.Combine(folderUji, "Test08");

        Directory.CreateDirectory(folder);

        File.WriteAllText(
            Path.Combine(folder, "progres.json"),
            ""
        );

        using var penyimpanan =
            new PenyimpananJson("Test08", folderUji);

        Pastikan(penyimpanan.Muat("skor") == null,
            "JSON kosong harus menghasilkan data kosong.");
    });

    // UT-09 Muat setelah Dispose
    Uji("PenyimpananJson_MuatSetelahDispose", () =>
    {
        var penyimpanan =
            new PenyimpananJson("Test09", folderUji);

        penyimpanan.Dispose();

        PastikanMelempar<ObjectDisposedException>(
            () => penyimpanan.Muat("skor"),
            "Muat setelah Dispose harus ditolak."
        );
    });

    // UT-10 Simpan setelah Dispose
    Uji("PenyimpananJson_SimpanSetelahDispose", () =>
    {
        var penyimpanan =
            new PenyimpananJson("Test10", folderUji);

        penyimpanan.Dispose();

        PastikanMelempar<ObjectDisposedException>(
            () => penyimpanan.Simpan("skor", "100"),
            "Simpan setelah Dispose harus ditolak."
        );
    });
}
finally
{
    // Membersihkan data sementara pengujian
    if (Directory.Exists(folderUji))
    {
        Directory.Delete(folderUji, true);
    }
}

Uji("BlokPersamaan_SukuVariabelValid", () =>
{
    var blok = new BlokPersamaan(
        JenisBlokPersamaan.SukuVariabel,
        "3x",
        "3x",
        3
    );

    Pastikan(
        blok.Jenis == JenisBlokPersamaan.SukuVariabel,
        "Jenis blok harus suku variabel."
    );

    Pastikan(blok.TeksTampil == "3x",
        "Teks tampil harus 3x.");

    Pastikan(blok.EkspresiSuku == "3x",
        "Ekspresi suku harus 3x.");

    Pastikan(blok.KoefisienAtauNilai == 3,
        "Koefisien harus bernilai 3.");

    Pastikan(blok.Penyebut == 1,
        "Penyebut default harus 1.");
});

// UT-02 Membuat blok konstanta
Uji("BlokPersamaan_SukuKonstantaValid", () =>
{
    var blok = new BlokPersamaan(
        JenisBlokPersamaan.SukuKonstanta,
        "5",
        "5",
        5
    );

    Pastikan(
        blok.Jenis == JenisBlokPersamaan.SukuKonstanta,
        "Jenis blok harus suku konstanta."
    );

    Pastikan(blok.KoefisienAtauNilai == 5,
        "Nilai konstanta harus 5.");

    Pastikan(!blok.BisaBukaKurung,
        "Konstanta tidak dapat membuka kurung.");
});

// UT-03 Pengujian kemampuan diseret
Uji("BlokPersamaan_BisaDiseretSebagaiSuku", () =>
{
    var variabel = new BlokPersamaan(
        JenisBlokPersamaan.SukuVariabel,
        "2x", "2x", 2
    );

    var konstanta = new BlokPersamaan(
        JenisBlokPersamaan.SukuKonstanta,
        "4", "4", 4
    );

    Pastikan(variabel.BisaDiseretSebagaiSuku,
        "Variabel harus bisa diseret.");

    Pastikan(konstanta.BisaDiseretSebagaiSuku,
        "Konstanta harus bisa diseret.");
});

// UT-04 Pengujian kurung distributif
Uji("BlokPersamaan_KurungDistributif", () =>
{
    var variabel = new BlokPersamaan(
        JenisBlokPersamaan.SukuVariabel,
        "x", "x", 1
    );

    var konstanta = new BlokPersamaan(
        JenisBlokPersamaan.SukuKonstanta,
        "2", "2", 2
    );

    var blok = new BlokPersamaan(
        JenisBlokPersamaan.KurungDistributif,
        "3(x + 2)",
        "3(x + 2)",
        3,
        punyaFaktorDiseret: true,
        nilaiFaktorDiseret: 3,
        sukuDalamKurung: new[] { variabel, konstanta }
    );

    Pastikan(blok.BisaBukaKurung,
        "Kurung distributif harus bisa dibuka.");

    Pastikan(!blok.BisaDiseretSebagaiSuku,
        "Kurung tidak boleh diseret sebagai suku biasa.");

    Pastikan(blok.NilaiFaktorDiseret == 3,
        "Faktor harus bernilai 3.");

    Pastikan(blok.SukuDalamKurung.Count == 2,
        "Jumlah suku dalam kurung harus 2.");
});

// UT-05 Pengujian pecahan majemuk
Uji("BlokPersamaan_PecahanMajemuk", () =>
{
    var variabel = new BlokPersamaan(
        JenisBlokPersamaan.SukuVariabel,
        "x", "x", 1
    );

    var konstanta = new BlokPersamaan(
        JenisBlokPersamaan.SukuKonstanta,
        "2", "2", 2
    );

    var blok = new BlokPersamaan(
        JenisBlokPersamaan.PecahanMajemuk,
        "(x + 2)/3",
        "(x + 2)/3",
        1,
        penyebut: 3,
        punyaFaktorDiseret: true,
        nilaiFaktorDiseret: 3,
        faktorAdalahPembagi: true,
        sukuPembilang: new[] { variabel, konstanta }
    );

    Pastikan(blok.Penyebut == 3,
        "Penyebut harus bernilai 3.");

    Pastikan(blok.SukuPembilang.Count == 2,
        "Jumlah suku pembilang harus 2.");

    Pastikan(blok.FaktorAdalahPembagi,
        "Faktor harus berupa pembagi.");

    Pastikan(!blok.BisaBukaKurung,
        "Pecahan tidak dapat membuka kurung.");

    Pastikan(!blok.BisaDiseretSebagaiSuku,
        "Pecahan tidak boleh diseret sebagai suku biasa.");
});

// UT-06 Jenis blok tidak valid
Uji("BlokPersamaan_JenisTidakValid", () =>
{
    PastikanMelempar<ArgumentOutOfRangeException>(
        () => new BlokPersamaan(
            (JenisBlokPersamaan)99,
            "x", "x", 1
        ),
        "Jenis blok tidak valid harus ditolak."
    );
});

// UT-07 Penyebut nol
Uji("BlokPersamaan_PenyebutNol", () =>
{
    PastikanMelempar<ArgumentOutOfRangeException>(
        () => new BlokPersamaan(
            JenisBlokPersamaan.SukuVariabel,
            "x", "x", 1,
            penyebut: 0
        ),
        "Penyebut nol harus ditolak."
    );
});

// UT-08 Penyebut negatif
Uji("BlokPersamaan_PenyebutNegatif", () =>
{
    PastikanMelempar<ArgumentOutOfRangeException>(
        () => new BlokPersamaan(
            JenisBlokPersamaan.SukuVariabel,
            "x", "x", 1,
            penyebut: -2
        ),
        "Penyebut negatif harus ditolak."
    );
});

// UT-09 Teks tampil kosong
Uji("BlokPersamaan_TeksTampilKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new BlokPersamaan(
            JenisBlokPersamaan.SukuVariabel,
            "", "x", 1
        ),
        "Teks tampil kosong harus ditolak."
    );
});

// UT-10 Ekspresi suku kosong
Uji("BlokPersamaan_EkspresiSukuKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new BlokPersamaan(
            JenisBlokPersamaan.SukuVariabel,
            "x", "", 1
        ),
        "Ekspresi suku kosong harus ditolak."
    );
});

// UT-11 Sub-blok mengandung null
Uji("BlokPersamaan_SubBlokNull", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new BlokPersamaan(
            JenisBlokPersamaan.PecahanMajemuk,
            "(x + 2)/3",
            "(x + 2)/3",
            1,
            penyebut: 3,
            sukuPembilang: new BlokPersamaan[] { null! }
        ),
        "Sub-blok pembilang null harus ditolak."
    );

    PastikanMelempar<ArgumentException>(
        () => new BlokPersamaan(
            JenisBlokPersamaan.KurungDistributif,
            "2(x + 1)",
            "2(x + 1)",
            2,
            sukuDalamKurung: new BlokPersamaan[] { null! }
        ),
        "Sub-blok dalam kurung null harus ditolak."
    );
});

// UT-12 Pengujian ToString
Uji("BlokPersamaan_ToString", () =>
{
    var blok = new BlokPersamaan(
        JenisBlokPersamaan.SukuVariabel,
        "7x", "7x", 7
    );

    Pastikan(blok.ToString() == "7x",
        "ToString harus menghasilkan teks tampil.");
});

Uji("HasilAksiPindahRuas_AksiBerhasil", () =>
{
    var hasil = new HasilAksiPindahRuas(
        true,
        "x = 5",
        "Pindahkan konstanta",
        "Jawaban benar"
    );

    Pastikan(hasil.Berhasil,
        "Status aksi harus berhasil.");

    Pastikan(hasil.PersamaanBaru == "x = 5",
        "Persamaan baru harus sesuai.");

    Pastikan(hasil.LangkahTercatat == "Pindahkan konstanta",
        "Langkah tercatat harus sesuai.");

    Pastikan(hasil.UmpanBalik == "Jawaban benar",
        "Umpan balik harus sesuai.");

    Pastikan(hasil.TugasBerikutnya == null,
        "Tugas berikutnya secara default harus null.");
});

// UT-02 Aksi gagal
Uji("HasilAksiPindahRuas_AksiGagal", () =>
{
    var hasil = new HasilAksiPindahRuas(
        false,
        "x + 2 = 7",
        "Langkah tidak valid",
        "Silakan coba lagi"
    );

    Pastikan(!hasil.Berhasil,
        "Status aksi harus gagal.");

    Pastikan(hasil.UmpanBalik == "Silakan coba lagi",
        "Pesan kesalahan harus sesuai.");
});

// UT-03 Persamaan kosong
Uji("HasilAksiPindahRuas_PersamaanKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new HasilAksiPindahRuas(
            true,
            "",
            "Pindahkan konstanta",
            "Benar"
        ),
        "Persamaan kosong harus ditolak."
    );
});

// UT-04 Langkah kosong
Uji("HasilAksiPindahRuas_LangkahKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new HasilAksiPindahRuas(
            true,
            "x = 5",
            "   ",
            "Benar"
        ),
        "Langkah kosong harus ditolak."
    );
});

// UT-05 Umpan balik kosong
Uji("HasilAksiPindahRuas_UmpanBalikKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new HasilAksiPindahRuas(
            true,
            "x = 5",
            "Pindahkan konstanta",
            ""
        ),
        "Umpan balik kosong harus ditolak."
    );
});

// UT-06 Tugas berikutnya tersedia
Uji("HasilAksiPindahRuas_TugasBerikutnya", () =>
{
    var tugas = new TugasPenyederhanaan(
        JenisTugasPenyederhanaan.HitungKonstanta,
        "Hitung 7 - 2",
        "Hasil",
        null,
        5,
        0,
        "x = 5",
        "Menghitung konstanta"
    );

    var hasil = new HasilAksiPindahRuas(
        true,
        "x = 7 - 2",
        "Pindahkan konstanta",
        "Lanjutkan penyederhanaan",
        tugas
    );

    Pastikan(hasil.TugasBerikutnya == tugas,
        "Objek tugas berikutnya harus sesuai.");

    Pastikan(hasil.TugasBerikutnya?.TargetNilaiPertama == 5,
        "Target nilai harus 5.");
});

// UT-07 Pengujian ToString
Uji("HasilAksiPindahRuas_ToString", () =>
{
    var hasil = new HasilAksiPindahRuas(
        true,
        "x = 5",
        "Langkah selesai",
        "Jawaban benar"
    );

    Pastikan(
        hasil.ToString() == "x = 5: Jawaban benar",
        "Format ToString tidak sesuai."
    );
});

Uji("TugasPenyederhanaan_HitungKonstanta", () =>
{
    var tugas = new TugasPenyederhanaan(
        JenisTugasPenyederhanaan.HitungKonstanta,
        "Hitung 8 - 3",
        "Hasil",
        null,
        5,
        0,
        "x = 5",
        "Menghitung konstanta"
    );

    Pastikan(
        tugas.Jenis ==
        JenisTugasPenyederhanaan.HitungKonstanta,
        "Jenis tugas harus hitung konstanta."
    );

    Pastikan(tugas.TargetNilaiPertama == 5,
        "Target nilai harus 5.");

    Pastikan(tugas.LabelInputPertama == "Hasil",
        "Label pertama harus sesuai.");

    Pastikan(tugas.LabelInputKedua == null,
        "Label kedua harus null.");

    Pastikan(tugas.PersamaanSetelahSelesai == "x = 5",
        "Persamaan hasil tidak sesuai.");

    Pastikan(tugas.CatatanLangkah == "Menghitung konstanta",
        "Catatan langkah tidak sesuai.");
});

// UT-02 Menyederhanakan variabel
Uji("TugasPenyederhanaan_SederhanakanVariabel", () =>
{
    var tugas = new TugasPenyederhanaan(
        JenisTugasPenyederhanaan.SederhanakanVariabel,
        "Sederhanakan 2x + 3x",
        "Koefisien",
        "   ",
        5,
        0,
        "5x = 10",
        "Menjumlahkan koefisien"
    );

    Pastikan(
        tugas.Jenis ==
        JenisTugasPenyederhanaan.SederhanakanVariabel,
        "Jenis tugas tidak sesuai."
    );

    Pastikan(tugas.TargetNilaiPertama == 5,
        "Koefisien harus 5.");

    Pastikan(tugas.LabelInputKedua == null,
        "Label kedua berisi spasi harus menjadi null.");

    Pastikan(tugas.PersamaanSetelahSelesai == "5x = 10",
        "Persamaan hasil harus sesuai.");
});

// UT-03 Distributif kurung
Uji("TugasPenyederhanaan_DistributifKurung", () =>
{
    var tugas = new TugasPenyederhanaan(
        JenisTugasPenyederhanaan.DistributifKurung,
        "Sederhanakan 3(x + 2)",
        "Koefisien x",
        " Konstanta ",
        3,
        6,
        "3x + 6 = 12",
        "Menerapkan sifat distributif"
    );

    Pastikan(
        tugas.Jenis ==
        JenisTugasPenyederhanaan.DistributifKurung,
        "Jenis tugas harus distributif kurung."
    );

    Pastikan(tugas.TargetNilaiPertama == 3,
        "Koefisien harus 3.");

    Pastikan(tugas.TargetNilaiKedua == 6,
        "Konstanta harus 6.");

    Pastikan(tugas.LabelInputKedua == "Konstanta",
        "Spasi tambahan pada label harus dihapus.");

    Pastikan(
        tugas.PersamaanSetelahSelesai == "3x + 6 = 12",
        "Persamaan distributif tidak sesuai."
    );
});

// UT-04 Jenis tugas tidak valid
Uji("TugasPenyederhanaan_JenisTidakValid", () =>
{
    PastikanMelempar<ArgumentOutOfRangeException>(
        () => new TugasPenyederhanaan(
            (JenisTugasPenyederhanaan)99,
            "Hitung konstanta",
            "Hasil",
            null,
            5,
            0,
            "x = 5",
            "Langkah selesai"
        ),
        "Jenis tugas tidak valid harus ditolak."
    );
});

// UT-05 Prompt utama kosong
Uji("TugasPenyederhanaan_PromptKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new TugasPenyederhanaan(
            JenisTugasPenyederhanaan.HitungKonstanta,
            "",
            "Hasil",
            null,
            5,
            0,
            "x = 5",
            "Langkah selesai"
        ),
        "Prompt kosong harus ditolak."
    );
});

// UT-06 Label pertama kosong
Uji("TugasPenyederhanaan_LabelPertamaKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new TugasPenyederhanaan(
            JenisTugasPenyederhanaan.HitungKonstanta,
            "Hitung konstanta",
            "",
            null,
            5,
            0,
            "x = 5",
            "Langkah selesai"
        ),
        "Label pertama kosong harus ditolak."
    );
});

// UT-07 Persamaan hasil kosong
Uji("TugasPenyederhanaan_PersamaanKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new TugasPenyederhanaan(
            JenisTugasPenyederhanaan.HitungKonstanta,
            "Hitung konstanta",
            "Hasil",
            null,
            5,
            0,
            "",
            "Langkah selesai"
        ),
        "Persamaan kosong harus ditolak."
    );
});

// UT-08 Catatan langkah kosong
Uji("TugasPenyederhanaan_CatatanKosong", () =>
{
    PastikanMelempar<ArgumentException>(
        () => new TugasPenyederhanaan(
            JenisTugasPenyederhanaan.HitungKonstanta,
            "Hitung konstanta",
            "Hasil",
            null,
            5,
            0,
            "x = 5",
            ""
        ),
        "Catatan kosong harus ditolak."
    );
});

// UT-09 Pengujian ToString
Uji("TugasPenyederhanaan_ToString", () =>
{
    var tugas = new TugasPenyederhanaan(
        JenisTugasPenyederhanaan.HitungKonstanta,
        " Hitung 10 - 5 ",
        "Hasil",
        null,
        5,
        0,
        "x = 5",
        "Langkah selesai"
    );

    Pastikan(
        tugas.ToString() == "Hitung 10 - 5",
        "ToString harus menghasilkan prompt utama tanpa spasi tambahan."
    );
});
Console.WriteLine($"Semua {lulus} pengujian lulus.");

sealed class ModeDummy : ModePembelajaran
{
    private int _urutan;

    public ModeDummy(ISumberAcak sumberAcak)
        : base("Dummy", "Mode uji", sumberAcak) { }

    public override Soal BuatSoalAcak(TingkatKesulitan level)
    {
        int angka = (_urutan++ % 2) + 1;
        var langkah = new[] { new LangkahPersamaan(1, $"x + {angka} = {angka + 3}", "Awal", false) };
        return new Soal($"D-{angka}", level, $"Cari x pada x + {angka} = {angka + 3}", 3, langkah, "Kurangi kedua ruas.");
    }

    public override HasilEvaluasi EvaluasiJawaban(Soal soal, string jawabanPengguna)
    {
        bool benar = jawabanPengguna == "benar";
        return new HasilEvaluasi(benar, benar ? HitungPoinDasar(soal.Level) : 0, benar ? "Tepat." : "Belum tepat.");
    }
}