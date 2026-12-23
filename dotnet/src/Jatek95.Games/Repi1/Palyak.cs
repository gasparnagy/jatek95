using Jatek95.Dos;

namespace Jatek95.Games.Repi1;

/// <summary>The writings inside the levels (PALYA*.KEP), in English.</summary>
/// <remarks>
/// A level file is a list of columns, string[23] each. The first is not part of the picture
/// (it holds the level editor's password), the others are the level from left to right.
/// </remarks>
public static class Palyak
{
    public const int OszlopMeret = 24; // string[23]

    // A translation takes exactly the place of the original, so the levels stay the same.
    static readonly Text[] Feliratok =
    [
        new("LÉGGÖMB CITY", "BALLOON CITY"),
        new("(  MÉZ  )", "( HUNNY )"), // under a sign that says A.A.MILNE
        new("21. lap", "page 21"),
        new("   barlang   ", "   cavern    "),
        new(" DOMB ", " HILL "),
        new("Ez a fal csak", "This is just "),
        new("     FAL.    ", "   a WALL.   "),
        new("Itt volt a VÉGE !", "Here was THE END!"),
        new("V É G E !", "THE END !"),
        new("Ez a pálya rád vár, hogy megszerkeszd !", "This level is waiting for you to edit !"),
        new("Ha érdekel a dolog keress meg !", "If you like the idea, find me !"),
        new("( Nagy Gáspár II.A 120-as terem )", "( Gáspár Nagy, 2.A,  room 120   )"),
    ];

    /// <summary>The level with its writings in English.</summary>
    public static byte[] Angolul(byte[] palya)
    {
        var d = (byte[])palya.Clone();
        int n = d.Length / OszlopMeret;
        foreach (var f in Feliratok)
        {
            if (f.Hu.Length != f.En.Length) throw new InvalidOperationException($"length of \"{f.En}\"");
            var hu = f.Hu.Select(Cwi2.ToByte).ToArray();
            for (int sor = 1; sor <= 23; sor++)
                for (int x = 1; x + hu.Length <= n; x++)
                {
                    int k = 0;
                    while (k < hu.Length && d[(x + k) * OszlopMeret + sor] == hu[k]) k++;
                    if (k < hu.Length) continue;
                    for (k = 0; k < hu.Length; k++) d[(x + k) * OszlopMeret + sor] = Cwi2.ToByte(f.En[k]);
                }
        }
        return d;
    }
}
