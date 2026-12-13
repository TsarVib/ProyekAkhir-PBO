# Algequest

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): ![Link Release](https://github.com/TsarVib/ProyekAkhir-PBO/releases)

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Firsto Al Kautsar Jagad Kurniaji | 5025251020 | tsarvib |
| Dafa Dega Wijaya | 5025251195 | Dafadega06 |
| Gede Mahendra Nanda Udrayana | 5025251224 | Kisahsipemula |

## Ide dan pembeda

- Ide dalam satu kalimat: Algequest adalah aplikasi edukasi desktop untuk siswa SMP (kelas 8-9) yang kesulitan memahami aljabar dan konsep pindah ruas, dengan dua mode interaktif (*Detektif Persamaan* dan *Equation Solver*), soal acak, serta umpan balik edukatif.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Fokus khusus pada aljabar SMP dengan melatih pencarian langkah keliru (*Detektif Persamaan*) dan praktik pindah ruas bertahap (*Equation Solver*), dilengkapi soal acak, penjelasan alasan matematis tiap jawaban, serta berjalan offline.

## Untuk guru

- Mata pelajaran dan jenjang: Matematika, SMP kelas 8-9 (Aljabar).
- Tujuan belajar: Siswa mampu menyelesaikan persamaan aljabar linear, memahami alasan matematis di balik perpindahan ruas (termasuk saat variabel berada di ruas kanan), mengidentifikasi kesalahan langkah, serta memodelkan soal cerita sederhana menjadi persamaan matematika.
- Cakupan materi (dan sumber rujukannya): Persamaan Linear dan Pertidaksamaan Linear Satu Variabel serta pengantar pemodelan aljabar, mengacu pada buku *Matematika untuk SMP/MTs Kelas VIII* (Tohir dkk., Kemendikbudristek, 2022, Bab 3) dan *Kelas IX* (Kristanto dkk., Kemendikbudristek, 2022, Bab 1).
- Cara menjalankan dan memakai: Unduh dan ekstrak paket rilis (`.zip`) dari GitHub Releases, lalu jalankan berkas `.exe` utama di Windows tanpa Visual Studio atau internet. Pilih mode dan level dari menu utama, kerjakan soal sambil membaca umpan balik tiap langkah, lalu cek progres pada halaman riwayat.

## Rancangan

Arsitektur **Algequest** memisahkan logika murni di proyek `src/Logika` dari antarmuka Windows Forms dan akses berkas di `src/Aplikasi`.

Pola desain yang diterapkan:
- **Strategy & Dependency Injection:** `ISumberAcak` (`SumberAcakSistem`, `SumberAcakDeterministik`) untuk pembangkitan soal acak dan `IPenyimpanan` (`PenyimpananJson`, `PenyimpananMemori`) untuk persistensi progres, keduanya disuntikkan melalui konstruktor.
- **Polimorfisme / Template Method:** `ModePembelajaran` (`abstract`) mendefinisikan kerangka pembuatan soal acak dan evaluasi jawaban yang di-override oleh `DetektifPersamaan` dan `EquationSolver`.
- **Observer (Event):** `ProgresBelajar` memicu event `ProgresBerubah` saat progres diperbarui, dan `FormUtama` berlangganan event tersebut untuk menyegarkan tampilan.

```mermaid
classDiagram
    %% ===== PROYEK LOGIKA (Logika Murni - K7) =====

    class TingkatKesulitan {
        <<enumeration>>
        Mudah
        Sedang
        Sulit
    }

    class ISumberAcak {
        <<interface>>
        +Berikutnya(int minInklusif, int maksEksklusif) int
        +AcakUrutan~T~(IList~T~ daftar) void
    }

    class SumberAcakDasar {
        <<abstract>>
        -Random _random
        #SumberAcakDasar(Random random)
        +Berikutnya(int minInklusif, int maksEksklusif) int
        +AcakUrutan~T~(IList~T~ daftar) void
    }

    class SumberAcakSistem {
        +SumberAcakSistem()
    }

    class SumberAcakDeterministik {
        +SumberAcakDeterministik(int seed)
    }

    class LangkahPersamaan {
        +int NomorLangkah
        +string Ekspresi
        +string Keterangan
        +bool AdalahSalah
        +LangkahPersamaan(int nomorLangkah, string ekspresi, string keterangan, bool adalahSalah)
        +ToString() string
    }

    class Soal {
        -List~LangkahPersamaan~ _langkah
        +string Id
        +TingkatKesulitan Level
        +string Pertanyaan
        +int NilaiVariabelBenar
        +IReadOnlyList~LangkahPersamaan~ Langkah
        +string Penjelasan
        +Soal(string id, TingkatKesulitan level, string pertanyaan, int nilaiVariabelBenar, IEnumerable~LangkahPersamaan~ langkah, string penjelasan)
        +ToString() string
    }

    class HasilEvaluasi {
        +bool Benar
        +int PoinDiperoleh
        +string UmpanBalik
        +HasilEvaluasi(bool benar, int poinDiperoleh, string umpanBalik)
        +ToString() string
    }

    class JenisBlokPersamaan {
        <<enumeration>>
        SukuVariabel
        SukuKonstanta
        KurungDistributif
        PecahanMajemuk
    }

    class BlokPersamaan {
        -List~BlokPersamaan~ _sukuPembilang
        -List~BlokPersamaan~ _sukuDalamKurung
        +JenisBlokPersamaan Jenis
        +string TeksTampil
        +string EkspresiSuku
        +int KoefisienAtauNilai
        +int Penyebut
        +bool PunyaFaktorDiseret
        +int NilaiFaktorDiseret
        +bool FaktorAdalahPembagi
        +IReadOnlyList~BlokPersamaan~ SukuPembilang
        +IReadOnlyList~BlokPersamaan~ SukuDalamKurung
        +bool BisaDiseretSebagaiSuku
        +bool BisaBukaKurung
        +BlokPersamaan(...)
        +ToString() string
    }

    class KeadaanPersamaan {
        -List~BlokPersamaan~ _ruasKiri
        -List~BlokPersamaan~ _ruasKanan
        +string EkspresiSaatIni
        +IReadOnlyList~BlokPersamaan~ RuasKiri
        +IReadOnlyList~BlokPersamaan~ RuasKanan
        +bool SudahSelesai
        +int? NilaiSolusi
        +KeadaanPersamaan(string ekspresiSaatIni, IEnumerable~BlokPersamaan~ ruasKiri, IEnumerable~BlokPersamaan~ ruasKanan, bool sudahSelesai, int? nilaiSolusi)
        +ToString() string
    }

    class JenisTugasPenyederhanaan {
        <<enumeration>>
        HitungKonstanta
        SederhanakanVariabel
        DistributifKurung
    }

    class TugasPenyederhanaan {
        +JenisTugasPenyederhanaan Jenis
        +string PromptUtama
        +string LabelInputPertama
        +string? LabelInputKedua
        +int TargetNilaiPertama
        +int TargetNilaiKedua
        +string PersamaanSetelahSelesai
        +string CatatanLangkah
        +TugasPenyederhanaan(...)
        +ToString() string
    }

    class HasilAksiPindahRuas {
        +bool Berhasil
        +string PersamaanBaru
        +string LangkahTercatat
        +string UmpanBalik
        +TugasPenyederhanaan? TugasBerikutnya
        +HasilAksiPindahRuas(bool berhasil, string persamaanBaru, string langkahTercatat, string umpanBalik, TugasPenyederhanaan? tugasBerikutnya)
        +ToString() string
    }

    class ModePembelajaran {
        <<abstract>>
        #ISumberAcak SumberAcak
        +string NamaMode
        +string PanduanSingkat
        #ModePembelajaran(string namaMode, string panduanSingkat, ISumberAcak sumberAcak)
        +BuatSoalAcak(TingkatKesulitan level) Soal*
        +EvaluasiJawaban(Soal soal, string jawabanPengguna) HasilEvaluasi*
        +HitungPoinDasar(TingkatKesulitan level) int
        +ToString() string
    }

    class DetektifPersamaan {
        -int _nomorSoal
        +DetektifPersamaan(ISumberAcak sumberAcak)
        +BuatSoalAcak(TingkatKesulitan level) Soal
        +EvaluasiJawaban(Soal soal, string jawabanPengguna) HasilEvaluasi
        +ToString() string
    }

    class EquationSolver {
        -int _nomorSoal
        -int _jumlahKesalahanLangkah
        +int JumlahKesalahanLangkah
        +EquationSolver(ISumberAcak sumberAcak)
        +BuatSoalAcak(TingkatKesulitan level) Soal
        +ValidasiLangkahPindahRuas(string ekspresiSaatIni, string operasiPengguna) bool
        +TerapkanLangkahPindahRuas(string ekspresiSaatIni, string operasiPengguna) string
        +UraiKeadaanPersamaan(string ekspresiSaatIni) KeadaanPersamaan
        +ProsesPindahSuku(...) HasilAksiPindahRuas
        +ProsesPindahFaktor(...) HasilAksiPindahRuas
        +ProsesPindahKomponen(...) HasilAksiPindahRuas
        +MulaiDistribusiKurung(...) HasilAksiPindahRuas
        +SelesaikanTugasPenyederhanaan(...) HasilAksiPindahRuas
        +BukaKurungPersamaan(string ekspresiSaatIni) HasilAksiPindahRuas
        +EvaluasiJawaban(Soal soal, string jawabanPengguna) HasilEvaluasi
        +ToString() string
    }

    class HasilSesi {
        +string NamaMode
        +TingkatKesulitan Level
        +int Skor
        +int JumlahBenar
        +int TotalSoal
        +DateTime TanggalSelesai
        +HasilSesi(string namaMode, TingkatKesulitan level, int skor, int jumlahBenar, int totalSoal, DateTime tanggalSelesai)
        +HitungKetelitianPersen() double
        +HitungBintang() int
    }

    class DataProgres {
        -int _totalSkor
        -int _totalBintang
        -List~TingkatKesulitan~ _levelSelesai
        -List~HasilSesi~ _riwayatSesi
        +int TotalSkor
        +int TotalBintang
        +IReadOnlyList~TingkatKesulitan~ LevelSelesai
        +IReadOnlyList~HasilSesi~ RiwayatSesi
        +DataProgres()
        +TambahHasilSesi(HasilSesi hasil) void
        +HitungSoalBenar(TingkatKesulitan level) int
        +TargetSoalBenar(TingkatKesulitan level)$ int
    }

    class ProgresBerubahEventArgs {
        +DataProgres Progres
        +ProgresBerubahEventArgs(DataProgres progres)
    }

    class IPenyimpanan {
        <<interface>>
        +Muat(string kunci) string?
        +Simpan(string kunci, string nilai) void
    }

    class PenyimpananMemori {
        -Dictionary~string, string~ _data
        +Muat(string kunci) string?
        +Simpan(string kunci, string nilai) void
    }

    class ProgresBelajar {
        -IPenyimpanan _penyimpanan
        -DataProgres _data
        +DataProgres Data
        +event EventHandler~ProgresBerubahEventArgs~ ProgresBerubah
        +ProgresBelajar(IPenyimpanan penyimpanan)
        +MuatProgres() void
        +CatatHasilSesi(HasilSesi hasil) void
        #OnProgresBerubah() void
    }

    class PengelolaSesi {
        -ModePembelajaran _modeAktif
        -int? _targetJumlahSoal
        -List~Soal~ _daftarSoalSesi
        -bool _sudahDibuang
        +TingkatKesulitan LevelAktif
        +bool ModeEndless
        +int? TotalSoalSesi
        +Soal? SoalSaatIni
        +int NomorSoalAktif
        +int JumlahSoalDijawab
        +int SkorSesi
        +int JumlahBenar
        +bool SesiSelesai
        +PengelolaSesi(ModePembelajaran mode, TingkatKesulitan level)
        +PengelolaSesi(ModePembelajaran mode, TingkatKesulitan level, int? jumlahSoal)
        +MulaiSesi() void
        +KirimJawaban(string jawaban) HasilEvaluasi
        +LewatiSoal() void
        +SelesaikanSesi() void
        +Dispose() void
    }

    class PenyimpananException {
        +PenyimpananException(string pesan)
        +PenyimpananException(string pesan, Exception inner)
    }

    class DataProgresTidakValidException {
        +DataProgresTidakValidException(string pesan)
        +DataProgresTidakValidException(string pesan, Exception inner)
    }

    class JawabanDetektifTidakValidException {
        +JawabanDetektifTidakValidException(string pesan)
        +JawabanDetektifTidakValidException(string pesan, Exception innerException)
    }

    class JawabanEquationSolverTidakValidException {
        +JawabanEquationSolverTidakValidException(string pesan)
        +JawabanEquationSolverTidakValidException(string pesan, Exception innerException)
    }

    %% ===== PROYEK APLIKASI (WinForms & File I/O) =====

    class PenyimpananJson {
        -string _jalur
        -Dictionary~string, string~ _data
        -bool _sudahDibuang
        +PenyimpananJson()
        +PenyimpananJson(string namaAplikasi)
        +PenyimpananJson(string namaAplikasi, string folderDasar)
        +Muat(string kunci) string?
        +Simpan(string kunci, string nilai) void
        +Dispose() void
    }

    class PenyimpananBerkas {
        -string _jalur
        -Dictionary~string, string~ _data
        +PenyimpananBerkas(string namaAplikasi)
        +Muat(string kunci) string?
        +Simpan(string kunci, string nilai) void
    }

    class FormUtama {
        -Panel panelUtama
        -IPenyimpanan _penyimpanan
        -ProgresBelajar _progresBelajar
        +FormUtama()
        +TampilkanLayar(UserControl layar) void
        -TanganiProgresBerubah(object? sender, ProgresBerubahEventArgs e) void
        #Dispose(bool disposing) void
    }

    class UcLayarAwal {
        +event EventHandler? MulaiBelajarDiklik
        +event EventHandler? RiwayatDiklik
    }

    class UcPemilihanMode {
        +event EventHandler? MulaiDiklik
        +event EventHandler? KembaliDiklik
    }

    class UcLayarBelajar {
        +event EventHandler~HasilEvaluasiEventArgs~? JawabanDiperiksa
        +event EventHandler? SoalDilewati
        +event EventHandler? KeluarDiklik
    }

    class UcUmpanBalik {
        +event EventHandler? LanjutDiklik
        +event EventHandler? KeluarDiklik
    }

    class UcLayarHasil {
        +event EventHandler? UlangiDiklik
        +event EventHandler? KembaliKeMenuDiklik
    }

    class UcHistory {
        +event EventHandler? KembaliDiklik
    }

    %% ===== RELASI PEWARISAN & IMPLEMENTASI =====
    ISumberAcak <|.. SumberAcakDasar
    SumberAcakDasar <|-- SumberAcakSistem
    SumberAcakDasar <|-- SumberAcakDeterministik
    ModePembelajaran <|-- DetektifPersamaan
    ModePembelajaran <|-- EquationSolver
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan <|.. PenyimpananJson
    IPenyimpanan <|.. PenyimpananBerkas

    %% ===== RELASI KOMPOSISI, ASOSIASI & DEPENDENSI =====
    ModePembelajaran --> ISumberAcak : memakai (DI)
    ModePembelajaran ..> Soal : menghasilkan
    ModePembelajaran ..> HasilEvaluasi : mengembalikan
    DetektifPersamaan ..> JawabanDetektifTidakValidException : melempar
    EquationSolver ..> KeadaanPersamaan : mengurai
    EquationSolver ..> HasilAksiPindahRuas : menghasilkan
    EquationSolver ..> JawabanEquationSolverTidakValidException : melempar
    KeadaanPersamaan *-- BlokPersamaan : memuat blok
    BlokPersamaan --> JenisBlokPersamaan : berjenis
    HasilAksiPindahRuas --> TugasPenyederhanaan : opsional
    TugasPenyederhanaan --> JenisTugasPenyederhanaan : berjenis
    Soal *-- LangkahPersamaan : terdiri dari
    Soal --> TingkatKesulitan : berlevel
    PengelolaSesi --> ModePembelajaran : memakai polimorfik
    PengelolaSesi *-- Soal : daftar sesi
    ProgresBelajar --> IPenyimpanan : memakai (DI)
    ProgresBelajar *-- DataProgres : mengelola
    ProgresBelajar ..> ProgresBerubahEventArgs : memicu event
    ProgresBerubahEventArgs --> DataProgres : membawa
    DataProgres *-- HasilSesi : menyimpan riwayat
    ProgresBelajar ..> DataProgresTidakValidException : melempar
    PenyimpananJson ..> PenyimpananException : melempar
    FormUtama --> IPenyimpanan : memakai
    FormUtama --> ProgresBelajar : melanggan event
    FormUtama ..> PengelolaSesi : membuat & menjalankan
    FormUtama ..> HasilSesi : membuat & mencatat
    FormUtama ..> UcLayarAwal : menampilkan
    FormUtama ..> UcPemilihanMode : menampilkan
    FormUtama ..> UcLayarBelajar : menampilkan
    FormUtama ..> UcUmpanBalik : menampilkan
    FormUtama ..> UcLayarHasil : menampilkan
    FormUtama ..> UcHistory : menampilkan
```

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi       # menjalankan aplikasi (otomatis via Wine di Linux/macOS)
dotnet run --project tests/Logika.Tests # menjalankan pengujian logika
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | selesai | Ide telah disetujui dosen. Aplikasi memiliki dua mode pembelajaran, tiga tingkat kesulitan, minimal 30 variasi soal, umpan balik edukatif, dan penyimpanan progres lokal. Paket rilis Windows mandiri, uji coba pengguna, aspek privasi dan etika, serta panduan penggunaan telah diselesaikan. |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Enkapsulasi diterapkan melalui field private dan properti private setter. Pewarisan dan polimorfisme diterapkan melalui ModePembelajaran, DetektifPersamaan, dan EquationSolver. Komposisi diterapkan pada Soal dan LangkahPersamaan. Dependency Injection menggunakan ISumberAcak dan IPenyimpanan. Penanganan kesalahan menggunakan custom exception serta pengelolaan siklus hidup objek menggunakan IDisposable. |
| K6 | Event | selesai | Event ProgresBerubah pada ProgresBelajar digunakan untuk memberi notifikasi kepada FormUtama ketika progres belajar diperbarui sehingga tampilan dapat diperbarui secara otomatis. |
| K7 | Logika murni | selesai | Logika pembelajaran, pengelolaan sesi, evaluasi jawaban, dan perhitungan skor dipisahkan dalam proyek Logika tanpa ketergantungan pada Windows Forms. Antarmuka pengguna dan akses berkas ditempatkan dalam proyek Aplikasi. |

## Yang belum selesai

Tidak ada.
