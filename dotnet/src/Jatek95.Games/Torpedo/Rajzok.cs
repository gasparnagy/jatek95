using Jatek95.Dos.Windows;

namespace Jatek95.Games.Torpedo;

/// <summary>
/// Gaspar's design of the game from 1995, TORP.PCX: the picture of the whole window next to the
/// parts to draw on it. The 1995 program never got as far as using it.
/// </summary>
sealed class Rajzok(byte[] pcx)
{
    readonly Bitmap kep = Bitmap.FromPcx(pcx);

    /// <summary>The size of the window in the picture, which is <c>Attr.W</c> and <c>Attr.H</c> in TORP.PAS too.</summary>
    public const int W = 318, H = 446;

    /// <summary>From one square of a board to the next one. (A square with its frame is 19 pixels.)</summary>
    public const int Mezo = 18;

    /// <summary>The top left corners of the two boards in the window.</summary>
    public const int TablaX = 24, FelsoY = 24, AlsoY = 241;

    /// <summary>The centre of the radar, and how long its hand is.</summary>
    public const int RadarX = 257, RadarY = 60, RadarR = 32;

    // the ships 1 to 5 in the picture: whole and burning
    static readonly (int X, int Y)[] Ep = [default, (492, 459), (624, 304), (492, 392), (499, 286), (519, 172)];
    static readonly (int X, int Y)[] Ego = [default, (558, 461), (680, 306), (558, 394), (561, 289), (598, 174)];

    public void Ablak(DC dc)
    {
        dc.BitBlt(0, 0, W, H, kep, 104, 58);
        dc.BitBlt(RadarX - 36, RadarY - 36, 73, 73, kep, 462, 68); // the radar without its hand
    }

    /// <summary>A ship with its top left square at a pixel; the bits of <paramref name="tuz"/> are the squares on fire.</summary>
    public void Hajo(DC dc, int x, int y, int hajo, bool fekvo, int tuz = 0)
    {
        Resz(Ep[hajo], 0, Jatek.H[hajo]);
        for (int i = 0; i < Jatek.H[hajo]; i++)
        {
            if ((tuz >> i & 1) != 0) Resz(Ego[hajo], i, 1);
        }

        void Resz((int X, int Y) honnan, int elso, int db)
        {
            int d = elso * Mezo;
            if (fekvo) dc.BitBltTurned(x + d, y, Mezo + 1, db * Mezo + 1, kep, honnan.X, honnan.Y + d);
            else dc.BitBlt(x, y + d, Mezo + 1, db * Mezo + 1, kep, honnan.X, honnan.Y + d);
        }
    }

    public void Talalat(DC dc, int x, int y) => dc.BitBlt(x, y, Mezo + 1, Mezo + 1, kep, 662, 232);

    public void Melle(DC dc, int x, int y) => dc.BitBlt(x, y, Mezo + 1, Mezo + 1, kep, 700, 245);
}
