using System.Text.RegularExpressions;

namespace Aplikasi.Layar;

internal sealed class PanelEkspresiMatematika : Control
{
    private static readonly Regex PolaPecahan = new(
        @"\(([^()]+)\)\s*/\s*([A-Za-z0-9]+)|([A-Za-z0-9]+)\s*/\s*([A-Za-z0-9]+)",
        RegexOptions.Compiled);

    private readonly List<Segmen> _segmen;
    private readonly Font _fontPecahan;

    public PanelEkspresiMatematika(string teks, Font font, Color warnaTeks, int lebarMaks = 1140)
    {
        ArgumentNullException.ThrowIfNull(font);

        _segmen = ParseSegmen(teks ?? string.Empty);
        _fontPecahan = new Font(font.FontFamily, Math.Max(9F, font.Size * 0.82F), font.Style);

        SetStyle(
            ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.UserPaint
            | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor,
            true);

        Font = font;
        ForeColor = warnaTeks;
        BackColor = Color.Transparent;
        MaximumSize = new Size(lebarMaks, 0);
        AutoSize = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _fontPecahan.Dispose();

        base.Dispose(disposing);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        int batasLebar = MaximumSize.Width > 0 ? MaximumSize.Width : int.MaxValue;
        var tataLetak = HitungTataLetak(batasLebar);
        return tataLetak.UkuranTotal;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        int batasLebar = MaximumSize.Width > 0 ? MaximumSize.Width : Width;
        var tataLetak = HitungTataLetak(batasLebar);

        using var penaGaris = new Pen(ForeColor, 2F);
        foreach (var item in tataLetak.Item)
        {
            if (item.Segmen.AdalahPecahan)
            {
                int xTengah = item.Area.X + item.Area.Width / 2;
                var ukuranPembilang = TextRenderer.MeasureText(e.Graphics, item.Segmen.Pembilang, _fontPecahan, Size.Empty, TextFormatFlags.NoPadding);
                var ukuranPenyebut = TextRenderer.MeasureText(e.Graphics, item.Segmen.Penyebut, _fontPecahan, Size.Empty, TextFormatFlags.NoPadding);

                TextRenderer.DrawText(
                    e.Graphics,
                    item.Segmen.Pembilang,
                    _fontPecahan,
                    new Point(xTengah - ukuranPembilang.Width / 2, item.Area.Y),
                    ForeColor,
                    TextFormatFlags.NoPadding);

                int yGaris = item.Area.Y + ukuranPembilang.Height + 2;
                e.Graphics.DrawLine(penaGaris, item.Area.X + 2, yGaris, item.Area.Right - 2, yGaris);

                TextRenderer.DrawText(
                    e.Graphics,
                    item.Segmen.Penyebut,
                    _fontPecahan,
                    new Point(xTengah - ukuranPenyebut.Width / 2, yGaris + 3),
                    ForeColor,
                    TextFormatFlags.NoPadding);
            }
            else
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    item.Segmen.Teks,
                    Font,
                    item.Area.Location,
                    ForeColor,
                    TextFormatFlags.NoPadding);
            }
        }
    }

    private TataLetak HitungTataLetak(int batasLebar)
    {
        var hasil = new List<ItemTataLetak>();
        int x = 0;
        int y = 0;
        int tinggiBaris = 0;
        int lebarMaksBaris = 0;
        var indeksBarisSaatIni = new List<int>();

        using var g = CreateGraphics();
        int tinggiTeksDasar = TextRenderer.MeasureText(g, "Mg", Font, Size.Empty, TextFormatFlags.NoPadding).Height;

        foreach (var seg in _segmen)
        {
            Size ukuran;
            if (seg.AdalahPecahan)
            {
                var uPembilang = TextRenderer.MeasureText(g, seg.Pembilang, _fontPecahan, Size.Empty, TextFormatFlags.NoPadding);
                var uPenyebut = TextRenderer.MeasureText(g, seg.Penyebut, _fontPecahan, Size.Empty, TextFormatFlags.NoPadding);
                int lebar = Math.Max(uPembilang.Width, uPenyebut.Width) + 10;
                int tinggi = uPembilang.Height + 5 + uPenyebut.Height;
                ukuran = new Size(lebar, tinggi);
            }
            else
            {
                ukuran = TextRenderer.MeasureText(g, seg.Teks, Font, Size.Empty, TextFormatFlags.NoPadding);
                ukuran.Height = tinggiTeksDasar;
            }

            if (x > 0 && x + ukuran.Width > batasLebar)
            {
                SejajarkanBaris(hasil, indeksBarisSaatIni, tinggiBaris);
                lebarMaksBaris = Math.Max(lebarMaksBaris, x);
                x = 0;
                y += tinggiBaris + 6;
                tinggiBaris = 0;
                indeksBarisSaatIni.Clear();
            }

            hasil.Add(new ItemTataLetak(seg, new Rectangle(x, y, ukuran.Width, ukuran.Height)));
            indeksBarisSaatIni.Add(hasil.Count - 1);
            x += ukuran.Width;
            tinggiBaris = Math.Max(tinggiBaris, ukuran.Height);
        }

        SejajarkanBaris(hasil, indeksBarisSaatIni, tinggiBaris);
        lebarMaksBaris = Math.Max(lebarMaksBaris, x);
        int tinggiTotal = hasil.Count == 0 ? tinggiTeksDasar : y + tinggiBaris;

        return new TataLetak(hasil, new Size(Math.Max(1, lebarMaksBaris), Math.Max(1, tinggiTotal)));
    }

    private static void SejajarkanBaris(List<ItemTataLetak> items, List<int> indeksBaris, int tinggiBaris)
    {
        foreach (int idx in indeksBaris)
        {
            var item = items[idx];
            int offsetY = (tinggiBaris - item.Area.Height) / 2;
            items[idx] = item with { Area = new Rectangle(item.Area.X, item.Area.Y + offsetY, item.Area.Width, item.Area.Height) };
        }
    }

    private static List<Segmen> ParseSegmen(string teks)
    {
        var daftar = new List<Segmen>();
        int posisi = 0;

        foreach (Match cocok in PolaPecahan.Matches(teks))
        {
            if (cocok.Index > posisi)
                TambahSegmenTeks(daftar, teks[posisi..cocok.Index]);

            string pembilang = cocok.Groups[1].Success ? cocok.Groups[1].Value.Trim() : cocok.Groups[3].Value.Trim();
            string penyebut = cocok.Groups[2].Success ? cocok.Groups[2].Value.Trim() : cocok.Groups[4].Value.Trim();
            daftar.Add(Segmen.DariPecahan(pembilang, penyebut));
            posisi = cocok.Index + cocok.Length;
        }

        if (posisi < teks.Length)
            TambahSegmenTeks(daftar, teks[posisi..]);

        return daftar;
    }

    private static void TambahSegmenTeks(List<Segmen> daftar, string teks)
    {
        foreach (Match token in Regex.Matches(teks, @"\S+|\s+"))
            daftar.Add(Segmen.DariTeks(token.Value));
    }

    private readonly record struct Segmen(bool AdalahPecahan, string Teks, string Pembilang, string Penyebut)
    {
        public static Segmen DariTeks(string teks) => new(false, teks, string.Empty, string.Empty);
        public static Segmen DariPecahan(string pembilang, string penyebut) => new(true, string.Empty, pembilang, penyebut);
    }

    private readonly record struct ItemTataLetak(Segmen Segmen, Rectangle Area);
    private readonly record struct TataLetak(List<ItemTataLetak> Item, Size UkuranTotal);
}
