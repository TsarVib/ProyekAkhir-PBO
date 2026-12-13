using Logika;

namespace Aplikasi.Layar;

public class UcHistory : UserControl
{
    public event EventHandler? KembaliDiklik;

    public UcHistory(IReadOnlyList<HasilSesi> riwayat)
    {
        ArgumentNullException.ThrowIfNull(riwayat);

        TemaAlgequest.TerapkanLatar(this);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(54, 28, 54, 28),
            BackColor = Color.Transparent,
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJudul = new Label
        {
            Text = "Riwayat Latihan",
            Font = new Font("Segoe UI", 25F, FontStyle.Bold),
            ForeColor = TemaAlgequest.Tinta,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var lblPetunjuk = new Label
        {
            Text = "Daftar hasil sesi latihan yang telah kamu selesaikan (hanya baca).",
            Font = new Font("Segoe UI", 13F, FontStyle.Regular),
            ForeColor = TemaAlgequest.TeksLembut,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20),
        };

        var tabel = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 12F, FontStyle.Regular),
            RowTemplate = { Height = 48 },
            ColumnHeadersHeight = 48,
            Margin = new Padding(0),
            GridColor = TemaAlgequest.Garis,
            EnableHeadersVisualStyles = false,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
            AllowUserToOrderColumns = false,
            MultiSelect = false,
        };
        tabel.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        tabel.ColumnHeadersDefaultCellStyle.BackColor = TemaAlgequest.Ungu;
        tabel.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tabel.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 8, 0);
        tabel.DefaultCellStyle.BackColor = Color.White;
        tabel.DefaultCellStyle.ForeColor = TemaAlgequest.Tinta;
        tabel.DefaultCellStyle.SelectionBackColor = TemaAlgequest.Lavender;
        tabel.DefaultCellStyle.SelectionForeColor = TemaAlgequest.Tinta;
        tabel.DefaultCellStyle.Padding = new Padding(12, 0, 8, 0);
        tabel.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 248, 255);

        tabel.Columns.Add("Tanggal", "Tanggal");
        tabel.Columns.Add("Mode", "Mode");
        tabel.Columns.Add("Level", "Level");
        tabel.Columns.Add("Skor", "Skor");
        tabel.Columns.Add("BenarTotal", "Benar/Total");

        foreach (var item in riwayat)
        {
            tabel.Rows.Add(
                item.TanggalSelesai.ToString("dd/MM/yyyy HH:mm"),
                item.NamaMode,
                item.Level.ToString(),
                item.Skor,
                $"{item.JumlahBenar}/{item.TotalSoal}");
        }

        var btnKembali = TemaAlgequest.BuatTombol("Kembali", Color.White, TemaAlgequest.Tinta, new Size(150, 50));
        btnKembali.Click += (_, _) => KembaliDiklik?.Invoke(this, EventArgs.Empty);

        layoutUtama.Controls.Add(lblJudul, 0, 0);
        layoutUtama.Controls.Add(lblPetunjuk, 0, 1);

        if (riwayat.Count == 0)
        {
            var lblKosong = new Label
            {
                Text = "Belum ada riwayat latihan. Selesaikan satu sesi belajar untuk melihat catatanmu di sini.",
                Font = new Font("Segoe UI", 13F, FontStyle.Regular),
                ForeColor = TemaAlgequest.TeksLembut,
                BackColor = Color.White,
                Padding = new Padding(24),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
            };
            var kartuKosong = TemaAlgequest.BuatKartu();
            kartuKosong.AutoSize = true;
            kartuKosong.Controls.Add(lblKosong);
            layoutUtama.Controls.Add(kartuKosong, 0, 2);
        }
        else
        {
            var kartuTabel = TemaAlgequest.BuatKartu();
            kartuTabel.Dock = DockStyle.Fill;
            kartuTabel.Padding = new Padding(12);
            kartuTabel.Margin = new Padding(0, 0, 0, 20);
            kartuTabel.Controls.Add(tabel);
            layoutUtama.Controls.Add(kartuTabel, 0, 2);
        }

        layoutUtama.Controls.Add(btnKembali, 0, 3);

        Controls.Add(layoutUtama);
    }
}
