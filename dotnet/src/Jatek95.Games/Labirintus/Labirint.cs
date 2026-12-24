using Jatek95.Dos;

namespace Jatek95.Games.Labirintus;

/// <summary>
/// A line of the best times: <c>mentett = record nev: string[8]; ora, perc, mperc: byte;
/// pont: word; end;</c> (14 bytes in CSUCS.LAB). Pont is the whole time in seconds.
/// </summary>
public readonly record struct Mentett(string Nev, int Ora, int Perc, int MPerc, int Pont);

public sealed class MentettCodec : IRecordCodec<Mentett>
{
    public static readonly MentettCodec Instance = new();

    public int Size => 14;

    public void Encode(Mentett v, Span<byte> output)
    {
        var nev = Pascal.Short(v.Nev, 8);
        output[0] = (byte)nev.Length;
        for (int i = 0; i < nev.Length; i++) output[1 + i] = Cwi2.ToByte(nev[i]);
        (output[9], output[10], output[11]) = ((byte)v.Ora, (byte)v.Perc, (byte)v.MPerc);
        BitConverter.TryWriteBytes(output[12..], (ushort)v.Pont);
    }

    public Mentett Decode(ReadOnlySpan<byte> b)
    {
        var nev = new char[Math.Min((int)b[0], 8)];
        for (int i = 0; i < nev.Length; i++) nev[i] = Cwi2.Chr(b[1 + i]);
        return new Mentett(new string(nev), b[9], b[10], b[11], BitConverter.ToUInt16(b[12..]));
    }
}

/// <summary>LABIRINT.PAS, "Labirintus": the maze seen from above (orig/JATEK/LABIRINT.PAS, 1994).</summary>
/// <remarks>
/// The source finds the graphics card by itself (<c>gd:=detect</c>), but the picture is drawn for
/// the 720x348 of a Hercules card, so that is what it gets here. The maze is only on the screen:
/// the walls are found with GetPixel.
/// </remarks>
public sealed class Labirint(Machine m) : PascalProgram(m)
{
    public static Task Run(Machine m) => new Labirint(m).Main();

    const string labs = "                    * * * LABIRINTUS * * *";

    /// <summary>
    /// The time of one step of the demo. The original does not wait at all: it was as fast as the
    /// PC could draw. From the machine code of the drawing this is about 1 to 3 ms on a 286 or 386.
    /// </summary>
    const int DemoLepes = 3;

    readonly Graph g = new(m);

    int oszto, ora, perc, mperc;
    readonly bool[] viz = new bool[678]; // the columns and the rows that have a wall
    readonly bool[] fug = new bool[338];
    int m, x, y, xr, yr, i, j;
    char ch;
    byte[,] reg = new byte[0, 0], poi = new byte[0, 0];
    bool demo, volt; // the demo is running; it was running in this game
    int eros; // the number of walls to try: how hard the maze is
    double max, hossz;

    /// <summary>The best times.</summary>
    async Task Csucs()
    {
        var adat = new Mentett[31]; // [1..30]
        int a, me;

        void Sor(int c) =>
            Write(adat[c].Nev, Fmt(adat[c].Ora, 2), ":", Fmt(adat[c].Perc, 2), ":", Fmt(adat[c].MPerc, 2));

        void Kiir(int b)
        {
            TextBackground(0); TextColor(2); ClrScr();
            GotoXY(26, 6); Write(L("╔═══ Csúcstartók ═══╗", "╔═══ Best times ════╗"));
            for (int c = 1; c <= 12; c++)
            {
                GotoXY(26, 6 + c);
                Write("║                   ║");
            }
            GotoXY(26, 19); Write("╚═══════════════════╝");
            for (int c = b; c <= b + 9; c++)
            {
                GotoXY(28, 8 + c - b);
                Sor(c);
            }
            if (me != 123)
            {
                TextBackground(0); TextColor(10);
                GotoXY(28, 8 + me - b); Sor(me);
                GotoXY(28, 8 + me - b);
            }
        }

        // The error messages of the original for a file that cannot be written are left out:
        // this disk has no such errors.
        CursorOff();
        var f = new TypedFile<Mentett>(M, MentettCodec.Instance);
        f.Assign("csucs.lab");
        f.Reset();
        if (IOResult() != 0)
        {
            f.Rewrite();
            for (i = 1; i <= 30; i++) f.Write(new Mentett("        ", 0, 0, 0, 65535));
        }
        f.Seek(0);
        for (i = 1; i <= 30; i++) adat[i] = f.Read();
        a = eros switch { 25 => 1, 60 => 11, _ => 21 };
        int pont = (mperc + perc * 60 + ora * 3600) & 0xffff;
        bool beir = false; me = 123;
        if (!volt)
        {
            for (i = a; i <= a + 9; i++)
            {
                if (adat[i].Pont < pont) continue;
                beir = true;
                for (j = a + 9; j >= i + 1; j--) adat[j] = adat[j - 1];
                adat[i] = new Mentett("        ", ora, perc, mperc, pont);
                me = i;
                break;
            }
        }
        Kiir(a);
        if (beir)
        {
            CursorOn();
            var nev = Short(await ReadLn(), 8);
            CursorOff();
            adat[me] = adat[me] with { Nev = nev.PadRight(8) };
        }
        else
        {
            GotoXY(1, 1);
            await ReadKey();
        }
        f.Rewrite();
        for (i = 1; i <= 30; i++) f.Write(adat[i]);
        f.Close();
        TextColor(2); TextBackground(0); CursorOn();
        ClrScr();
    }

    async Task Menu()
    {
        char f;

        void Szin(int e)
        {
            if (eros == e)
            {
                TextColor(0); TextBackground(15);
            }
            else
            {
                TextColor(10); TextBackground(0);
            }
        }

        GotoXY(7, 20);
        Write(L("Játékerösség  ", "Difficulty"));
        eros = 1;
        do
        {
            Szin(1);
            GotoXY(14, 22); Write(L(" Könnyü ", " Easy "));
            Szin(2);
            GotoXY(36, 22); Write(L(" Közepes ", " Medium "));
            Szin(3);
            GotoXY(59, 22); Write(L(" Nehéz ", " Hard "));
            f = char.ToUpperInvariant(await ReadKey());
            if (f == '\0') f = await ReadKey();
            switch ((int)f)
            {
                case 75: // left
                    if (eros == 1) eros = 3;
                    else eros--;
                    break;
                case 77: // right
                    if (eros == 3) eros = 1;
                    else eros++;
                    break;
                case 79: eros = 3; break; // End
                case 71: eros = 1; break; // Home
            }
            if (f == '\x1b')
            {
                TextColor(2);
                TextBackground(0);
                ClrScr();
                CursorOn();
                Halt();
            }
        } while (f != '\r');
        eros = eros switch { 1 => 25, 2 => 60, _ => 200 };
        TextColor(2);
    }

    void Help()
    {
        WriteLn();
        WriteLn(L("      Utasítások", "      Keys"));
        WriteLn();
        WriteLn(L("           Mozgás    : Nyilak", "           Move      : Arrows"));
        WriteLn(L("           Gyorsítás : Shift + Nyilak", "           Faster    : Shift + Arrows"));
        WriteLn(L("           Uj játék  : U", "           New game  : U"));
        WriteLn("           Demo      : D");
        WriteLn(L("           Segítség  : F1", "           Help      : F1"));
        WriteLn(L("           Kilépés   : Esc", "           Quit      : Esc"));
        WriteLn();
    }

    async Task Info()
    {
        ClrScr();
        CursorOff();
        WriteLn(); WriteLn();
        WriteLn("                          * * * LABIRINTUS * * * ");
        WriteLn();
        WriteLn();
        WriteLn();
        WriteLn();
        WriteLn(L("      Ebben a játékban egy labirintuson kell átjutnod. Az átjutáshoz",
                  "      In this game you have to find your way through a maze. If you"));
        WriteLn(L("      igénybevett idövel a legjobbak listájára is felkerülhetsz.",
                  "      are fast enough, you get on the list of the best times."));
        Help();
        await Menu();
        CursorOn();
    }

    /// <summary>Is there a wall too close to this column (a = 0) or row (a = 1)?</summary>
    bool Jo(int a, int c)
    {
        var (falak, tav) = a == 0 ? (viz, 10) : (fug, 5);
        bool joo = false;
        for (int b = Math.Max(c - tav, 0); b <= Math.Min(c + tav, falak.Length - 1); b++) joo |= falak[b];
        return joo;
    }

    /// <summary>
    /// Draw a wall across the whole maze, with a gap before every wall that it meets.
    /// a: 0 down, 1 to the right, 2 up, 3 to the left; b: the column or the row.
    /// </summary>
    void Vonal(int a, int b)
    {
        int c, d = 0;
        switch (a)
        {
            case 0:
                for (c = 0; c <= 337; c++)
                {
                    if (g.GetPixel(b, c + 5) == 1) d = 6;
                    if (d == 0) g.PutPixel(b, c, 1);
                    if (d > 0) d--;
                }
                break;
            case 1:
                for (c = 0; c <= 677; c++)
                {
                    if (g.GetPixel(c + 7, b) == 1) d = 7;
                    if (d == 0) g.PutPixel(c, b, 1);
                    if (d > 0) d--;
                }
                break;
            case 2:
                for (c = 337; c >= 0; c--)
                {
                    if (g.GetPixel(b, c - 5) == 1) d = 5;
                    if (d == 0) g.PutPixel(b, c, 1);
                    if (d > 0) d--;
                }
                break;
            case 3:
                for (c = 677; c >= 0; c--)
                {
                    if (g.GetPixel(c - 7, b) == 1) d = 7;
                    if (d == 0) g.PutPixel(c, b, 1);
                    if (d > 0) d--;
                }
                break;
        }
    }

    /// <summary>One step with an arrow key, if there is no wall.</summary>
    void Irany()
    {
        switch ((int)ch)
        {
            case 72: if (g.GetPixel(x, y - 2) != 1) y--; break;
            case 80: if (g.GetPixel(x, y + 2) != 1) y++; break;
            case 75: if (g.GetPixel(x - 3, y) != 1) x--; break;
            case 77: if (g.GetPixel(x + 3, y) != 1) x++; break;
        }
    }

    /// <summary>One step of the demo: along the wall on the left.</summary>
    void DemoIrany()
    {
        // Turn left if there is no wall there any more...
        switch ((int)ch)
        {
            case 72: if (g.GetPixel(x - 3, y) != 1) { ch = (char)75; x -= 2; y--; } break;
            case 80: if (g.GetPixel(x + 3, y) != 1) { ch = (char)77; x += 2; y++; } break;
            case 75: if (g.GetPixel(x, y + 2) != 1) { ch = (char)80; y++; x -= 2; } break;
            case 77: if (g.GetPixel(x, y - 2) != 1) { ch = (char)72; y--; x += 2; } break;
        }
        // ...or right if there is one ahead.
        switch ((int)ch)
        {
            case 72: if (g.GetPixel(x, y - 2) == 1) ch = (char)77; break;
            case 80: if (g.GetPixel(x, y + 2) == 1) ch = (char)75; break;
            case 75: if (g.GetPixel(x - 3, y) == 1) ch = (char)72; break;
            case 77: if (g.GetPixel(x + 3, y) == 1) ch = (char)80; break;
        }
        switch ((int)ch)
        {
            case 72: y--; break;
            case 80: y++; break;
            case 77: x++; break;
            case 75: x--; break;
        }
    }

    /// <summary>The clock ("stopper" is a stopwatch), on the timer interrupt.</summary>
    void Stopper()
    {
        oszto++;
        if (oszto != 18) return;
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
        var s = (Fmt(perc, 2) + ":" + Fmt(mperc, 2)).Replace(' ', '0');
        g.SetViewPort(678, 1, 718, 9, false);
        g.ClearViewPort();
        g.OutTextXY(1, 1, s);
        g.SetViewPort(0, 10, 677, 347, false);
    }

    /// <summary>The frame, the clock and the scale on the right, and the walls.</summary>
    void Rajz()
    {
        g.Rectangle(0, 10, 719, 347);
        g.Rectangle(0, 0, 719, 347);
        g.Rectangle(0, 0, 677, 347);
        g.Rectangle(677, 0, 719, 10);
        g.OutTextXY(679, 2, "00:00");
        g.Rectangle(0, 0, 45, 10);
        g.OutTextXY(4, 2, "START");
        g.Rectangle(677, 337, 719, 347);
        g.OutTextXY(687, 339, T("CEL", "END"));
        g.OutTextXY(47, 2, labs);
        g.SetTextStyle(2, 0, 0);
        g.OutTextXY(501, 0, T("Copyright (c) Nagy Gáspár 1994", "Copyright (c) Gáspár Nagy 1994"));
        g.SetTextStyle(0, 0, 0);
        for (i = 0; i <= 10; i++)
        {
            g.SetTextJustify(1, 1);
            g.OutTextXY(704, 16 + i * 30, Fmt(100 - i * 10, 3));
            g.Line(681, 20 + i * 30, 715, 20 + i * 30);
        }
        g.Bar(681, 20, 692, 320);
        g.OutTextXY(704, 327, "  %");
        g.SetTextJustify(0, 2);
        g.SetViewPort(0, 10, 677, 347, false);
        Array.Clear(viz);
        Array.Clear(fug);
        viz[0] = true; viz[677] = true;
        fug[0] = true; fug[337] = true;
        for (i = 1; i <= eros; i++)
        {
            int r = Random(6);
            int irany = r switch { 0 or 4 => 0, 1 => 1, 2 or 5 => 2, _ => 3 };
            var falak = irany is 0 or 2 ? viz : fug;
            m = 0;
            do
            {
                j = Random(falak.Length);
                m++;
            } while (Jo(irany & 1, j) && m <= 100);
            if (m <= 100)
            {
                Vonal(irany, j);
                falak[j] = true;
            }
        }
    }

    /// <summary>One game. True: the U key, for a new one.</summary>
    async Task<bool> Jatek()
    {
        oszto = 17; ora = 0; perc = 0; mperc = 0;
        demo = false;
        volt = false;
        x = 3; y = 2;
        reg = g.GetImage(x - 2, y - 1, x + 2, y + 1);
        g.SetColor(1);
        g.Circle(x, y, 2);
        SetTimer(Stopper);
        ch = (char)77;
        max = 747.3; m = 0;
        do
        {
            m = Pascal.Int16(m + 1);
            xr = x; yr = y;
            if (m % 10 == 5)
            {
                hossz = Math.Sqrt((677.0 - x) * (677 - x) + (337.0 - y) * (337 - y)) / max * 100;
                int tet = (int)Math.Round(300 - hossz * 3);
                SetTimer(null);
                g.Bar(681, tet + 10, 692, 310);
                g.SetFillStyle(0, 0);
                g.Bar(681, 10, 692, tet + 9);
                g.SetFillStyle(1, 1);
                SetTimer(Stopper);
            }
            if (!demo)
            {
                ch = char.ToUpperInvariant(await ReadKey());
                if (ch == '\0')
                {
                    ch = await ReadKey();
                    if (KbFlags == (KbFlags | 2)) // left Shift
                    {
                        for (i = 1; i <= 3; i++) Irany();
                    }
                    else Irany();
                }
            }
            else
            {
                DemoIrany();
                await Delay(DemoLepes);
                if (await KeyPressed())
                {
                    demo = false;
                    ch = char.ToUpperInvariant(await ReadKey());
                    if (ch == '\0') ch = await ReadKey();
                }
                volt = true;
            }
            switch (ch)
            {
                case 'U':
                    SetTimer(null);
                    g.CloseGraph();
                    return true;
                case 'D':
                    ch = (char)77;
                    demo = true;
                    do x++; while (g.GetPixel(x + 2, y) != 1);
                    break;
                case (char)59: // F1
                    SetTimer(null);
                    g.SetViewPort(0, 0, 719, 347, false);
                    poi = g.GetImage(0, 0, 719, 347);
                    g.RestoreCrtMode();
                    ClrScr();
                    CursorOff();
                    Help();
                    await ReadKey();
                    CursorOn();
                    g.SetGraphMode();
                    g.PutImage(0, 0, poi);
                    g.SetViewPort(0, 10, 677, 347, false);
                    SetTimer(Stopper);
                    break;
            }
            g.PutImage(xr - 2, yr - 1, reg);
            reg = g.GetImage(x - 2, y - 1, x + 2, y + 1);
            g.SetColor(1);
            g.Circle(x, y, 2);
        } while (!(ch == '\x1b' || (x > 673 && y > 332)));
        SetTimer(null);
        return false;
    }

    /// <summary>You are through: how good was it?</summary>
    async Task Ertekeles()
    {
        string szov = (ora, perc) switch
        {
            (0, 0) when mperc < 30 => T("Ez valami csalas lehetett !", "That must have been cheating !"),
            (0, 0) => T("Nagyon jol jatszol !", "You play very well !"),
            (0, 1 or 2) => T("Eleg jo !", "Pretty good !"),
            (0, _) => T("Van meg mit gyakorolnod !", "You still have to practise !"),
            _ => T("Azt hitted az orakat nem szamolom ?!", "Did you think I don't count the hours ?!"),
        };
        if (volt) szov = T("DEMO-val konnyu...", "Easy with the DEMO...");
        int kx = g.GetMaxX / 2, ky = g.GetMaxY / 2;
        int sz = g.TextWidth(szov) / 2 + 20, mag = g.TextHeight * 3 / 2;
        g.SetViewPort(kx - sz, ky - mag, kx + sz, ky + mag, true);
        g.ClearViewPort();
        g.SetViewPort(0, 0, 719, 347, true);
        g.Rectangle(kx - sz, ky - mag, kx + sz, ky + mag);
        g.SetTextJustify(1, 1);
        g.OutTextXY(kx, ky, szov);
        await Delay(1000);
        ClearKeys();
        await ReadKey();
    }

    async Task Main()
    {
        do
        {
            await Info();
            Randomize();
            g.InitGraph(Graph.HercMono, Graph.HercMonoHi);
            Rajz();
        } while (await Jatek());
        if (ch != '\x1b') await Ertekeles();
        else volt = true;
        g.CloseGraph();
        await Csucs();
    }
}
