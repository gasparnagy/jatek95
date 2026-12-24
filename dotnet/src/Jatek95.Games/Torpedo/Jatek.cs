using Jatek95.Dos;

namespace Jatek95.Games.Torpedo;

/// <summary>
/// What TORP.PAS could do in 1995 (orig/JATEK/TORP): it places five ships at random, and the
/// computer shoots at them. Ported line by line, with the original names; the player's part
/// (<see cref="EmberLo"/>) and the counting were only declared in the source, and are new.
/// </summary>
/// <remarks>
/// A square of a board (<c>TablaType</c>) is [x, y], 1 to 10 each: 0 is water, 1 to 5 a part of a ship.
/// A shot adds 10 to it: 10 is a miss, 11 to 15 a hit. When a ship sinks, its squares become 21 to 25.
/// The computer does not cheat: it never looks at the number of a square that nobody has shot at.
/// </remarks>
public sealed class Jatek(Machine m)
{
    /// <summary>The lengths of the ships 1 to 5.</summary>
    public static readonly int[] H = [0, 2, 3, 3, 4, 5];

    /// <summary>The indexes of <see cref="Loves"/>, <see cref="Talalat"/> and <see cref="ElSully"/>.</summary>
    public const int Gep = 1, Ember = 2;

    /// <summary>The boards: the computer's ships are on Pl1, the player's on Pl2.</summary>
    public readonly int[,] Pl1 = new int[11, 11], Pl2 = new int[11, 11];

    /// <summary>How likely the squares are, after a hit (T) and while searching (MT).</summary>
    public readonly int[,] T = new int[11, 11], MT = new int[11, 11];
    readonly int[,] TT = new int[11, 11];

    /// <summary>The way of shooting: 0 is searching, 1 is finishing off the ships it has hit.</summary>
    public int Metod { get; private set; }

    /// <summary>The way in which the last shot was chosen.</summary>
    public int UtolsoMetod { get; private set; }

    int PSz; // the number of hits on ships that are not sunk yet, and their places
    (int X, int Y)[] Pont = new (int, int)[21];
    readonly bool[] Sullyedt = new bool[6];

    /// <summary>Shots, hits and sunk ships of the two players.</summary>
    public readonly int[] Loves = new int[3], Talalat = new int[3], ElSully = new int[3];

    int Random(int range) => m.Rnd(range);

    /// <summary>Is there room for a ship here? Ships may touch each other.</summary>
    public static bool JoHely(int[,] pl, int x1, int y1, int x2, int y2)
    {
        if (x1 < 1 || y1 < 1 || x2 > 10 || y2 > 10) return false;
        for (int mx = x1; mx <= x2; mx++)
            for (int my = y1; my <= y2; my++)
                if (pl[mx, my] != 0) return false;
        return true;
    }

    public void Elhelyez(int[,] pl)
    {
        for (int i = 5; i >= 1; i--)
        {
            int x, y, x2, y2;
            do
            {
                int dx = Random(2);
                x = Random(10) + 1;
                y = Random(10) + 1;
                (x2, y2) = (x, y);
                if (dx == 1) x = Random(11 - H[i]) + 1;
                else y = Random(11 - H[i]) + 1;
                if (dx == 1) x2 = x + H[i] - 1;
                else y2 = y + H[i] - 1;
            }
            while (!JoHely(pl, x, y, x2, y2));
            for (int mx = x; mx <= x2; mx++)
                for (int my = y; my <= y2; my++)
                    pl[mx, my] = i;
        }
    }

    public void UjGame()
    {
        Array.Clear(Loves);
        Array.Clear(Talalat);
        Array.Clear(ElSully);
        Array.Clear(Pl1);
        Array.Clear(Pl2);
        Array.Clear(T);
        Array.Clear(MT);
        Array.Clear(Sullyedt);
        Metod = UtolsoMetod = PSz = 0;
    }

    // --- the player's shot (new) ------------------------------------------------------

    /// <summary>The player shoots at the computer's board. Returns the new value of the square.</summary>
    public int EmberLo(int x, int y)
    {
        Loves[Ember]++;
        Pl1[x, y] += 10;
        int hajo = Pl1[x, y] - 10;
        if (hajo > 0 && Szamol(Pl1, hajo + 10) == H[hajo]) Elsullyeszt(Pl1, hajo);
        Konyvel(Ember, Pl1[x, y]);
        return Pl1[x, y];
    }

    void Konyvel(int ki, int mezo)
    {
        if (mezo > 10) Talalat[ki]++;
        if (mezo > 20) ElSully[ki]++;
    }

    static int Szamol(int[,] pl, int mezo)
    {
        int db = 0;
        for (int mx = 1; mx <= 10; mx++)
            for (int my = 1; my <= 10; my++)
                if (pl[mx, my] == mezo) db++;
        return db;
    }

    static void Elsullyeszt(int[,] pl, int hajo)
    {
        for (int mx = 1; mx <= 10; mx++)
            for (int my = 1; my <= 10; my++)
                if (pl[mx, my] == hajo + 10) pl[mx, my] += 10;
    }

    // --- the computer's shot (1995) ---------------------------------------------------

    /// <summary>
    /// Can a ship that still floats be here? Not if there is a miss or a sunk ship in its way, or if
    /// every square of it has been hit.
    /// </summary>
    bool Jo(int x1, int y1, int x2, int y2)
    {
        if (x1 < 1 || y1 < 1 || x2 > 10 || y2 > 10) return false;
        for (int mx = x1; mx <= x2; mx++)
            for (int my = y1; my <= y2; my++)
                if (Pl2[mx, my] == 10 || Pl2[mx, my] > 20) return false;
        int db = 0;
        for (int mx = x1; mx <= x2; mx++)
            for (int my = y1; my <= y2; my++)
                if (Pl2[mx, my] < 10) db++;
        return db != 0;
    }

    static int TMax(int[,] ttt)
    {
        int max = 0;
        for (int mx = 1; mx <= 10; mx++)
            for (int my = 1; my <= 10; my++)
                if (ttt[mx, my] > max) max = ttt[mx, my];
        return max;
    }

    /// <summary>In how many ways can the floating ships cover this square? (In TT, with their other squares too.)</summary>
    int Terkep(int x, int y)
    {
        for (int j = 1; j <= 5; j++)
        {
            if (Sullyedt[j]) continue;
            for (int k = x - H[j] + 1; k <= x; k++)
                if (Jo(k, y, k + H[j] - 1, y))
                    for (int ii = k; ii <= k + H[j] - 1; ii++) TT[ii, y]++;
            for (int k = y - H[j] + 1; k <= y; k++)
                if (Jo(x, k, x, k + H[j] - 1))
                    for (int ii = k; ii <= k + H[j] - 1; ii++) TT[x, ii]++;
        }
        return TMax(TT);
    }

    /// <summary>After a hit: give points to the squares around the hits, for every ship that can be there.</summary>
    void FelTerkepez()
    {
        int modell = 0, e = 0;

        // Would a ship here leave out some of the hits? (They may belong to two ships.)
        bool Osztott(int x1, int y1, int x2, int y2)
        {
            bool Benne(int mi) => Pont[mi].X >= x1 && Pont[mi].X <= x2 && Pont[mi].Y >= y1 && Pont[mi].Y <= y2;
            if (modell == 1)
            {
                for (int mi = 1; mi <= PSz; mi++)
                    if (!Benne(mi) && ((x1 == x2 && Pont[mi].X == x1) || (y1 == y2 && Pont[mi].Y == y1))) return true;
                e = 2;
                for (int mi = 1; mi <= PSz; mi++)
                    if (Benne(mi)) e += 5;
                e -= 5;
            }
            else
            {
                for (int mi = 1; mi <= PSz; mi++)
                    if (!Benne(mi)) return true;
            }
            return false;
        }

    vissza:
        bool vanNemOsztott = false;
        Array.Clear(T);
        for (int i = 1; i <= PSz; i++)
        {
            var (x, y) = Pont[i];
            for (int j = 1; j <= 5; j++)
            {
                if (Sullyedt[j]) continue;
                for (int k = x - H[j] + 1; k <= x; k++)
                {
                    if (!Jo(k, y, k + H[j] - 1, y)) continue;
                    if (Osztott(k, y, k + H[j] - 1, y)) e = 1;
                    else
                    {
                        if (modell == 0) e = 8;
                        vanNemOsztott = true;
                    }
                    for (int ii = k; ii <= k + H[j] - 1; ii++) T[ii, y] += e;
                }
                for (int k = y - H[j] + 1; k <= y; k++)
                {
                    if (!Jo(x, k, x, k + H[j] - 1)) continue;
                    if (Osztott(x, k, x, k + H[j] - 1)) e = 1;
                    else
                    {
                        if (modell == 0) e = 8;
                        vanNemOsztott = true;
                    }
                    for (int ii = k; ii <= k + H[j] - 1; ii++) T[x, ii] += e;
                }
            }
        }
        if (modell == 0 && !vanNemOsztott)
        {
            // no ship can explain all the hits, so there are more ships here
            modell = 1;
            goto vissza;
        }
        for (int i = 1; i <= PSz; i++) T[Pont[i].X, Pont[i].Y] = -1;
    }

    /// <summary>One of the squares with the most points.</summary>
    (int X, int Y) Tippel()
    {
        var jp = new List<(int, int)>();
        int max = TMax(T);
        for (int mx = 1; mx <= 10; mx++)
            for (int my = 1; my <= 10; my++)
                if (T[mx, my] == max) jp.Add((mx, my));
        return jp[Random(jp.Count)];
    }

    /// <summary>The best of 30 random squares.</summary>
    (int X, int Y) JoLoves()
    {
        var xy = new (int X, int Y)[30];
        for (int i = 0; i < 30; i++)
        {
            do
            {
                xy[i].X = Random(10) + 1;
                xy[i].Y = Random(10) + 1;
            }
            while (!(Pl2[xy[i].X, xy[i].Y] < 10 && Terkep(xy[i].X, xy[i].Y) > 0));
        }
        int max = xy.Max(p => MT[p.X, p.Y]);
        var legjobb = xy.Where(p => MT[p.X, p.Y] == max).ToArray();
        return legjobb[Random(legjobb.Length)];
    }

    bool Sullyed()
    {
        for (int mi = 1; mi <= 5; mi++)
        {
            if (Sullyedt[mi] || Szamol(Pl2, mi + 10) != H[mi]) continue;
            Elsullyeszt(Pl2, mi);
            // forget the hits on this ship
            int db = 0;
            for (int mx = 1; mx <= PSz; mx++)
                if (Pl2[Pont[mx].X, Pont[mx].Y] < 20) Pont[++db] = Pont[mx];
            PSz = db;
            Sullyedt[mi] = true;
            return true;
        }
        return false;
    }

    /// <summary>The computer shoots at the player's board. Returns the square, or (0, 0) if there is nothing left to hit.</summary>
    public (int X, int Y) GepLo()
    {
        Loves[Gep]++;
        for (int i = 1; i <= 10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Array.Clear(TT);
                Terkep(i, j);
                MT[i, j] = TT[i, j];
            }
        }
        if (TMax(MT) == 0) return (0, 0);
        int x, y;
        UtolsoMetod = Metod;
        if (Metod == 0)
        {
            do
            {
                x = Random(10) + 1;
                y = Random(10) + 1;
                if (Loves[Gep] > 10) (x, y) = JoLoves();
                if (Loves[Gep] == 1) (x, y) = (5, 5); // it always starts with E5
            }
            while (!(Pl2[x, y] < 10 && Terkep(x, y) > 0));
            Pl2[x, y] += 10;
            if (Pl2[x, y] != 10)
            {
                Metod = 1;
                Pont[1] = (x, y);
                PSz = 1;
            }
        }
        else
        {
            FelTerkepez();
            (x, y) = Tippel();
            Pl2[x, y] += 10;
            if (Pl2[x, y] > 10) Pont[++PSz] = (x, y);
            Sullyed();
            if (PSz == 0) Metod = 0;
        }
        Konyvel(Gep, Pl2[x, y]);
        return (x, y);
    }
}
