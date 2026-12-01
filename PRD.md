# PRD: Algequest

Dokumen kebutuhan ringkas untuk **Algequest** (Kelompok 09), disusun berdasarkan ketentuan di [SOAL.md](SOAL.md) dan proposal kelompok.

## 1. Ringkasan Produk

- **Sasaran:** Siswa SMP (kelas 8-9) yang belajar aljabar secara mandiri di rumah atau lab komputer.
- **Platform:** Aplikasi desktop Windows (.NET 8, Windows Forms), berjalan 100% offline.
- **Masalah Utama:** Siswa menghafal aturan pindah ruas tanpa paham konsep, bingung saat posisi variabel berubah, dan cepat menyerah jika jawaban salah tidak disertai penjelasan.
- **Ruang Lingkup:** Dua mode interaktif (*Detektif Persamaan* dan *Equation Solver*), minimal 3 tingkat kesulitan, pembangkitan soal acak, umpan balik edukatif, dan pencatatan progres lokal.
- **Di Luar Cakupan:** Login/akun pengguna, fitur daring/multiplayer, materi di luar aljabar SMP, serta versi web/mobile.

---

## 2. Kebutuhan Fungsional

| ID | Kebutuhan | Ringkasan Spesifikasi |
|---|---|---|
| **FR-01** | Navigasi & Panduan | Menu utama menghubungkan layar mode latihan, riwayat/dashboard, dan panduan cara bermain yang jelas tanpa menu kosong. |
| **FR-02** | Dua Mode Interaktif | **Detektif Persamaan** (menemukan langkah penyelesaian yang salah) dan **Equation Solver** (memindahkan/mengoperasikan ruas secara bertahap hingga menemukan nilai variabel). |
| **FR-03** | Level Kesulitan | Minimal **3 level kesulitan** (mis. satu langkah dasar, dua langkah / variabel di ruas kanan, hingga persamaan lebih kompleks). |
| **FR-04** | Generator Soal Acak | Soal **tidak ditulis statis dari awal**, melainkan di-generate secara dinamis menggunakan algoritma *random number* sesuai parameter level (menjamin koefisien valid, tidak membagi nol, solusi terdefinisi, dan variasi posisi `x` di kiri/kanan). |
| **FR-05** | Variasi & Jumlah Isi | Generator menyediakan tantangan berulang yang setara minimal **30 butir unik/tervariasi** tanpa pengulangan soal identik berturut-turut dalam satu sesi. |
| **FR-06** | Injeksi Kesalahan Terkontrol | Khusus *Detektif Persamaan*, generator menghitung langkah benar lalu menyisipkan satu kesalahan matematis yang terstruktur (mis. lupa ubah tanda, salah operasi) beserta alasannya. |
| **FR-07** | Evaluasi & Umpan Balik Edukatif | Setiap jawaban atau langkah (benar maupun salah) langsung menampilkan penjelasan matematis letak kesalahan dan alasan penyelesaiannya, bukan sekadar label benar/salah. |
| **FR-08** | Indikator Progres Sesi | Selama sesi berlangsung, aplikasi menampilkan nomor soal/langkah, skor berjalan, dan level yang aktif. |
| **FR-09** | Layar Hasil Akhir | Setelah sesi selesai, tampil ringkasan skor, jumlah benar, ketelitian, bintang/pencapaian, serta tombol ulangi atau lanjut level. |
| **FR-10** | Dashboard & Riwayat | Menampilkan total skor, bintang, status level selesai, dan daftar riwayat sesi; menampilkan *empty state* yang jelas jika belum ada riwayat. |
| **FR-11** | Penyimpanan Progres Lokal | Progres dan riwayat disimpan otomatis ke `%AppData%\Algequest\progres.json` via `IPenyimpanan` dan dimuat ulang saat aplikasi dibuka. |
| **FR-12** | Penanganan Berkas Rusak | Jika `progres.json` korup atau gagal dibaca/ditulis, aplikasi menangani error secara aman, memberi peringatan jelas, dan memulihkan state awal tanpa *crash*. |

---

## 3. Kebutuhan Non-Fungsional

### A. Arsitektur OOP (`src/Logika`, Memenuhi K1-K7)
- **NFR-01 (Logika Murni, K7):** Proyek `Logika` tidak merujuk `System.Windows.Forms`, tipe grafis (`Bitmap`, `Graphics`, `Image`), atau proyek `Aplikasi`.
- **NFR-02 (Enkapsulasi, K1):** Tidak ada field `public`; validasi lewat konstruktor/setter dengan `ArgumentException`; minimal satu `private set`/`init`; koleksi internal dibuka sebagai `IReadOnlyList<T>`.
- **NFR-03 (Pewarisan & Komposisi, K2):** `ModePembelajaran` (`abstract`) diturunkan minimal ke `DetektifPersamaan` dan `EquationSolver` dengan `: base(...)`, serta minimal dua relasi komposisi (mis. `PengelolaSesi`, `ProgresBelajar`, `DataProgres`, `HasilSesi`).
- **NFR-04 (Polimorfisme, K3):** Minimal dua anggota `abstract`/`virtual` di-`override` dan dipanggil polimorfik tanpa rantai `if (x is ...)`, serta override `ToString()`.
- **NFR-05 (Interface & DI, K4):** `IPenyimpanan` memiliki minimal dua implementasi (`PenyimpananJson` dan `PenyimpananMemori`) yang disuntikkan via konstruktor. Generator soal acak juga dibungkus agar terpisah dari UI dan mudah diuji.
- **NFR-06 (Exception & Life Cycle, K5):** Minimal dua custom exception (`PenyimpananException`, `DataProgresTidakValidException`), `try/catch/finally` bermakna **tanpa `catch` kosong**, minimal satu kelas `IDisposable` dipakai dengan `using`, dan constructor chaining `: this(...)`.
- **NFR-07 (Event, K6):** Minimal satu `event` di `Logika` (mis. `ProgresBerubah`) yang dilanggan (`+=`) oleh UI untuk memperbarui tampilan.

### B. Antarmuka, Kegunaan & Kualitas UI (P2, P3, Antislop)
- **NFR-08 (Resolusi & Tata Letak):** Tampilan utuh tanpa terpotong pada layar **1366 x 768** (DPI scaling 100%-125%).
- **NFR-09 (Keterbacaan & Interaksi):** Teks isi minimal **14 pt**, bahasa ramah siswa SMP, tombol mudah diklik (ukuran minimal 44 px), seluruh elemen interaktif berfungsi nyata.
- **NFR-10 (Aksesibilitas):** Kontras teks memenuhi WCAG AA (minimal 4.5:1 teks normal, 3:1 teks besar) dan mendukung navigasi keyboard (`Tab`, `Enter`, `Escape`).
- **NFR-11 (Kejujuran Konten):** Tidak menampilkan angka statistik fiktif atau komponen dekoratif yang tidak memiliki fungsi nyata.

### C. Portabilitas, Privasi & Pengujian (P3, P5, P6, P7)
- **NFR-12 (Offline & Paket Rilis):** Berjalan tanpa internet dan tanpa Visual Studio melalui build `dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit`.
- **NFR-13 (Privasi & Lisensi):** Tidak mengumpulkan data pribadi/jaringan/iklan; aset visual/audio buatan sendiri atau berlisensi bebas dengan sumber tercatat.
- **NFR-14 (Pengujian & Kolaborasi):** Teruji manual (alur utama, kasus tepi, generator soal, dan berkas rusak), diuji coba ke minimal 3 pengguna sasaran dengan minimal 3 perbaikan nyata, serta dikerjakan bertahap via Pull Request dengan `README.md` dan `AI-LOG.md` lengkap.
