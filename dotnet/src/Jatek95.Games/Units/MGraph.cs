using System.Buffers.Binary;
using Jatek95.Dos;

namespace Jatek95.Games.Units;

/// <summary>A picture: its size (two words) and a byte for each pixel.</summary>
public sealed record MyImage(int Sx, int Sy, byte[] Pixels)
{
    /// <summary>The pictures of a .DAT file, one after the other.</summary>
    public static IEnumerable<MyImage> ReadAll(byte[] file)
    {
        for (int at = 0; at < file.Length;)
        {
            int sx = BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(at));
            int sy = BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(at + 2));
            at += 4;
            yield return new MyImage(sx, sy, file[at..(at + sx * sy)]);
            at += sx * sy;
        }
    }
}

/// <summary>
/// MGRAPH and MPC: Gaspar's own units for the 320x200 mode with 256 colours, which are lost. These
/// are the routines that Tetris and Kimittud use, after the machine code in their EXEs.
/// </summary>
/// <remarks>BGI is slow, so the pictures are copied straight to the video memory at A000:0.</remarks>
public sealed class MGraph(Machine m)
{
    public const int Sorhossz = 320, Sorok = 200;

    GraphScreen Screen => m.Graphics ?? throw new InvalidOperationException("not in graphics mode");

    /// <summary><c>kep: screen256tip absolute $a000:0</c>, the picture on the screen.</summary>
    public byte[] Kep => Screen.Memory;

    /// <summary>The program wrote to <see cref="Kep"/>.</summary>
    public void KepValtozott() => Screen.Changed();

    /// <summary>SetOutputScreen: a picture in the memory to draw on; null is the screen itself.</summary>
    public byte[]? OutputScreen { get; set; }

    /// <summary>SetBackColor: the colour that PutMyImage leaves out when <c>mind</c> is false.</summary>
    public int BackColor { get; set; }

    byte[] Out => OutputScreen ?? Kep;

    /// <summary>Copy a part of the output screen. Like in the original, there is no check for the edges.</summary>
    public MyImage GetMyImage(int x1, int y1, int x2, int y2)
    {
        int sx = x2 - x1 + 1, sy = y2 - y1 + 1, count = 0;
        var pixels = new byte[sx * sy];
        for (int y = y1; y <= y2; y++)
            for (int x = x1; x <= x2; x++) pixels[count++] = Out[(ushort)(y * Sorhossz + x)];
        return new MyImage(sx, sy, pixels);
    }

    /// <summary>
    /// Put a picture on the output screen: all of it, or only the pixels that are not
    /// <see cref="BackColor"/> (normally 0). It may hang
    /// over the top and the bottom of the screen, but not over the sides.
    /// </summary>
    public void PutMyImage(int x, int y, MyImage image, bool mind)
    {
        for (int row = Math.Max(0, -y); row < image.Sy && y + row < Sorok; row++)
        {
            var from = image.Pixels.AsSpan(row * image.Sx, image.Sx);
            int to = (y + row) * Sorhossz + x;
            for (int i = 0; i < from.Length; i++)
                if (mind || from[i] != BackColor) Out[(ushort)(to + i)] = from[i];
        }
        if (OutputScreen is null) KepValtozott();
    }

    // --- palette ---------------------------------------------------------------

    public void SetRgbPal(int color, int r, int g, int b) => Screen.SetRgb(color, r, g, b);

    public (int R, int G, int B) GetRgbPal(int color) => Screen.GetRgb(color);

    /// <summary>A palette: red, green and blue (0 to 63) of the 256 colours.</summary>
    public void SetAllPalette(ReadOnlySpan<byte> pal)
    {
        for (int c = 0; c < 256; c++) SetRgbPal(c, pal[c * 3], pal[c * 3 + 1], pal[c * 3 + 2]);
    }

    public byte[] GetAllPalette()
    {
        var pal = new byte[256 * 3];
        for (int c = 0; c < 256; c++)
        {
            var (r, g, b) = GetRgbPal(c);
            (pal[c * 3], pal[c * 3 + 1], pal[c * 3 + 2]) = ((byte)r, (byte)g, (byte)b);
        }
        return pal;
    }

    /// <summary>"Divide the palette": darken the palette itself to some percent, and set it.</summary>
    public void OsztPalette(byte[] pal, int szazalek)
    {
        for (int i = 0; i < pal.Length; i++) pal[i] = (byte)(pal[i] * szazalek / 100);
        SetAllPalette(pal);
    }

    // --- files -----------------------------------------------------------------

    public byte[] Betolt(string name) => m.Disk.Load(name) ?? throw new FileNotFoundException("game file", name);

    public void LoadPalette(string name) => SetAllPalette(Betolt(name));

    /// <summary>Show a 320x200 .PCX picture (Kimittud calls them .KPC) with its palette.</summary>
    public void PcxView(string name)
    {
        var file = Betolt(name);
        for (int at = 128, to = 0; to < Sorhossz * Sorok;)
        {
            int n = 1, b = file[at++];
            if (b >= 0xc0) (n, b) = (b & 0x3f, file[at++]);
            Kep.AsSpan(to, n).Fill((byte)b);
            to += n;
        }
        SetAllPalette([.. file[^768..].Select(v => (byte)(v >> 2))]); // 0 to 255 in a PCX
        KepValtozott();
    }

    /// <summary>
    /// Show an .MPC picture: a palette, then packed pixels. A byte under 128 is followed by that many
    /// different pixels, a byte above it by one pixel that is repeated (byte - 128) times.
    /// </summary>
    public void MpcView(string name)
    {
        var file = Betolt(name);
        SetAllPalette(file);
        int at = 256 * 3, to = 0;
        while (to < Sorhossz * Sorok)
        {
            int n = file[at++];
            if ((n & 0x80) != 0) Kep.AsSpan(to, n &= 0x7f).Fill(file[at++]);
            else
            {
                file.AsSpan(at, n).CopyTo(Kep.AsSpan(to));
                at += n;
            }
            to += n;
        }
        KepValtozott();
    }
}
