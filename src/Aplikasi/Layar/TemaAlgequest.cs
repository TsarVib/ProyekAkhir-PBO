using System.Drawing.Drawing2D;

namespace Aplikasi.Layar;

internal static class TemaAlgequest
{
    public static readonly Color Latar = Color.FromArgb(250, 248, 255);
    public static readonly Color Tinta = Color.FromArgb(43, 38, 67);
    public static readonly Color TeksLembut = Color.FromArgb(113, 104, 139);
    public static readonly Color Ungu = Color.FromArgb(119, 87, 232);
    public static readonly Color Lavender = Color.FromArgb(239, 233, 255);
    public static readonly Color Coral = Color.FromArgb(255, 126, 117);
    public static readonly Color Mint = Color.FromArgb(99, 211, 176);
    public static readonly Color Kuning = Color.FromArgb(255, 207, 89);
    public static readonly Color Garis = Color.FromArgb(231, 225, 245);

    public static void TerapkanLatar(Control kontrol)
    {
        kontrol.BackColor = Latar;
        kontrol.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var lavender = new SolidBrush(Color.FromArgb(75, 224, 214, 255));
            using var peach = new SolidBrush(Color.FromArgb(65, 255, 208, 192));
            using var mint = new SolidBrush(Color.FromArgb(55, 180, 239, 216));
            e.Graphics.FillEllipse(lavender, kontrol.ClientSize.Width - 210, -110, 270, 270);
            e.Graphics.FillEllipse(peach, -115, kontrol.ClientSize.Height - 175, 230, 230);
            e.Graphics.FillEllipse(mint, kontrol.ClientSize.Width - 90, kontrol.ClientSize.Height - 115, 145, 145);
        };
    }

    public static Label BuatLabel(string teks, float ukuran, FontStyle gaya, Color? warna = null)
        => new()
        {
            Text = teks,
            Font = new Font("Segoe UI", ukuran, gaya),
            ForeColor = warna ?? Tinta,
            AutoSize = true,
            UseMnemonic = false,
        };

    public static TombolAlgequest BuatTombol(string teks, Color latar, Color teksWarna, Size ukuran)
        => new(teks, latar, teksWarna)
        {
            Size = ukuran,
            Margin = new Padding(0, 0, 12, 12),
        };

    public static KartuAlgequest BuatKartu(Color? warna = null)
        => new(warna ?? Color.White);

    internal static GraphicsPath BuatJalurBulat(Rectangle batas, int radius)
    {
        int diameter = Math.Min(radius * 2, Math.Min(batas.Width, batas.Height));
        var jalur = new GraphicsPath();
        jalur.AddArc(batas.X, batas.Y, diameter, diameter, 180, 90);
        jalur.AddArc(batas.Right - diameter, batas.Y, diameter, diameter, 270, 90);
        jalur.AddArc(batas.Right - diameter, batas.Bottom - diameter, diameter, diameter, 0, 90);
        jalur.AddArc(batas.X, batas.Bottom - diameter, diameter, diameter, 90, 90);
        jalur.CloseFigure();
        return jalur;
    }
}

internal sealed class KartuAlgequest : Panel
{
    public KartuAlgequest(Color warna)
    {
        BackColor = warna;
        Padding = new Padding(22);
        SetStyle(
            ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.UserPaint,
            true);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Region?.Dispose();
        if (Width > 0 && Height > 0)
        {
            using var jalur = TemaAlgequest.BuatJalurBulat(new Rectangle(0, 0, Width, Height), 24);
            Region = new Region(jalur);
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var jalur = TemaAlgequest.BuatJalurBulat(
            new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1)),
            24);
        using var isi = new SolidBrush(BackColor);
        using var garis = new Pen(TemaAlgequest.Garis, 1.5F);
        e.Graphics.FillPath(isi, jalur);
        e.Graphics.DrawPath(garis, jalur);
    }
}

internal sealed class TombolAlgequest : Button
{
    private bool _hover;
    private bool _pressed;

    public TombolAlgequest(string teks, Color latar, Color warnaTeks)
    {
        Text = teks;
        BackColor = latar;
        ForeColor = warnaTeks;
        Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _pressed = true;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var batas = new Rectangle(1, 1, Math.Max(1, Width - 3), Math.Max(1, Height - 3));
        using var jalur = TemaAlgequest.BuatJalurBulat(batas, 18);
        var warna = Enabled ? BackColor : Color.FromArgb(220, 216, 229);
        if (_hover)
            warna = Campur(warna, Color.White, 0.13F);
        if (_pressed)
            warna = Campur(warna, Color.Black, 0.08F);

        using var kuas = new SolidBrush(warna);
        e.Graphics.FillPath(kuas, jalur);
        if (Focused)
        {
            using var penaFokus = new Pen(Color.FromArgb(150, TemaAlgequest.Ungu), 2F);
            e.Graphics.DrawPath(penaFokus, jalur);
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            batas,
            Enabled ? ForeColor : TemaAlgequest.TeksLembut,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private static Color Campur(Color asal, Color tujuan, float proporsi)
        => Color.FromArgb(
            asal.A,
            (int)(asal.R + (tujuan.R - asal.R) * proporsi),
            (int)(asal.G + (tujuan.G - asal.G) * proporsi),
            (int)(asal.B + (tujuan.B - asal.B) * proporsi));
}

internal sealed class MaskotAlgequest : Control
{
    private readonly System.Windows.Forms.Timer _timer;
    private float _fase;

    public MaskotAlgequest()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor
            | ControlStyles.UserPaint,
            true);
        BackColor = Color.Transparent;

        _timer = new System.Windows.Forms.Timer { Interval = 48 };
        _timer.Tick += (_, _) =>
        {
            _fase += 0.075F;
            if (_fase >= MathF.Tau)
                _fase -= MathF.Tau;
            Invalidate();
        };
        _timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        float ukuran = Math.Min(Width, Height) * 0.62F;
        float x = (Width - ukuran) / 2F;
        float y = (Height - ukuran) / 2F + MathF.Sin(_fase) * 5F;
        float skala = ukuran / 150F;

        using var ungu = new SolidBrush(TemaAlgequest.Ungu);
        using var unguMuda = new SolidBrush(Color.FromArgb(155, 129, 244));
        using var putih = new SolidBrush(Color.White);
        using var tinta = new SolidBrush(TemaAlgequest.Tinta);
        using var pipi = new SolidBrush(Color.FromArgb(255, 174, 178));
        using var kuning = new SolidBrush(TemaAlgequest.Kuning);
        using var garis = new Pen(TemaAlgequest.Tinta, Math.Max(2F, 3F * skala))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };

        e.Graphics.FillEllipse(unguMuda, x + ukuran * 0.13F, y + ukuran * 0.08F, ukuran * 0.24F, ukuran * 0.24F);
        e.Graphics.FillEllipse(unguMuda, x + ukuran * 0.63F, y + ukuran * 0.08F, ukuran * 0.24F, ukuran * 0.24F);
        e.Graphics.FillEllipse(ungu, x + ukuran * 0.08F, y + ukuran * 0.17F, ukuran * 0.84F, ukuran * 0.78F);
        e.Graphics.FillEllipse(putih, x + ukuran * 0.18F, y + ukuran * 0.27F, ukuran * 0.18F, ukuran * 0.12F);

        float mataY = y + ukuran * 0.49F;
        float mataUkuran = Math.Max(3F, ukuran * 0.045F);
        bool berkedip = _fase > 5.85F;
        if (berkedip)
        {
            e.Graphics.DrawLine(garis, x + ukuran * 0.34F, mataY, x + ukuran * 0.43F, mataY);
            e.Graphics.DrawLine(garis, x + ukuran * 0.57F, mataY, x + ukuran * 0.66F, mataY);
        }
        else
        {
            e.Graphics.FillEllipse(tinta, x + ukuran * 0.35F, mataY - mataUkuran / 2F, mataUkuran, mataUkuran * 1.25F);
            e.Graphics.FillEllipse(tinta, x + ukuran * 0.61F, mataY - mataUkuran / 2F, mataUkuran, mataUkuran * 1.25F);
        }

        e.Graphics.FillEllipse(pipi, x + ukuran * 0.22F, y + ukuran * 0.55F, ukuran * 0.13F, ukuran * 0.075F);
        e.Graphics.FillEllipse(pipi, x + ukuran * 0.65F, y + ukuran * 0.55F, ukuran * 0.13F, ukuran * 0.075F);
        e.Graphics.DrawArc(garis, x + ukuran * 0.39F, y + ukuran * 0.51F, ukuran * 0.22F, ukuran * 0.18F, 15, 150);
        e.Graphics.FillEllipse(kuning, x + ukuran * 0.78F, y + ukuran * 0.02F, ukuran * 0.12F, ukuran * 0.12F);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }
}
