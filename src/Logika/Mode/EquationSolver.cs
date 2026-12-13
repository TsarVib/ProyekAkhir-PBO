using System.Globalization;
using System.Text;

namespace Logika;

/// <summary>
/// Mode pembelajaran Equation Solver: membangkitkan soal persamaan linear acak dan memvalidasi langkah pindah ruas.
/// </summary>
public class EquationSolver : ModePembelajaran
{
    private const int PenaltiPerKesalahan = 5;

    private int _nomorSoal;
    private int _jumlahKesalahanLangkah;

    public int JumlahKesalahanLangkah => _jumlahKesalahanLangkah;

    public EquationSolver(ISumberAcak sumberAcak)
        : base(
            "Equation Solver",
            "Selesaikan persamaan linear dengan memindahkan dan menyederhanakan ruas secara bertahap.",
            sumberAcak)
    {
    }

    public override Soal BuatSoalAcak(TingkatKesulitan level)
    {
        if (!Enum.IsDefined(level))
            throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.");

        _jumlahKesalahanLangkah = 0;

        return level switch
        {
            TingkatKesulitan.Mudah => BuatSoalMudah(),
            TingkatKesulitan.Sedang => BuatSoalSedang(),
            TingkatKesulitan.Sulit => BuatSoalSulit(),
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.")
        };
    }

    /// <summary>
    /// Memeriksa apakah operasi atau langkah pindah ruas yang dimasukkan pengguna valid secara aljabar dan mendekati solusi x.
    /// </summary>
    public bool ValidasiLangkahPindahRuas(string ekspresiSaatIni, string operasiPengguna)
        => CobaHitungLangkah(ekspresiSaatIni, operasiPengguna, out _);

    /// <summary>
    /// Menerapkan operasi pindah ruas ke persamaan saat ini dan mengembalikan bentuk persamaan terbarunya.
    /// </summary>
    public string TerapkanLangkahPindahRuas(string ekspresiSaatIni, string operasiPengguna)
    {
        if (!CobaHitungLangkah(ekspresiSaatIni, operasiPengguna, out var hasil))
            throw new JawabanEquationSolverTidakValidException($"Langkah '{operasiPengguna.Trim()}' tidak membantu menyederhanakan atau tidak setara dengan persamaan.");

        return FormatPersamaan(hasil);
    }

    private bool CobaHitungLangkah(string ekspresiSaatIni, string operasiPengguna, out PersamaanLinear hasil)
    {
        if (string.IsNullOrWhiteSpace(operasiPengguna))
            throw new JawabanEquationSolverTidakValidException("Operasi atau langkah pindah ruas wajib diisi.");

        try
        {
            var persamaanAwal = ParsePersamaan(ekspresiSaatIni);
            PastikanSolusiTunggal(persamaanAwal);

            string inputOperasi = operasiPengguna.Trim();
            if (inputOperasi.Contains('='))
            {
                hasil = ParsePersamaan(inputOperasi);
                return ApakahKandidatLangkahValid(persamaanAwal, hasil, ekspresiSaatIni, inputOperasi);
            }

            hasil = TerapkanOperasiKePersamaan(persamaanAwal, inputOperasi);
            return HitungSkorKerumitan(hasil) < HitungSkorKerumitan(persamaanAwal);
        }
        catch (OverflowException ex)
        {
            throw new JawabanEquationSolverTidakValidException("Angka pada ekspresi terlalu besar untuk diproses.", ex);
        }
    }

    /// <summary>
    /// Mengurai ekspresi persamaan menjadi blok-blok interaktif pada ruas kiri dan kanan untuk papan drag-and-drop.
    /// </summary>
    public KeadaanPersamaan UraiKeadaanPersamaan(string ekspresiSaatIni)
    {
        var persamaan = ParsePersamaan(ekspresiSaatIni);
        PastikanSolusiTunggal(persamaan);

        string[] ruas = NormalisasiTeksMatematika(ekspresiSaatIni).Split('=');
        var blokKiri = UraiBlokRuas(ruas[0]);
        var blokKanan = UraiBlokRuas(ruas[1]);

        bool kiriSederhana = !ruas[0].Contains('(') && !ruas[0].Contains('/') && !ruas[0].Contains('*') && blokKiri.Count == 1;
        bool kananSederhana = !ruas[1].Contains('(') && !ruas[1].Contains('/') && !ruas[1].Contains('*') && blokKanan.Count <= 1;

        int? nilaiSolusi = null;
        if (kiriSederhana && kananSederhana)
        {
            if (persamaan.Kiri.KoefX == Pecahan.Satu && persamaan.Kiri.Konstanta == Pecahan.Nol
                && persamaan.Kanan.KoefX == Pecahan.Nol && persamaan.Kanan.Konstanta.Penyebut == 1)
            {
                nilaiSolusi = KonversiKeInt(persamaan.Kanan.Konstanta.Pembilang);
            }
            else if (persamaan.Kanan.KoefX == Pecahan.Satu && persamaan.Kanan.Konstanta == Pecahan.Nol
                && persamaan.Kiri.KoefX == Pecahan.Nol && persamaan.Kiri.Konstanta.Penyebut == 1)
            {
                nilaiSolusi = KonversiKeInt(persamaan.Kiri.Konstanta.Pembilang);
            }
        }

        return new KeadaanPersamaan(
            ekspresiSaatIni.Trim(),
            blokKiri,
            blokKanan,
            nilaiSolusi.HasValue,
            nilaiSolusi);
    }

    /// <summary>
    /// Memvalidasi perpindahan satu suku melewati '=' dengan tanda baru (+ atau -) yang dipilih siswa.
    /// </summary>
    public HasilAksiPindahRuas ProsesPindahSuku(
        string ekspresiSaatIni,
        BlokPersamaan blok,
        bool dariRuasKiri,
        bool pilihTambah)
    {
        ArgumentNullException.ThrowIfNull(blok);
        if (!blok.BisaDiseretSebagaiSuku)
            throw new JawabanEquationSolverTidakValidException("Blok ini tidak dapat dipindahkan sebagai suku penjumlahan/pengurangan.");

        var keadaan = UraiKeadaanPersamaan(ekspresiSaatIni);
        if (keadaan.RuasKiri.Any(b => !b.BisaDiseretSebagaiSuku) || keadaan.RuasKanan.Any(b => !b.BisaDiseretSebagaiSuku))
        {
            string saran = (keadaan.RuasKiri.Concat(keadaan.RuasKanan).Any(b => b.BisaBukaKurung))
                ? "Buka kurung terlebih dahulu sebelum memindahkan suku."
                : "Pindahkan penyebut pecahan terlebih dahulu sebelum memindahkan suku.";
            return CatatKesalahanLangkah(ekspresiSaatIni, "Langkah belum tepat", saran);
        }

        var nilaiSuku = new PemindaiEkspresi(blok.EkspresiSuku).Parse();
        bool sukuAsliPositif = nilaiSuku.KoefX != Pecahan.Nol
            ? nilaiSuku.KoefX.Pembilang > 0
            : nilaiSuku.Konstanta.Pembilang > 0;

        string namaSuku = FormatSukuRingkas(nilaiSuku);
        if (pilihTambah == sukuAsliPositif)
        {
            string tandaAsli = sukuAsliPositif ? "positif (+)" : "negatif (-)";
            string tandaSeharusnya = sukuAsliPositif ? "negatif (-)" : "positif (+)";
            return CatatKesalahanLangkah(
                ekspresiSaatIni,
                "Tanda pindah ruas keliru",
                $"Belum tepat! Suku '{namaSuku}' bertanda {tandaAsli}. Saat melewati '=', tandanya berubah menjadi {tandaSeharusnya}.");
        }

        var awal = ParsePersamaan(ekspresiSaatIni);
        var lawan = dariRuasKiri ? awal.Kanan : awal.Kiri;
        var asal = dariRuasKiri ? awal.Kiri : awal.Kanan;
        if (nilaiSuku.KoefX != Pecahan.Nol && lawan.KoefX == Pecahan.Nol && asal.Konstanta == Pecahan.Nol && asal.KoefX.Pembilang > 0)
        {
            return CatatKesalahanLangkah(
                ekspresiSaatIni,
                "Variabel sudah sendirian",
                $"Suku '{namaSuku}' sudah sendirian di ruasnya. Seret angka koefisien untuk membagi ruas seberang.");
        }

        string operasi = $"{(pilihTambah ? '+' : '-')} {namaSuku}";
        var baru = TerapkanOperasiKePersamaan(awal, operasi);
        string persamaanTarget = FormatPersamaan(baru);
        string tandaDipilih = pilihTambah ? "+" : "-";

        var sumberAsal = dariRuasKiri ? keadaan.RuasKiri : keadaan.RuasKanan;
        int idxHapus = -1;
        for (int i = 0; i < sumberAsal.Count; i++)
        {
            if (ReferenceEquals(sumberAsal[i], blok) || sumberAsal[i].EkspresiSuku == blok.EkspresiSuku)
            {
                idxHapus = i;
                break;
            }
        }
        var asalBlok = sumberAsal.Where((_, i) => i != idxHapus).ToList();
        var tujuanBlok = (dariRuasKiri ? keadaan.RuasKanan : keadaan.RuasKiri).ToList();
        string teksAsal = GabungkanBlokRuas(asalBlok);
        string teksTujuanSederhana = tujuanBlok.Count == 0
            ? (pilihTambah ? namaSuku : $"-{namaSuku}")
            : $"{GabungkanBlokRuas(tujuanBlok)} {tandaDipilih} {namaSuku}";

        if (nilaiSuku.KoefX == Pecahan.Nol)
        {
            var konstantaAda = tujuanBlok.FirstOrDefault(b => b.Jenis == JenisBlokPersamaan.SukuKonstanta);
            if (konstantaAda is not null && konstantaAda.Penyebut == 1 && nilaiSuku.Konstanta.Penyebut == 1)
            {
                int kLama = konstantaAda.KoefisienAtauNilai;
                int absNilai = KonversiKeInt(Math.Abs(nilaiSuku.Konstanta.Pembilang));
                int kHasil = pilihTambah ? kLama + absNilai : kLama - absNilai;
                string persamaanBelum = SusunPersamaan(teksAsal, teksTujuanSederhana, !dariRuasKiri);
                string ekspresiHitung = $"{kLama} {tandaDipilih} {absNilai}";
                var tugas = new TugasPenyederhanaan(
                    JenisTugasPenyederhanaan.HitungKonstanta,
                    "Hitung hasil operasi konstanta:",
                    $"{ekspresiHitung} =",
                    null,
                    kHasil,
                    0,
                    persamaanTarget,
                    $"{persamaanTarget}   (hitung {ekspresiHitung} = {kHasil})");

                return new HasilAksiPindahRuas(
                    true,
                    persamaanBelum,
                    $"{persamaanBelum}   (pindah {blok.TeksTampil.Trim()} -> {tandaDipilih} {namaSuku})",
                    $"Benar! {blok.TeksTampil.Trim()} melewati '=' menjadi {tandaDipilih} {namaSuku}. Sekarang hitung {ekspresiHitung}!",
                    tugas);
            }
        }
        else
        {
            var varAda = tujuanBlok.FirstOrDefault(b => b.Jenis == JenisBlokPersamaan.SukuVariabel);
            if (varAda is not null && varAda.Penyebut == 1 && nilaiSuku.KoefX.Penyebut == 1)
            {
                int aLama = varAda.KoefisienAtauNilai;
                int absKoef = KonversiKeInt(Math.Abs(nilaiSuku.KoefX.Pembilang));
                int aHasil = pilihTambah ? aLama + absKoef : aLama - absKoef;
                string persamaanBelum = SusunPersamaan(teksAsal, teksTujuanSederhana, !dariRuasKiri);
                string ekspresiHitung = $"{FormatSukuX(aLama)} {tandaDipilih} {FormatSukuX(absKoef)}";
                var tugas = new TugasPenyederhanaan(
                    JenisTugasPenyederhanaan.SederhanakanVariabel,
                    "Sederhanakan suku variabel sejenis:",
                    $"{ekspresiHitung} =",
                    null,
                    aHasil,
                    0,
                    persamaanTarget,
                    $"{persamaanTarget}   (sederhanakan {ekspresiHitung} = {FormatSukuX(aHasil)})");

                return new HasilAksiPindahRuas(
                    true,
                    persamaanBelum,
                    $"{persamaanBelum}   (pindah {blok.TeksTampil.Trim()} -> {tandaDipilih} {namaSuku})",
                    $"Benar! {blok.TeksTampil.Trim()} melewati '=' menjadi {tandaDipilih} {namaSuku}. Sekarang sederhanakan {ekspresiHitung}!",
                    tugas);
            }
        }

        return new HasilAksiPindahRuas(
            true,
            persamaanTarget,
            $"{persamaanTarget}   (pindah {blok.TeksTampil.Trim()} -> {tandaDipilih} {namaSuku})",
            $"Tepat! {blok.TeksTampil.Trim()} melewati '=' menjadi {tandaDipilih} {namaSuku}, sehingga menjadi {persamaanTarget}.");
    }

    /// <summary>
    /// Memvalidasi perpindahan koefisien pengali atau penyebut pembagi melewati '=' dengan operasi baru (× atau ÷).
    /// </summary>
    public HasilAksiPindahRuas ProsesPindahFaktor(
        string ekspresiSaatIni,
        BlokPersamaan blok,
        bool pilihKali)
    {
        ArgumentNullException.ThrowIfNull(blok);
        if (!blok.PunyaFaktorDiseret || blok.NilaiFaktorDiseret == 0)
            throw new JawabanEquationSolverTidakValidException("Blok ini tidak memiliki faktor pengali atau pembagi yang dapat diseret.");

        int faktor = blok.NilaiFaktorDiseret;
        var keadaan = UraiKeadaanPersamaan(ekspresiSaatIni);
        bool dariRuasKiri = keadaan.RuasKiri.Any(b => ReferenceEquals(b, blok) || b.EkspresiSuku == blok.EkspresiSuku);
        var awal = ParsePersamaan(ekspresiSaatIni);

        if (blok.FaktorAdalahPembagi)
        {
            if (!pilihKali)
            {
                return CatatKesalahanLangkah(
                    ekspresiSaatIni,
                    "Operasi faktor keliru",
                    $"Belum tepat! Bilangan {faktor} pada pembagian '/{faktor}' harus berubah menjadi perkalian (× {faktor}) saat melewati '='.");
            }

            var baru = TerapkanOperasiKePersamaan(awal, $"* {faktor}");
            string persamaanTarget = FormatPersamaan(baru);

            var lawanBlok = dariRuasKiri ? keadaan.RuasKanan : keadaan.RuasKiri;
            string pembilangBebas = blok.SukuPembilang.Count > 0
                ? GabungkanBlokRuas(blok.SukuPembilang)
                : FormatSukuX(blok.KoefisienAtauNilai);
            var asalLain = (dariRuasKiri ? keadaan.RuasKiri : keadaan.RuasKanan)
                .Where(b => !ReferenceEquals(b, blok) && b.EkspresiSuku != blok.EkspresiSuku)
                .ToList();

            if (asalLain.Count == 0 && lawanBlok.Count >= 2)
            {
                string isiLawan = GabungkanBlokRuas(lawanBlok);
                string bentukKurung = SusunPersamaan(pembilangBebas, $"{faktor}({isiLawan})", !dariRuasKiri);
                return new HasilAksiPindahRuas(
                    true,
                    bentukKurung,
                    $"{bentukKurung}   (pindah /{faktor} -> × {faktor})",
                    $"Tepat! Penyebut {faktor} menjadi pengali untuk seluruh ruas seberang: {bentukKurung}. Sekarang seret {faktor} masuk ke tanda kurung!");
            }

            if (asalLain.Count == 0 && lawanBlok.Count == 1 && lawanBlok[0].Jenis == JenisBlokPersamaan.SukuKonstanta && lawanBlok[0].Penyebut == 1)
            {
                int k = lawanBlok[0].KoefisienAtauNilai;
                string ekspresiKali = $"{k} × {faktor}";
                string persamaanBelum = SusunPersamaan(pembilangBebas, ekspresiKali, !dariRuasKiri);
                var tugas = new TugasPenyederhanaan(
                    JenisTugasPenyederhanaan.HitungKonstanta,
                    "Hitung hasil perkalian:",
                    $"{ekspresiKali} =",
                    null,
                    k * faktor,
                    0,
                    persamaanTarget,
                    $"{persamaanTarget}   (hitung {ekspresiKali} = {k * faktor})");

                return new HasilAksiPindahRuas(
                    true,
                    persamaanBelum,
                    $"{persamaanBelum}   (pindah /{faktor} -> × {faktor})",
                    $"Tepat! Pembagi {faktor} melewati '=' menjadi × {faktor}. Sekarang hitung {ekspresiKali}!",
                    tugas);
            }

            return new HasilAksiPindahRuas(
                true,
                persamaanTarget,
                $"{persamaanTarget}   (pindah /{faktor} -> × {faktor})",
                $"Tepat! Pembagi {faktor} melewati '=' menjadi pengali × {faktor}, sehingga {persamaanTarget}.");
        }

        // Untuk koefisien -1 (mis. -x = -4), mengali atau membagi dengan -1 menghasilkan persamaan setara x = 4.
        if (pilihKali && faktor != -1)
        {
            return CatatKesalahanLangkah(
                ekspresiSaatIni,
                "Operasi koefisien keliru",
                $"Belum tepat! Pada '{blok.TeksTampil.Trim()}', koefisien {faktor} adalah pengali. Saat melewati '=', ubah menjadi pembagian (÷ {faktor}).");
        }

        string operasi = pilihKali ? $"* {faktor}" : $"/ {faktor}";
        var hasilBaru = TerapkanOperasiKePersamaan(awal, operasi);
        string teksTarget = FormatPersamaan(hasilBaru);
        string simbol = pilihKali ? "×" : "÷";

        var ruasSeberang = dariRuasKiri ? awal.Kanan : awal.Kiri;
        if (ruasSeberang.KoefX == Pecahan.Nol && ruasSeberang.Konstanta.Penyebut == 1)
        {
            int k = KonversiKeInt(ruasSeberang.Konstanta.Pembilang);
            string teksFaktor = faktor < 0 ? $"({faktor})" : faktor.ToString(CultureInfo.InvariantCulture);
            string ekspresiHitung = pilihKali ? $"{k} × {teksFaktor}" : $"{k} / {teksFaktor}";
            int hasilNilai = pilihKali ? k * faktor : k / faktor;
            string persamaanBelum = SusunPersamaan("x", ekspresiHitung, !dariRuasKiri);
            var tugas = new TugasPenyederhanaan(
                JenisTugasPenyederhanaan.HitungKonstanta,
                $"Hitung hasil {(pilihKali ? "perkalian" : "pembagian")}:",
                $"{ekspresiHitung} =",
                null,
                hasilNilai,
                0,
                teksTarget,
                $"{teksTarget}   (hitung {ekspresiHitung} = {hasilNilai})");

            return new HasilAksiPindahRuas(
                true,
                persamaanBelum,
                $"{persamaanBelum}   (pindah koefisien {faktor} -> {simbol} {faktor})",
                $"Tepat! Koefisien {faktor} melewati '=' menjadi {simbol} {faktor}. Sekarang hitung {ekspresiHitung}!",
                tugas);
        }

        return new HasilAksiPindahRuas(
            true,
            teksTarget,
            $"{teksTarget}   (pindah koefisien {faktor} -> {simbol} {faktor})",
            $"Tepat! Koefisien {faktor} melewati '=' menjadi {simbol} {faktor}, sehingga {teksTarget}.");
    }

    /// <summary>
    /// Memvalidasi perpindahan suku atau faktor dengan pilihan operasi lengkap ('+', '-', '*', '/').
    /// </summary>
    public HasilAksiPindahRuas ProsesPindahKomponen(
        string ekspresiSaatIni,
        BlokPersamaan blok,
        bool dariRuasKiri,
        bool adalahFaktor,
        char operasi)
    {
        ArgumentNullException.ThrowIfNull(blok);
        if (operasi is not ('+' or '-' or '*' or '/'))
            throw new JawabanEquationSolverTidakValidException("Operasi pindah ruas harus berupa +, -, ×, atau ÷.");

        if (adalahFaktor)
        {
            if (operasi is '*' or '/')
                return ProsesPindahFaktor(ekspresiSaatIni, blok, pilihKali: operasi == '*');

            if (!blok.PunyaFaktorDiseret || blok.NilaiFaktorDiseret == 0)
                throw new JawabanEquationSolverTidakValidException("Blok ini tidak memiliki faktor pengali atau pembagi yang dapat diseret.");

            int faktor = blok.NilaiFaktorDiseret;
            string operasiBenar = blok.FaktorAdalahPembagi ? $"perkalian (× {faktor})" : $"pembagian (÷ {faktor})";
            return CatatKesalahanLangkah(
                ekspresiSaatIni,
                "Operasi faktor keliru",
                $"Belum tepat! Faktor {faktor} bukan penjumlahan/pengurangan. Saat melewati '=', ubah menjadi {operasiBenar}.");
        }

        if (operasi is '+' or '-')
            return ProsesPindahSuku(ekspresiSaatIni, blok, dariRuasKiri, pilihTambah: operasi == '+');

        if (!blok.BisaDiseretSebagaiSuku)
            throw new JawabanEquationSolverTidakValidException("Blok ini tidak dapat dipindahkan sebagai suku penjumlahan/pengurangan.");

        var nilaiSuku = new PemindaiEkspresi(blok.EkspresiSuku).Parse();
        bool sukuAsliPositif = nilaiSuku.KoefX != Pecahan.Nol
            ? nilaiSuku.KoefX.Pembilang > 0
            : nilaiSuku.Konstanta.Pembilang > 0;
        string namaSuku = FormatSukuRingkas(nilaiSuku);
        string tandaSeharusnya = sukuAsliPositif ? "pengurangan (-)" : "penjumlahan (+)";
        return CatatKesalahanLangkah(
            ekspresiSaatIni,
            "Operasi pindah ruas keliru",
            $"Belum tepat! Suku '{namaSuku}' bukan faktor perkalian/pembagian. Saat melewati '=', ubah tandanya menjadi {tandaSeharusnya}.");
    }

    /// <summary>
    /// Memulai langkah distribusi perkalian ketika angka pengali diseret masuk ke dalam tanda kurung.
    /// </summary>
    public HasilAksiPindahRuas MulaiDistribusiKurung(
        string ekspresiSaatIni,
        BlokPersamaan blokKurung,
        bool dariRuasKiri)
    {
        ArgumentNullException.ThrowIfNull(blokKurung);
        if (!blokKurung.BisaBukaKurung || blokKurung.SukuDalamKurung.Count < 2)
            throw new JawabanEquationSolverTidakValidException("Blok ini bukan grup kurung distributif yang valid.");

        var keadaan = UraiKeadaanPersamaan(ekspresiSaatIni);
        int pengali = blokKurung.NilaiFaktorDiseret;
        var suku1 = blokKurung.SukuDalamKurung[0];
        var suku2 = blokKurung.SukuDalamKurung[1];

        var expr1 = new PemindaiEkspresi(suku1.EkspresiSuku).Parse();
        var expr2 = new PemindaiEkspresi(suku2.EkspresiSuku).Parse();
        int targetKoef1 = pengali * KonversiKeInt(expr1.KoefX.Pembilang);
        int targetKonst2 = pengali * KonversiKeInt(expr2.Konstanta.Pembilang);

        string hasilDistribusi = $"{FormatSukuX(targetKoef1)} {(targetKonst2 >= 0 ? "+" : "-")} {Math.Abs(targetKonst2)}";
        var blokAsal = (dariRuasKiri ? keadaan.RuasKiri : keadaan.RuasKanan)
            .Select(b => (ReferenceEquals(b, blokKurung) || b.EkspresiSuku == blokKurung.EkspresiSuku) ? hasilDistribusi : b.TeksTampil.Trim())
            .ToList();
        string ruasAsalBaru = string.Join(" ", blokAsal);
        string ruasSeberang = GabungkanBlokRuas(dariRuasKiri ? keadaan.RuasKanan : keadaan.RuasKiri);
        string persamaanSetelahDistribusi = SusunPersamaan(ruasAsalBaru, ruasSeberang, !dariRuasKiri);

        string teksPengali = pengali < 0 ? $"({pengali})" : pengali.ToString(CultureInfo.InvariantCulture);
        string teksSuku2 = suku2.TeksTampil.Trim().StartsWith('+')
            ? suku2.TeksTampil.Trim()[1..].Trim()
            : $"({suku2.TeksTampil.Trim()})";

        var tugas = new TugasPenyederhanaan(
            JenisTugasPenyederhanaan.DistributifKurung,
            $"Kalikan {pengali} ke setiap suku di dalam kurung:",
            $"{teksPengali} × {suku1.TeksTampil.Trim()} =",
            $"{teksPengali} × {teksSuku2} =",
            targetKoef1,
            targetKonst2,
            persamaanSetelahDistribusi,
            $"{persamaanSetelahDistribusi}   (distributif {blokKurung.TeksTampil.Trim()})");

        return new HasilAksiPindahRuas(
            true,
            ekspresiSaatIni,
            $"Membuka {blokKurung.TeksTampil.Trim()}",
            $"Bagus! Sekarang hitung kedua perkalian distributif dengan {pengali}.",
            tugas);
    }

    /// <summary>
    /// Memvalidasi hasil hitungan siswa untuk langkah aritmetika atau distribusi yang tertunda.
    /// </summary>
    public HasilAksiPindahRuas SelesaikanTugasPenyederhanaan(
        TugasPenyederhanaan tugas,
        string inputPertama,
        string? inputKedua = null)
    {
        ArgumentNullException.ThrowIfNull(tugas);
        if (string.IsNullOrWhiteSpace(inputPertama))
            throw new JawabanEquationSolverTidakValidException("Isi hasil hitungan terlebih dahulu.");

        string bersih1 = NormalisasiTeksMatematika(inputPertama);

        if (tugas.Jenis == JenisTugasPenyederhanaan.HitungKonstanta)
        {
            if (!int.TryParse(bersih1, NumberStyles.Integer, CultureInfo.InvariantCulture, out int nilai1))
                throw new JawabanEquationSolverTidakValidException("Masukkan bilangan bulat yang valid.");

            if (nilai1 != tugas.TargetNilaiPertama)
            {
                return CatatKesalahanLangkah(
                    tugas.PersamaanSetelahSelesai,
                    "Hitungan belum tepat",
                    $"Belum tepat! Hasil {tugas.LabelInputPertama.TrimEnd(' ', '=')} adalah {tugas.TargetNilaiPertama} (bukan {nilai1}).");
            }

            return new HasilAksiPindahRuas(
                true,
                tugas.PersamaanSetelahSelesai,
                tugas.CatatanLangkah,
                $"Tepat! Diperoleh {tugas.PersamaanSetelahSelesai}.");
        }

        if (tugas.Jenis == JenisTugasPenyederhanaan.SederhanakanVariabel)
        {
            var expr1 = new PemindaiEkspresi(bersih1).Parse();
            if (expr1.KoefX == Pecahan.Nol && expr1.Konstanta != Pecahan.Nol)
                throw new JawabanEquationSolverTidakValidException("Jangan lupa menyertakan variabel x (contoh: 2x atau x).");

            if (expr1.Konstanta != Pecahan.Nol || expr1.KoefX != new Pecahan(tugas.TargetNilaiPertama, 1))
            {
                return CatatKesalahanLangkah(
                    tugas.PersamaanSetelahSelesai,
                    "Penyederhanaan variabel belum tepat",
                    $"Belum tepat! Hasil {tugas.LabelInputPertama.TrimEnd(' ', '=')} adalah {FormatSukuX(tugas.TargetNilaiPertama)}.");
            }

            return new HasilAksiPindahRuas(
                true,
                tugas.PersamaanSetelahSelesai,
                tugas.CatatanLangkah,
                $"Tepat! Diperoleh {tugas.PersamaanSetelahSelesai}.");
        }

        if (string.IsNullOrWhiteSpace(inputKedua))
            throw new JawabanEquationSolverTidakValidException("Isi kedua hasil perkalian distributif terlebih dahulu.");

        var hasilSuku1 = new PemindaiEkspresi(bersih1).Parse();
        if (hasilSuku1.KoefX == Pecahan.Nol && hasilSuku1.Konstanta != Pecahan.Nol)
            throw new JawabanEquationSolverTidakValidException("Hasil perkalian pertama harus memuat variabel x (contoh: 2x).");

        if (hasilSuku1.Konstanta != Pecahan.Nol || hasilSuku1.KoefX != new Pecahan(tugas.TargetNilaiPertama, 1))
        {
            return CatatKesalahanLangkah(
                tugas.PersamaanSetelahSelesai,
                "Perkalian distributif pertama keliru",
                $"Belum tepat pada perkalian pertama: {tugas.LabelInputPertama.TrimEnd(' ', '=')} menghasilkan {FormatSukuX(tugas.TargetNilaiPertama)}.");
        }

        string bersih2 = NormalisasiTeksMatematika(inputKedua);
        if (!int.TryParse(bersih2, NumberStyles.Integer, CultureInfo.InvariantCulture, out int hasilSuku2))
            throw new JawabanEquationSolverTidakValidException("Hasil perkalian kedua harus berupa bilangan bulat (contoh: 6 atau -6).");

        if (hasilSuku2 != tugas.TargetNilaiKedua)
        {
            return CatatKesalahanLangkah(
                tugas.PersamaanSetelahSelesai,
                "Perkalian distributif kedua keliru",
                $"Belum tepat pada perkalian kedua: {tugas.LabelInputKedua!.TrimEnd(' ', '=')} menghasilkan {tugas.TargetNilaiKedua} (ingat tanda dan sifat distributif!).");
        }

        // Cek apakah hasil distribusi masih menyisakan suku x sejenis di ruas yang sama (mis. 3x + 6 - x = 14)
        var keadaanBaru = UraiKeadaanPersamaan(tugas.PersamaanSetelahSelesai);
        TugasPenyederhanaan? lanjutan = CekTugasGabungSukuSejenis(keadaanBaru.RuasKiri, tugas.PersamaanSetelahSelesai)
            ?? CekTugasGabungSukuSejenis(keadaanBaru.RuasKanan, tugas.PersamaanSetelahSelesai);

        string pesan = lanjutan is not null
            ? $"Distribusi tepat! Sekarang sederhanakan suku x sejenis pada {tugas.PersamaanSetelahSelesai}."
            : $"Tepat! Sifat distributif menghasilkan {tugas.PersamaanSetelahSelesai}.";

        return new HasilAksiPindahRuas(
            true,
            tugas.PersamaanSetelahSelesai,
            tugas.CatatanLangkah,
            pesan,
            lanjutan);
    }

    /// <summary>
    /// Membuka kurung dengan sifat distributif dan menyederhanakan suku sejenis pada persamaan saat ini.
    /// </summary>
    public HasilAksiPindahRuas BukaKurungPersamaan(string ekspresiSaatIni)
    {
        var awal = ParsePersamaan(ekspresiSaatIni);
        PastikanSolusiTunggal(awal);

        string persamaanBaru = FormatPersamaan(awal);
        return new HasilAksiPindahRuas(
            true,
            persamaanBaru,
            $"{persamaanBaru}   (buka kurung / distributif)",
            $"Sifat distributif diterapkan dan suku sejenis digabungkan menjadi {persamaanBaru}.");
    }

    private HasilAksiPindahRuas CatatKesalahanLangkah(string ekspresiSaatIni, string ringkasan, string pesan)
    {
        _jumlahKesalahanLangkah++;
        return new HasilAksiPindahRuas(false, ekspresiSaatIni, ringkasan, pesan);
    }

    public override HasilEvaluasi EvaluasiJawaban(Soal soal, string jawabanPengguna)
    {
        ArgumentNullException.ThrowIfNull(soal);

        int jawabanNilai = ParseJawabanNilaiX(jawabanPengguna);
        int kesalahan = _jumlahKesalahanLangkah;
        _jumlahKesalahanLangkah = 0;
        if (jawabanNilai == soal.NilaiVariabelBenar)
        {
            int poinDasar = HitungPoinDasar(soal.Level);
            int penalti = kesalahan * PenaltiPerKesalahan;
            int poin = Math.Max(0, poinDasar - penalti);
            string catatanPenalti = kesalahan > 0
                ? $" (poin {poinDasar} - {penalti} dari {kesalahan} kesalahan langkah = {poin})"
                : string.Empty;

            return new HasilEvaluasi(
                true,
                poin,
                $"Tepat! Nilai x = {soal.NilaiVariabelBenar} memenuhi persamaan{catatanPenalti}. {soal.Penjelasan}");
        }

        return new HasilEvaluasi(
            false,
            0,
            $"Belum tepat. Jawabanmu x = {jawabanNilai}, sedangkan nilai yang benar adalah x = {soal.NilaiVariabelBenar}. {soal.Penjelasan}");
    }

    private static int ParseJawabanNilaiX(string? jawabanPengguna)
    {
        if (string.IsNullOrWhiteSpace(jawabanPengguna))
            throw new JawabanEquationSolverTidakValidException("Jawaban nilai x wajib diisi.");

        string bersih = NormalisasiTeksMatematika(jawabanPengguna);
        if (int.TryParse(bersih, NumberStyles.Integer, CultureInfo.InvariantCulture, out int nilaiLangsung))
            return nilaiLangsung;

        if (bersih.Contains('='))
        {
            try
            {
                var p = ParsePersamaan(bersih);
                if (p.Kiri.KoefX == Pecahan.Satu && p.Kiri.Konstanta == Pecahan.Nol && p.Kanan.KoefX == Pecahan.Nol && p.Kanan.Konstanta.Penyebut == 1)
                    return KonversiKeInt(p.Kanan.Konstanta.Pembilang);

                if (p.Kanan.KoefX == Pecahan.Satu && p.Kanan.Konstanta == Pecahan.Nol && p.Kiri.KoefX == Pecahan.Nol && p.Kiri.Konstanta.Penyebut == 1)
                    return KonversiKeInt(p.Kiri.Konstanta.Pembilang);
            }
            catch (OverflowException ex)
            {
                throw new JawabanEquationSolverTidakValidException("Nilai x terlalu besar untuk diproses.", ex);
            }
        }

        throw new JawabanEquationSolverTidakValidException("Jawaban harus berupa bilangan bulat yang valid (contoh: 4 atau x = 4).");
    }

    private static int KonversiKeInt(long nilai)
    {
        if (nilai < int.MinValue || nilai > int.MaxValue)
            throw new JawabanEquationSolverTidakValidException("Nilai x berada di luar rentang bilangan bulat yang didukung.");

        return (int)nilai;
    }

    public override string ToString() => $"EquationSolver: {PanduanSingkat}";

    private Soal BuatSoalMudah()
    {
        int variasi = SumberAcak.Berikutnya(0, 3);
        string id = $"ES-M-{++_nomorSoal:D3}";

        return variasi switch
        {
            0 => BuatSoalMudahSatuLangkahKonstanta(id),
            1 => BuatSoalMudahSatuLangkahKoefisien(id),
            _ => BuatSoalMudahDuaLangkah(id)
        };
    }

    private Soal BuatSoalMudahSatuLangkahKonstanta(string id)
    {
        int x = SumberAcak.Berikutnya(2, 20);
        int b = SumberAcak.Berikutnya(2, 13);
        bool tambah = SumberAcak.Berikutnya(0, 2) == 1;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        int c = tambah ? x + b : x - b;
        string tandaAwal = tambah ? "+" : "-";
        string tandaLawannya = tambah ? "-" : "+";
        string operasiTeks = tambah ? $"Kurangi kedua ruas dengan {b}" : $"Tambahkan kedua ruas dengan {b}";
        string langkahPindah = xDiKanan ? $"{c} {tandaLawannya} {b} = x" : $"x = {c} {tandaLawannya} {b}";

        string persamaanAwal = SusunPersamaan($"x {tandaAwal} {b}", c.ToString(), xDiKanan);
        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, langkahPindah, operasiTeks, false),
            new(3, $"x = {x}", $"Sederhanakan {c} {tandaLawannya} {b}", false)
        };

        string penjelasan = $"Untuk mengisolasi x, {operasiTeks.ToLowerInvariant()} sehingga diperoleh {langkahPindah} dan x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Mudah, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalMudahSatuLangkahKoefisien(string id)
    {
        int a = SumberAcak.Berikutnya(2, 10);
        int x = SumberAcak.Berikutnya(2, 13);
        int c = a * x;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        string persamaanAwal = SusunPersamaan($"{a}x", c.ToString(), xDiKanan);
        string langkahBagi = xDiKanan ? $"{c} / {a} = x" : $"x = {c} / {a}";

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, langkahBagi, $"Bagi kedua ruas dengan {a}", false),
            new(3, $"x = {x}", $"Hasil pembagian {c} / {a}", false)
        };

        string penjelasan = $"Bagi kedua ruas dengan koefisien {a} agar x berdiri sendiri: {c} / {a} = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Mudah, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalMudahDuaLangkah(string id)
    {
        int a = SumberAcak.Berikutnya(2, 7);
        int x = SumberAcak.Berikutnya(2, 11);
        int b = SumberAcak.Berikutnya(1, 11);
        bool tambah = SumberAcak.Berikutnya(0, 2) == 1;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        int hasilAx = a * x;
        int c = tambah ? hasilAx + b : hasilAx - b;
        string tandaAwal = tambah ? "+" : "-";
        string tandaLawannya = tambah ? "-" : "+";
        string operasiKonstanta = tambah ? $"Kurangi kedua ruas dengan {b}" : $"Tambahkan kedua ruas dengan {b}";

        string persamaanAwal = SusunPersamaan($"{a}x {tandaAwal} {b}", c.ToString(), xDiKanan);
        string langkahPindah = SusunPersamaan($"{a}x", $"{c} {tandaLawannya} {b}", xDiKanan);
        string langkahSederhana = SusunPersamaan($"{a}x", hasilAx.ToString(), xDiKanan);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, langkahPindah, operasiKonstanta, false),
            new(3, langkahSederhana, $"Hitung {c} {tandaLawannya} {b}", false),
            new(4, $"x = {x}", $"Bagi kedua ruas dengan {a}", false)
        };

        string penjelasan = $"{operasiKonstanta} sehingga {langkahSederhana}, lalu bagi kedua ruas dengan {a} untuk memperoleh x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Mudah, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalSedang()
    {
        int variasi = SumberAcak.Berikutnya(0, 3);
        string id = $"ES-S-{++_nomorSoal:D3}";

        return variasi switch
        {
            0 => BuatSoalSedangVariabelDuaRuas(id),
            1 => BuatSoalSedangPecahanSederhana(id),
            _ => BuatSoalSedangKoefisienNegatif(id)
        };
    }

    private Soal BuatSoalSedangVariabelDuaRuas(string id)
    {
        int c = SumberAcak.Berikutnya(1, 5);
        int selisih = SumberAcak.Berikutnya(2, 5);
        int a = c + selisih;
        int x = SumberAcak.Berikutnya(2, 11);
        int b = SumberAcak.Berikutnya(1, 10);
        bool tambahKiri = SumberAcak.Berikutnya(0, 2) == 1;
        bool xBesarDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        int kiriKonstanta = tambahKiri ? b : -b;
        int d = selisih * x + kiriKonstanta;

        string ruasBesar = FormatEkspresiLinear(a, kiriKonstanta);
        string ruasKecil = FormatEkspresiLinear(c, d);
        string persamaanAwal = SusunPersamaan(ruasBesar, ruasKecil, xBesarDiKanan);

        string sukuKecilX = FormatSukuX(c);
        string sukuSelisih = FormatSukuX(selisih);
        int hasilKonstanta = d - kiriKonstanta;

        string setelahPindahX = SusunPersamaan(FormatEkspresiLinear(selisih, kiriKonstanta), d.ToString(), xBesarDiKanan);
        string setelahPindahKonstanta = SusunPersamaan(sukuSelisih, hasilKonstanta.ToString(), xBesarDiKanan);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, setelahPindahX, $"Kurangi kedua ruas dengan {sukuKecilX}", false),
            new(3, setelahPindahKonstanta, JelaskanOperasiKonstanta(kiriKonstanta), false),
            new(4, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = $"Kumpulkan suku x dengan mengurangi kedua ruas dengan {sukuKecilX}, lalu pindahkan konstanta hingga diperoleh {setelahPindahKonstanta} dan x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Sedang, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalSedangPecahanSederhana(string id)
    {
        int p = SumberAcak.Berikutnya(2, 7);
        int k = SumberAcak.Berikutnya(2, 10);
        int x = p * k;
        int b = SumberAcak.Berikutnya(1, 10);
        bool tambah = SumberAcak.Berikutnya(0, 2) == 1;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        int c = tambah ? k + b : k - b;
        string tandaAwal = tambah ? "+" : "-";
        string tandaLawannya = tambah ? "-" : "+";
        string operasiKonstanta = tambah ? $"Kurangi kedua ruas dengan {b}" : $"Tambahkan kedua ruas dengan {b}";

        string persamaanAwal = SusunPersamaan($"x/{p} {tandaAwal} {b}", c.ToString(), xDiKanan);
        string langkahPindah = SusunPersamaan($"x/{p}", $"{c} {tandaLawannya} {b}", xDiKanan);
        string langkahSederhana = SusunPersamaan($"x/{p}", k.ToString(), xDiKanan);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, langkahPindah, operasiKonstanta, false),
            new(3, langkahSederhana, $"Hitung {c} {tandaLawannya} {b}", false),
            new(4, $"x = {x}", $"Kalikan kedua ruas dengan {p}", false)
        };

        string penjelasan = $"{operasiKonstanta} sehingga {langkahSederhana}, kemudian kalikan kedua ruas dengan {p} untuk mendapatkan x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Sedang, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalSedangKoefisienNegatif(string id)
    {
        int a = SumberAcak.Berikutnya(2, 7);
        int x = SumberAcak.Berikutnya(2, 10);
        int b = a * x + SumberAcak.Berikutnya(2, 16);
        int c = b - a * x;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        string persamaanAwal = SusunPersamaan($"{b} - {a}x", c.ToString(), xDiKanan);
        string pindahSukuX = SusunPersamaan(b.ToString(), $"{c} + {a}x", xDiKanan);
        string pindahKonstanta = SusunPersamaan($"{b} - {c}", $"{a}x", xDiKanan);
        string sederhana = SusunPersamaan((b - c).ToString(), $"{a}x", xDiKanan);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, pindahSukuX, $"Tambahkan kedua ruas dengan {a}x", false),
            new(3, pindahKonstanta, $"Kurangi kedua ruas dengan {c}", false),
            new(4, sederhana, $"Sederhanakan {b} - {c}", false),
            new(5, $"x = {x}", $"Bagi kedua ruas dengan {a}", false)
        };

        string penjelasan = $"Pindahkan -{a}x dengan menambahkan {a}x pada kedua ruas menjadi {pindahSukuX}, kurangi {c} sehingga {sederhana}, lalu bagi dengan {a} untuk memperoleh x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Sedang, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalSulit()
    {
        int variasi = SumberAcak.Berikutnya(0, 3);
        string id = $"ES-L-{++_nomorSoal:D3}";

        return variasi switch
        {
            0 => BuatSoalSulitDistributifDuaRuas(id),
            1 => BuatSoalSulitPecahanMajemuk(id),
            _ => BuatSoalSulitGabunganKurung(id)
        };
    }

    private Soal BuatSoalSulitDistributifDuaRuas(string id)
    {
        int k = SumberAcak.Berikutnya(2, 5);
        int dalamX = SumberAcak.Berikutnya(1, 3);
        int a = k * dalamX;
        int c = SumberAcak.Berikutnya(1, a);
        int selisih = a - c;
        int b = SumberAcak.Berikutnya(1, 6);
        bool tambahDalam = SumberAcak.Berikutnya(0, 2) == 1;
        bool xBesarDiKanan = SumberAcak.Berikutnya(0, 2) == 1;
        int x = SumberAcak.Berikutnya(2, 10);

        int konstantaDistribusi = tambahDalam ? k * b : -k * b;
        int d = selisih * x + konstantaDistribusi;

        string isiKurung = $"{FormatSukuX(dalamX)} {(tambahDalam ? "+" : "-")} {b}";
        string ruasKurung = $"{k}({isiKurung})";
        string ruasKanan = FormatEkspresiLinear(c, d);
        string persamaanAwal = SusunPersamaan(ruasKurung, ruasKanan, xBesarDiKanan);

        string hasilDistribusi = FormatEkspresiLinear(a, konstantaDistribusi);
        string langkahDistribusi = SusunPersamaan(hasilDistribusi, ruasKanan, xBesarDiKanan);
        string sukuKecilX = FormatSukuX(c);
        string langkahKumpulX = SusunPersamaan(FormatEkspresiLinear(selisih, konstantaDistribusi), d.ToString(), xBesarDiKanan);
        int hasilKonstanta = d - konstantaDistribusi;
        string langkahKonstanta = SusunPersamaan(FormatSukuX(selisih), hasilKonstanta.ToString(), xBesarDiKanan);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, langkahDistribusi, $"Gunakan sifat distributif untuk membuka kurung {ruasKurung}", false),
            new(3, langkahKumpulX, $"Kurangi kedua ruas dengan {sukuKecilX}", false),
            new(4, langkahKonstanta, JelaskanOperasiKonstanta(konstantaDistribusi), false)
        };

        if (selisih != 1)
            langkah.Add(new(5, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false));

        string penjelasan = $"Buka kurung dengan sifat distributif menjadi {langkahDistribusi}, kelompokkan suku x dan konstanta hingga {langkahKonstanta}, sehingga x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Sulit, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalSulitPecahanMajemuk(string id)
    {
        int p = SumberAcak.Berikutnya(2, 5);
        int c = SumberAcak.Berikutnya(1, 4);
        // Pastikan selisih bukan kelipatan p agar koefisien x tetap berupa pecahan sebelum dikalikan p.
        int selisih = p == 2 ? 3 : SumberAcak.Berikutnya(2, p);
        int k = c * p;
        int a = k + selisih;
        int x = SumberAcak.Berikutnya(3, 9);
        int minD = (selisih * x) / p + 1;
        int d = SumberAcak.Berikutnya(minD, minD + 4);
        int b = p * d - selisih * x;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        string pembilang = FormatEkspresiLinear(a, b);
        string ruasPecahan = $"({pembilang}) / {p}";
        string ruasKanan = FormatEkspresiLinear(c, d);
        string persamaanAwal = SusunPersamaan(ruasPecahan, ruasKanan, xDiKanan);

        int kananKonstanta = p * d;
        int totalKanan = selisih * x;
        string ruasKananDikali = FormatEkspresiLinear(k, kananKonstanta);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, SusunPersamaan(pembilang, ruasKananDikali, xDiKanan), $"Kalikan kedua ruas dengan {p}", false),
            new(3, SusunPersamaan(FormatEkspresiLinear(selisih, b), kananKonstanta.ToString(), xDiKanan), $"Kurangi kedua ruas dengan {k}x", false),
            new(4, SusunPersamaan($"{selisih}x", totalKanan.ToString(), xDiKanan), JelaskanOperasiKonstanta(b), false),
            new(5, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = $"Kalikan kedua ruas dengan penyebut {p} terlebih dahulu menjadi {SusunPersamaan(pembilang, ruasKananDikali, xDiKanan)}, lalu kumpulkan suku x dan konstanta hingga x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Sulit, persamaanAwal, x, langkah, penjelasan);
    }

    private Soal BuatSoalSulitGabunganKurung(string id)
    {
        int p = SumberAcak.Berikutnya(3, 7);
        int q = SumberAcak.Berikutnya(1, p - 1);
        int selisih = p - q;
        int b = SumberAcak.Berikutnya(1, 7);
        int x = SumberAcak.Berikutnya(2, 10);
        bool tambahDalam = SumberAcak.Berikutnya(0, 2) == 1;
        bool xDiKanan = SumberAcak.Berikutnya(0, 2) == 1;

        int konstantaDistribusi = tambahDalam ? p * b : -p * b;
        int c = selisih * x + konstantaDistribusi;

        string ruasKurung = $"{p}(x {(tambahDalam ? "+" : "-")} {b}) - {FormatSukuX(q)}";
        string persamaanAwal = SusunPersamaan(ruasKurung, c.ToString(), xDiKanan);
        string hasilDistribusi = $"{p}x {(tambahDalam ? "+" : "-")} {p * b} - {FormatSukuX(q)}";
        string gabungX = FormatEkspresiLinear(selisih, konstantaDistribusi);
        string pindahKonstanta = SusunPersamaan(FormatSukuX(selisih), (c - konstantaDistribusi).ToString(), xDiKanan);

        var langkah = new List<LangkahPersamaan>
        {
            new(1, persamaanAwal, "Persamaan awal", false),
            new(2, SusunPersamaan(hasilDistribusi, c.ToString(), xDiKanan), "Gunakan sifat distributif untuk membuka kurung", false),
            new(3, SusunPersamaan(gabungX, c.ToString(), xDiKanan), $"Gabungkan suku sejenis ({p}x - {FormatSukuX(q)})", false),
            new(4, pindahKonstanta, JelaskanOperasiKonstanta(konstantaDistribusi), false),
            new(5, $"x = {x}", $"Bagi kedua ruas dengan {selisih}", false)
        };

        string penjelasan = $"Buka kurung, gabungkan suku sejenis menjadi {SusunPersamaan(gabungX, c.ToString(), xDiKanan)}, lalu isolasi x sehingga x = {x}.";
        return BuatObjekSoal(id, TingkatKesulitan.Sulit, persamaanAwal, x, langkah, penjelasan);
    }

    private static Soal BuatObjekSoal(
        string id,
        TingkatKesulitan level,
        string persamaanAwal,
        int nilaiX,
        IEnumerable<LangkahPersamaan> langkah,
        string penjelasan)
        => new(id, level, $"{persamaanAwal}, tentukan nilai x!", nilaiX, langkah, penjelasan);

    private static string SusunPersamaan(string ruasVariabel, string ruasLain, bool variabelDiKanan)
        => variabelDiKanan ? $"{ruasLain} = {ruasVariabel}" : $"{ruasVariabel} = {ruasLain}";

    private static string FormatSukuX(int koefisien) => koefisien switch
    {
        1 => "x",
        -1 => "-x",
        _ => $"{koefisien}x"
    };

    private static string FormatEkspresiLinear(int koefX, int konstanta)
    {
        var sb = new StringBuilder();
        if (koefX != 0)
            sb.Append(FormatSukuX(koefX));

        if (konstanta != 0)
        {
            if (sb.Length > 0)
                sb.Append(konstanta > 0 ? $" + {konstanta}" : $" - {Math.Abs(konstanta)}");
            else
                sb.Append(konstanta.ToString(CultureInfo.InvariantCulture));
        }

        return sb.Length > 0 ? sb.ToString() : "0";
    }

    private static string JelaskanOperasiKonstanta(int konstanta)
    {
        if (konstanta > 0)
            return $"Kurangi kedua ruas dengan {konstanta}";
        if (konstanta < 0)
            return $"Tambahkan kedua ruas dengan {Math.Abs(konstanta)}";
        return "Pertahankan konstanta";
    }

    private static PersamaanLinear TerapkanOperasiKePersamaan(PersamaanLinear p, string operasi)
    {
        string teks = NormalisasiTeksMatematika(operasi);

        if (CobaAmbilOperasiKata(teks, out char simbolKata, out string sisaKata))
        {
            if (simbolKata is '+' or '-')
                return TerapkanTambahKurang(p, simbolKata == '+', sisaKata);

            return TerapkanKaliBagi(p, simbolKata == '*', sisaKata);
        }

        char simbol = teks[0];
        string argumen = teks[1..].Trim();

        return simbol switch
        {
            '+' or '-' => TerapkanTambahKurang(p, simbol == '+', argumen),
            '*' => TerapkanKaliBagi(p, true, argumen),
            '/' or ':' => TerapkanKaliBagi(p, false, argumen),
            _ => throw new JawabanEquationSolverTidakValidException(
                "Format operasi tidak dikenali. Gunakan contoh seperti '+ 5', '- 2x', '* 3', '/ 2', atau tulis persamaan baru.")
        };
    }

    private static PersamaanLinear TerapkanTambahKurang(PersamaanLinear p, bool tambah, string argumen)
    {
        if (string.IsNullOrWhiteSpace(argumen))
            throw new JawabanEquationSolverTidakValidException("Nilai operasi penjumlahan atau pengurangan wajib diisi.");

        var suku = new PemindaiEkspresi(argumen).Parse();
        if (suku.KoefX != Pecahan.Nol && suku.Konstanta != Pecahan.Nol)
            throw new JawabanEquationSolverTidakValidException("Gunakan satu suku per langkah (mis. '- 2x' atau '+ 4').");

        if (!tambah)
            suku = new EkspresiLinear(-suku.KoefX, -suku.Konstanta);

        return new PersamaanLinear(
            new EkspresiLinear(p.Kiri.KoefX + suku.KoefX, p.Kiri.Konstanta + suku.Konstanta),
            new EkspresiLinear(p.Kanan.KoefX + suku.KoefX, p.Kanan.Konstanta + suku.Konstanta));
    }

    private static PersamaanLinear TerapkanKaliBagi(PersamaanLinear p, bool kali, string argumen)
    {
        if (string.IsNullOrWhiteSpace(argumen))
            throw new JawabanEquationSolverTidakValidException("Faktor perkalian atau pembagian wajib diisi.");

        var faktor = new PemindaiEkspresi(argumen).Parse();
        if (faktor.KoefX != Pecahan.Nol)
            throw new JawabanEquationSolverTidakValidException("Perkalian atau pembagian kedua ruas tidak boleh memuat variabel x.");

        if (faktor.Konstanta == Pecahan.Nol)
            throw new JawabanEquationSolverTidakValidException("Pembagian atau perkalian dengan nol tidak diperbolehkan.");

        Pecahan pengali = kali ? faktor.Konstanta : Pecahan.Satu / faktor.Konstanta;
        return new PersamaanLinear(
            new EkspresiLinear(p.Kiri.KoefX * pengali, p.Kiri.Konstanta * pengali),
            new EkspresiLinear(p.Kanan.KoefX * pengali, p.Kanan.Konstanta * pengali));
    }

    private static bool CobaAmbilOperasiKata(string teks, out char simbol, out string sisa)
    {
        ReadOnlySpan<(string Awalan, char Simbol)> petaKata =
        [
            ("tambah", '+'),
            ("kurangi", '-'),
            ("kurang", '-'),
            ("kali", '*'),
            ("bagi", '/')
        ];

        foreach (var (awalan, s) in petaKata)
        {
            if (teks.StartsWith(awalan, StringComparison.OrdinalIgnoreCase) &&
                (teks.Length == awalan.Length || char.IsWhiteSpace(teks[awalan.Length])))
            {
                simbol = s;
                sisa = teks[awalan.Length..].Trim();
                return true;
            }
        }

        simbol = '\0';
        sisa = string.Empty;
        return false;
    }

    private static bool ApakahKandidatLangkahValid(
        PersamaanLinear awal,
        PersamaanLinear kandidat,
        string teksAwal,
        string teksKandidat)
    {
        if (kandidat.Kiri.KoefX == kandidat.Kanan.KoefX)
            return false;

        if (SolusiTunggal(awal) != SolusiTunggal(kandidat))
            return false;

        int skorAwal = HitungSkorKerumitan(awal);
        int skorKandidat = HitungSkorKerumitan(kandidat);
        if (skorKandidat < skorAwal)
            return true;

        // Izinkan penyederhanaan aritmetika atau pertukaran ruas selama kandidat sudah dalam bentuk kanonik sederhana
        bool samaAtauBertukarRuas = kandidat == awal
            || (kandidat.Kiri == awal.Kanan && kandidat.Kanan == awal.Kiri);

        if (skorKandidat == skorAwal && samaAtauBertukarRuas)
            return !string.Equals(NormalisasiSpasi(teksAwal), NormalisasiSpasi(teksKandidat), StringComparison.OrdinalIgnoreCase)
                && string.Equals(NormalisasiSpasi(teksKandidat), NormalisasiSpasi(FormatPersamaan(kandidat)), StringComparison.OrdinalIgnoreCase);

        return false;
    }

    private static int HitungSkorKerumitan(PersamaanLinear p)
    {
        int skor = 0;

        if (p.Kiri.KoefX != Pecahan.Nol && p.Kanan.KoefX != Pecahan.Nol)
            skor += 100;

        skor += HitungPenaltiPecahan(p.Kiri.KoefX)
              + HitungPenaltiPecahan(p.Kiri.Konstanta)
              + HitungPenaltiPecahan(p.Kanan.KoefX)
              + HitungPenaltiPecahan(p.Kanan.Konstanta);

        if (p.Kiri.KoefX != Pecahan.Nol && p.Kiri.Konstanta != Pecahan.Nol)
            skor += 10;

        if (p.Kanan.KoefX != Pecahan.Nol && p.Kanan.Konstanta != Pecahan.Nol)
            skor += 10;

        if (p.Kiri.KoefX == Pecahan.Nol || p.Kanan.KoefX == Pecahan.Nol)
        {
            Pecahan koefAktif = p.Kiri.KoefX != Pecahan.Nol ? p.Kiri.KoefX : p.Kanan.KoefX;
            if (koefAktif != Pecahan.Satu)
                skor += 5;
        }

        return skor;
    }

    private static int HitungPenaltiPecahan(Pecahan nilai) => nilai.Penyebut > 1 ? 20 : 0;

    private static PersamaanLinear ParsePersamaan(string? ekspresi)
    {
        if (string.IsNullOrWhiteSpace(ekspresi))
            throw new JawabanEquationSolverTidakValidException("Ekspresi persamaan wajib diisi.");

        string normal = NormalisasiTeksMatematika(ekspresi);
        string[] ruas = normal.Split('=');
        if (ruas.Length != 2 || string.IsNullOrWhiteSpace(ruas[0]) || string.IsNullOrWhiteSpace(ruas[1]))
            throw new JawabanEquationSolverTidakValidException($"Format persamaan '{ekspresi}' tidak valid. Harus memuat tepat satu tanda '='.");

        var kiri = new PemindaiEkspresi(ruas[0]).Parse();
        var kanan = new PemindaiEkspresi(ruas[1]).Parse();
        return new PersamaanLinear(kiri, kanan);
    }

    private static void PastikanSolusiTunggal(PersamaanLinear p)
    {
        if (p.Kiri.KoefX == p.Kanan.KoefX)
            throw new JawabanEquationSolverTidakValidException("Persamaan tidak memiliki solusi tunggal untuk variabel x.");
    }

    private static Pecahan SolusiTunggal(PersamaanLinear p)
        => (p.Kanan.Konstanta - p.Kiri.Konstanta) / (p.Kiri.KoefX - p.Kanan.KoefX);

    private static string FormatPersamaan(PersamaanLinear p)
        => $"{FormatEkspresi(p.Kiri)} = {FormatEkspresi(p.Kanan)}";

    private static List<BlokPersamaan> UraiBlokRuas(string teksRuas)
    {
        var tokenMentah = PisahkanSukuRuas(teksRuas);
        var hasil = new List<BlokPersamaan>();

        foreach (string token in tokenMentah)
        {
            string bersih = token.Trim();
            if (string.IsNullOrEmpty(bersih))
                continue;

            int indeksTutup = bersih.LastIndexOf(')');
            if (bersih.StartsWith('(') && indeksTutup > 0)
            {
                string sesudah = bersih[(indeksTutup + 1)..].Trim();
                if (sesudah.StartsWith('/'))
                {
                    var penyebutExpr = new PemindaiEkspresi(sesudah[1..]).Parse();
                    int penyebutPecahan = KonversiKeInt(penyebutExpr.Konstanta.Pembilang);
                    var sukuPembilang = UraiBlokRuas(bersih[1..indeksTutup]);
                    hasil.Add(new BlokPersamaan(
                        JenisBlokPersamaan.PecahanMajemuk,
                        bersih,
                        bersih,
                        0,
                        penyebutPecahan,
                        punyaFaktorDiseret: true,
                        nilaiFaktorDiseret: penyebutPecahan,
                        faktorAdalahPembagi: true,
                        sukuPembilang: sukuPembilang));
                    continue;
                }
            }

            int idxBuka = bersih.IndexOf('(');
            if (idxBuka >= 0 && indeksTutup > idxBuka
                && bersih[(idxBuka + 1)..indeksTutup].Contains('x', StringComparison.OrdinalIgnoreCase))
            {
                string tampilKurung = FormatTampilSuku(bersih, hasil.Count == 0);
                string awalanPengali = bersih[..idxBuka].Trim();
                int pengali = awalanPengali switch
                {
                    "" or "+" => 1,
                    "-" => -1,
                    _ => KonversiKeInt(new PemindaiEkspresi(awalanPengali).Parse().Konstanta.Pembilang)
                };
                var sukuDalamKurung = UraiBlokRuas(bersih[(idxBuka + 1)..indeksTutup]);
                hasil.Add(new BlokPersamaan(
                    JenisBlokPersamaan.KurungDistributif,
                    tampilKurung,
                    bersih,
                    pengali,
                    1,
                    punyaFaktorDiseret: false,
                    nilaiFaktorDiseret: pengali,
                    faktorAdalahPembagi: false,
                    sukuPembilang: null,
                    sukuDalamKurung: sukuDalamKurung));
                continue;
            }

            var expr = new PemindaiEkspresi(bersih).Parse();
            if (expr.KoefX == Pecahan.Nol && expr.Konstanta == Pecahan.Nol)
                continue;

            string tampil = FormatTampilSuku(bersih, hasil.Count == 0);
            if (expr.KoefX != Pecahan.Nol)
            {
                int penyebut = KonversiKeInt(expr.KoefX.Penyebut);
                int pembilang = KonversiKeInt(expr.KoefX.Pembilang);
                bool tunggal = tokenMentah.Count == 1;
                bool punyaFaktor = penyebut > 1 || (tunggal && pembilang != 1);
                int nilaiFaktor = penyebut > 1 ? penyebut : pembilang;

                List<BlokPersamaan>? sukuPembilang = null;
                if (penyebut > 1)
                {
                    string teksPembilang = FormatSukuX(pembilang);
                    sukuPembilang =
                    [
                        new BlokPersamaan(JenisBlokPersamaan.SukuVariabel, teksPembilang, teksPembilang, pembilang)
                    ];
                }

                hasil.Add(new BlokPersamaan(
                    JenisBlokPersamaan.SukuVariabel,
                    tampil,
                    bersih,
                    pembilang,
                    penyebut,
                    punyaFaktor,
                    nilaiFaktor,
                    penyebut > 1,
                    sukuPembilang));
            }
            else
            {
                int nilai = KonversiKeInt(expr.Konstanta.Pembilang);
                int penyebut = KonversiKeInt(expr.Konstanta.Penyebut);
                hasil.Add(new BlokPersamaan(JenisBlokPersamaan.SukuKonstanta, tampil, bersih, nilai, penyebut));
            }
        }

        return hasil;
    }

    private static List<string> PisahkanSukuRuas(string teksRuas)
    {
        var hasil = new List<string>();
        string trimmed = teksRuas.Trim();
        int awal = 0;
        int kedalamanKurung = 0;

        for (int i = 0; i < trimmed.Length; i++)
        {
            char c = trimmed[i];
            if (c == '(') kedalamanKurung++;
            else if (c == ')' && kedalamanKurung > 0) kedalamanKurung--;
            else if (kedalamanKurung == 0 && i > awal && (c is '+' or '-'))
            {
                char sebelum = '\0';
                for (int j = i - 1; j >= awal; j--)
                {
                    if (!char.IsWhiteSpace(trimmed[j]))
                    {
                        sebelum = trimmed[j];
                        break;
                    }
                }

                if (sebelum is not ('\0' or '*' or '/' or ':'))
                {
                    hasil.Add(trimmed[awal..i].Trim());
                    awal = i;
                }
            }
        }

        if (awal < trimmed.Length)
            hasil.Add(trimmed[awal..].Trim());

        return hasil;
    }

    private static string GabungkanBlokRuas(IReadOnlyList<BlokPersamaan> blok)
    {
        if (blok.Count == 0)
            return "0";

        return string.Join(" ", blok.Select((b, i) => FormatTampilSuku(b.EkspresiSuku, pertama: i == 0)));
    }

    private static TugasPenyederhanaan? CekTugasGabungSukuSejenis(
        IReadOnlyList<BlokPersamaan> ruas,
        string persamaanSaatIni)
    {
        var daftarVar = ruas.Where(b => b.Jenis == JenisBlokPersamaan.SukuVariabel).ToList();
        if (daftarVar.Count < 2)
            return null;

        int totalKoef = daftarVar.Sum(v => v.KoefisienAtauNilai);
        string sukuPertama = FormatTampilSuku(daftarVar[0].EkspresiSuku, pertama: true);
        string sukuKedua = FormatTampilSuku(daftarVar[1].EkspresiSuku, pertama: false);
        string ekspresiGabung = $"{sukuPertama} {sukuKedua}";
        string target = FormatPersamaan(ParsePersamaan(persamaanSaatIni));

        return new TugasPenyederhanaan(
            JenisTugasPenyederhanaan.SederhanakanVariabel,
            "Sederhanakan suku variabel sejenis:",
            $"{ekspresiGabung} =",
            null,
            totalKoef,
            0,
            target,
            $"{target}   (sederhanakan {ekspresiGabung} = {FormatSukuX(totalKoef)})");
    }

    private static string FormatTampilSuku(string suku, bool pertama)
    {
        string bersih = suku.Trim();
        if (pertama)
        {
            if (bersih.StartsWith('+'))
                return bersih[1..].TrimStart();
            if (bersih.StartsWith('-'))
                return "-" + bersih[1..].TrimStart();
            return bersih;
        }

        if (bersih.StartsWith('+') || bersih.StartsWith('-'))
            return $"{bersih[0]} {bersih[1..].TrimStart()}";

        return $"+ {bersih}";
    }

    private static string FormatSukuRingkas(EkspresiLinear suku)
    {
        if (suku.KoefX != Pecahan.Nol)
        {
            Pecahan absX = suku.KoefX.Pembilang < 0 ? -suku.KoefX : suku.KoefX;
            if (absX == Pecahan.Satu)
                return "x";
            if (absX.Penyebut == 1)
                return $"{absX.Pembilang}x";
            if (absX.Pembilang == 1)
                return $"x/{absX.Penyebut}";
            return $"({absX.Pembilang}/{absX.Penyebut})x";
        }

        Pecahan absK = suku.Konstanta.Pembilang < 0 ? -suku.Konstanta : suku.Konstanta;
        return absK.Penyebut == 1
            ? absK.Pembilang.ToString(CultureInfo.InvariantCulture)
            : $"{absK.Pembilang}/{absK.Penyebut}";
    }

    private static string FormatEkspresi(EkspresiLinear e)
    {
        var sb = new StringBuilder();
        if (e.KoefX != Pecahan.Nol)
        {
            if (e.KoefX == Pecahan.Satu)
                sb.Append('x');
            else if (e.KoefX == -Pecahan.Satu)
                sb.Append("-x");
            else if (e.KoefX.Penyebut == 1)
                sb.Append($"{e.KoefX.Pembilang}x");
            else if (e.KoefX.Pembilang == 1)
                sb.Append($"x/{e.KoefX.Penyebut}");
            else if (e.KoefX.Pembilang == -1)
                sb.Append($"-x/{e.KoefX.Penyebut}");
            else
                sb.Append($"{e.KoefX.Pembilang}x/{e.KoefX.Penyebut}");
        }

        if (e.Konstanta != Pecahan.Nol)
        {
            Pecahan abs = e.Konstanta.Pembilang < 0 ? -e.Konstanta : e.Konstanta;
            string teksAbs = abs.Penyebut == 1 ? abs.Pembilang.ToString(CultureInfo.InvariantCulture) : $"{abs.Pembilang}/{abs.Penyebut}";

            if (sb.Length > 0)
                sb.Append(e.Konstanta.Pembilang > 0 ? $" + {teksAbs}" : $" - {teksAbs}");
            else
                sb.Append(e.Konstanta.Pembilang < 0 ? $"-{teksAbs}" : teksAbs);
        }

        return sb.Length > 0 ? sb.ToString() : "0";
    }

    private static string NormalisasiTeksMatematika(string teks)
        => teks.Trim()
            .Replace('×', '*')
            .Replace('÷', '/')
            .Replace('−', '-');

    private static string NormalisasiSpasi(string teks)
        => string.Join("", teks.Where(c => !char.IsWhiteSpace(c)));

    private readonly record struct Pecahan
    {
        public static readonly Pecahan Nol = new(0, 1);
        public static readonly Pecahan Satu = new(1, 1);

        public long Pembilang { get; }
        public long Penyebut { get; }

        public Pecahan(long pembilang, long penyebut)
        {
            if (penyebut == 0)
                throw new JawabanEquationSolverTidakValidException("Pembagian dengan nol tidak diperbolehkan.");

            if (pembilang == 0)
            {
                Pembilang = 0;
                Penyebut = 1;
                return;
            }

            if (pembilang == long.MinValue || penyebut == long.MinValue)
                throw new JawabanEquationSolverTidakValidException("Angka pada ekspresi terlalu besar untuk diproses.");

            if (penyebut < 0)
            {
                pembilang = -pembilang;
                penyebut = -penyebut;
            }

            long fpb = HitungFpb(Math.Abs(pembilang), penyebut);
            Pembilang = pembilang / fpb;
            Penyebut = penyebut / fpb;
        }

        public static implicit operator Pecahan(long nilai) => new(nilai, 1);

        public static Pecahan operator -(Pecahan a) => new(-a.Pembilang, a.Penyebut);

        public static Pecahan operator +(Pecahan a, Pecahan b)
            => new(checked(a.Pembilang * b.Penyebut + b.Pembilang * a.Penyebut), checked(a.Penyebut * b.Penyebut));

        public static Pecahan operator -(Pecahan a, Pecahan b)
            => new(checked(a.Pembilang * b.Penyebut - b.Pembilang * a.Penyebut), checked(a.Penyebut * b.Penyebut));

        public static Pecahan operator *(Pecahan a, Pecahan b)
            => new(checked(a.Pembilang * b.Pembilang), checked(a.Penyebut * b.Penyebut));

        public static Pecahan operator /(Pecahan a, Pecahan b)
        {
            if (b.Pembilang == 0)
                throw new JawabanEquationSolverTidakValidException("Pembagian dengan nol tidak diperbolehkan.");

            return new(checked(a.Pembilang * b.Penyebut), checked(a.Penyebut * b.Pembilang));
        }

        private static long HitungFpb(long a, long b)
        {
            while (b != 0)
            {
                long sisa = a % b;
                a = b;
                b = sisa;
            }

            return a;
        }
    }

    private readonly record struct EkspresiLinear(Pecahan KoefX, Pecahan Konstanta);

    private readonly record struct PersamaanLinear(EkspresiLinear Kiri, EkspresiLinear Kanan);

    private ref struct PemindaiEkspresi
    {
        private readonly string _teks;
        private int _indeks;

        public PemindaiEkspresi(string teks)
        {
            _teks = teks;
            _indeks = 0;
        }

        public EkspresiLinear Parse()
        {
            var hasil = ParseEkspresi();
            LewatiSpasi();
            if (_indeks < _teks.Length)
                throw new JawabanEquationSolverTidakValidException($"Karakter tidak terduga '{_teks[_indeks]}' pada ekspresi '{_teks}'.");

            return hasil;
        }

        private EkspresiLinear ParseEkspresi()
        {
            var hasil = ParseSuku();

            while (true)
            {
                LewatiSpasi();
                if (_indeks >= _teks.Length)
                    break;

                char op = _teks[_indeks];
                if (op is not ('+' or '-'))
                    break;

                _indeks++;
                var kanan = ParseSuku();
                hasil = op == '+'
                    ? new EkspresiLinear(hasil.KoefX + kanan.KoefX, hasil.Konstanta + kanan.Konstanta)
                    : new EkspresiLinear(hasil.KoefX - kanan.KoefX, hasil.Konstanta - kanan.Konstanta);
            }

            return hasil;
        }

        private EkspresiLinear ParseSuku()
        {
            var hasil = ParseFaktor();

            while (true)
            {
                LewatiSpasi();
                if (_indeks >= _teks.Length)
                    break;

                char c = _teks[_indeks];
                if (c is '*' or '/' or ':')
                {
                    _indeks++;
                    var kanan = ParseFaktor();
                    hasil = c == '*' ? Kalikan(hasil, kanan) : Bagi(hasil, kanan);
                }
                else if (c is '(' or 'x' or 'X')
                {
                    var kanan = ParseFaktor();
                    hasil = Kalikan(hasil, kanan);
                }
                else
                {
                    break;
                }
            }

            return hasil;
        }

        private EkspresiLinear ParseFaktor()
        {
            LewatiSpasi();
            if (_indeks >= _teks.Length)
                throw new JawabanEquationSolverTidakValidException($"Ekspresi '{_teks}' tidak lengkap.");

            char c = _teks[_indeks];
            if (c is '+' or '-')
            {
                _indeks++;
                var dalam = ParseFaktor();
                return c == '-' ? new EkspresiLinear(-dalam.KoefX, -dalam.Konstanta) : dalam;
            }

            if (c == '(')
            {
                _indeks++;
                var dalam = ParseEkspresi();
                LewatiSpasi();
                if (_indeks >= _teks.Length || _teks[_indeks] != ')')
                    throw new JawabanEquationSolverTidakValidException($"Kurung tutup ')' tidak ditemukan pada ekspresi '{_teks}'.");

                _indeks++;
                return dalam;
            }

            if (c is 'x' or 'X')
            {
                _indeks++;
                return new EkspresiLinear(Pecahan.Satu, Pecahan.Nol);
            }

            if (char.IsDigit(c))
                return new EkspresiLinear(Pecahan.Nol, BacaBilangan());

            throw new JawabanEquationSolverTidakValidException($"Token '{c}' tidak valid pada ekspresi '{_teks}'.");
        }

        private Pecahan BacaBilangan()
        {
            int awal = _indeks;
            while (_indeks < _teks.Length && char.IsDigit(_teks[_indeks]))
                _indeks++;

            if (!long.TryParse(_teks.AsSpan(awal, _indeks - awal), NumberStyles.None, CultureInfo.InvariantCulture, out long nilai))
                throw new JawabanEquationSolverTidakValidException($"Angka pada ekspresi '{_teks}' terlalu besar.");

            return new Pecahan(nilai, 1);
        }

        private void LewatiSpasi()
        {
            while (_indeks < _teks.Length && char.IsWhiteSpace(_teks[_indeks]))
                _indeks++;
        }

        private static EkspresiLinear Kalikan(EkspresiLinear kiri, EkspresiLinear kanan)
        {
            if (kiri.KoefX != Pecahan.Nol && kanan.KoefX != Pecahan.Nol)
                throw new JawabanEquationSolverTidakValidException("Operasi perkalian antar variabel x tidak didukung pada persamaan linear.");

            return new EkspresiLinear(
                kiri.KoefX * kanan.Konstanta + kanan.KoefX * kiri.Konstanta,
                kiri.Konstanta * kanan.Konstanta);
        }

        private static EkspresiLinear Bagi(EkspresiLinear kiri, EkspresiLinear kanan)
        {
            if (kanan.KoefX != Pecahan.Nol)
                throw new JawabanEquationSolverTidakValidException("Pembagian dengan variabel x tidak didukung.");

            if (kanan.Konstanta == Pecahan.Nol)
                throw new JawabanEquationSolverTidakValidException("Pembagian dengan nol tidak diperbolehkan.");

            return new EkspresiLinear(kiri.KoefX / kanan.Konstanta, kiri.Konstanta / kanan.Konstanta);
        }
    }
}
