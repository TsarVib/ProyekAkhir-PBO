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
- **Observer (Event):** `ProgresBelajar` memicu event `ProgresBerubah` saat progres diperbarui, dan `AlgequestForm` berlangganan event tersebut untuk menyegarkan tampilan.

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

    class SumberAcakSistem {
        -Random _random
        +SumberAcakSistem()
        +Berikutnya(int minInklusif, int maksEksklusif) int
        +AcakUrutan~T~(IList~T~ daftar) void
    }

    class SumberAcakDeterministik {
        -Random _random
        +SumberAcakDeterministik(int seed)
        +Berikutnya(int minInklusif, int maksEksklusif) int
        +AcakUrutan~T~(IList~T~ daftar) void
    }

    class LangkahPersamaan {
        -int _nomorLangkah
        -string _ekspresi
        -string _keterangan
        -bool _adalahSalah
        +int NomorLangkah
        +string Ekspresi
        +string Keterangan
        +bool AdalahSalah
        +LangkahPersamaan(int nomorLangkah, string ekspresi, string keterangan, bool adalahSalah)
        +ToString() string
    }

    class Soal {
        -string _id
        -TingkatKesulitan _level
        -string _pertanyaan
        -int _nilaiVariabelBenar
        -List~LangkahPersamaan~ _langkah
        -string _penjelasan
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
    }

    class ModePembelajaran {
        <<abstract>>
        #ISumberAcak SumberAcak
        -string _namaMode
        -string _panduanSingkat
        +string NamaMode
        +string PanduanSingkat
        #ModePembelajaran(string namaMode, string panduanSingkat, ISumberAcak sumberAcak)
        +BuatSoalAcak(TingkatKesulitan level) Soal*
        +EvaluasiJawaban(Soal soal, string jawabanPengguna) HasilEvaluasi*
        +HitungPoinDasar(TingkatKesulitan level) int
        +ToString() string
    }

    class DetektifPersamaan {
        +DetektifPersamaan(ISumberAcak sumberAcak)
        +BuatSoalAcak(TingkatKesulitan level) Soal
        +EvaluasiJawaban(Soal soal, string jawabanPengguna) HasilEvaluasi
        +ToString() string
    }

    class EquationSolver {
        +EquationSolver(ISumberAcak sumberAcak)
        +BuatSoalAcak(TingkatKesulitan level) Soal
        +ValidasiLangkahPindahRuas(string ekspresiSaatIni, string operasiPengguna) bool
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
    }

    class ProgresBerubahEventArgs {
        +DataProgres DataTerbaru
        +ProgresBerubahEventArgs(DataProgres dataTerbaru)
    }

    class IPenyimpanan {
        <<interface>>
        +Muat(string kunci) string
        +Simpan(string kunci, string nilai) void
    }

    class PenyimpananMemori {
        -Dictionary~string, string~ _data
        +Muat(string kunci) string
        +Simpan(string kunci, string nilai) void
    }

    class ProgresBelajar {
        -IPenyimpanan _penyimpanan
        -DataProgres _data
        +DataProgres Data
        +EventHandler~ProgresBerubahEventArgs~ ProgresBerubah
        +ProgresBelajar(IPenyimpanan penyimpanan)
        +MuatProgres() void
        +CatatHasilSesi(HasilSesi hasil) void
        #OnProgresBerubah() void
    }

    class PengelolaSesi {
        -ModePembelajaran _modeAktif
        -ProgresBelajar _progres
        -List~Soal~ _daftarSoalSesi
        -int _indeksSaatIni
        -int _skorSesi
        -int _jumlahBenar
        +TingkatKesulitan LevelAktif
        +Soal SoalSaatIni
        +int NomorSoalAktif
        +int TotalSoalSesi
        +int SkorSesi
        +bool SesiSelesai
        +PengelolaSesi(ModePembelajaran mode, ProgresBelajar progres, TingkatKesulitan level, int jumlahSoal)
        +MulaiSesi() void
        +KirimJawaban(string jawaban) HasilEvaluasi
        +SelesaikanSesi() HasilSesi
    }

    class PenyimpananException {
        +PenyimpananException(string pesan)
        +PenyimpananException(string pesan, Exception inner)
    }

    class DataProgresTidakValidException {
        +DataProgresTidakValidException(string pesan)
        +DataProgresTidakValidException(string pesan, Exception inner)
    }

    %% ===== PROYEK APLIKASI (WinForms & File I/O) =====

    class PenyimpananJson {
        -string _jalurBerkas
        -Dictionary~string, string~ _cache
        -bool _disposed
        +PenyimpananJson()
        +PenyimpananJson(string jalurBerkas)
        +Muat(string kunci) string
        +Simpan(string kunci, string nilai) void
        +Dispose() void
    }

    class AlgequestForm {
        -ProgresBelajar _progres
        -PengelolaSesi _pengelolaSesi
        +AlgequestForm()
        -TanganiProgresBerubah(object sender, ProgresBerubahEventArgs e) void
    }

    %% ===== RELASI PEWARISAN & IMPLEMENTASI =====
    ISumberAcak <|.. SumberAcakSistem
    ISumberAcak <|.. SumberAcakDeterministik
    ModePembelajaran <|-- DetektifPersamaan
    ModePembelajaran <|-- EquationSolver
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan <|.. PenyimpananJson

    %% ===== RELASI KOMPOSISI, ASOSIASI & DEPENDENSI =====
    ModePembelajaran --> ISumberAcak : memakai (DI)
    ModePembelajaran ..> Soal : menghasilkan
    ModePembelajaran ..> HasilEvaluasi : mengembalikan
    Soal *-- LangkahPersamaan : terdiri dari
    Soal --> TingkatKesulitan : berlevel
    PengelolaSesi --> ModePembelajaran : memakai polimorfik
    PengelolaSesi --> ProgresBelajar : mencatat ke
    PengelolaSesi *-- Soal : daftar sesi
    PengelolaSesi ..> HasilSesi : membuat
    ProgresBelajar --> IPenyimpanan : memakai (DI)
    ProgresBelajar *-- DataProgres : mengelola
    ProgresBelajar ..> ProgresBerubahEventArgs : memicu event
    ProgresBerubahEventArgs --> DataProgres : membawa
    DataProgres *-- HasilSesi : menyimpan riwayat
    ProgresBelajar ..> DataProgresTidakValidException : melempar
    PenyimpananJson ..> PenyimpananException : melempar
    AlgequestForm --> ProgresBelajar : melanggan event
    AlgequestForm --> PengelolaSesi : mengendalikan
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
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | TULIS_DI_SINI | |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | TULIS_DI_SINI | |
| K6 | Event | TULIS_DI_SINI | |
| K7 | Logika murni | TULIS_DI_SINI | |

## Yang belum selesai

TULIS_DI_SINI (tulis "tidak ada" bila semuanya selesai)
