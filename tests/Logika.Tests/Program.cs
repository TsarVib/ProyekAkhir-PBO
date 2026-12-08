using Logika;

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

// ===== Pengujian #5: DetektifPersamaan (milik TsarVib) =====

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

// ===== Pengujian #9: HasilSesi, DataProgres, ProgresBelajar =====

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