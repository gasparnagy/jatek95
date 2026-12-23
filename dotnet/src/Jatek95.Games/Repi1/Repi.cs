using Jatek95.Dos;

namespace Jatek95.Games.Repi1;

/// <summary>
/// REPI.PAS, the game itself (Nagy Gáspár, 1994), ported line by line from orig/REPI/REGI/REPI.PAS.
/// </summary>
/// <remarks>
/// A plane flies through a cave drawn with characters. The structure, names and quirks of the
/// original are kept on purpose. Some of the characters in a level mean something:
/// <c>#</c> wall, <c>0</c> wall that the plane can fly into (a hidden passage), <c>[ ]</c> bricks
/// that can be shot, <c>♫</c> 10 points, <c>☺ ☻</c> energy, <c>♥</c> a life, <c>↨ ↕ ↔</c> guns that
/// shoot up, down and left, <c>═ ╩</c> a crusher ("döngölő"), <c>☼</c> a place that pulls down,
/// <c>»</c> where the game goes on after a lost life, <c>¿ ?</c> turn the picture upside down and back.
/// </remarks>
public sealed class Repi(Machine m) : RepiProgram(m)
{
    public static Task Run(Machine m) => new Repi(m).Main();

    // The original has no speed limit until the first key press, when "gy" gets its value: it
    // relied on the PC being slow. The key presses recorded in DEMOPLAY.DAT show that one step
    // took Gaspar's PC about 28 ms in 1994, besides the Delay.
    const int LassuGep = 28;

    static readonly byte[] ParosUtem = [0, 2, 4, 6, 8, 10];

    static bool Fal(byte k) => k is (byte)'#' or (byte)'[' or (byte)']' or (byte)')' or (byte)'(' or (byte)'\\' or (byte)'/';

    static bool Rossz(byte k) => k is (byte)'#' or (byte)'/' or (byte)'\\' or (byte)')' or (byte)'(';

    /// <summary>One bit for each column of a row of the screen: is it a hidden passage ('0')?</summary>
    struct Szam
    {
        public ushort Fel;
        public uint Koz, Al;

        public readonly bool Bit(int x) => x switch
        {
            >= 1 and <= 16 => (Fel & (0x8000 >> (x - 1))) != 0,
            >= 17 and <= 48 => (Koz & (0x80000000 >> (x - 17))) != 0,
            >= 49 and <= 80 => (Al & (0x80000000 >> (x - 49))) != 0,
            _ => false,
        };
    }

    struct Pozi
    {
        public int X, Y;
    }

    /// <summary>
    /// keptip = array[1..25, 1..80] of (character, attribute). There is no range check, so an
    /// index next to the edge means the neighbouring row, as in Pascal.
    /// </summary>
    sealed class Kep
    {
        const int Meret = 25 * 80;
        readonly byte[] k = new byte[Meret], att = new byte[Meret];

        static int Hely(int y, int x) => (y - 1) * 80 + x - 1;

        public byte this[int y, int x]
        {
            get => Hely(y, x) is >= 0 and < Meret and var h ? k[h] : (byte)0;
            set
            {
                if (Hely(y, x) is >= 0 and < Meret and var h) k[h] = value;
            }
        }

        public void SetAtt(int y, int x, byte a) => att[Hely(y, x)] = a;

        public ushort Cella(int y, int x) => (ushort)(k[Hely(y, x)] | att[Hely(y, x)] << 8);

        public void SetCella(int y, int x, ushort c) => (k[Hely(y, x)], att[Hely(y, x)]) = ((byte)c, (byte)(c >> 8));

        /// <summary>Everything one column to the left (the last column stays).</summary>
        public void Balra()
        {
            for (int y = 0; y < 23; y++)
            {
                k.AsSpan(y * 80 + 1, 79).CopyTo(k.AsSpan(y * 80));
                att.AsSpan(y * 80 + 1, 79).CopyTo(att.AsSpan(y * 80));
            }
        }
    }

    // Guns: [2] shoots up, [3] down, [4] left. Bombs: [1] the plane's, [2..4] the guns'.
    const int MaxBomba = 40;
    readonly Pozi[][] all = Tomb(5, 100);
    readonly Pozi[][] bomb = Tomb(5, MaxBomba + 100);
    readonly int[] bomsz = new int[5], allsz = new int[5];
    readonly HashSet<int>[] oszt = [[], [], [], [], []];
    readonly Szam[] sorok = new Szam[25]; // [1..23], and a neighbour on both sides
    HashSet<int> ddt = [.. ParosUtem];

    byte[] f = []; // file of string[23]
    int fpos;
    byte[] d = []; // file of char
    int dpos;
    byte[] oszlop = new byte[Palyak.OszlopMeret];

    readonly Kep kep = new();
    Pozi don;
    bool null2, forditott, mozd, le, dongi, demoplay, igaz, fo;
    int elet, gy, ford, vford;
    int oszto, dony, i, j, x, y, energia;
    int visz, viszr, pont, n;

    static Pozi[][] Tomb(int n, int m) => Enumerable.Range(0, n).Select(_ => new Pozi[m]).ToArray();

    // --- files --------------------------------------------------------------------------

    bool Eof => (fpos + 1) * Palyak.OszlopMeret > f.Length;

    byte[] ReadOszlop()
    {
        if (Eof) Halt(); // runtime error 100
        return f.AsSpan(fpos++ * Palyak.OszlopMeret, Palyak.OszlopMeret).ToArray();
    }

    char ReadD()
    {
        if (dpos >= d.Length) Halt(); // runtime error 100
        return (char)d[dpos++];
    }

    // ------------------------------------------------------------------------------------

    async Task Alj()
    {
        await ReadKey();
        CursorOn();
        SetPont(pont);
        TextBackground(0);
        TextColor(LightGray);
        ClrScr();
        Halt();
    }

    void Allit()
    {
        for (int a = 1; a <= 25; a++)
            for (int b = 1; b <= 80; b++)
                AllitEgy(a, b);
    }

    void AllitEgy(int a, int b)
    {
        switch (kep[a, b])
        {
            case (byte)'#': kep.SetAtt(a, b, 0x0f); break;
            case 3: kep.SetAtt(a, b, 0x8c); break;
            case (byte)'0':
                kep[a, b] = (byte)'#';
                kep.SetAtt(a, b, 0x0f);
                break;
            default: kep.SetAtt(a, b, 0x07); break;
        }
    }

    void KiirXY(int mx, int my, string s)
    {
        if (forditott)
        {
            my = 24 - my;
            s = string.Concat(s.Select(c => c switch { '/' => '\\', '\\' => '/', _ => c }));
        }
        GotoXY(mx, my);
        Write(s);
    }

    void Kiir()
    {
        var kepernyo = M.Screen.Cells;
        for (int a = 24; a <= 25; a++)
            for (int b = 1; b <= 80; b++) kep.SetCella(a, b, kepernyo[(a - 1) * 80 + b - 1]);
        for (int a = 1; a <= 23; a++)
            for (int b = 1; b <= 80; b++)
                kepernyo[(a - 1) * 80 + b - 1] = kep.Cella(forditott ? 24 - a : a, b);
    }

    void Sortol(int sorsz)
    {
        ref var s = ref sorok[sorsz];
        s.Fel = (ushort)(s.Fel << 1 | (int)(s.Koz >> 31));
        s.Koz = s.Koz << 1 | s.Al >> 31;
        s.Al <<= 1;
    }

    void Allapot(string vege)
    {
        TextColor(10);
        GotoXY(1, 24);
        Write(L("Pont: ", "Score:"), Fmt(pont, 4), L(" Energia: ", " Energy:  "), Fmt(energia, 3), L(" ÉLET : ", " LIVES: "), elet, vege);
        TextColor(LightGray);
    }

    async Task Elveszt()
    {
        Allapot("");
        Hang(1500); await Delay(500); NoSound();
        await Delay(5);
        Hang(1500); await Delay(500); NoSound();
        elet--;
        if (elet <= 0) await Alj();
        if (energia == 0) energia = 100;
        fpos = viszr - 4 + 1;
        for (i = 1; i <= 80; i++)
        {
            var osz = ReadOszlop();
            for (j = 1; j <= 23; j++) kep[j, i] = osz[j];
        }
        n = viszr + 77;
        x = 3; y = 21;
        forditott = false; fo = false;
        ClrScr();
        Allit();
        Kiir();
        KiirXY(x, y, Repulo);
        while (await KeyPressed()) await ReadKey();
        dongi = false;
        for (i = 2; i <= 4; i++) allsz[i] = 0;
        if (pont < 40) pont = 0;
        else pont -= 40;
        if (!demoplay) await ReadKey();
    }

    async Task<bool> Megnez(byte kar)
    {
        switch (kar)
        {
            case 14:
                pont += 10;
                await Katt();
                break;
            case 1:
                if (energia < 75) energia += 9;
                else pont += 50;
                await Katt();
                break;
            case 2:
                if (energia < 99)
                {
                    energia += 3;
                    await Katt();
                }
                else energia = 100;
                break;
            case 3:
                elet++;
                await Katt();
                break;
            default:
                return false;
        }
        return true;
    }

    void Torol(int mx, int my) => kep[my, mx] = (byte)' ';

    async Task Alatta()
    {
        for (int a = 0; a <= 2; a++) if (await Megnez(kep[y, x + a])) Torol(x + a, y);
    }

    /// <summary>The bombs of the guns move, and may hit the plane.</summary>
    async Task Bomb2Nez()
    {
        for (int c = 2; c <= 4; c++)
        {
            int b = 0, db = bomsz[c];
            var ideig = new Pozi[bomb[c].Length];
            for (int a = 1; a <= db; a++)
            {
                if (!mozd) bomb[c][a].X--;
                var bo = bomb[c][a];
                if (kep[bo.Y, bo.X] != (byte)'#' && bo.X > 1)
                {
                    bool ki = false;
                    if (bo.Y == y && bo.X >= x && bo.X <= x + 2)
                    {
                        await Elveszt();
                        ki = true;
                    }
                    KiirXY(bo.X, bo.Y, c == 4 ? "\u001d" : "\u0012");
                    switch (c)
                    {
                        case 2: bo.Y--; break;
                        case 3: bo.Y++; break;
                        case 4: bo.X--; break;
                    }
                    if (!ki && bo.Y is >= 1 and <= 23 && bo.X >= 1) ideig[++b] = bo;
                }
            }
            bomb[c] = ideig;
            bomsz[c] = b;
        }
    }

    /// <summary>Did the plane's bomb hit a gun's bomb? Then that is gone, for 5 points.</summary>
    async Task<bool> VanB(int a, int b)
    {
        for (int c = 2; c <= 4; c++)
            for (int d = 1; d <= bomsz[c]; d++)
                if (bomb[c][d].X == a && bomb[c][d].Y == b)
                {
                    for (int e = d + 1; e <= bomsz[c]; e++) bomb[c][e - 1] = bomb[c][e];
                    bomsz[c]--;
                    pont += 5;
                    await Katt();
                    return true;
                }
        return false;
    }

    /// <summary>The plane's own bombs fly on.</summary>
    async Task BombaNez()
    {
        int b = 0, db = bomsz[1];
        var ideig = new Pozi[bomb[1].Length];
        for (int a = 1; a <= db; a++)
        {
            var (bx, by) = (bomb[1][a].X, bomb[1][a].Y);
            if (await Megnez(kep[by, bx])) Torol(bx, by);
            else if (bx < 80 && !(Rossz(kep[by, bx]) || Rossz(kep[by, bx - 1])) && by > 0)
            {
                if (kep[by, bx] is (byte)'[' or (byte)']')
                {
                    Torol(bx, by);
                    pont += 3;
                    await Katt();
                }
                else if (!await VanB(bx, by))
                {
                    KiirXY(bx, by, "∞");
                    ideig[++b] = new Pozi { X = bx + 1, Y = by };
                }
            }
        }
        bomb[1] = ideig;
        bomsz[1] = b;
    }

    /// <summary>Move the plane: K left, M right, H up, P down are the scan codes of the arrows.</summary>
    void Kiolvas(char kar)
    {
        bool null1 = sorok[y].Bit(x), null3 = sorok[y - 1].Bit(x), null4 = sorok[y + 1].Bit(x);
        bool nullJobbra = sorok[y].Bit(x + 3);
        switch ((int)kar)
        {
            case 75:
                if (x > 1 && (!Fal(kep[y, x]) || null1))
                {
                    x--;
                    KiirXY(x, y, Repulo);
                    Kiolvas('\u0001');
                }
                break;
            case 77: if (x < 78 && (!Fal(kep[y, x + 3]) || nullJobbra)) x++; break;
            case 72: if (y > 1 && (!Fal(kep[y - 1, x]) || null3)) y--; break;
            case 80: if (y < 23 && (!Fal(kep[y + 1, x]) || null4)) y++; break;
            case 1: if (x > 1 && (!Fal(kep[y, x]) || null1)) x--; break;
        }
        // Faster at the right edge. (0 and 24 until Gaspar doubled the delay in December 1997.)
        if (x == 78) gy = 24;
        else gy = 48;
    }

    /// <summary>The crusher moves up and down.</summary>
    void DonVizsgal()
    {
        if (!dongi) return;
        if (!mozd) don.X--;
        if (don.X < 1)
        {
            dongi = false;
            return;
        }
        if (don.X is >= 4 and <= 77) for (int a = don.X - 3; a <= don.X + 3; a++) kep[dony, a] = (byte)' ';
        if (ddt.Contains(oszto))
        {
            if (le) dony++;
            else dony--;
            if (kep[dony - 1, don.X - 1] == (byte)'#' || kep[dony + 1, don.X - 1] == (byte)'#') le = !le;
        }
        if (don.X is >= 4 and <= 77)
        {
            for (int a = don.Y; a <= dony - 1; a++) kep[a, don.X] = Cwi2.ToByte('║');
            for (int a = don.X - 3; a <= don.X + 3; a++) kep[dony, a] = Cwi2.ToByte('═');
            kep[dony, don.X] = Cwi2.ToByte(forditott ? '╦' : '╩');
        }
    }

    /// <summary>The plane is under the crusher.</summary>
    async Task Dongol()
    {
        // [don.x-5..don.x+3] is a set of byte: with a negative end it is empty.
        if (y == dony && don.X >= 5 && x >= don.X - 5 && x <= don.X + 3)
        {
            ddt = [.. Enumerable.Range(0, 12)];
            if (kep[dony + 1, don.X - 1] == (byte)'#')
            {
                ddt = [.. ParosUtem];
                await Elveszt();
            }
            else y++;
        }
    }

    void Lehuz()
    {
        if (kep[23, x] == 15)
        {
            if (mozd) Kiolvas('P');
            if (y > 12 && Random(10) == 0) Kiolvas('P');
            if (y > 17 && Random(2) == 0) Kiolvas('P');
        }
    }

    /// <summary>The guns move with the picture and shoot.</summary>
    void ObjVizsgal()
    {
        if (!mozd) return;
        for (int c = 2; c <= 4; c++)
        {
            int b = 0;
            if (bomsz[c] < MaxBomba)
                for (int a = 1; a <= allsz[c]; a++)
                {
                    var l = all[c][a];
                    l.X--;
                    if (l.X < 1) continue;
                    if (oszt[c].Contains(oszto))
                        bomb[c][++bomsz[c]] = c switch
                        {
                            2 => new Pozi { X = l.X, Y = l.Y - 1 },
                            3 => new Pozi { X = l.X, Y = l.Y + 1 },
                            _ => new Pozi { X = l.X - 21, Y = l.Y },
                        };
                    all[c][++b] = l;
                }
            allsz[c] = b;
        }
    }

    // --- main program -------------------------------------------------------------------

    async Task Main()
    {
        demoplay = false;
        if (M.ParamCount < 3) InditasHiba();
        else if (ParamStr(1) == "demo") demoplay = true;
        if (ParamStr(2) != Kulcs) InditasHiba();
        AssignFile(ParamStr(3));
        var fname = ParamStr(1);
        if (demoplay)
        {
            if (M.Disk.Load("demoplay.dat") is not { } demo) Halt();
            else d = demo;
            fname = "";
            for (i = 1; i <= 12; i++) fname += ReadD();
        }
        if (M.Disk.Load(fname.Trim()) is not { } palya) InditasHiba();
        else f = English ? Palyak.Angolul(palya) : palya;
        oszlop = ReadOszlop();
        ClrScr();
        CursorOff();
        Randomize();
        x = 6; y = 22;
        i = Random(12);
        j = Random(12);
        if (demoplay)
        {
            j = ReadD();
            i = ReadD();
        }
        // i was meant to be a second random moment for the guns that shoot left, but the loop
        // uses the same i, so it is always 4 afterwards.
        for (i = 2; i <= 4; i++) oszt[i] = [j];
        i = 4;
        oszt[i].Add(i);
        pont = 0;
        mozd = true;
        forditott = false;
        elet = 3; dongi = false;
        energia = 100;
        oszto = 0;
        visz = 5; viszr = 5;
        for (i = 1; i <= 80; i++)
        {
            oszlop = ReadOszlop();
            for (j = 1; j <= 23; j++) kep[j, i] = oszlop[j];
        }
        n = 81;
        Allit(); Kiir();
        KiirXY(x, y, Repulo);
        await ReadKey();
        while (!Eof && ch != '\x1b')
        {
            if (mozd)
            {
                oszlop = ReadOszlop();
                n++;
                kep.Balra();
                for (i = 1; i <= 23; i++)
                {
                    kep[i, 80] = oszlop[i];
                    Sortol(i);
                    AllitEgy(i, 80);
                    if (oszlop[i] == (byte)'0') sorok[i].Al |= 1;
                }
            }
            mozd = !mozd;
            DonVizsgal();
            Kiir();
            Lehuz();
            switch (kep[y, x + 2])
            {
                case (byte)'#':
                    null2 = sorok[y].Bit(x + 2);
                    if (!null2)
                    {
                        x--;
                        energia--;
                    }
                    if (energia == 0) await Elveszt();
                    break;
                case (byte)'/' or (byte)'\\' or (byte)'(' or (byte)')':
                    x--;
                    if (energia <= 5)
                    {
                        energia = 0;
                        await Elveszt();
                    }
                    else energia -= 5;
                    break;
                case (byte)'[' or (byte)']':
                    x--;
                    break;
            }
            if (x < 1) await Elveszt();
            if (dongi) await Dongol();
            TextColor(10);
            KiirXY(x, y, Repulo);
            await BombaNez();
            await Bomb2Nez();
            Allapot($"      {x}:{y} ");
            await Alatta();
            await Delay(gy == 0 ? LassuGep : gy);
            if (!demoplay && await KeyPressed())
            {
                ch = await ReadKey();
                if (ch == '\0') ch = await ReadKey();
                Kiolvas(ch);
            }
            igaz = (KbFlags & (Keyboard.LShift | Keyboard.RShift)) != 0 && mozd && bomsz[1] < MaxBomba;
            if (demoplay)
            {
                if (await KeyPressed()) await Alj();
                ch = ReadD();
                if (ch > 80)
                {
                    igaz = mozd && bomsz[1] < MaxBomba;
                    ch = (char)(ch - 80);
                }
                else igaz = false;
                if (ch != '0') Kiolvas(ch);
            }
            if (igaz)
            {
                bomsz[1]++;
                bomb[1][bomsz[1]] = new Pozi { X = x + 2, Y = y };
            }
            if (!mozd)
                for (i = 1; i <= 23; i++)
                    switch (oszlop[i])
                    {
                        case 23: all[2][++allsz[2]] = new Pozi { X = 81, Y = i }; break;
                        case 18: all[3][++allsz[3]] = new Pozi { X = 81, Y = i }; break;
                        case 29: all[4][++allsz[4]] = new Pozi { X = 101, Y = i }; break;
                        case 0xcd: // ═
                            kep[i, 80] = (byte)' ';
                            if (!dongi)
                            {
                                dongi = true;
                                don.X = 83;
                                don.Y = i;
                                dony = i;
                                le = true;
                                ddt = [.. ParosUtem];
                            }
                            break;
                        case 0xca: kep[i, 80] = (byte)' '; break; // ╩
                        case 0xaf: visz = n; break; // »
                        case 0xa8: // ¿
                            ford = 81;
                            fo = true;
                            break;
                        case (byte)'?': vford = 81; break;
                    }
            if (!mozd)
            {
                ford--;
                if (ford < 0) ford = 0;
                vford--;
                if (vford < 0) vford = 0;
            }
            if (x >= ford && fo)
            {
                forditott = true;
                fo = false;
            }
            if (x >= vford && vford != 0)
            {
                forditott = false;
                fo = false;
            }
            ObjVizsgal();
            if (visz < n - 85) viszr = visz;
            if (mozd) oszto++;
            if (oszto >= 12) oszto = 0;
        }
        await Alj();
    }
}
