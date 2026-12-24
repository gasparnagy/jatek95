using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Labirintus;

/// <summary>TERLAB10.PAS, "terbeli_labirintus": the 3D maze (orig/JATEK/TERLAB10.PAS, 1994).</summary>
/// <remarks>
/// <para>
/// The maze is a grid of points. A point holds which walls start from it: 1 up, 2 right,
/// 4 down, 8 left. You stand next to a wall point, which is always on your right.
/// </para>
/// <para>
/// The source asks for a VGA (<c>gd:=VGA; gm:=1</c>, 640x350), but everything in it is made for a
/// Hercules card: the clock is at 615..719, and white is colour 1. On a VGA the
/// <c>setviewport(615,10,719,20)</c> of the clock fails, so the <c>clearviewport</c> after it
/// clears the whole picture every second. So here it runs on a Hercules card.
/// </para>
/// </remarks>
public sealed class Terlab10(Machine m) : PascalProgram(m)
{
    public static Task Run(Machine m) => new Terlab10(m).Main();

    const int maxx = 34, maxy = 34;
    const bool orokelet = false; // "eternal life": walk through the walls

    readonly Graph g = new(m);

    int oszto = 17, ora, perc, mperc;
    readonly byte[] lab = new byte[256 * 242]; // array[0..255, 0..241] of byte
    int sz, i, j, n, szx, szy;
    readonly int[] max = new int[3];
    readonly (byte X, byte Y)[,] va = new (byte, byte)[3, 10001];
    bool old;
    int active;
    string s = "";
    int mp;

    /// <summary>
    /// lab[x, y]. The corridor of the START sticks out to x = -1, and labkeret puts its walls
    /// at x = 255. The original finds them only if x is a byte; where x is an integer it reads
    /// whatever is in the memory before the maze. Here x = -1 is always 255, as it was meant.
    /// </summary>
    ref byte Lab(int x, int y)
    {
        int at = (x & 0xff) * 242 + y;
        if (at >= 0 && at < lab.Length) return ref lab[at];
        semmi = 0;
        return ref semmi;
    }

    byte semmi; // "nothing"

    static bool Odd(int v) => (v & 1) != 0;

    void Randi()
    {
        Randomize();
        int db = Random(1000);
        for (i = 0; i <= db; i++) j = Random(6);
    }

    /// <summary>The clock ("stopper" is a stopwatch), on the timer interrupt.</summary>
    void Stopper()
    {
        oszto++;
        if (oszto == 18)
        {
            oszto = 0;
            mperc++;
            if (mperc == 60)
            {
                mperc = 0;
                perc++;
                if (perc == 60)
                {
                    perc = 0;
                    ora++;
                }
            }
        }
    }

    void OraKiir()
    {
        s = Fmt(perc, 2) + ":" + Fmt(mperc, 2);
        s = s.Replace(' ', '0');
        if (mperc != mp)
        {
            g.SetViewPort(615, 10, 719, 20, true);
            g.ClearViewPort();
            g.SetViewPort(0, 0, 719, 347, true);
            mp = mperc;
        }
        g.OutTextXY(615, 10, s);
    }

    /// <summary>The frame of the maze, with the gaps at START and VÉGE.</summary>
    void LabKeret()
    {
        for (i = 0; i <= maxx; i++)
            for (j = 0; j <= maxy; j++) Lab(i, j) = 0;
        for (i = 2; i <= maxy - 1; i++) Lab(0, i) = 5;
        for (i = 1; i <= maxx - 1; i++) Lab(i, maxy) = 10;
        for (i = 1; i <= 67; i++) Lab(maxx, i) = 5;
        for (i = 1; i <= maxx - 1; i++) Lab(i, 0) = 10;
        Lab(0, 1) = 12; Lab(0, maxy) = 3; Lab(maxx, maxy) = 10;
        Lab(maxx, maxy - 1) = 3; Lab(maxx, 0) = 12; Lab(0, 0) = 10;
        Lab(maxx + 1, maxy) = 9; Lab(maxx + 1, maxy - 1) = 12;
        Lab(255, 0) = 6; Lab(255, 1) = 3;
    }

    void VonalRajz(int a, int b)
    {
        int von = Lab(a, b);
        g.MoveTo(a * sz, b * szy);
        g.PutPixel(a * sz, b * szy, 1);
        if (Odd(von))
        {
            g.LineRel(0, -szy);
            g.MoveTo(a * sz, b * szy);
        }
        von /= 2;
        if (Odd(von))
        {
            g.LineRel(sz, 0);
            g.MoveTo(a * sz, b * szy);
        }
        von /= 2;
        if (Odd(von))
        {
            g.LineRel(0, szy);
            g.MoveTo(a * sz, b * szy);
        }
        von /= 2;
        if (Odd(von)) g.LineRel(-szy, 0); // (sic) szy; the point on the left draws the whole line
    }

    void LabRajz()
    {
        for (int a = 0; a <= maxx; a++)
            for (int b = 0; b <= maxy; b++) VonalRajz(a, b);
    }

    /// <summary>"Bad": no way to go on from here.</summary>
    bool Rossz(int a, int b) =>
        a == 0 || a == maxx || b == 0 || b == maxy ||
        (Lab(a - 1, b) != 0 && Lab(a + 1, b) != 0 && Lab(a, b - 1) != 0 && Lab(a, b + 1) != 0);

    /// <summary>"Good": a point inside, without walls yet.</summary>
    bool Jo(int a, int b) => a >= 0 && a <= maxx && b >= 0 && b <= maxy && Lab(a, b) == 0;

    /// <summary>
    /// Draw one more wall from a point. Two walls grow side by side (m = 1, 2), one from the bottom
    /// and one from the top; the points of each are on a stack (va), to step back from a dead end.
    /// </summary>
    void FalRajz(int x, int y, int m)
    {
        int dx, dy, db;
        do
        {
            dx = 1; dy = 1;
            switch (Random(4))
            {
                case 0: dx = 0; break;
                case 1: dx = 2; break;
                case 2: dy = 0; break;
                case 3: dy = 2; break;
            }
            if (Rossz(x, y) && y is >= 1 and <= maxy - 1)
            {
                if (!old)
                {
                    max[m]--;
                    return;
                }
                // Start a new wall from the frame.
                n++;
                max[m]++;
                db = 0;
            vissza:
                do
                {
                    db++;
                    switch (Random(3))
                    {
                        case 0:
                            dx = (m - 1) * maxx;
                            dy = Random(maxy + 1);
                            break;
                        default:
                            dy = (m - 1) * maxy;
                            dx = Random(maxx + 1);
                            break;
                    }
                    if (db > 80)
                    {
                        old = false;
                        max[m]--;
                        return;
                    }
                } while (!(Lab(dx, dy) is 5 or 10));
                switch (dx)
                {
                    case 0:
                        if (Lab(1, dy) != 0) goto vissza;
                        Lab(dx, dy) += 2;
                        dx = 1;
                        Lab(dx, dy) += 8;
                        break;
                    case maxx:
                        if (Lab(maxx - 1, dy) != 0) goto vissza;
                        Lab(dx, dy) += 8;
                        dx = maxx - 1;
                        Lab(dx, dy) += 2;
                        break;
                    default:
                        switch (dy)
                        {
                            case 0:
                                if (Lab(dx, 1) != 0) goto vissza;
                                Lab(dx, dy) += 4;
                                dy = 1;
                                Lab(dx, dy) += 1;
                                break;
                            case maxy:
                                if (Lab(dx, maxy - 1) != 0) goto vissza;
                                Lab(dx, dy) += 1;
                                dy = maxy - 1;
                                Lab(dx, dy) += 4;
                                break;
                        }
                        break;
                }
                va[m, max[m]] = ((byte)dx, (byte)dy);
                if (n > 100) old = false;
                return;
            }
        } while (!Jo(x + dx - 1, y + dy - 1));
        switch (dx)
        {
            case 0:
                Lab(x, y) += 8;
                Lab(x - 1, y) += 2;
                break;
            case 2:
                Lab(x, y) += 2;
                Lab(x + 1, y) += 8;
                break;
            default:
                switch (dy)
                {
                    case 0:
                        Lab(x, y) += 1;
                        Lab(x, y - 1) += 4;
                        break;
                    case 2:
                        Lab(x, y) += 4;
                        Lab(x, y + 1) += 1;
                        break;
                }
                break;
        }
        max[m]++;
        va[m, max[m]] = ((byte)(x + dx - 1), (byte)(y + dy - 1));
    }

    // x, top and bottom of the edges of the walls, one step farther each: the perspective.
    static readonly int[] falossz =
    [
        0, 0, 347, 110, 48, 267, 180, 78, 217, 217, 94, 190, 242,
        105, 172, 259, 112, 159, 271, 118, 151, 279, 121, 145,
        285, 123, 141, 290, 125, 138,
    ];

    /// <summary>
    /// The view from x, y. irany (direction): 1 up, 2 right, 3 down, 4 left. Despite its name
    /// ("map") this is the 3D picture; the map is LabRajz.
    /// </summary>
    void Terkep(int x, int y, int irany)
    {
        var fal = new (int X1, int Y1, int X2, int Y2)[11]; // [1..10]
        int ker = 0, f = 0; // wall bits: in front of you, beside you
        int dx = 0, dy = 0, ddx = 0, ddy = 0; // a step forward, a step to the left

        void Init()
        {
            for (i = 0; i <= 9; i++)
                fal[i + 1] = (falossz[i * 3], falossz[i * 3 + 1], falossz[i * 3], falossz[i * 3 + 2]);
        }

        // The walls on the right (o = 0) or on the left (o = 1).
        void TerkepOld(int o)
        {
            if (o == 0)
                ker = irany switch { 1 => 8, 2 => 1, 3 => 2, 4 => 4, _ => ker };
            else
                ker = irany switch { 3 => 8, 4 => 1, 1 => 2, 2 => 4, _ => ker };
            for (i = 0; i <= 8; i++)
            {
                var (i1x1, i1x2, i2x1, i2x2) = (fal[i + 1].X1, fal[i + 1].X2, fal[i + 2].X1, fal[i + 2].X2);
                if (o == 0) (i1x1, i1x2, i2x1, i2x2) = (600 - i1x1, 600 - i1x2, 600 - i2x1, 600 - i2x2);
                int itt = Lab(x + i * dx + o * ddx, y + i * dy + o * ddy);
                if ((itt & ker) != 0)
                {
                    // A wall across the corridor: nothing can be seen behind it.
                    g.SetColor(1);
                    g.Line(i1x1, fal[i + 1].Y1, i1x2, fal[i + 1].Y2);
                    g.SetFillStyle(0, 0);
                    g.Bar(fal[i + 1].X1, fal[i + 1].Y1, 600 - fal[i + 1].X2, fal[i + 1].Y2);
                    g.Rectangle(fal[i + 1].X1, fal[i + 1].Y1, 600 - fal[i + 1].X2, fal[i + 1].Y2);
                    if (x + i * dx == maxx + 1 && y + i * dy == maxy)
                    {
                        i1x1 = 7 - i;
                        if (i1x1 < 1) i1x1 = 1;
                        g.SetTextJustify(Graph.CenterText, Graph.CenterText);
                        g.SetTextStyle(1, Graph.HorizDir, 0);
                        g.SetUserCharSize(i1x1, 4, i1x1, 4);
                        g.OutTextXY(300, 153 - 3 * i, T("VEGE", "END"));
                        if (!English) g.OutTextXY(290 + i, 136 - i, " ' "); // the accent of VÉGE
                        g.SetTextJustify(0, 2);
                        g.SetTextStyle(0, Graph.HorizDir, 0);
                    }
                    if (x + i * dx == -1 && y + i * dy == 0)
                    {
                        i1x1 = 7 - i;
                        if (i1x1 < 1) i1x1 = 1;
                        g.SetTextJustify(Graph.CenterText, Graph.CenterText);
                        g.SetTextStyle(1, Graph.HorizDir, 0);
                        g.SetUserCharSize(i1x1, 4, i1x1, 4);
                        g.OutTextXY(300, 153 - 3 * i, "START");
                        g.SetTextJustify(0, 2);
                        g.SetTextStyle(0, Graph.HorizDir, 0);
                    }
                    return;
                }
                bool oldalt = (itt & f) != 0; // a wall beside you, or an opening?
                g.SetColor(oldalt ? 1 : 0);
                g.Line(i1x1, fal[i + 1].Y1, i2x1, fal[i + 2].Y1);
                g.Line(i1x2, fal[i + 1].Y2, i2x2, fal[i + 2].Y2);
                g.SetColor(oldalt ? 0 : 1);
                g.Line(i1x1, fal[i + 2].Y1, i2x1, fal[i + 2].Y1);
                g.Line(i1x2, fal[i + 2].Y2, i2x2, fal[i + 2].Y2);
                g.SetColor(1);
                g.Line(i1x1, fal[i + 1].Y1, i1x2, fal[i + 1].Y2);
            }
        }

        Init();
        g.Rectangle(0, 0, 600, 347);
        g.Line(0, 0, 300, 130);
        g.Line(300, 130, 600, 0);
        g.Line(0, 347, 300, 130);
        g.Line(300, 130, 600, 347);
        g.SetFillStyle(0, 0);
        g.Bar(290, 120, 310, 140);
        g.Rectangle(290, 125, 310, 138);
        switch (irany)
        {
            case 1: dy = -1; ddx = -1; f = 1; break;
            case 2: dx = 1; ddy = -1; f = 2; break;
            case 3: dy = 1; ddx = 1; f = 4; break;
            case 4: dx = -1; ddy = 1; f = 8; break;
        }
        for (j = 0; j <= 1; j++) TerkepOld(j);
        g.SetFillStyle(Graph.WideDotFill, 1);
        g.FloodFill(300, 345, 1); // the floor
        ClearKeys(); // the original does this at many places while it draws
    }

    /// <summary>The game: walk from the START to the VÉGE.</summary>
    async Task TerLab()
    {
        int x = 0, y = 1, irany = 2, f = 0, ker = 0;
        int dx, dy, ddx, ddy;
        char ch;
        string pot1;
        bool valt;

        void Kep()
        {
            active = 1 - active;
            g.SetActivePage(active); g.ClearViewPort();
            Terkep(x, y, irany);
            g.OutTextXY(615, 0, $"{x}:{y}");
            OraKiir();
            g.SetVisualPage(active);
        }

        active = 0;
        Kep();
        do
        {
            dx = 0; dy = 0; ddx = 0; ddy = 0;
            pot1 = "";
            switch (irany)
            {
                case 1: dy = -1; ddx = -1; ker = 8; f = 1; pot1 = "\u0018"; break;
                case 2: dx = 1; ddy = -1; ker = 1; f = 2; pot1 = "\u001a"; break;
                case 3: dy = 1; ddx = 1; ker = 2; f = 4; pot1 = "\u0019"; break;
                case 4: dx = -1; ddy = 1; ker = 4; f = 8; pot1 = "\u001b"; break;
            }
            do OraKiir(); while (!await KeyPressed());
            ch = await ReadKey();
            if (ch == '\0') ch = await ReadKey();
            valt = true;
            switch ((int)ch)
            {
                case 72: // up: forward
                    if ((Lab(x + dx, y + dy) & ker) == 0 || orokelet)
                    {
                        x = (byte)(x + dx);
                        y = (byte)(y + dy);
                    }
                    else valt = false;
                    break;
                case 80: // down: turn back
                    if (irany > 2) irany -= 2;
                    else irany += 2;
                    x = (byte)(x + ddx);
                    y = (byte)(y + ddy);
                    break;
                case 77: // right, if there is an opening
                    if ((Lab(x, y) & f) == 0)
                    {
                        if (irany == 4) irany = 1;
                        else irany++;
                    }
                    else valt = false;
                    break;
                case 75: // left, if there is an opening
                    if ((Lab(x + ddx, y + ddy) & f) == 0)
                    {
                        if (irany == 1) irany = 4;
                        else irany--;
                        x = (byte)(x + dx + ddx);
                        y = (byte)(y + dy + ddy);
                    }
                    else valt = false;
                    break;
                case 61: // F3: the map
                    g.ClearViewPort();
                    LabRajz();
                    g.Circle(x * sz + ddx * sz / 2, y * szy + ddy * szy / 2, 5); // round(sz * 0.3)
                    g.SetTextJustify(Graph.CenterText, Graph.CenterText);
                    g.OutTextXY(x * sz + ddx * sz / 2, y * szy + ddy * szy / 2, pot1);
                    g.SetTextJustify(0, 2);
                    await ReadKey();
                    g.ClearViewPort();
                    valt = false;
                    break;
                default:
                    valt = false;
                    break;
            }
            ClearKeys();
            if (valt || ch == (char)61)
            {
                Kep();
                if (valt) await Zene.Lep(M);
            }
            ClearKeys();
            if (x == maxx && y == maxy)
            {
                g.SetTextJustify(Graph.CenterText, Graph.CenterText);
                g.SetTextStyle(1, Graph.HorizDir, 0);
                g.SetUserCharSize(6, 4, 6, 4);
                g.SetViewPort(200, 120, 400, 170, true);
                g.ClearViewPort();
                g.SetViewPort(0, 0, 719, 347, true);
                g.OutTextXY(300, 150, T("VEGE", "END"));
                if (!English) g.OutTextXY(290, 135, " ' ");
                for (int a = 1; a <= 3; a++)
                {
                    await Zene.Hibahang(M);
                    await Delay(50);
                }
                SetTimer(null);
                await ReadKey();
                return;
            }
        } while (ch != '\x1b');
    }

    async Task Main()
    {
        g.InitGraph(Graph.HercMono, Graph.HercMonoHi); // see the remarks above
        g.SetVisualPage(0);
        g.SetActivePage(0);
        Randi();
        szx = 715 / maxx;
        szy = 530 / maxy;
        sz = Math.Min(szx, szy);
        szy = 10; // round(sz * 0.65)
        LabKeret();
        LabRajz();
        old = true; mp = 0;
        max[1] = 1; max[2] = 1; n = 0;
        va[1, 1] = (1, maxy);
        va[2, 1] = (maxx - 1, 0);
        do
        {
            if (max[1] >= 1) FalRajz(va[1, max[1]].X, va[1, max[1]].Y, 1);
            if (max[2] >= 1) FalRajz(va[2, max[2]].X, va[2, max[2]].Y, 2);
            if (max[1] == 1) max[1] = 0;
            if (max[2] == 1) max[2] = 0;
        } while (!((max[1] <= 1 && max[2] <= 1) || max[1] >= 10000 || max[2] >= 10000));
        LabRajz();
        await ReadKey();
        SetTimer(Stopper);
        g.ClearViewPort(); await TerLab();
        SetTimer(null);
        g.CloseGraph();
    }
}
