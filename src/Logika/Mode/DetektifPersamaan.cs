namespace Logika;

/// <summary>
/// Mode pembelajaran Detektif Persamaan: membangkitkan soal persamaan dengan satu langkah keliru terstruktur.
/// </summary>
public class DetektifPersamaan : ModePembelajaran
{
    private int _nomorSoal;

    public DetektifPersamaan(ISumberAcak sumberAcak)
        : base(
            "Detektif Persamaan",
            "Temukan langkah penyelesaian aljabar yang keliru.",
            sumberAcak)
    {
    }

    public override Soal BuatSoalAcak(TingkatKesulitan level)
    {
        if (!Enum.IsDefined(level))
            throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.");

        return level switch
        {
            TingkatKesulitan.Mudah => BuatSoalMudah(),
            TingkatKesulitan.Sedang => BuatSoalSedang(),
            TingkatKesulitan.Sulit => BuatSoalSulit(),
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.")
        };
    }

    public override HasilEvaluasi EvaluasiJawaban(Soal soal, string jawabanPengguna)
    {
        ArgumentNullException.ThrowIfNull(soal);

        var daftarLangkahSalah = soal.Langkah.Where(l => l.AdalahSalah).ToList();
        if (daftarLangkahSalah.Count != 1)
        {
            throw new JawabanDetektifTidakValidException(
                "Struktur soal tidak valid: harus memiliki tepat satu langkah yang salah.");
        }

        if (string.IsNullOrWhiteSpace(jawabanPengguna))
            throw new JawabanDetektifTidakValidException("Nomor langkah jawaban wajib diisi.");

        if (!int.TryParse(jawabanPengguna.Trim(), out int nomorDipilih))
            throw new JawabanDetektifTidakValidException("Jawaban harus berupa nomor langkah yang valid.");

        if (nomorDipilih < 1 || nomorDipilih > soal.Langkah.Count)
        {
            throw new JawabanDetektifTidakValidException(
                $"Nomor langkah harus berada di antara 1 dan {soal.Langkah.Count}.");
        }

        var langkahSalah = daftarLangkahSalah[0];
        int nomorTampilSalah = Math.Max(1, langkahSalah.NomorLangkah - 1);
        if (nomorDipilih == langkahSalah.NomorLangkah)
        {
            int poin = HitungPoinDasar(soal.Level);
            return new HasilEvaluasi(
                true,
                poin,
                $"Tepat! Kesalahan berada pada Langkah {nomorTampilSalah}: '{langkahSalah.Ekspresi}'. {soal.Penjelasan}");
        }

        var langkahDipilih = soal.Langkah.First(l => l.NomorLangkah == nomorDipilih);
        int nomorTampilDipilih = Math.Max(1, langkahDipilih.NomorLangkah - 1);
        return new HasilEvaluasi(
            false,
            0,
            $"Belum tepat. Langkah {nomorTampilDipilih}: '{langkahDipilih.Ekspresi}' sudah benar. " +
            $"Kesalahan berada pada Langkah {nomorTampilSalah}: '{langkahSalah.Ekspresi}'. {soal.Penjelasan}");
    }

    public override string ToString() => $"DetektifPersamaan: {PanduanSingkat}";

    private Soal BuatSoalMudah()
    {
        int variasi = SumberAcak.Berikutnya(0, 3);
        string id = $"DP-M-{++_nomorSoal:D3}";

        return variasi switch
        {
            0 => BuatSoalMudahDuaLangkah(id),
            1 => BuatSoalMudahSatuLangkahPindahRuas(id),
            _ => BuatSoalMudahSalahOperasiKoefisien(id)
        };
    }

    private Soal BuatSoalMudahDuaLangkah(string id)
    {
        int a = SumberAcak.Berikutnya(2, 6);
        int x = SumberAcak.Berikutnya(2, 10);
        int b = SumberAcak.Berikutnya(1, 10);
        bool tambah = SumberAcak.Berikutnya(0, 2) == 1;
        int posisiSalah = SumberAcak.Berikutnya(2, 5);

        int c = tambah ? a * x + b : a * x - b;
        string tandaAwal = tambah ? "+" : "-";
        string tandaBenar = tambah ? "-" : "+";
        string operasiTeks = tambah ? "pengurangan" : "penjumlahan";
        string persamaanAwal = $"{a}x {tandaAwal} {b} = {c}";
        int hasilSalahHitung = tambah ? c + b : c - b;

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{a}x = {c} {tandaAwal} {b}", $"Pindahkan {tandaAwal}{b} ke ruas kanan menjadi {tandaAwal}{b}", true)
                : new LangkahPersamaan(2, $"{a}x = {c} {tandaBenar} {b}", $"Pindahkan {tandaAwal}{b} ke ruas kanan menjadi {tandaBenar}{b}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{a}x = {hasilSalahHitung}", $"Hasil {operasiTeks} ruas kanan", true)
                : new LangkahPersamaan(3, $"{a}x = {a * x}", $"Hasil {operasiTeks} {c} {tandaBenar} {b}", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"x = {a * x - a}", $"Kurangi kedua ruas dengan {a}", true)
                : new LangkahPersamaan(4, $"x = {x}", $"Bagi kedua ruas dengan {a}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Saat memindahkan {tandaAwal}{b} ke ruas kanan, tandanya harus berubah menjadi {tandaBenar}{b} sehingga {a}x = {c} {tandaBenar} {b} = {a * x}, lalu x = {x}.",
            3 => $"Hasil dari {c} {tandaBenar} {b} adalah {a * x} (bukan {hasilSalahHitung}), sehingga x = {a * x} / {a} = {x}.",
            _ => $"Untuk menghilangkan koefisien {a} pada {a}x = {a * x}, bagi kedua ruas dengan {a} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Mudah, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalMudahSatuLangkahPindahRuas(string id)
    {
        int x = SumberAcak.Berikutnya(2, 16);
        int b = SumberAcak.Berikutnya(2, 10);
        bool tambah = SumberAcak.Berikutnya(0, 2) == 1;
        int posisiSalah = SumberAcak.Berikutnya(2, 4);

        int c = tambah ? x + b : x - b;
        string tandaAwal = tambah ? "+" : "-";
        string tandaBenar = tambah ? "-" : "+";
        string aksiBenar = tambah ? $"Kurangi kedua ruas dengan {b}" : $"Tambahkan kedua ruas dengan {b}";
        string persamaanAwal = $"x {tandaAwal} {b} = {c}";
        int hasilSalahHitung = tambah ? c + b : c - b;

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"x = {c} {tandaAwal} {b}", $"Pindahkan {tandaAwal}{b} ke ruas kanan menjadi {tandaAwal}{b}", true)
                : new LangkahPersamaan(2, $"x = {c} {tandaBenar} {b}", $"Pindahkan {tandaAwal}{b} ke ruas kanan menjadi {tandaBenar}{b}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"x = {hasilSalahHitung}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(3, $"x = {x}", aksiBenar, false)
        };

        string penjelasan = posisiSalah == 2
            ? $"Memindahkan {tandaAwal}{b} ke ruas kanan mengubah tandanya menjadi {tandaBenar}{b}, sehingga x = {c} {tandaBenar} {b} = {x}."
            : $"Hasil dari {c} {tandaBenar} {b} adalah {x} (bukan {hasilSalahHitung}).";

        return new Soal(id, TingkatKesulitan.Mudah, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalMudahSalahOperasiKoefisien(string id)
    {
        int a = SumberAcak.Berikutnya(2, 8);
        int x = SumberAcak.Berikutnya(2, 12);
        int c = a * x;
        int posisiSalah = SumberAcak.Berikutnya(2, 4);
        int hasilSalahBagi = x + SumberAcak.Berikutnya(1, 4);
        string persamaanAwal = $"{a}x = {c}";

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"x = {c} - {a}", $"Kurangi {c} dengan {a}", true)
                : new LangkahPersamaan(2, $"x = {c} / {a}", $"Bagi kedua ruas dengan {a}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"x = {hasilSalahBagi}", "Hitung hasil pembagian", true)
                : new LangkahPersamaan(3, $"x = {x}", $"Hasil pembagian {c} / {a}", false)
        };

        string penjelasan = posisiSalah == 2
            ? $"Untuk menghilangkan koefisien {a} pada {a}x, bagi kedua ruas dengan {a} (bukan dikurangi) sehingga x = {c} / {a} = {x}."
            : $"Hasil pembagian {c} / {a} adalah {x} (bukan {hasilSalahBagi}).";

        return new Soal(id, TingkatKesulitan.Mudah, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSedang()
    {
        int variasi = SumberAcak.Berikutnya(0, 4);
        string id = $"DP-S-{++_nomorSoal:D3}";

        return variasi switch
        {
            0 => BuatSoalSedangSalahTandaKonstanta(id),
            1 => BuatSoalSedangSalahTandaVariabel(id),
            2 => BuatSoalSedangPecahanSederhana(id),
            _ => BuatSoalSedangPecahanMajemuk(id)
        };
    }

    private Soal BuatSoalSedangSalahTandaKonstanta(string id)
    {
        int c = SumberAcak.Berikutnya(1, 5);
        int selisih = SumberAcak.Berikutnya(2, 5);
        int a = c + selisih;
        int x = SumberAcak.Berikutnya(3, 10);
        int totalKanan = selisih * x;
        int b = SumberAcak.Berikutnya(1, totalKanan);
        int d = totalKanan - b;

        string sukuKiri = FormatKoefisienX(a);
        string sukuKanan = FormatKoefisienX(c);
        string sukuSelisih = FormatKoefisienX(selisih);
        string persamaanAwal = $"{sukuKiri} - {b} = {sukuKanan} + {d}";
        int posisiSalah = SumberAcak.Berikutnya(2, 7);

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{sukuKiri} + {sukuKanan} - {b} = {d}", $"Pindahkan +{sukuKanan} ke ruas kiri menjadi +{sukuKanan}", true)
                : new LangkahPersamaan(2, $"{sukuKiri} - {sukuKanan} - {b} = {d}", $"Pindahkan +{sukuKanan} ke ruas kiri menjadi -{sukuKanan}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{FormatKoefisienX(a + c)} - {b} = {d}", "Sederhanakan suku x di ruas kiri", true)
                : new LangkahPersamaan(3, $"{sukuSelisih} - {b} = {d}", $"Sederhanakan suku x ({sukuKiri} - {sukuKanan})", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"{sukuSelisih} = {d} - {b}", $"Pindahkan -{b} ke ruas kanan menjadi -{b}", true)
                : new LangkahPersamaan(4, $"{sukuSelisih} = {d} + {b}", $"Pindahkan -{b} ke ruas kanan menjadi +{b}", false),
            posisiSalah == 5
                ? new LangkahPersamaan(5, $"{sukuSelisih} = {d - b}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(5, $"{sukuSelisih} = {totalKanan}", $"Hitung hasil penjumlahan {d} + {b}", false),
            posisiSalah == 6
                ? new LangkahPersamaan(6, $"x = {totalKanan - selisih}", $"Kurangi kedua ruas dengan {selisih}", true)
                : new LangkahPersamaan(6, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Saat memindahkan +{sukuKanan} ke ruas kiri, tandanya berubah menjadi -{sukuKanan} sehingga {sukuKiri} - {sukuKanan} - {b} = {d}, lalu x = {x}.",
            3 => $"Pengurangan {sukuKiri} - {sukuKanan} menghasilkan {sukuSelisih} (bukan {FormatKoefisienX(a + c)}), sehingga x = {x}.",
            4 => $"Saat memindahkan -{b} ke ruas kanan, tandanya berubah menjadi +{b} sehingga {sukuSelisih} = {d} + {b} = {totalKanan}, lalu x = {x}.",
            5 => $"Hasil dari {d} + {b} adalah {totalKanan} (bukan {d - b}), sehingga x = {totalKanan} / {selisih} = {x}.",
            _ => $"Untuk memperoleh x dari {sukuSelisih} = {totalKanan}, bagi kedua ruas dengan {selisih} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sedang, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSedangSalahTandaVariabel(string id)
    {
        int c = SumberAcak.Berikutnya(1, 5);
        int selisih = SumberAcak.Berikutnya(2, 5);
        int a = c + selisih;
        int x = SumberAcak.Berikutnya(3, 10);
        int totalKanan = selisih * x;
        int b = SumberAcak.Berikutnya(1, 9);
        int d = totalKanan + b;

        string sukuKiri = FormatKoefisienX(a);
        string sukuKanan = FormatKoefisienX(c);
        string sukuSelisih = FormatKoefisienX(selisih);
        string persamaanAwal = $"{sukuKiri} + {b} = {sukuKanan} + {d}";
        int posisiSalah = SumberAcak.Berikutnya(2, 7);

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{sukuKiri} + {sukuKanan} + {b} = {d}", $"Pindahkan +{sukuKanan} ke ruas kiri menjadi +{sukuKanan}", true)
                : new LangkahPersamaan(2, $"{sukuKiri} - {sukuKanan} + {b} = {d}", $"Pindahkan +{sukuKanan} ke ruas kiri menjadi -{sukuKanan}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{FormatKoefisienX(a + c)} + {b} = {d}", "Sederhanakan suku x di ruas kiri", true)
                : new LangkahPersamaan(3, $"{sukuSelisih} + {b} = {d}", $"Sederhanakan suku x ({sukuKiri} - {sukuKanan})", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"{sukuSelisih} = {d} + {b}", $"Pindahkan +{b} ke ruas kanan menjadi +{b}", true)
                : new LangkahPersamaan(4, $"{sukuSelisih} = {d} - {b}", $"Pindahkan +{b} ke ruas kanan menjadi -{b}", false),
            posisiSalah == 5
                ? new LangkahPersamaan(5, $"{sukuSelisih} = {d + b}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(5, $"{sukuSelisih} = {totalKanan}", $"Hitung hasil pengurangan {d} - {b}", false),
            posisiSalah == 6
                ? new LangkahPersamaan(6, $"x = {totalKanan - selisih}", $"Kurangi kedua ruas dengan {selisih}", true)
                : new LangkahPersamaan(6, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Saat memindahkan +{sukuKanan} ke ruas kiri, tandanya berubah menjadi -{sukuKanan} sehingga {sukuKiri} - {sukuKanan} + {b} = {d}, lalu x = {x}.",
            3 => $"Pengurangan {sukuKiri} - {sukuKanan} menghasilkan {sukuSelisih} (bukan {FormatKoefisienX(a + c)}), sehingga x = {x}.",
            4 => $"Saat memindahkan +{b} ke ruas kanan, tandanya berubah menjadi -{b} sehingga {sukuSelisih} = {d} - {b} = {totalKanan}, lalu x = {x}.",
            5 => $"Hasil dari {d} - {b} adalah {totalKanan} (bukan {d + b}), sehingga {sukuSelisih} = {totalKanan} dan x = {x}.",
            _ => $"Untuk memperoleh x dari {sukuSelisih} = {totalKanan}, bagi kedua ruas dengan {selisih} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sedang, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSedangPecahanSederhana(string id)
    {
        int p = SumberAcak.Berikutnya(2, 6);
        int k = SumberAcak.Berikutnya(2, 9);
        int x = p * k;
        int b = SumberAcak.Berikutnya(1, 10);
        bool tambah = SumberAcak.Berikutnya(0, 2) == 1;
        int c = tambah ? k + b : k - b;

        string tandaAwal = tambah ? "+" : "-";
        string tandaBenar = tambah ? "-" : "+";
        string persamaanAwal = $"x/{p} {tandaAwal} {b} = {c}";
        int posisiSalah = SumberAcak.Berikutnya(2, 5);
        int hasilSalahHitung = tambah ? c + b : c - b;

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"x/{p} = {c} {tandaAwal} {b}", $"Pindahkan {tandaAwal}{b} ke ruas kanan menjadi {tandaAwal}{b}", true)
                : new LangkahPersamaan(2, $"x/{p} = {c} {tandaBenar} {b}", $"Pindahkan {tandaAwal}{b} ke ruas kanan menjadi {tandaBenar}{b}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"x/{p} = {hasilSalahHitung}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(3, $"x/{p} = {k}", $"Sederhanakan ruas kanan ({c} {tandaBenar} {b})", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"x = {k + p}", $"Tambahkan kedua ruas dengan {p}", true)
                : new LangkahPersamaan(4, $"x = {x}", $"Kalikan kedua ruas dengan {p} ({k} × {p})", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Saat memindahkan {tandaAwal}{b} ke ruas kanan, tandanya berubah menjadi {tandaBenar}{b} sehingga x/{p} = {c} {tandaBenar} {b} = {k}, lalu x = {k} × {p} = {x}.",
            3 => $"Hasil dari {c} {tandaBenar} {b} adalah {k} (bukan {hasilSalahHitung}), sehingga x = {k} × {p} = {x}.",
            _ => $"Untuk menghilangkan pembagian /{p} pada x/{p} = {k}, kalikan kedua ruas dengan {p} (bukan ditambah) sehingga x = {k} × {p} = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sedang, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSedangPecahanMajemuk(string id)
    {
        int a = SumberAcak.Berikutnya(2, 5);
        int x = SumberAcak.Berikutnya(2, 9);
        int p = SumberAcak.Berikutnya(2, 5);
        int sisa = (a * x) % p;
        int b = (p - sisa) % p + p * SumberAcak.Berikutnya(1, 3);
        int totalPembilang = a * x + b;
        int c = totalPembilang / p;

        string persamaanAwal = $"({a}x + {b}) / {p} = {c}";
        int posisiSalah = SumberAcak.Berikutnya(2, 6);

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{a}x + {b} = {c + p}", $"Tambahkan {c} dengan {p} untuk menghilangkan penyebut", true)
                : new LangkahPersamaan(2, $"{a}x + {b} = {totalPembilang}", $"Kalikan kedua ruas dengan {p} ({c} × {p})", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{a}x = {totalPembilang} + {b}", $"Pindahkan +{b} ke kanan menjadi +{b}", true)
                : new LangkahPersamaan(3, $"{a}x = {totalPembilang} - {b}", $"Pindahkan +{b} ke kanan menjadi -{b}", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"{a}x = {totalPembilang + b}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(4, $"{a}x = {a * x}", $"Sederhanakan ruas kanan ({totalPembilang} - {b})", false),
            posisiSalah == 5
                ? new LangkahPersamaan(5, $"x = {a * x - a}", $"Kurangi kedua ruas dengan {a}", true)
                : new LangkahPersamaan(5, $"x = {x}", $"Bagi kedua ruas dengan {a}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Untuk menghilangkan pembagian /{p}, kalikan kedua ruas dengan {p} (bukan ditambah) sehingga {a}x + {b} = {c} × {p} = {totalPembilang}, lalu x = {x}.",
            3 => $"Saat memindahkan +{b} ke ruas kanan, tandanya berubah menjadi -{b} sehingga {a}x = {totalPembilang} - {b} = {a * x}, lalu x = {x}.",
            4 => $"Hasil dari {totalPembilang} - {b} adalah {a * x} (bukan {totalPembilang + b}), sehingga x = {a * x} / {a} = {x}.",
            _ => $"Untuk menghilangkan koefisien {a} pada {a}x = {a * x}, bagi kedua ruas dengan {a} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sedang, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSulit()
    {
        int variasi = SumberAcak.Berikutnya(0, 3);
        string id = $"DP-L-{++_nomorSoal:D3}";

        return variasi switch
        {
            0 => BuatSoalSulitSalahDistribusi(id),
            1 => BuatSoalSulitDistribusiDanPindahRuas(id),
            _ => BuatSoalSulitPecahanDanVariabelDuaRuas(id)
        };
    }

    private Soal BuatSoalSulitSalahDistribusi(string id)
    {
        int a = SumberAcak.Berikutnya(2, 6);
        int x = SumberAcak.Berikutnya(2, 10);
        int b = SumberAcak.Berikutnya(1, 8);
        int c = a * (x + b);
        int hasilDistribusi = a * b;
        int posisiSalah = SumberAcak.Berikutnya(2, 5);
        string persamaanAwal = $"{a}(x + {b}) = {c}";

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{a}x + {b} = {c}", $"Kalikan {a} hanya dengan x saat membuka kurung", true)
                : new LangkahPersamaan(2, $"{a}x + {hasilDistribusi} = {c}", "Gunakan sifat distributif pada ruas kiri", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{a}x = {c + hasilDistribusi}", $"Pindahkan +{hasilDistribusi} ke kanan menjadi +{hasilDistribusi}", true)
                : new LangkahPersamaan(3, $"{a}x = {c - hasilDistribusi}", $"Pindahkan +{hasilDistribusi} ke kanan ({c} - {hasilDistribusi})", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"x = {c - hasilDistribusi - a}", $"Kurangi kedua ruas dengan {a}", true)
                : new LangkahPersamaan(4, $"x = {x}", $"Bagi kedua ruas dengan {a}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Menurut sifat distributif, {a}(x + {b}) = {a}x + {hasilDistribusi} (bukan {a}x + {b}). Dengan demikian {a}x = {c} - {hasilDistribusi} = {c - hasilDistribusi}, sehingga x = {x}.",
            3 => $"Saat memindahkan +{hasilDistribusi} ke ruas kanan, tandanya berubah menjadi -{hasilDistribusi} sehingga {a}x = {c} - {hasilDistribusi} = {c - hasilDistribusi}, lalu x = {x}.",
            _ => $"Untuk menghilangkan koefisien {a} pada {a}x = {c - hasilDistribusi}, bagi kedua ruas dengan {a} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sulit, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSulitDistribusiDanPindahRuas(string id)
    {
        int selisih = SumberAcak.Berikutnya(2, 4);
        int c = SumberAcak.Berikutnya(1, 4);
        int a = c + selisih;
        int b = SumberAcak.Berikutnya(1, 4);
        int minX = (a * b) / selisih + 1;
        int x = SumberAcak.Berikutnya(minX, minX + 6);

        int hasilDistribusi = a * b;
        int d = selisih * x - hasilDistribusi;
        int totalKanan = d + hasilDistribusi;
        int posisiSalah = SumberAcak.Berikutnya(2, 8);

        string sukuKanan = FormatKoefisienX(c);
        string sukuSelisih = FormatKoefisienX(selisih);
        string persamaanAwal = $"{a}(x - {b}) = {sukuKanan} + {d}";

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{a}x - {b} = {sukuKanan} + {d}", $"Kalikan {a} hanya dengan x saat membuka kurung", true)
                : new LangkahPersamaan(2, $"{a}x - {hasilDistribusi} = {sukuKanan} + {d}", "Gunakan sifat distributif pada ruas kiri", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{a}x + {sukuKanan} - {hasilDistribusi} = {d}", $"Pindahkan +{sukuKanan} ke ruas kiri menjadi +{sukuKanan}", true)
                : new LangkahPersamaan(3, $"{a}x - {sukuKanan} - {hasilDistribusi} = {d}", $"Pindahkan +{sukuKanan} ke ruas kiri menjadi -{sukuKanan}", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"{FormatKoefisienX(a + c)} - {hasilDistribusi} = {d}", "Sederhanakan suku x di ruas kiri", true)
                : new LangkahPersamaan(4, $"{sukuSelisih} - {hasilDistribusi} = {d}", $"Sederhanakan suku x ({a}x - {sukuKanan})", false),
            posisiSalah == 5
                ? new LangkahPersamaan(5, $"{sukuSelisih} = {d} - {hasilDistribusi}", $"Pindahkan -{hasilDistribusi} ke kanan menjadi -{hasilDistribusi}", true)
                : new LangkahPersamaan(5, $"{sukuSelisih} = {d} + {hasilDistribusi}", $"Pindahkan -{hasilDistribusi} ke kanan menjadi +{hasilDistribusi}", false),
            posisiSalah == 6
                ? new LangkahPersamaan(6, $"{sukuSelisih} = {d - hasilDistribusi}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(6, $"{sukuSelisih} = {totalKanan}", $"Hitung hasil penjumlahan {d} + {hasilDistribusi}", false),
            posisiSalah == 7
                ? new LangkahPersamaan(7, $"x = {totalKanan - selisih}", $"Kurangi kedua ruas dengan {selisih}", true)
                : new LangkahPersamaan(7, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Menurut sifat distributif, {a}(x - {b}) = {a}x - {hasilDistribusi} (bukan {a}x - {b}), sehingga diperoleh {sukuSelisih} = {totalKanan} dan x = {x}.",
            3 => $"Saat memindahkan +{sukuKanan} ke ruas kiri, tandanya berubah menjadi -{sukuKanan} sehingga {a}x - {sukuKanan} - {hasilDistribusi} = {d}, lalu x = {x}.",
            4 => $"Pengurangan {a}x - {sukuKanan} menghasilkan {sukuSelisih} (bukan {FormatKoefisienX(a + c)}), sehingga x = {x}.",
            5 => $"Memindahkan -{hasilDistribusi} ke ruas kanan mengubah tandanya menjadi +{hasilDistribusi}, sehingga {sukuSelisih} = {d} + {hasilDistribusi} = {totalKanan} dan x = {x}.",
            6 => $"Hasil dari {d} + {hasilDistribusi} adalah {totalKanan} (bukan {d - hasilDistribusi}), sehingga x = {totalKanan} / {selisih} = {x}.",
            _ => $"Untuk memperoleh x dari {sukuSelisih} = {totalKanan}, bagi kedua ruas dengan {selisih} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sulit, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private Soal BuatSoalSulitPecahanDanVariabelDuaRuas(string id)
    {
        int p = SumberAcak.Berikutnya(2, 5);
        int c = SumberAcak.Berikutnya(1, 4);
        int selisih = SumberAcak.Berikutnya(2, 4);
        int k = c * p;
        int a = k + selisih;
        int x = SumberAcak.Berikutnya(3, 9);
        int minD = (selisih * x) / p + 1;
        int d = SumberAcak.Berikutnya(minD, minD + 4);
        int b = p * d - selisih * x;
        int kananKonstanta = p * d;
        int totalKanan = selisih * x;
        int posisiSalah = SumberAcak.Berikutnya(2, 8);

        string sukuKanan = FormatKoefisienX(c);
        string persamaanAwal = $"({a}x + {b})/{p} = {sukuKanan} + {d}";

        var langkah = new[]
        {
            new LangkahPersamaan(1, persamaanAwal, "Persamaan awal", false),
            posisiSalah == 2
                ? new LangkahPersamaan(2, $"{a}x + {b} = {sukuKanan} + {kananKonstanta}", $"Kalikan kedua ruas dengan {p} (hanya konstanta di kanan)", true)
                : new LangkahPersamaan(2, $"{a}x + {b} = {k}x + {kananKonstanta}", $"Kalikan kedua ruas dengan {p}", false),
            posisiSalah == 3
                ? new LangkahPersamaan(3, $"{a}x + {k}x + {b} = {kananKonstanta}", $"Pindahkan +{k}x ke ruas kiri menjadi +{k}x", true)
                : new LangkahPersamaan(3, $"{a}x - {k}x + {b} = {kananKonstanta}", $"Pindahkan +{k}x ke ruas kiri menjadi -{k}x", false),
            posisiSalah == 4
                ? new LangkahPersamaan(4, $"{a + k}x + {b} = {kananKonstanta}", "Sederhanakan suku x di ruas kiri", true)
                : new LangkahPersamaan(4, $"{selisih}x + {b} = {kananKonstanta}", $"Sederhanakan suku x ({a}x - {k}x)", false),
            posisiSalah == 5
                ? new LangkahPersamaan(5, $"{selisih}x = {kananKonstanta} + {b}", $"Pindahkan +{b} ke ruas kanan menjadi +{b}", true)
                : new LangkahPersamaan(5, $"{selisih}x = {kananKonstanta} - {b}", $"Pindahkan +{b} ke ruas kanan menjadi -{b}", false),
            posisiSalah == 6
                ? new LangkahPersamaan(6, $"{selisih}x = {kananKonstanta + b}", "Hitung hasil ruas kanan", true)
                : new LangkahPersamaan(6, $"{selisih}x = {totalKanan}", $"Hitung hasil pengurangan {kananKonstanta} - {b}", false),
            posisiSalah == 7
                ? new LangkahPersamaan(7, $"x = {totalKanan - selisih}", $"Kurangi kedua ruas dengan {selisih}", true)
                : new LangkahPersamaan(7, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = posisiSalah switch
        {
            2 => $"Saat mengalikan kedua ruas dengan {p}, seluruh suku di ruas kanan harus dikalikan {p} sehingga {a}x + {b} = {k}x + {kananKonstanta}, lalu x = {x}.",
            3 => $"Saat memindahkan +{k}x ke ruas kiri, tandanya berubah menjadi -{k}x sehingga {a}x - {k}x + {b} = {kananKonstanta}, lalu x = {x}.",
            4 => $"Pengurangan {a}x - {k}x menghasilkan {selisih}x (bukan {a + k}x), sehingga x = {x}.",
            5 => $"Saat memindahkan +{b} ke ruas kanan, tandanya berubah menjadi -{b} sehingga {selisih}x = {kananKonstanta} - {b} = {totalKanan} dan x = {x}.",
            6 => $"Hasil dari {kananKonstanta} - {b} adalah {totalKanan} (bukan {kananKonstanta + b}), sehingga {selisih}x = {totalKanan} dan x = {x}.",
            _ => $"Untuk memperoleh x dari {selisih}x = {totalKanan}, bagi kedua ruas dengan {selisih} (bukan dikurangi) sehingga x = {x}."
        };

        return new Soal(id, TingkatKesulitan.Sulit, $"{persamaanAwal}, tentukan nilai x!", x, langkah, penjelasan);
    }

    private static string FormatKoefisienX(int koefisien) => koefisien == 1 ? "x" : $"{koefisien}x";
}
