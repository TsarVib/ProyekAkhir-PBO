using Logika;

namespace Aplikasi.Layar;

public class UcHistory : UserControl
{
    public event EventHandler? KembaliDiklik;

    public UcHistory(IReadOnlyList<HasilSesi> riwayat)
    {
        ArgumentNullException.ThrowIfNull(riwayat);

        BackColor = Color.FromArgb(245, 247, 250);
        Dock = DockStyle.Fill;

        var layoutUtama = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(60, 40, 60, 40),
        };
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutUtama.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblJudul = new Label
        {
            Text = "Riwayat Latihan",
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8),
        };

        var lblPetunjuk = new Label
        {
            Text = "Daftar hasil sesi latihan yang telah kamu selesaikan (hanya baca).",
            Font = new Font("Segoe UI", 14F, FontStyle.Regular),
            ForeColor = Color.FromArgb(71, 85, 105),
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
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 14F, FontStyle.Regular),
            RowTemplate = { Height = 42 },
            ColumnHeadersHeight = 48,
            Margin = new Padding(0, 0, 0, 20),
        };
        tabel.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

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

        var btnKembali = new Button
        {
            Text = "Kembali",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            FlatStyle = FlatStyle.Flat,
            Size = new Size(180, 54),
            Cursor = Cursors.Hand,
        };
        btnKembali.FlatAppearance.BorderSize = 1;
        btnKembali.FlatAppearance.BorderColor = Color.FromArgb(100, 116, 139);
        btnKembali.Click += (_, _) => KembaliDiklik?.Invoke(this, EventArgs.Empty);

        layoutUtama.Controls.Add(lblJudul, 0, 0);
        layoutUtama.Controls.Add(lblPetunjuk, 0, 1);

        if (riwayat.Count == 0)
        {
            var lblKosong = new Label
            {
                Text = "Belum ada riwayat latihan. Selesaikan satu sesi belajar untuk melihat catatanmu di sini.",
                Font = new Font("Segoe UI", 15F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.White,
                Padding = new Padding(24),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
            };
            layoutUtama.Controls.Add(lblKosong, 0, 2);
        }
        else
        {
            layoutUtama.Controls.Add(tabel, 0, 2);
        }

        layoutUtama.Controls.Add(btnKembali, 0, 3);

        Controls.Add(layoutUtama);
    }
}
