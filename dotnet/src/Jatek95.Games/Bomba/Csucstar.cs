using Jatek95.Dos;

namespace Jatek95.Games.Bomba;

/// <summary>
/// The high-score record shared by BOMBA and CSUCSNEZ:
/// <c>ad = record nev: string[8]; pont: integer; end;</c> (11 bytes in CSUCSTAR.TOK).
/// </summary>
public struct Ad(string nev, int pont)
{
    public string Nev = nev;
    public int Pont = pont;
}

public sealed class AdCodec : IRecordCodec<Ad>
{
    public static readonly AdCodec Instance = new();

    public int Size => 11;

    public void Encode(Ad v, Span<byte> output)
    {
        var nev = Pascal.Short(v.Nev ?? "", 8);
        output[0] = (byte)nev.Length;
        for (int i = 0; i < nev.Length; i++) output[1 + i] = Cp852.ToByte(nev[i]);
        int p = Pascal.Int16(v.Pont) & 0xffff;
        output[9] = (byte)(p & 0xff);
        output[10] = (byte)(p >> 8);
    }

    public Ad Decode(ReadOnlySpan<byte> b)
    {
        var nev = new char[Math.Min((int)b[0], 8)];
        for (int i = 0; i < nev.Length; i++) nev[i] = Cp852.Chr(b[1 + i]);
        return new Ad(new string(nev), Pascal.Int16(b[9] | (b[10] << 8)));
    }
}
