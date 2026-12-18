using System.Globalization;
using System.Text.RegularExpressions;

namespace Jatek95.Dos;

/// <summary>Small helpers that give Pascal's semantics where C# differs.</summary>
public static partial class Pascal
{
    /// <summary>A value as Write would print it.</summary>
    public static string Str(object v) => v switch
    {
        string s => s,
        char c => c.ToString(),
        bool b => b ? "TRUE" : "FALSE",
        double d => Math.Truncate(d).ToString(CultureInfo.InvariantCulture),
        float f => Math.Truncate(f).ToString(CultureInfo.InvariantCulture),
        IFormattable n => n.ToString(null, CultureInfo.InvariantCulture),
        _ => v.ToString() ?? "",
    };

    /// <summary>Write(x:width): right-align in a field of <paramref name="width"/> characters.</summary>
    public static string Fmt(object v, int width) => Str(v).PadLeft(width);

    /// <summary>Assignment to a string[n] variable keeps only the first n characters.</summary>
    public static string Short(string s, int n) => s.Length <= n ? s : s[..n];

    /// <summary>Pascal integer: 16-bit signed wrap-around.</summary>
    public static int Int16(int v) => (short)v;

    /// <summary>Pascal Val() for an integer: the value and the error position (0 = no error).</summary>
    public static (int Value, int Code) Val(string s)
    {
        var m = ValPattern().Match(s);
        if (!m.Success) return (0, Math.Max(1, s.Length));
        var digits = m.Groups[2].Value;
        long n = digits[0] == '$'
            ? long.Parse(digits[1..], NumberStyles.HexNumber, CultureInfo.InvariantCulture)
            : long.Parse(digits, CultureInfo.InvariantCulture);
        long v = m.Groups[1].Value == "-" ? -n : n;
        if (v < -32768 || v > 32767) return (0, s.Length);
        return ((int)v, 0);
    }

    [GeneratedRegex(@"^\s*([+-]?)(\d+|\$[0-9a-fA-F]+)$")]
    private static partial Regex ValPattern();
}

/// <summary>Turbo Pascal's random generator: RandSeed := RandSeed * 134775813 + 1.</summary>
public sealed class PascalRandom
{
    public uint RandSeed { get; set; }

    /// <summary>TP seeds from the DOS clock (hours, minutes, seconds, hundredths).</summary>
    public void Randomize(DateTime t) =>
        RandSeed = (uint)((t.Hour << 24) | (t.Minute << 16) | (t.Second << 8) | (t.Millisecond / 10));

    public int Next(int range)
    {
        RandSeed = unchecked(RandSeed * 134775813u + 1);
        return (int)Math.Floor(RandSeed / 4294967296.0 * range);
    }
}
