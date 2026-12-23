using Jatek95.Dos;

namespace Jatek95.Games.Repi2;

/// <summary>REPIUNIT.PAS: the constants and types of REPIv2 (orig/REPI/REPIUNIT.PAS).</summary>
public static class RepiUnit
{
    public const int FirstData = 1; // record 0 of a level is not shown
    public const bool Jobb = true, Bal = false, Fel = true, Le = false;
    public const int MaxTime = 7; // ticks of 1/100 s in one step of the game

    public const int MaxTamado = 15, MaxBalJobb = 200, MaxFelLe = 80, MaxTamadoBomb = 40, MaxRepiBomb = 100,
        MaxDongi = 5, MaxDenever = 5, MaxBalJobbAll = 20, MaxFelLeAll = 20, MaxLegGomb = 5;

    // What is in a place of the background ("hatter").
    public const byte MgFal = 1, Mg0Fal = 2, MgECsokk = 3, MgKiloheto = 4, MgElet = 5, Mg10Pont = 6, Mg50Pont = 7,
        MgEnergia = 8, MgLeggomb = 9, MgDenever = 10, MgBalJobb = 11, MgFelLe = 12, MgDongi = 13, MgRepiBomb = 14,
        MgTamadoBomb = 15, MgRepi = 16, MgTamado = 17, MgBalJobbAll = 18, MgFelLeAll = 19;

    // What a message ("uzenet") says.
    public const byte CmSemmi = 0, CmTargy = 1, CmAjandek = 2, CmLoves = 3, CmKilove = 4, CmMozgo = 5, CmDongol = 6;

    public const int CFekete = 0, CKek = 1, CTurkiz = 3, CPiros = 4, CVTurkiz = 11, CVPiros = 12, CSarga = 14,
        CFeher = 15, CVillog = 128;

    public static readonly ByteHalmaz SFal = [MgFal, Mg0Fal, MgECsokk, MgKiloheto];
    public static readonly ByteHalmaz SAji = [MgElet, Mg10Pont, Mg50Pont, MgEnergia];

    public static readonly AdressTip Semmi = default;

    /// <summary>UresPos: kep[1,1] of the empty game area, a space in light green on blue.</summary>
    public const ushort UresPos = 0x1a20;
}

/// <summary>Address of an object: its kind (mg…) and its number in the array of that kind.</summary>
public readonly record struct AdressTip(byte Tip, byte Num);

/// <summary>A message to an object, or to whatever is at (X, Y).</summary>
public struct UzenetTip
{
    public byte Command;
    public AdressTip Kitol;
    public byte X, Y;
}

/// <summary>A rectangle.</summary>
public readonly record struct TeglaTip(byte X1, byte Y1, byte X2, byte Y2)
{
    /// <remarks>The parameters are bytes in the original too, so -1 becomes 255.</remarks>
    public static TeglaTip Init(int x1, int y1, int x2, int y2) => new((byte)x1, (byte)y1, (byte)x2, (byte)y2);
}

/// <summary>set of byte.</summary>
[System.Runtime.CompilerServices.CollectionBuilder(typeof(ByteHalmaz), nameof(Create))]
public readonly record struct ByteHalmaz(UInt128 Also, UInt128 Felso) : IEnumerable<byte>
{
    public static ByteHalmaz Create(ReadOnlySpan<byte> elemek)
    {
        ByteHalmaz h = default;
        foreach (var b in elemek) h = h.Plusz(b);
        return h;
    }

    public ByteHalmaz Plusz(byte b) => b < 128
        ? this with { Also = Also | UInt128.One << b }
        : this with { Felso = Felso | UInt128.One << (b - 128) };

    public bool Contains(byte b) => ((b < 128 ? Also >> b : Felso >> (b - 128)) & 1) != 0;

    /// <summary>a * b &lt;&gt; []</summary>
    public bool Metszi(ByteHalmaz b) => (Also & b.Also) != 0 || (Felso & b.Felso) != 0;

    public IEnumerator<byte> GetEnumerator()
    {
        for (int b = 0; b < 256; b++) if (Contains((byte)b)) yield return (byte)b;
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>
/// screentip (character, attribute) or hattertip (kind, number): a table of byte pairs.
/// </summary>
/// <remarks>
/// There is no range check, as in Pascal: a column outside the row is a place in the neighbouring
/// row. The objects at the edges of the screen rely on it.
/// </remarks>
public sealed class Tabla(int sorok, int oszlopok, int elsoOszlop)
{
    readonly ushort[] t = new ushort[sorok * oszlopok];

    int Hely(int y, int x) => (y - 1) * oszlopok + x - elsoOszlop;

    public ushort this[int y, int x]
    {
        get => Hely(y, x) is var h && (uint)h < t.Length ? t[h] : (ushort)0;
        set
        {
            if (Hely(y, x) is var h && (uint)h < t.Length) t[h] = value;
        }
    }

    /// <summary>The first byte of the pair: the character, or the kind of the object.</summary>
    public byte Also(int y, int x) => (byte)this[y, x];

    public void SetAlso(int y, int x, byte b) => this[y, x] = (ushort)(this[y, x] & 0xff00 | b);

    public void Masol(Tabla honnan) => honnan.t.CopyTo(t, 0);

    public void Betolt(ReadOnlySpan<ushort> honnan) => honnan.CopyTo(t);

    public void Kitesz(Span<ushort> hova) => t.CopyTo(hova);

    /// <summary>Columns 2..80 of the 21 rows of the game go one to the left.</summary>
    public void Balra()
    {
        for (int y = 1; y <= 21; y++) t.AsSpan(Hely(y, 2), 79).CopyTo(t.AsSpan(Hely(y, 1)));
    }
}
