namespace Jatek95.Dos;

/// <summary>CWI-2 (the Hungarian DOS code page of the time) to and from Unicode.</summary>
/// <remarks>
/// CWI-2 is code page 437 with the Hungarian capitals and ő, ű put in place of
/// some accented letters (Í 8D, Á 8F, ő 93, Ó 95, ű 96, Ú 97, Ű 98, Ő A7). The games'
/// sources are written in it (for example "repülő" has ő as byte 93), and the rest of
/// the upper half is 437, so Bomba's bomb byte 157 is ¥, not code page 852's Ł.
/// </remarks>
public static class Cwi2
{
    // Bytes 0..31 are shown as the classic IBM glyphs (a DOS screen shows them that way).
    const string Low = "\u0000\u263a\u263b\u2665\u2666\u2663\u2660\u2022\u25d8\u25cb\u25d9\u2642\u2640\u266a\u266b\u263c\u25ba\u25c4\u2195\u203c\u00b6\u00a7\u25ac\u21a8\u2191\u2193\u2192\u2190\u221f\u2194\u25b2\u25bc";
    const string High = "\u00c7\u00fc\u00e9\u00e2\u00e4\u00e0\u00e5\u00e7\u00ea\u00eb\u00e8\u00ef\u00ee\u00cd\u00c4\u00c1\u00c9\u00e6\u00c6\u0151\u00f6\u00d3\u0171\u00da\u0170\u00d6\u00dc\u00a2\u00a3\u00a5\u20a7\u0192\u00e1\u00ed\u00f3\u00fa\u00f1\u00d1\u00aa\u0150\u00bf\u2310\u00ac\u00bd\u00bc\u00a1\u00ab\u00bb\u2591\u2592\u2593\u2502\u2524\u2561\u2562\u2556\u2555\u2563\u2551\u2557\u255d\u255c\u255b\u2510\u2514\u2534\u252c\u251c\u2500\u253c\u255e\u255f\u255a\u2554\u2569\u2566\u2560\u2550\u256c\u2567\u2568\u2564\u2565\u2559\u2558\u2552\u2553\u256b\u256a\u2518\u250c\u2588\u2584\u258c\u2590\u2580\u03b1\u00df\u0393\u03c0\u03a3\u03c3\u00b5\u03c4\u03a6\u0398\u03a9\u03b4\u221e\u03c6\u03b5\u2229\u2261\u00b1\u2265\u2264\u2320\u2321\u00f7\u2248\u00b0\u2219\u00b7\u221a\u207f\u00b2\u25a0\u00a0";

    static readonly char[] Table = Build();
    static readonly Dictionary<char, byte> Reverse = BuildReverse();

    static char[] Build()
    {
        var t = new char[256];
        for (int i = 0; i < 256; i++)
            t[i] = i < 32 ? Low[i] : i < 127 ? (char)i : i == 127 ? '\u2302' : High[i - 128];
        return t;
    }

    static Dictionary<char, byte> BuildReverse()
    {
        var r = new Dictionary<char, byte>();
        for (int i = 32; i < 256; i++) r[Table[i]] = (byte)i;
        return r;
    }

    /// <summary>The character a byte shows on screen.</summary>
    public static char Glyph(int b) => Table[b & 0xff];

    /// <summary>Byte value of a character in a Pascal string. Characters below 128 are the byte itself.</summary>
    public static byte ToByte(char c) => c < 128 ? (byte)c : Reverse.TryGetValue(c, out var b) ? b : (byte)'?';

    /// <summary>Pascal chr(): the character for a byte value.</summary>
    public static char Chr(int n)
    {
        n &= 0xff;
        return n < 128 ? (char)n : High[n - 128];
    }

    /// <summary>Can this character be typed in CWI-2?</summary>
    public static bool Contains(char c) => c < 128 || Reverse.ContainsKey(c);
}
