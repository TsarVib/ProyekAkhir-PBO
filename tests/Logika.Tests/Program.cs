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

// SEMENTARA: ganti dengan test simpan-muat yang sebenarnya setelah HitungBintang() terisi.
Uji("ProgresBelajar_DataValidSampaiKeHitungBintang_Sementara", () =>
{
    var penyimpanan = new PenyimpananMemori();
    penyimpanan.Simpan("progres", "[{\"NamaMode\":\"Dummy\",\"Level\":0,\"Skor\":10,\"JumlahBenar\":1,\"TotalSoal\":2,\"TanggalSelesai\":\"2026-12-07T00:00:00\"}]");
    var progres = new ProgresBelajar(penyimpanan);

    PastikanMelempar<NotImplementedException>(() => progres.MuatProgres(), "data valid harus terbaca sampai ke HitungBintang.");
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