using Logika;

namespace Aplikasi.Dummy;

// TODO: ganti dengan implementasi asli (ModePembelajaran / DetektifPersamaan / EquationSolver)
public static class DataSoalPalsu
{
    public static List<Soal> Ambil(TingkatKesulitan level) => level switch
    {
        TingkatKesulitan.Mudah =>
        [
            new Soal(
                "M-01",
                TingkatKesulitan.Mudah,
                "2x + 3 = 11, tentukan nilai x!",
                4,
                [
                    new LangkahPersamaan(1, "2x + 3 = 11", "Persamaan awal", false),
                    new LangkahPersamaan(2, "2x = 11 + 3", "Pindahkan +3 ke ruas kanan menjadi +3", true),
                    new LangkahPersamaan(3, "2x = 8", "Hasil pengurangan 11 - 3", false),
                    new LangkahPersamaan(4, "x = 4", "Bagi kedua ruas dengan 2", false),
                ],
                "Saat memindahkan +3 ke ruas kanan, tandanya berubah menjadi -3 sehingga 2x = 11 - 3 = 8, lalu x = 4."),
            new Soal(
                "M-02",
                TingkatKesulitan.Mudah,
                "x - 5 = 9, tentukan nilai x!",
                14,
                [
                    new LangkahPersamaan(1, "x - 5 = 9", "Persamaan awal", false),
                    new LangkahPersamaan(2, "x = 9 - 5", "Pindahkan -5 ke ruas kanan menjadi -5", true),
                    new LangkahPersamaan(3, "x = 14", "Tambahkan kedua ruas dengan 5", false),
                ],
                "Memindahkan -5 ke ruas kanan mengubah tandanya menjadi +5, sehingga x = 9 + 5 = 14."),
            new Soal(
                "M-03",
                TingkatKesulitan.Mudah,
                "3x = 18, tentukan nilai x!",
                6,
                [
                    new LangkahPersamaan(1, "3x = 18", "Persamaan awal", false),
                    new LangkahPersamaan(2, "x = 18 - 3", "Kurangi 18 dengan 3", true),
                    new LangkahPersamaan(3, "x = 6", "Bagi kedua ruas dengan 3", false),
                ],
                "Untuk menghilangkan koefisien 3 pada 3x, bagi kedua ruas dengan 3 sehingga x = 18 / 3 = 6."),
        ],
        TingkatKesulitan.Sedang =>
        [
            new Soal(
                "S-01",
                TingkatKesulitan.Sedang,
                "3x - 4 = 2x + 5, tentukan nilai x!",
                9,
                [
                    new LangkahPersamaan(1, "3x - 4 = 2x + 5", "Persamaan awal", false),
                    new LangkahPersamaan(2, "3x - 2x = 5 - 4", "Pindahkan -4 ke kanan menjadi -4", true),
                    new LangkahPersamaan(3, "x = 9", "Sederhanakan kedua ruas", false),
                ],
                "Kumpulkan suku x di kiri dan konstanta di kanan: 3x - 2x = 5 + 4, sehingga x = 9."),
            new Soal(
                "S-02",
                TingkatKesulitan.Sedang,
                "2(x + 3) = 16, tentukan nilai x!",
                5,
                [
                    new LangkahPersamaan(1, "2(x + 3) = 16", "Persamaan awal", false),
                    new LangkahPersamaan(2, "2x + 3 = 16", "Kalikan 2 hanya dengan x", true),
                    new LangkahPersamaan(3, "2x = 10", "Kurangi kedua ruas dengan 6", false),
                    new LangkahPersamaan(4, "x = 5", "Bagi kedua ruas dengan 2", false),
                ],
                "Sifat distributif mengalikan 2 ke x dan 3: 2x + 6 = 16, lalu 2x = 10, sehingga x = 5."),
            new Soal(
                "S-03",
                TingkatKesulitan.Sedang,
                "4x + 7 = 3x + 15, tentukan nilai x!",
                8,
                [
                    new LangkahPersamaan(1, "4x + 7 = 3x + 15", "Persamaan awal", false),
                    new LangkahPersamaan(2, "4x + 3x = 15 - 7", "Pindahkan 3x ke kiri menjadi +3x", true),
                    new LangkahPersamaan(3, "x = 8", "Sederhanakan 4x - 3x = 15 - 7", false),
                ],
                "Memindahkan 3x ke ruas kiri mengubah tandanya menjadi -3x, sehingga x = 15 - 7 = 8."),
        ],
        TingkatKesulitan.Sulit =>
        [
            new Soal(
                "L-01",
                TingkatKesulitan.Sulit,
                "3(2x - 1) = 4x + 7, tentukan nilai x!",
                5,
                [
                    new LangkahPersamaan(1, "3(2x - 1) = 4x + 7", "Persamaan awal", false),
                    new LangkahPersamaan(2, "6x - 1 = 4x + 7", "Kalikan 3 hanya dengan 2x", true),
                    new LangkahPersamaan(3, "2x = 10", "Kurangi 4x dan tambah 3 di kedua ruas", false),
                    new LangkahPersamaan(4, "x = 5", "Bagi kedua ruas dengan 2", false),
                ],
                "Distributif: 3(2x - 1) = 6x - 3. Maka 6x - 4x = 7 + 3 => 2x = 10 => x = 5."),
            new Soal(
                "L-02",
                TingkatKesulitan.Sulit,
                "5x - 2(x - 4) = 20, tentukan nilai x!",
                4,
                [
                    new LangkahPersamaan(1, "5x - 2(x - 4) = 20", "Persamaan awal", false),
                    new LangkahPersamaan(2, "5x - 2x - 8 = 20", "Kalikan -2 dengan -4 menjadi -8", true),
                    new LangkahPersamaan(3, "3x = 12", "Kurangi kedua ruas dengan 8", false),
                    new LangkahPersamaan(4, "x = 4", "Bagi kedua ruas dengan 3", false),
                ],
                "Perkalian -2 dengan -4 menghasilkan +8, sehingga 3x + 8 = 20 => 3x = 12 => x = 4."),
            new Soal(
                "L-03",
                TingkatKesulitan.Sulit,
                "4(x + 2) - 2x = 18, tentukan nilai x!",
                5,
                [
                    new LangkahPersamaan(1, "4(x + 2) - 2x = 18", "Persamaan awal", false),
                    new LangkahPersamaan(2, "4x + 8 - 2x = 18", "Gunakan sifat distributif", false),
                    new LangkahPersamaan(3, "2x = 26", "Tambahkan 18 dengan 8", true),
                    new LangkahPersamaan(4, "x = 5", "Bagi kedua ruas dengan 2", false),
                ],
                "Dari 2x + 8 = 18, kurangi kedua ruas dengan 8 sehingga 2x = 10 dan x = 5."),
        ],
        _ => throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.")
    };
}
