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

## Anggota 2

## Anggota 3
