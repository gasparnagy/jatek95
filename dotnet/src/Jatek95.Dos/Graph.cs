namespace Jatek95.Dos;

/// <summary>
/// Borland's GRAPH unit (BGI) on a VGA (16 or 256 colours) or a Hercules card: the routines the ported games
/// use, with the 8x8 ROM font and the stroked .CHR fonts.
/// </summary>
/// <remarks>
/// Checked pixel by pixel against the original EXEs in DOSBox, and against the machine code
/// of GRAPH.TPU and HERC.BGI in an emulator.
/// </remarks>
public sealed class Graph(Machine m)
{
    // GraphDriver and GraphMode
    public const int Detect = 0, HercMono = 7, VGA = 9;
    public const int SVGA256 = 12; // the number in Gaspar's mgraph unit; Jordan Hargraphix's driver
    public const int HercMonoHi = 0;
    public const int VGAMed = 1, VGAHi = 2;
    // SetTextStyle
    public const int DefaultFont = 0, TriplexFont = 1, SmallFont = 2, SansSerifFont = 3;
    public const int HorizDir = 0, VertDir = 1;
    // SetTextJustify
    public const int LeftText = 0, CenterText = 1, RightText = 2;
    public const int BottomText = 0, TopText = 2;
    // SetFillStyle
    public const int EmptyFill = 0, SolidFill = 1, WideDotFill = 10, CloseDotFill = 11;

    static readonly byte[] WideDot = [0x80, 0x00, 0x08, 0x00, 0x80, 0x00, 0x08, 0x00];
    static readonly byte[] CloseDot = [0x88, 0x00, 0x22, 0x00, 0x88, 0x00, 0x22, 0x00];

    static readonly string[] FontFiles = ["", "TRIP.CHR", "LITT.CHR", "SANS.CHR", "GOTH.CHR"];

    // Magnification of the stroked fonts for CharSize 1 to 10 (0 is SetUserCharSize).
    static readonly (int Mul, int Div)[] Sizes =
        [(1, 1), (3, 5), (2, 3), (3, 4), (1, 1), (4, 3), (5, 3), (2, 1), (5, 2), (3, 1), (4, 1)];

    readonly byte[] romFont = Resources.Load("vgacwi2.f08", 256 * 8);
    readonly Dictionary<int, StrokedFont> fonts = [];
    GraphScreen? screen;

    int color, fillPattern, fillColor;
    int font, direction, charSize, horiz, vert;
    (int Mul, int Div) userSizeX = (1, 1), userSizeY = (1, 1);
    int curX, curY;
    int viewX1, viewY1, viewX2, viewY2;
    bool clip;
    bool hercules, svga256;
    int aspect; // height of a pixel's width, in 1/10000 (GetAspectRatio)

    GraphScreen Screen => screen ?? throw new InvalidOperationException("BGI Error: Graphics not initialized (use InitGraph)");

    public int GetMaxX => Screen.Width - 1;
    public int GetMaxY => Screen.Height - 1;

    // --- modes and pages -------------------------------------------------------

    /// <summary>InitGraph. <see cref="Detect"/> finds a VGA card in its best mode, 640x480.</summary>
    public void InitGraph(int driver, int mode)
    {
        if (driver == Detect) mode = VGAHi;
        screen = (driver, mode) switch
        {
            (HercMono, HercMonoHi) => new GraphScreen(720, 348, 2, colors: 2),
            (SVGA256, 0) => Vga256(),
            (Detect or VGA, VGAMed) => new GraphScreen(640, 350, 2),
            (Detect or VGA, VGAHi) => new GraphScreen(640, 480, 1),
            _ => throw new NotSupportedException($"graphics driver {driver}, mode {mode}"),
        };
        (hercules, svga256) = (driver == HercMono, driver == SVGA256);
        aspect = hercules ? 7500 : svga256 ? 8333 : mode == VGAMed ? 7750 : 10000;
        GraphDefaults();
        m.Graphics = screen;
    }

    /// <summary>320x200 in 256 colours, with the palette that the VGA BIOS sets.</summary>
    static GraphScreen Vga256()
    {
        var s = new GraphScreen(320, 200, 1, colors: 256);
        for (int c = 0; c < 16; c++)
        {
            uint rgba = TextScreen.Palette[c];
            s.SetRgb(c, (int)(rgba >> 2 & 63), (int)(rgba >> 10 & 63), (int)(rgba >> 18 & 63));
        }
        int[] greys = [0, 5, 8, 11, 14, 17, 20, 24, 28, 32, 36, 40, 45, 50, 56, 63];
        for (int i = 0; i < 16; i++) s.SetRgb(16 + i, greys[i], greys[i], greys[i]);

        // Then 24 hues from blue to blue (through red and green), bright, dark and darker, each of them in
        // three saturations: a row has the five values that a component can have.
        int[][] levels =
        [
            [0, 16, 31, 47, 63], [31, 39, 47, 55, 63], [45, 49, 54, 58, 63],
            [0, 7, 14, 21, 28], [14, 17, 21, 24, 28], [20, 22, 24, 26, 28],
            [0, 4, 8, 12, 16], [8, 10, 12, 14, 16], [11, 12, 13, 15, 16],
        ];
        static int Level(int hue) => (hue % 24) switch { < 4 and var h => h, <= 12 => 4, < 16 and var h => 16 - h, _ => 0 };
        for (int i = 0; i < 9 * 24; i++)
        {
            var row = levels[i / 24];
            s.SetRgb(32 + i, row[Level(i)], row[Level(i + 16)], row[Level(i + 8)]);
        }
        for (int c = 248; c < 256; c++) s.SetRgb(c, 0, 0, 0);
        return s;
    }

    void GraphDefaults()
    {
        color = Screen.MaxColor;
        (fillPattern, fillColor) = (SolidFill, Screen.MaxColor);
        SetTextStyle(DefaultFont, HorizDir, 1);
        SetTextJustify(LeftText, TopText);
        SetViewPort(0, 0, GetMaxX, GetMaxY, true);
    }

    /// <summary>RestoreCrtMode: to an empty text screen, until <see cref="SetGraphMode"/>.</summary>
    public void RestoreCrtMode()
    {
        m.Graphics = null;
        m.Screen.Clear();
    }

    /// <summary>SetGraphMode, with the mode that is already set: an empty screen and the default settings.</summary>
    public void SetGraphMode()
    {
        GraphDefaults();
        ClearDevice();
        m.Graphics = Screen;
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
        Screen[x, y] = (byte)(c & Screen.MaxColor);
    }

    /// <summary>The colour of a pixel, also outside the viewport; 0 off the screen.</summary>
    public int GetPixel(int x, int y)
    {
        x += viewX1;
        y += viewY1;
        return x < 0 || y < 0 || x > GetMaxX || y > GetMaxY ? 0 : Screen[x, y];
    }

    public void MoveTo(int x, int y) => (curX, curY) = (x, y);

    public void LineRel(int dx, int dy)
    {
        Line(curX, curY, curX + dx, curY + dy);
        MoveTo(curX + dx, curY + dy);
    }

    public void Line(int x1, int y1, int x2, int y2)
    {
        // The VGA driver draws downwards, the Hercules driver to the right, SVGA256 from the second point back to the first.
        int dx = Math.Abs(x2 - x1), dy = Math.Abs(y2 - y1);
        if (hercules ? x1 > x2 : svga256 || y1 > y2) (x1, y1, x2, y2) = (x2, y2, x1, y1);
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

    // The right half of the small circles, from the middle row down: what BGI's sine table and
    // lines make of them. Bigger ones are not needed by any of the games.
    static readonly Dictionary<(int, int), (int From, int To)[]> Ellipses = new()
    {
        [(2, 1)] = [(2, 2), (0, 1)],
        [(5, 3)] = [(5, 5), (5, 5), (3, 4), (0, 2)],
    };

    /// <summary>Circle, for the radii that the games use (2 and 5 on a Hercules card).</summary>
    public void Circle(int x, int y, int radius)
    {
        int ry = radius * aspect / 10000;
        if (!Ellipses.TryGetValue((radius, ry), out var rows)) throw new NotSupportedException($"circle of {radius}x{ry}");
        for (int dy = 0; dy < rows.Length; dy++)
            for (int dx = rows[dy].From; dx <= rows[dy].To; dx++)
            {
                PutPixel(x - dx, y - dy, color);
                PutPixel(x + dx, y - dy, color);
                PutPixel(x - dx, y + dy, color);
                PutPixel(x + dx, y + dy, color);
            }
    }

    /// <summary>GetImage: the pixels of a rectangle (x2 and y2 included).</summary>
    public byte[,] GetImage(int x1, int y1, int x2, int y2)
    {
        var image = new byte[y2 - y1 + 1, x2 - x1 + 1];
        for (int y = y1; y <= y2; y++)
            for (int x = x1; x <= x2; x++) image[y - y1, x - x1] = (byte)GetPixel(x, y);
        return image;
    }

    /// <summary>PutImage with NormalPut.</summary>
    public void PutImage(int x, int y, byte[,] image)
    {
        for (int dy = 0; dy < image.GetLength(0); dy++)
            for (int dx = 0; dx < image.GetLength(1); dx++) PutPixel(x + dx, y + dy, image[dy, dx]);
    }

    static int Dot(byte[] pattern, int x, int y, int c) => (pattern[y & 7] & (0x80 >> (x & 7))) != 0 ? c : 0;

    int FillPixel(int x, int y) => fillPattern switch
    {
        EmptyFill => 0,
        SolidFill => fillColor,
        WideDotFill => Dot(WideDot, x, y, fillColor),
        CloseDotFill => Dot(CloseDot, x, y, fillColor),
        _ => throw new NotSupportedException($"fill pattern {fillPattern}"),
    };

    public void Bar(int x1, int y1, int x2, int y2)
    {
        for (int y = Math.Min(y1, y2); y <= Math.Max(y1, y2); y++)
            for (int x = Math.Min(x1, x2); x <= Math.Max(x1, x2); x++)
                PutPixel(x, y, FillPixel(x + viewX1, y + viewY1));
    }

    /// <summary>Fill around a point up to the border colour (over every other colour).</summary>
    public void FloodFill(int x, int y, int border) =>
        new FloodFiller(Screen, viewX1, viewY1, viewX2, viewY2, FillPixel, border).Fill(x + viewX1, y + viewY1);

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

    /// <summary>SetUserCharSize: the size of the stroked fonts for CharSize 0.</summary>
    public void SetUserCharSize(int mulX, int divX, int mulY, int divY)
    {
        charSize = 0;
        (userSizeX, userSizeY) = ((mulX, divX), (mulY, divY));
    }

    int Scale(int v) => Scale(v, userSizeX);

    int ScaleY(int v) => Scale(v, userSizeY);

    int Scale(int v, (int Mul, int Div) userSize)
    {
        var (mul, div) = charSize == 0 ? userSize : Sizes[charSize];
        return v * mul / div;
    }

    public int TextWidth(string s) =>
        font == DefaultFont ? s.Length * 8 * Math.Max(charSize, 1) : Scale(s.Sum(c => Font.Width(Cwi2.ToByte(c))));

    public int TextHeight =>
        font == DefaultFont ? 8 * Math.Max(charSize, 1) : ScaleY(Font.Height);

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
            int along = Scale(fx), across = -ScaleY(fy);
            var (nx, ny) = direction == HorizDir ? (x + along, y + across) : (x + across, y - along);
            if (draw) Line(px, py, nx, ny);
            (px, py) = (nx, ny);
        }
        return Scale(Font.Width(b));
    }
}
