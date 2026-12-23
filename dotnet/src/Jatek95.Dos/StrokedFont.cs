using System.Buffers.Binary;

namespace Jatek95.Dos;

/// <summary>A Borland stroked font (.CHR): every character is a list of pen moves and lines.</summary>
public sealed class StrokedFont
{
    readonly byte[] data;
    readonly int first, count, offsets, widths, strokes;

    /// <summary>From the top of a capital letter to the lowest descender, in font units.</summary>
    public int Height { get; }

    public StrokedFont(byte[] data)
    {
        this.data = data;
        // A text header ends with ^Z, then comes the size of the whole header.
        int header = Word(Array.IndexOf(data, (byte)0x1a) + 1);
        if (data[header] != '+') throw new InvalidDataException("not a stroked font");
        count = Word(header + 1);
        first = data[header + 4];
        strokes = header + Word(header + 5);
        Height = (sbyte)data[header + 8] - (sbyte)data[header + 10];
        offsets = header + 16;
        widths = offsets + 2 * count;
    }

    int Word(int at) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at));

    bool Has(byte ch) => ch >= first && ch < first + count;

    public int Width(byte ch) => Has(ch) ? data[widths + ch - first] : 0;

    /// <summary>The pen's way: draw a line to (or only move to) each point.</summary>
    public IEnumerable<(bool Draw, int X, int Y)> Strokes(byte ch)
    {
        if (!Has(ch)) yield break;
        for (int at = strokes + Word(offsets + 2 * (ch - first)); ; at += 2)
        {
            byte a = data[at], b = data[at + 1];
            if ((a & 0x80) == 0) yield break;
            yield return ((b & 0x80) != 0, Signed(a), Signed(b));
        }
    }

    // 7-bit two's complement
    static int Signed(byte b) => (b & 0x40) != 0 ? (b & 0x7f) - 128 : b & 0x7f;
}
