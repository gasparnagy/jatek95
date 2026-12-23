using System.Runtime.InteropServices;

namespace Jatek95.Dos;

/// <summary>
/// VGA 80x25 colour text mode (mode 3), as seen on a VGA monitor:
/// 720x400 pixels, 9x16 character cells, attribute bit 7 = blink.
/// </summary>
public sealed class TextScreen
{
    public const int Cols = 80;
    public const int Rows = 25;
    public const int CellWidth = 9; // VGA text mode uses 9-dot wide cells
    public const int CellHeight = 16;
    public const int Width = Cols * CellWidth; // 720
    public const int Height = Rows * CellHeight; // 400

    // The 16 colours of the default VGA text palette (note the brown, not dark yellow).
    static readonly uint[] PaletteRgb =
    [
        0x000000, 0x0000aa, 0x00aa00, 0x00aaaa, 0xaa0000, 0xaa00aa, 0xaa5500, 0xaaaaaa,
        0x555555, 0x5555ff, 0x55ff55, 0x55ffff, 0xff5555, 0xff55ff, 0xffff55, 0xffffff,
    ];

    // The same as RGBA bytes in memory (little-endian 0xAABBGGRR), ready for a canvas ImageData.
    internal static readonly uint[] Palette = PaletteRgb
        .Select(c => 0xff000000u | ((c & 0xff) << 16) | (c & 0xff00) | (c >> 16))
        .ToArray();

    /// <summary>char | attr &lt;&lt; 8, row-major, like the words at B800:0000.</summary>
    public ushort[] Cells { get; } = new ushort[Cols * Rows];

    public int CursorX { get; set; }
    public int CursorY { get; set; }

    /// <summary>Cursor scan lines, as set with INT 10h AH=01h; start &gt; end hides it.</summary>
    public int CursorStart { get; set; } = 13;
    public int CursorEnd { get; set; } = 14;
    public bool CursorHidden { get; set; }

    static byte[] RomFont() => Resources.Load("vgacwi2.f16", 256 * CellHeight);

    readonly byte[] font = RomFont();

    // What each cell looked like when it was last drawn, so a frame only redraws what changed.
    readonly long[] drawn = new long[Cols * Rows];

    public TextScreen()
    {
        Clear();
    }

    /// <summary>What setting the video mode does: an empty screen with the cursor at the top left.</summary>
    public void Clear()
    {
        Array.Fill(Cells, (ushort)0x0720);
        CursorX = CursorY = 0;
        CursorStart = 13;
        CursorEnd = 14;
        CursorHidden = false;
        Invalidate();
    }

    /// <summary>Replace font glyphs (programs that redefine characters through INT 10h AX=1110h).</summary>
    public void LoadFont(ReadOnlySpan<byte> data, int first = 0)
    {
        data.CopyTo(font.AsSpan(first * CellHeight));
        Invalidate();
    }

    /// <summary>The font of the card again (INT 10h AX=1104h).</summary>
    public void ResetFont() => LoadFont(RomFont());

    /// <summary>Force the next Render to draw every cell.</summary>
    public void Invalidate() => Array.Fill(drawn, -1L);

    public void Put(int x, int y, int ch, int attr) =>
        Cells[y * Cols + x] = (ushort)((ch & 0xff) | ((attr & 0xff) << 8));

    public byte CharAt(int x, int y) => (byte)Cells[y * Cols + x];

    public byte AttrAt(int x, int y) => (byte)(Cells[y * Cols + x] >> 8);

    /// <summary>One row as Unicode text (the characters only).</summary>
    public string RowText(int y)
    {
        var chars = new char[Cols];
        for (int x = 0; x < Cols; x++) chars[x] = Cwi2.Glyph(CharAt(x, y));
        return new string(chars);
    }

    /// <summary>The whole screen as text, one line per row.</summary>
    public string Text() => string.Join('\n', Enumerable.Range(0, Rows).Select(RowText));

    /// <summary>
    /// Draw the screen into an RGBA buffer of Width x Height pixels. <paramref name="frame"/>
    /// counts 70 Hz VGA frames, which drive both blink rates. Returns false if nothing changed.
    /// </summary>
    public bool Render(int frame, Span<byte> rgba)
    {
        var px = MemoryMarshal.Cast<byte, uint>(rgba);
        bool blinkOn = (frame & 16) != 0; // characters blink every 16 frames
        bool cursorOn = (frame & 8) != 0; // the cursor every 8
        bool showCursor = !CursorHidden && cursorOn && CursorStart <= CursorEnd;
        int cursorCell = CursorY * Cols + CursorX;
        bool changed = false;

        for (int idx = 0; idx < Cells.Length; idx++)
        {
            int cell = Cells[idx];
            int attr = cell >> 8;
            bool hide = (attr & 0x80) != 0 && !blinkOn;
            bool cursorHere = showCursor && idx == cursorCell;
            long key = (uint)cell | (hide ? 1L << 16 : 0) | (cursorHere ? 1L << 17 | (long)CursorStart << 18 | (long)CursorEnd << 24 : 0);
            if (drawn[idx] == key) continue;
            drawn[idx] = key;
            changed = true;
            DrawCell(px, idx % Cols, idx / Cols, cell, hide, cursorHere);
        }
        return changed;
    }

    void DrawCell(Span<uint> px, int col, int row, int cell, bool hide, bool cursorHere)
    {
        int ch = cell & 0xff;
        int attr = cell >> 8;
        uint fg = Palette[attr & 15];
        uint bg = Palette[(attr >> 4) & 7];
        // Line-drawing range C0-DF repeats the 8th dot in the 9th column.
        bool wide = ch >= 0xc0 && ch <= 0xdf;
        int p = row * CellHeight * Width + col * CellWidth;
        int g = ch * CellHeight;
        for (int line = 0; line < CellHeight; line++)
        {
            if (cursorHere && line >= CursorStart && line <= CursorEnd)
            {
                px.Slice(p, CellWidth).Fill(fg);
            }
            else
            {
                int bits = hide ? 0 : font[g + line];
                px[p] = (bits & 0x80) != 0 ? fg : bg;
                px[p + 1] = (bits & 0x40) != 0 ? fg : bg;
                px[p + 2] = (bits & 0x20) != 0 ? fg : bg;
                px[p + 3] = (bits & 0x10) != 0 ? fg : bg;
                px[p + 4] = (bits & 0x08) != 0 ? fg : bg;
                px[p + 5] = (bits & 0x04) != 0 ? fg : bg;
                px[p + 6] = (bits & 0x02) != 0 ? fg : bg;
                px[p + 7] = (bits & 0x01) != 0 ? fg : bg;
                px[p + 8] = wide && (bits & 0x01) != 0 ? fg : bg;
            }
            p += Width;
        }
    }
}
