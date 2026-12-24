using System.Runtime.InteropServices;

namespace Jatek95.Dos;

/// <summary>
/// A graphics mode: 16-colour VGA (640x350 with two pages, or 640x480 with one), or a
/// monochrome Hercules card (720x348 with two pages).
/// </summary>
public sealed class GraphScreen(int width, int height, int pageCount, bool mono = false)
{
    // Black and white: colour 1 of a Hercules card is a lit pixel.
    static readonly uint[] MonoPalette = [TextScreen.Palette[0], TextScreen.Palette[15]];

    readonly uint[] palette = mono ? MonoPalette : TextScreen.Palette;

    readonly byte[][] pages = Enumerable.Range(0, pageCount).Select(_ => new byte[width * height]).ToArray();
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

    /// <summary>Draw the visible page into an RGBA buffer. Returns false if nothing changed.</summary>
    public bool Render(Span<byte> rgba)
    {
        var page = pages[VisualPage];
        if (!dirty && drawnPage == page) return false;
        var px = MemoryMarshal.Cast<byte, uint>(rgba);
        for (int i = 0; i < page.Length; i++) px[i] = palette[page[i]];
        drawnPage = page;
        dirty = false;
        return true;
    }
}
