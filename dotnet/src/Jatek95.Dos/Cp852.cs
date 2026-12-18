namespace Jatek95.Dos;

/// <summary>Code page 852 (Hungarian DOS) to and from Unicode.</summary>
public static class Cp852
{
    // Bytes 0..31 are shown as the classic IBM glyphs (a DOS screen shows them that way).
    const string Low = "\u0000\u263a\u263b\u2665\u2666\u2663\u2660\u2022\u25d8\u25cb\u25d9\u2642\u2640\u266a\u266b\u263c\u25ba\u25c4\u2195\u203c\u00b6\u00a7\u25ac\u21a8\u2191\u2193\u2192\u2190\u221f\u2194\u25b2\u25bc";
    const string High = "\u00c7\u00fc\u00e9\u00e2\u00e4\u016f\u0107\u00e7\u0142\u00eb\u0150\u0151\u00ee\u0179\u00c4\u0106\u00c9\u0139\u013a\u00f4\u00f6\u013d\u013e\u015a\u015b\u00d6\u00dc\u0164\u0165\u0141\u00d7\u010d\u00e1\u00ed\u00f3\u00fa\u0104\u0105\u017d\u017e\u0118\u0119\u00ac\u017a\u010c\u015f\u00ab\u00bb\u2591\u2592\u2593\u2502\u2524\u00c1\u00c2\u011a\u015e\u2563\u2551\u2557\u255d\u017b\u017c\u2510\u2514\u2534\u252c\u251c\u2500\u253c\u0102\u0103\u255a\u2554\u2569\u2566\u2560\u2550\u256c\u00a4\u0111\u0110\u010e\u00cb\u010f\u0147\u00cd\u00ce\u011b\u2518\u250c\u2588\u2584\u0162\u016e\u2580\u00d3\u00df\u00d4\u0143\u0144\u0148\u0160\u0161\u0154\u00da\u0155\u0170\u00fd\u00dd\u0163\u00b4\u00ad\u02dd\u02db\u02c7\u02d8\u00a7\u00f7\u00b8\u00b0\u00a8\u02d9\u0171\u0158\u0159\u25a0\u00a0";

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

    /// <summary>Can this character be typed in code page 852?</summary>
    public static bool Contains(char c) => c < 128 || Reverse.ContainsKey(c);
}
