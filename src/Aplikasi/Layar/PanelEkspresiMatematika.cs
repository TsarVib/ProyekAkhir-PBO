using System.Drawing.Text;
using System.Text.RegularExpressions;

namespace Aplikasi.Layar;

internal sealed class PanelEkspresiMatematika : Control
{
    private static readonly Regex PolaPecahan = new(
        @"\(([^()]+)\)\s*/\s*([A-Za-z0-9]+)|([A-Za-z0-9]+)\s*/\s*([A-Za-z0-9]+)",
        RegexOptions.Compiled);

    private static readonly Regex PolaToken = new(@"\S+|\s+", RegexOptions.Compiled);

    private readonly List<Segmen> _segmen;
    private readonly Font _fontPecahan;
    private readonly StringFormat _formatTeks;
    private TataLetak? _tataLetakTersimpan;
    private int _lebarTersimpan = -1;

    public PanelEkspresiMatematika(string teks, Font font, Color warnaTeks, int lebarMaks = 1140)
    {
        ArgumentNullException.ThrowIfNull(font);

        _segmen = ParseSegmen(teks ?? string.Empty);
        _fontPecahan = new Font(font.FontFamily, Math.Max(9F, font.Size * 0.82F), font.Style);
        _formatTeks = new StringFormat(StringFormat.GenericTypographic)
        {
            FormatFlags = StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap,
        };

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
        {
            _fontPecahan.Dispose();
            _formatTeks.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        _tataLetakTersimpan = null;
        _lebarTersimpan = -1;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        int batasLebar = MaximumSize.Width > 0 ? MaximumSize.Width : int.MaxValue;
        var tataLetak = AmbilTataLetak(batasLebar);
        return tataLetak.UkuranTotal;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

        int batasLebar = MaximumSize.Width > 0 ? MaximumSize.Width : Width;
        var tataLetak = AmbilTataLetak(batasLebar, e.Graphics);

        using var penaGaris = new Pen(ForeColor, 2F);
        using var kuasTeks = new SolidBrush(ForeColor);
        foreach (var item in tataLetak.Item)
        {
            if (item.Segmen.AdalahPecahan)
            {
                int xTengah = item.Area.X + item.Area.Width / 2;

                e.Graphics.DrawString(
                    item.Segmen.Pembilang,
                    _fontPecahan,
                    kuasTeks,
                    xTengah - item.UkuranPembilang.Width / 2F,
                    item.Area.Y,
                    _formatTeks);

                int yGaris = item.Area.Y + item.UkuranPembilang.Height + 2;
                e.Graphics.DrawLine(penaGaris, item.Area.X + 2, yGaris, item.Area.Right - 2, yGaris);

                e.Graphics.DrawString(
                    item.Segmen.Penyebut,
                    _fontPecahan,
                    kuasTeks,
                    xTengah - item.UkuranPenyebut.Width / 2F,
                    yGaris + 3,
                    _formatTeks);
            }
            else
            {
                e.Graphics.DrawString(
                    item.Segmen.Teks,
                    Font,
                    kuasTeks,
                    item.Area.X,
                    item.Area.Y,
                    _formatTeks);
            }
        }
    }

    private TataLetak AmbilTataLetak(int batasLebar, Graphics? g = null)
    {
        if (_tataLetakTersimpan is { } tersimpan && _lebarTersimpan == batasLebar)
            return tersimpan;

        var hasil = HitungTataLetak(batasLebar, g);
        _tataLetakTersimpan = hasil;
        _lebarTersimpan = batasLebar;
        return hasil;
    }

    private Size UkurTeks(Graphics g, string teks, Font font)
    {
        if (string.IsNullOrEmpty(teks))
            return Size.Empty;

        var ukuran = g.MeasureString(teks, font, PointF.Empty, _formatTeks);
        return new Size((int)Math.Ceiling(ukuran.Width), (int)Math.Ceiling(ukuran.Height));
    }

    private TataLetak HitungTataLetak(int batasLebar, Graphics? graphicsTersedia = null)
    {
        var hasil = new List<ItemTataLetak>();
        int x = 0;
        int y = 0;
        int tinggiBaris = 0;
        int lebarMaksBaris = 0;
        var indeksBarisSaatIni = new List<int>();

        using var graphicsBaru = graphicsTersedia is null ? CreateGraphics() : null;
        var g = graphicsTersedia ?? graphicsBaru!;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        int tinggiTeksDasar = UkurTeks(g, "Mg", Font).Height + 2;

        foreach (var seg in _segmen)
        {
            Size ukuran;
            Size uPembilang = Size.Empty;
            Size uPenyebut = Size.Empty;
            if (seg.AdalahPecahan)
            {
                uPembilang = UkurTeks(g, seg.Pembilang, _fontPecahan);
                uPenyebut = UkurTeks(g, seg.Penyebut, _fontPecahan);
                int lebar = Math.Max(uPembilang.Width, uPenyebut.Width) + 10;
                int tinggi = uPembilang.Height + 5 + uPenyebut.Height;
                ukuran = new Size(lebar, tinggi);
            }
            else
            {
                ukuran = UkurTeks(g, seg.Teks, Font);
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

            hasil.Add(new ItemTataLetak(seg, new Rectangle(x, y, ukuran.Width, ukuran.Height), uPembilang, uPenyebut));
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
        foreach (Match token in PolaToken.Matches(teks))
            daftar.Add(Segmen.DariTeks(token.Value));
    }

    private readonly record struct Segmen(bool AdalahPecahan, string Teks, string Pembilang, string Penyebut)
    {
        public static Segmen DariTeks(string teks) => new(false, teks, string.Empty, string.Empty);
        public static Segmen DariPecahan(string pembilang, string penyebut) => new(true, string.Empty, pembilang, penyebut);
    }

    private readonly record struct ItemTataLetak(Segmen Segmen, Rectangle Area, Size UkuranPembilang, Size UkuranPenyebut);
    private readonly record struct TataLetak(List<ItemTataLetak> Item, Size UkuranTotal);
}
