namespace Logika;

public class HasilSesi
{
    public string NamaMode { get; private set; }
    public TingkatKesulitan Level { get; private set; }
    public int Skor { get; private set; }
    public int JumlahBenar { get; private set; }
    public int TotalSoal { get; private set; }
    public DateTime TanggalSelesai { get; private set; }

    public HasilSesi(
        string namaMode,
        TingkatKesulitan level,
        int skor,
        int jumlahBenar,
        int totalSoal,
        DateTime tanggalSelesai)
    {
        NamaMode = ValidasiArgumen.WajibDiisi(namaMode, nameof(namaMode), "Nama mode wajib diisi.");

        if (!Enum.IsDefined(level))
            throw new ArgumentOutOfRangeException(nameof(level), "Tingkat kesulitan tidak valid.");

        if (skor < 0)
            throw new ArgumentOutOfRangeException(nameof(skor), "Skor tidak boleh negatif.");

        if (totalSoal <= 0)
            throw new ArgumentOutOfRangeException(nameof(totalSoal), "Total soal harus lebih dari 0.");

        if (jumlahBenar < 0 || jumlahBenar > totalSoal)
            throw new ArgumentOutOfRangeException(nameof(jumlahBenar), "Jumlah benar harus antara 0 dan total soal.");

        Level = level;
        Skor = skor;
        JumlahBenar = jumlahBenar;
        TotalSoal = totalSoal;
        TanggalSelesai = tanggalSelesai;
    }

    public double HitungKetelitianPersen()
    {
        return (double)JumlahBenar / TotalSoal * 100;
    }

    public int HitungBintang()
    {
       if (JumlahBenar == TotalSoal)
        return 3;

    if (JumlahBenar == 0)
        return 0;

    if (JumlahBenar * 2 <= TotalSoal)
        return 1;

    return 2;
    }
}