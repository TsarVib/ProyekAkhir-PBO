# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: tsarvib)

- **Prompt (ringkas):** Membagi task issue `#1` dan `#2` pada branch `gameplay-core` menjadi langkah kecil yang bersih, OOP, mudah dibaca, serta menerapkan audit `antislop` dan `ponytail`.
- **Bagian yang dipakai:**
  - `src/Logika/TingkatKesulitan.cs`, `ISumberAcak.cs`, `SumberAcakDasar.cs`, `SumberAcakSistem.cs`, `SumberAcakDeterministik.cs`
  - `src/Logika/ValidasiArgumen.cs`, `LangkahPersamaan.cs`, `Soal.cs`, `HasilEvaluasi.cs`
  - `src/Logika/ModePembelajaran.cs`
  - `src/Logika/PengelolaSesi.cs`
  - `src/Aplikasi/Services/PenyimpananBerkas.cs` dan `src/Aplikasi/FormUtama.cs` (penanganan error berkas)
  - `tests/Logika.Tests/Logika.Tests.csproj` dan `tests/Logika.Tests/Program.cs` (self-check offline)
- **Yang diubah dari hasil AI:**
  - Memindahkan pembuatan custom exception (`PenyimpananException`, `DataProgresTidakValidException`) dari issue `#2` ke `#9` agar setiap issue membuat exception handling-nya sendiri.
  - Menyederhanakan `SumberAcakHelper` + dua wrapper menjadi satu abstract base `SumberAcakDasar` agar tidak ada method penerus berulang.
  - Menyesuaikan `PengelolaSesi` agar mendukung level tetap per sesi serta pilihan jumlah soal tertentu atau mode *endless* (`jumlahSoal = null`).

### Pengujian Otomatis (`tests/Logika.Tests`)
- **Prompt (ringkas):** Menambahkan pengujian otomatis untuk memverifikasi fondasi `Logika` (`SumberAcakDeterministik`, validasi model, `ModePembelajaran`, dan `PengelolaSesi` mode tetap & *endless*).
- **Bagian yang dipakai:** `tests/Logika.Tests/Logika.Tests.csproj` dan `tests/Logika.Tests/Program.cs` (6 skenario uji).
- **Yang diubah dari hasil AI:** Mengganti rancangan awal `MSTest` menjadi console test runner tanpa dependensi eksternal agar dapat dijalankan secara offline.

### Mode `DetektifPersamaan`, Generator Soal Acak, & Pembaruan UI (Issue `#5`)
- **Prompt (ringkas):** Membagi issue `#5` menjadi langkah kecil, mengimplementasikan `DetektifPersamaan` untuk membangkitkan soal acak pada level `Mudah`, `Sedang` (minimal 4 langkah dengan pecahan/pembagian & perkalian), dan `Sulit` (distributif & pecahan dua ruas) dengan injeksi 1 kesalahan terstruktur, menambahkan pemilih jumlah soal (`- 5` / `+ 5` & *endless*), merender pecahan bertumpuk, serta menjadikan tiap langkah penyelesaian sebagai tombol pilihan.
- **Bagian yang dipakai:**
  - `src/Logika/DetektifPersamaan.cs` dan `src/Logika/JawabanDetektifTidakValidException.cs`
  - `src/Logika/PengelolaSesi.cs` (`LewatiSoal()`)
  - `src/Aplikasi/Layar/PanelEkspresiMatematika.cs`, `GayaTombol.cs`, `UcPemilihanMode.cs`, `UcLayarBelajar.cs`, `UcUmpanBalik.cs`, `FormUtama.cs`
  - `src/Aplikasi/Services/PenyimpananRiwayat.cs` dan `tests/Logika.Tests/Program.cs` (tambahan 4 skenario uji untuk `DetektifPersamaan` & integrasinya)
- **Yang diubah dari hasil AI:**
  - Mengubah injeksi kesalahan agar posisi langkah salah (`posisiSalah`) diacak di seluruh langkah penyelesaian, bukan selalu di langkah 2.
  - Memecah langkah pindah ruas pada level `Sedang` dan `Sulit` agar setiap langkah hanya berisi satu perpindahan atau operasi saja.
  - Menghapus nomor langkah pada persamaan awal, menyembunyikan soal berulang di kiri atas dan clue di kanan langkah, memusatkan kartu langkah & tombol aksi, serta menyelaraskan nomor langkah pada umpan balik agar sesuai dengan tombol yang diklik (`NomorLangkah - 1`).
  - Memperbaiki urutan `SetStyle(..., SupportsTransparentBackColor, true)` sebelum `BackColor = Color.Transparent` dan menambahkan *word wrap* pada `PanelEkspresiMatematika` agar umpan balik panjang tidak terpotong.

### Audit Kode, Bug, & Kebersihan UI (`ponytail-audit` & `antislop`)
- **Prompt (ringkas):** Mengaudit keseluruhan kode untuk mencari bug logika, risiko kehilangan data/crash, duplikasi, kontras warna, aksesibilitas keyboard, dan komentar yang tidak perlu.
- **Bagian yang dipakai:**
  - Perbaikan bug pada `FormUtama.cs` (`TampilkanLayar` aman saat dispose, soal dilewati tidak dihitung pada mode *endless*, serta sesi `0/0` tidak disimpan ke riwayat).
  - Pemulihan aman di `PenyimpananBerkas.cs` saat `progres.json` rusak, pencegahan duplikasi teks penjelasan di `UcUmpanBalik.cs`, status kosong di `UcHistory.cs`, `UseMnemonic = false` di `UcPemilihanMode.cs`, kontras border & bintang di beberapa layar, dukungan keyboard (`Tab`/`Enter`/`Space`) di `UcLayarBelajar.cs`, serta penghapusan `src/Logika/Contoh/` dan duplikat `PenyimpananBerkasJson.cs`.
- **Yang diubah dari hasil AI:**
  - Mengecualikan temuan untuk mode `Equation Solver` karena mode tersebut belum dikembangkan pada tahap ini.
  - Tidak membuat proyek pengujian UI WinForms terpisah agar struktur proyek tetap sederhana; verifikasi dilakukan lewat `Logika.Tests` dan build `Aplikasi.csproj`.

### Perbaikan Bug UI, Modifikasi UI, Parsing Persamaan, & Generator Soal (`EquationSolver` & `DetektifPersamaan`)
- **Prompt (ringkas):** Menggunakan AI untuk memperbaiki bug visual dan performa UI saat memindahkan komponen persamaan, memodifikasi UI `Detektif Persamaan`, serta membuat kode *parsing* persamaan dan generator soal untuk `EquationSolver`.
- **Bagian yang dipakai:**
  - `src/Aplikasi/Layar/UcLayarBelajar.cs` dan `src/Aplikasi/Layar/PanelEkspresiMatematika.cs` (perbaikan ukuran dan keseragaman warna komponen persamaan, *double buffering* dan `SuspendLayout`/`ResumeLayout` untuk menghilangkan *reloading*/flicker, *caching* tata letak teks, kartu bayangan target saat *drag-and-drop*, pilihan operasi lengkap `+`, `-`, `×`, `÷`, serta modifikasi UI `Detektif Persamaan`)
  - `src/Logika/Mode/EquationSolver.cs` (*parsing* ekspresi persamaan ke blok interaktif, generator soal acak `EquationSolver`, serta `ProsesPindahKomponen`)
- **Yang diubah dari hasil AI:**
  - Menyesuaikan tampilan kartu bayangan target saat *drag-and-drop* agar menampilkan kartu `? <komponen>` di sisi tujuan, bukan menggelapkan seluruh panel.
  - Menyeragamkan warna dan ukuran seluruh komponen persamaan pada papan solver serta mengganti *rendering* teks `PanelEkspresiMatematika` ke GDI+ agar tidak muncul artefak titik di bawah teks.
  - Memperhalus daftar pilihan operasi pindah ruas agar keempat tanda (`+`, `-`, `×`, `÷`) selalu tersedia untuk suku maupun faktor.

## Anggota 2

### Penyegaran UI Algequest
- **Prompt (ringkas):** Memperbarui desain seluruh layar Algequest agar terasa modern, playful, dan cocok untuk Gen Z, menambahkan animasi ringan, serta menjaga fungsi dan alur yang sudah ada.
- **Bagian yang dipakai:** `src/Aplikasi/FormUtama.cs`, komponen layar di `src/Aplikasi/Layar/`, dan `TemaAlgequest.cs` (palet, kartu/tombol rounded, maskot vektor yang bergerak).
- **Referensi:** Meninjau kategori Education di Figma Community sebagai arah visual. Hasil dan detail template tidak dapat dimuat (403), jadi tidak menyalin file/desain tertentu.
- **Yang diubah dari hasil AI:** Menjaga event, pemilihan mode/level/jumlah soal, evaluasi, penyimpanan, dan navigasi tetap sama; perubahan dibatasi pada presentasi visual, microcopy, animasi maskot/hover, serta menghapus kartu statistik dari menu awal.
- **Verifikasi:** `dotnet build src/Aplikasi/Aplikasi.csproj --no-restore` dan menjalankan aplikasi.

## Anggota 3
### Logika & Services: Issue `#9` (`DataProgres`, `HasilSesi`, `ProgresBelajar`, `PenyimpananJson`)
- **Prompt (ringkas):** Meminta urutan pengerjaan issue `#9` pada branch `logika-services`, lalu kerangka kode untuk dua custom exception, `HasilSesi`, `DataProgres`, `ProgresBerubahEventArgs`, `ProgresBelajar` (DI `IPenyimpanan` dan event `ProgresBerubah`), dan `PenyimpananJson`, serta pemeriksaan kode terhadap konvensi yang dipakai di `Soal.cs`, `ValidasiArgumen.cs`, dan `PenyimpananBerkas.cs`.
- **Bagian yang dipakai:**
  - `src/Logika/PenyimpananException.cs` dan `DataProgresTidakValidException.cs`
  - `src/Logika/HasilSesi.cs`, `DataProgres.cs`, `ProgresBerubahEventArgs.cs`, `ProgresBelajar.cs`
  - `src/Aplikasi/Services/PenyimpananJson.cs`
  - `tests/Logika.Tests/Program.cs` (pengujian `HasilSesi`, `DataProgres`, dan `ProgresBelajar` yang ditambahkan ke file milik anggota 1)
- **Yang diubah dari hasil AI:**
  - Aturan bintang dan aturan level selesai tidak ditebak. Keduanya ditanyakan ke anggota 1. Hasilnya: 0 benar = 0 bintang, di atas 0 sampai 50% = 1, di atas 50% sampai kurang dari 100% = 2, 100% = 3. Level selesai kalau soal benar di level itu mencapai 10 (Mudah), 20 (Sedang), atau 30 (Sulit), dijumlahkan lintas sesi.
  - AI sempat menduga aturan bintang ada di FR-11 dan FR-12 pada `PRD.md`. Ternyata keduanya mengatur penyimpanan, jadi dugaan itu dibuang.
  - Versi awal `PenyimpananJson` membaca berkas di setiap panggilan. Setelah `PenyimpananBerkas.cs` dari kerangka dosen dibandingkan, dibuat ulang: berkas dibaca di konstruktor, kegagalan dibungkus `PenyimpananException`, penulisan lewat berkas `.tmp` lalu dipindahkan, dan constructor chaining ke `%AppData%\Algequest\progres.json`.
  - `HitungBintang()` memakai perbandingan bilangan bulat (`JumlahBenar == TotalSoal`, `JumlahBenar * 2 <= TotalSoal`), bukan `double`, supaya batas 50% dan 100% tepat. Kasus 0 benar ditambahkan setelah aturannya dikonfirmasi.
  - `TambahHasilSesi()` menghitung bintang lebih dulu, sebelum mengubah data apa pun, supaya data tidak berubah setengah jika terjadi kegagalan.
  - Pengujian sementara yang mengharapkan `NotImplementedException` dihapus setelah `HitungBintang()` terisi dan diganti pengujian sebenarnya (bintang, total skor dan riwayat, level selesai lintas sesi, simpan lalu muat ulang).
  - Konflik merge di `tests/Logika.Tests/Program.cs` diselesaikan dengan menyimpan pengujian dari kedua pihak, sehingga 21 pengujian lulus.
- **Verifikasi:** `dotnet build`, `dotnet run --project tests/Logika.Tests` (21 pengujian lulus), `git merge main` tanpa konflik tersisa, lalu Pull Request. [isi: hasil uji manual `PenyimpananJson` kalau sudah dilakukan]
