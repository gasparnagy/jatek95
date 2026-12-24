using System.Runtime.InteropServices;

namespace Jatek95.Dos;

/// <summary>
/// A graphics mode: 16-colour VGA (640x350 with two pages, or 640x480 with one), 256-colour VGA
/// (320x200), or a monochrome Hercules card (720x348 with two pages). The window of a Windows
/// program is one too, with the 16 colours of Windows.
/// </summary>
public sealed class GraphScreen(int width, int height, int pageCount, int colors = 16, uint[]? ownPalette = null)
{
    // Black and white: colour 1 of a Hercules card is a lit pixel.
    static readonly uint[] MonoPalette = [TextScreen.Palette[0], TextScreen.Palette[15]];

    /// <summary>Size of the video memory window at A000:0, all of which a program can use in the 256-colour mode.</summary>
    public const int WindowSize = 0x10000;

    readonly uint[] palette = ownPalette ?? colors switch
    {
        2 => MonoPalette,
        256 => new uint[256],
        _ => TextScreen.Palette,
    };

    // The colour registers of the VGA card (3 x 6 bits), in the 256-colour mode.
    readonly byte[] dac = new byte[colors == 256 ? 256 * 3 : 0];

    readonly byte[][] pages = Enumerable.Range(0, pageCount)
        .Select(_ => new byte[colors == 256 ? WindowSize : width * height]).ToArray();
    byte[]? drawnPage;
    bool dirty = true;

    public int Width { get; } = width;
    public int Height { get; } = height;

    /// <summary>The highest colour, which is also the default one (white).</summary>
    public int MaxColor => palette.Length - 1;

    /// <summary>The page that is drawn on. Pages a mode does not have are ignored, as in BGI.</summary>
    public int ActivePage { get; set => field = value < pages.Length ? value : field; }

    /// <summary>The page on the monitor.</summary>
    public int VisualPage { get; set => field = value < pages.Length ? value : field; }

    public byte this[int x, int y]
    {
        get => pages[ActivePage][y * Width + x];
        set
        {
            pages[ActivePage][y * Width + x] = value;
            dirty = true;
        }
    }

    /// <summary>Fill a rectangle that is inside the screen (x2 and y2 included).</summary>
    public void Fill(int x1, int y1, int x2, int y2, byte color)
    {
        for (int y = y1; y <= y2; y++) pages[ActivePage].AsSpan(y * Width + x1, x2 - x1 + 1).Fill(color);
        dirty = true;
    }

    /// <summary>Put a whole picture on the page, one byte a pixel.</summary>
    public void Load(ReadOnlySpan<byte> picture)
    {
        picture.CopyTo(pages[ActivePage]);
        dirty = true;
    }

    /// <summary>
    /// The video memory of the 256-colour mode (<c>absolute $A000:0</c>), one byte a pixel.
    /// Call <see cref="Changed"/> after writing to it.
    /// </summary>
    public byte[] Memory => colors == 256 ? pages[0] : throw new NotSupportedException("direct access to this graphics mode");

    /// <summary>The program wrote to <see cref="Memory"/>.</summary>
    public void Changed() => dirty = true;

    /// <summary>Set a colour register (ports 3C8h and 3C9h): 0 to 63 for each component.</summary>
    public void SetRgb(int color, int r, int g, int b)
    {
        (r, g, b) = (r & 63, g & 63, b & 63);
        (dac[color * 3], dac[color * 3 + 1], dac[color * 3 + 2]) = ((byte)r, (byte)g, (byte)b);
        static uint Full(int v) => (uint)(v << 2 | v >> 4);
        palette[color] = 0xff000000 | Full(b) << 16 | Full(g) << 8 | Full(r);
        dirty = true;
    }

    /// <summary>Read a colour register (ports 3C7h and 3C9h).</summary>
    public (int R, int G, int B) GetRgb(int color) => (dac[color * 3], dac[color * 3 + 1], dac[color * 3 + 2]);

    /// <summary>Draw the visible page into an RGBA buffer. Returns false if nothing changed.</summary>
    public bool Render(Span<byte> rgba)
    {
        var page = pages[VisualPage];
        if (!dirty && drawnPage == page) return false;
        var px = MemoryMarshal.Cast<byte, uint>(rgba);
        for (int i = 0; i < Width * Height; i++) px[i] = palette[page[i]];
        drawnPage = page;
        dirty = false;
        return true;
    }
}
