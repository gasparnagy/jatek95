namespace Jatek95.Dos;

/// <summary>
/// Borland's GRAPH unit (BGI) on a VGA card: the routines the ported games use,
/// with the 8x8 ROM font and the stroked .CHR fonts.
/// </summary>
/// <remarks>Checked pixel by pixel against the original EXEs in DOSBox.</remarks>
public sealed class Graph(Machine m)
{
    // GraphDriver and GraphMode (VGA)
    public const int Detect = 0, VGA = 9;
    public const int VGAMed = 1, VGAHi = 2;
    // SetTextStyle
    public const int DefaultFont = 0, TriplexFont = 1, SmallFont = 2, SansSerifFont = 3;
    public const int HorizDir = 0, VertDir = 1;
    // SetTextJustify
    public const int LeftText = 0, CenterText = 1, RightText = 2;
    public const int BottomText = 0, TopText = 2;
    // SetFillStyle
    public const int EmptyFill = 0, SolidFill = 1, CloseDotFill = 11;

    const int White = 15;

    static readonly byte[] CloseDot = [0x88, 0x00, 0x22, 0x00, 0x88, 0x00, 0x22, 0x00];

    static readonly string[] FontFiles = ["", "TRIP.CHR", "LITT.CHR", "SANS.CHR", "GOTH.CHR"];

    // Magnification of the stroked fonts for CharSize 0 (user size, 1:1) to 10.
    static readonly (int Mul, int Div)[] Sizes =
        [(1, 1), (3, 5), (2, 3), (3, 4), (1, 1), (4, 3), (5, 3), (2, 1), (5, 2), (3, 1), (4, 1)];

    readonly byte[] romFont = Resources.Load("vgacwi2.f08", 256 * 8);
    readonly Dictionary<int, StrokedFont> fonts = [];
    GraphScreen? screen;

    int color, fillPattern, fillColor;
    int font, direction, charSize, horiz, vert;
    int curX, curY;
    int viewX1, viewY1, viewX2, viewY2;
    bool clip;

    GraphScreen Screen => screen ?? throw new InvalidOperationException("BGI Error: Graphics not initialized (use InitGraph)");

    public int GetMaxX => Screen.Width - 1;
    public int GetMaxY => Screen.Height - 1;

    // --- modes and pages -------------------------------------------------------

    /// <summary>InitGraph. <see cref="Detect"/> finds a VGA card in its best mode, 640x480.</summary>
    public void InitGraph(int driver, int mode)
    {
        if (driver == Detect) mode = VGAHi;
        screen = mode switch
        {
            VGAMed => new GraphScreen(640, 350, 2),
            VGAHi => new GraphScreen(640, 480, 1),
            _ => throw new NotSupportedException($"VGA mode {mode}"),
        };
        color = White;
        (fillPattern, fillColor) = (SolidFill, White);
        SetTextStyle(DefaultFont, HorizDir, 1);
        SetTextJustify(LeftText, TopText);
        SetViewPort(0, 0, GetMaxX, GetMaxY, true);
        m.Graphics = screen;
    }

    /// <summary>CloseGraph: back to an empty text screen.</summary>
    public void CloseGraph()
    {
        if (screen is null) return;
        screen = null;
        m.Graphics = null;
        m.Screen.Clear();
    }

    public void SetActivePage(int page) => Screen.ActivePage = page;

    public void SetVisualPage(int page) => Screen.VisualPage = page;

    public void SetViewPort(int x1, int y1, int x2, int y2, bool clip)
    {
        (viewX1, viewY1, viewX2, viewY2) = (x1, y1, x2, y2);
        this.clip = clip;
        MoveTo(0, 0);
    }

    public void ClearViewPort()
    {
        Screen.Fill(viewX1, viewY1, viewX2, viewY2, 0);
        MoveTo(0, 0);
    }

    public void ClearDevice()
    {
        Screen.Fill(0, 0, GetMaxX, GetMaxY, 0);
        MoveTo(0, 0);
    }

    // --- drawing ---------------------------------------------------------------

    public void SetColor(int c) => color = c;

    public void SetFillStyle(int pattern, int c) => (fillPattern, fillColor) = (pattern, c);

    public void PutPixel(int x, int y, int c)
    {
        x += viewX1;
        y += viewY1;
        if (clip && (x < viewX1 || x > viewX2 || y < viewY1 || y > viewY2)) return;
        if (x < 0 || y < 0 || x > GetMaxX || y > GetMaxY) return;
        Screen[x, y] = (byte)c;
    }

    public void MoveTo(int x, int y) => (curX, curY) = (x, y);

    public void Line(int x1, int y1, int x2, int y2)
    {
        // The driver draws downwards.
        int dx = Math.Abs(x2 - x1), dy = Math.Abs(y2 - y1);
        if (y1 > y2) (x1, y1, x2, y2) = (x2, y2, x1, y1);
        int sx = Math.Sign(x2 - x1), sy = Math.Sign(y2 - y1);
        int err = (Math.Max(dx, dy) - 1) / 2;
        for (int n = Math.Max(dx, dy); ; n--)
        {
            PutPixel(x1, y1, color);
            if (n == 0) return;
            if (dx >= dy)
            {
                x1 += sx;
                if ((err -= dy) < 0) { err += dx; y1 += sy; }
            }
            else
            {
                y1 += sy;
                if ((err -= dx) < 0) { err += dy; x1 += sx; }
            }
        }
    }

    public void Rectangle(int x1, int y1, int x2, int y2)
    {
        Line(x1, y1, x2, y1);
        Line(x2, y1, x2, y2);
        Line(x1, y2, x2, y2);
        Line(x1, y1, x1, y2);
    }

    int FillPixel(int x, int y) => fillPattern switch
    {
        EmptyFill => 0,
        SolidFill => fillColor,
        CloseDotFill => (CloseDot[y & 7] & (0x80 >> (x & 7))) != 0 ? fillColor : 0,
        _ => throw new NotSupportedException($"fill pattern {fillPattern}"),
    };

    public void Bar(int x1, int y1, int x2, int y2)
    {
        for (int y = Math.Min(y1, y2); y <= Math.Max(y1, y2); y++)
            for (int x = Math.Min(x1, x2); x <= Math.Max(x1, x2); x++)
                PutPixel(x, y, FillPixel(x + viewX1, y + viewY1));
    }

    /// <summary>Fill around a point up to the border colour (over every other colour).</summary>
    public void FloodFill(int x, int y, int border)
    {
        int w = Screen.Width;
        var seen = new bool[w * Screen.Height];
        var todo = new Stack<(int X, int Y)>();
        void Visit(int px, int py)
        {
            if (px < viewX1 || px > viewX2 || py < viewY1 || py > viewY2) return;
            if (seen[py * w + px] || Screen[px, py] == border) return;
            seen[py * w + px] = true;
            todo.Push((px, py));
        }
        Visit(x + viewX1, y + viewY1);
        while (todo.TryPop(out var p))
        {
            Visit(p.X - 1, p.Y);
            Visit(p.X + 1, p.Y);
            Visit(p.X, p.Y - 1);
            Visit(p.X, p.Y + 1);
            Screen[p.X, p.Y] = (byte)FillPixel(p.X, p.Y);
        }
    }

    // --- text --------------------------------------------------------------------

    public void SetTextStyle(int font, int direction, int charSize) =>
        (this.font, this.direction, this.charSize) = (font, direction, charSize);

    public void SetTextJustify(int horiz, int vert) => (this.horiz, this.vert) = (horiz, vert);

    StrokedFont Font
    {
        get
        {
            if (!fonts.TryGetValue(font, out var f))
            {
                var data = m.Disk.Load(FontFiles[font]) ?? throw new FileNotFoundException("BGI font", FontFiles[font]);
                fonts[font] = f = new StrokedFont(data);
            }
            return f;
        }
    }

    int Scale(int v)
    {
        var (mul, div) = Sizes[charSize];
        return v * mul / div;
    }

    public int TextWidth(string s) =>
        font == DefaultFont ? s.Length * 8 * Math.Max(charSize, 1) : Scale(s.Sum(c => Font.Width(Cwi2.ToByte(c))));

    public int TextHeight =>
        font == DefaultFont ? 8 * Math.Max(charSize, 1) : Scale(Font.Height);

    /// <summary>OutText: at the current position, which moves on after left-justified text.</summary>
    public void OutText(string s)
    {
        OutTextXY(curX, curY, s);
        if (horiz == LeftText && direction == HorizDir) curX += TextWidth(s);
    }

    public void OutTextXY(int x, int y, string s)
    {
        int w = TextWidth(s), h = TextHeight;
        // The ROM font is placed by its top, a stroked font by its base line (so descenders
        // hang below bottom-justified text).
        if (direction == HorizDir)
        {
            x -= horiz switch { LeftText => 0, CenterText => w / 2 - 1, _ => w };
            y += font == DefaultFont
                ? vert switch { BottomText => -h, CenterText => -(h / 2), _ => 0 }
                : vert switch { BottomText => 0, CenterText => h / 2, _ => h };
        }
        else
        {
            // Vertical text runs upwards, with its base line on the right.
            x += horiz switch { LeftText => h, CenterText => h / 2, _ => 0 };
            y += vert switch { BottomText => 0, CenterText => w / 2 - 1, _ => w };
        }
        foreach (var c in s)
        {
            var b = Cwi2.ToByte(c);
            int advance = font == DefaultFont ? DrawRomChar(x, y, b) : DrawStrokedChar(x, y, b);
            if (direction == HorizDir) x += advance;
            else y -= advance;
        }
    }

    int DrawRomChar(int x, int y, byte b)
    {
        if (direction != HorizDir) throw new NotSupportedException("vertical text in the ROM font");
        int size = Math.Max(charSize, 1);
        for (int row = 0; row < 8 * size; row++)
            for (int col = 0; col < 8 * size; col++)
            {
                if ((romFont[b * 8 + row / size] & (0x80 >> (col / size))) == 0) continue;
                PutPixel(x + col, y + row, color);
            }
        return 8 * size;
    }

    int DrawStrokedChar(int x, int y, byte b)
    {
        int px = 0, py = 0;
        foreach (var (draw, fx, fy) in Font.Strokes(b))
        {
            // Font coordinates go up from the base line.
            int along = Scale(fx), across = -Scale(fy);
            var (nx, ny) = direction == HorizDir ? (x + along, y + across) : (x + across, y - along);
            if (draw) Line(px, py, nx, ny);
            (px, py) = (nx, ny);
        }
        return Scale(Font.Width(b));
    }
}
