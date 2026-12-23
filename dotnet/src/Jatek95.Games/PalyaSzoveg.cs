using Jatek95.Dos;

namespace Jatek95.Games;

/// <summary>Translates the writings inside the levels of the Repi games (PALYA*.KEP, TESZT.KEP).</summary>
/// <remarks>
/// A level file is a list of columns with a fixed size. The first is not part of the picture,
/// the others are the level from left to right.
/// </remarks>
public static class PalyaSzoveg
{
    /// <summary>
    /// The level with its writings in English. A translation takes the place of the original (a
    /// shorter one is padded), so the level stays the same.
    /// </summary>
    /// <param name="elsoSor">Where the first row is inside a column record.</param>
    public static byte[] Csere(byte[] palya, int oszlopMeret, int elsoSor, IEnumerable<Text> feliratok)
    {
        var d = (byte[])palya.Clone();
        int n = d.Length / oszlopMeret;
        foreach (var f in feliratok)
        {
            if (f.En.Length > f.Hu.Length) throw new InvalidOperationException($"\"{f.En}\" is too long");
            var hu = f.Hu.Select(Cwi2.ToByte).ToArray();
            var en = f.En.PadRight(f.Hu.Length).Select(Cwi2.ToByte).ToArray();
            for (int sor = elsoSor; sor < oszlopMeret; sor++)
                for (int x = 1; x + hu.Length <= n; x++)
                {
                    int k = 0;
                    while (k < hu.Length && d[(x + k) * oszlopMeret + sor] == hu[k]) k++;
                    if (k < hu.Length) continue;
                    for (k = 0; k < hu.Length; k++) d[(x + k) * oszlopMeret + sor] = en[k];
                }
        }
        return d;
    }
}
