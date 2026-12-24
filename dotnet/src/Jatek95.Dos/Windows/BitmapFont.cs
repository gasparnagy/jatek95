using System.Globalization;

namespace Jatek95.Dos.Windows;

/// <summary>A proportional bitmap font, read from a .BDF file.</summary>
public sealed class BitmapFont
{
    /// <summary>A character: its picture (the leftmost pixel of a row is bit 31), where that is, and how far the next one starts.</summary>
    readonly record struct Glyph(uint[] Rows, int X, int Top, int Advance);

    readonly Dictionary<char, Glyph> glyphs = [];

    public int Ascent { get; }
    public int Height { get; }

    public static readonly BitmapFont Small = new("helvR08.bdf");
    public static readonly BitmapFont Normal = new("helvR10.bdf");
    public static readonly BitmapFont Bold = new("helvB10.bdf");
    /// <summary>For title bars and menus, in place of the "System" font.</summary>
    public static readonly BitmapFont System = new("helvB12.bdf");

    BitmapFont(string name)
    {
        char ch = ' ';
        int advance = 0;
        int[] box = [];
        List<uint>? rows = null;
        foreach (var line in Resources.Lines(name))
        {
            var w = line.Split(' ');
            int Number(int i) => int.Parse(w[i], CultureInfo.InvariantCulture);
            switch (w[0])
            {
                case "FONT_ASCENT": Ascent = Number(1); break;
                case "FONT_DESCENT": Height = Ascent + Number(1); break;
                case "ENCODING": ch = (char)Number(1); break;
                case "DWIDTH": advance = Number(1); break;
                case "BBX": box = [Number(1), Number(2), Number(3), Number(4)]; break;
                case "BITMAP": rows = []; break;
                case "ENDCHAR":
                    glyphs[ch] = new Glyph([.. rows!], box[2], Ascent - box[3] - box[1], advance);
                    rows = null;
                    break;
                default:
                    rows?.Add(uint.Parse(line, NumberStyles.HexNumber, CultureInfo.InvariantCulture) << (32 - line.Length * 4));
                    break;
            }
        }
    }

    Glyph this[char c] => glyphs.TryGetValue(c, out var g) ? g : glyphs['?'];

    public int TextWidth(string s) => s.Sum(c => this[c].Advance);

    internal void Draw(DC dc, int x, int y, string s, byte color)
    {
        foreach (var c in s)
        {
            var g = this[c];
            for (int row = 0; row < g.Rows.Length; row++)
            {
                int px = x + g.X;
                for (uint bits = g.Rows[row]; bits != 0; bits <<= 1, px++)
                {
                    if ((bits & 0x80000000) != 0) dc.SetPixel(px, y + g.Top + row, color);
                }
            }
            x += g.Advance;
        }
    }
}
