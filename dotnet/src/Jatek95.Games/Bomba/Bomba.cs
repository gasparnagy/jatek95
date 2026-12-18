using Jatek95.Dos;

namespace Jatek95.Games.Bomba;

/// <summary>
/// BOMBA.PAS (Nagy Gáspár, 1992), ported line by line from orig/JATEK/BOMBA.PAS.
/// </summary>
/// <remarks>
/// A plane flies lower and lower over a city; drop bombs to flatten the houses
/// before you hit them. The structure, names and quirks of the original are kept
/// on purpose (shared global loop variables, the "goto ende" jump, the speed that
/// gets *slower* after level 35...), so that the game behaves the same.
/// The Pascal globals are fields and the procedures are methods, with their
/// original names. Texts are <c>L("original", "English")</c>.
/// </remarks>
public sealed class Bomba(Machine m) : PascalProgram(m)
{
    public static Task Run(Machine m) => new Bomba(m).Main();

    // const bomb:byte=6; hazmax:integer=11;   (typed constants are variables)
    byte bomb = 6;
    public int hazmax = 11;
    // var
    public readonly int[] haz = new int[26]; // [1..25]
    public int palya, i, j, tart, mag, bx, by, elet, gyors, pont;
    char ch, fh;
    readonly int[] job = new int[10]; // [1..9]
    public bool bomba;
    TypedFile<Ad>? f;
    string szoveg = ""; // string[79]

    void Info()
    {
        WriteLn();
        WriteLn(L("    Ebben a játékban az egyre alacsonyabban szálló repülögépböl kell ", "    In this game you drop bombs on the houses from a plane that flies"));
        WriteLn(L("  bombákat kidobni a házakra. Ha nekikmész meghalsz, de ha sikerül ", "  lower and lower. If you fly into a house you die, but if you"));
        WriteLn(L("  teljesen lebombázni kapsz 40 pontot, és egy nehezebb pályán foly-", "  flatten them all you get 40 points and go on to a harder level."));
        WriteLn(L("  tathatod. Pontot a bombázással is szerezhetsz(1 találat 1 pont).", "  Bombing scores points too (1 hit 1 point)."));
        WriteLn(L("  Összesen 3 repülöd van és 200 pontonként ujjabbat kapsz. Végül a", "  You have 3 planes in all, and you get a new one every 200 points."));
        WriteLn(L("  csúcstartók listájára is felkerülhetsz.", "  At the end you can get onto the high-score list too."));
        WriteLn();
        WriteLn(L("                               Sok sikert kíván : Nagy Gáspár ", "                                  Good luck! Gáspár Nagy"));
        WriteLn();
    }

    void Rajz()
    {
        TextBackground(7);
        TextColor(0);
        for (i = 1; i <= 25; i++)
            for (j = 1; j <= haz[i]; j++)
            {
                GotoXY((i - 1) * 3 + 1, 25 - j);
                Write("■■■");
            }
        TextBackground(0);
        TextColor(15);
    }

    void Rep(string s)
    {
        if (tart == 1)
        {
            GotoXY(1, mag);
            if (s == "   ") Write("  ");
            else Write(">");
        }
        else
        {
            GotoXY(tart - 1, mag);
            Write(s);
        }
    }

    async Task Zene()
    {
        if (KbFlags == (KbFlags | 0x10))
        {
            Hang(396); await Delay(156); NoSound();
            Hang(352); await Delay(156); NoSound();
            Hang(396); await Delay(156); NoSound();
            Hang(440); await Delay(156); NoSound();
            Hang(396); await Delay(156); NoSound();
            Hang(440); await Delay(156); NoSound();
            Hang(523); await Delay(740); NoSound();
        }
    }

    async Task PluszElet()
    {
        if (elet < 3)
        {
            elet = elet + 1;
            GotoXY(1, 1);
            Write(L("          Kaptál egy életet !           ", "          You got a new plane !"));
            await Zene();
            for (int k = 1; k <= elet; k++)
            {
                GotoXY(77, 26 - k * 2);
                Write("\\>");
            }
            for (int k = 1; k <= 3 - elet; k++)
            {
                GotoXY(77, 18 + k * 2);
                Write("   ");
            }
            GotoXY(4, 1);
            Write("                                        ");
        }
    }

    async Task Pause()
    {
        TextColor(15 + Crt.Blink);
        GotoXY(4, 1); Write("STOP");
        var ky = await ReadKey();
        if (ky == '\0') ky = await ReadKey();
        TextColor(15);
        GotoXY(4, 1); Write("    ");
    }

    async Task Porget(int mennyit)
    {
        for (i = 1; i <= mennyit; i++)
        {
            pont++;
            if (pont % 200 == 0) await PluszElet();
            GotoXY(77, 3);
            Write(pont);
            Hang(170);
            await Delay(20);
            NoSound();
        }
    }

    bool Biztat()
    {
        j = 0;
        bool result = false;
        for (i = 1; i <= 25; i++) j = haz[i] + j;
        if (j < 25) result = true;
        return result;
    }

    bool Vege()
    {
        bool result = true;
        for (i = 1; i <= 25; i++) if (haz[i] > 0) result = false;
        return result;
    }

    async Task Csucs()
    {
        string s;
        var adat = new Ad[11];
        int me = 0;
        var egy = new Ad("", 0);
        bool ir, beir;
        f = new TypedFile<Ad>(M, AdCodec.Instance);

        async Task Hiba(int b)
        {
            string sz = b switch
            {
                1 => L("Nem tudom létrehozni a szükséges file-t !", "I can't create the file I need !"),
                2 => L("Nem tudom megnyitni a szükséges file-t !", "I can't open the file I need !"),
                3 => L("Nem tudok olvasni a file-ból !", "I can't read from the file !"),
                4 => L("Hiba a file müveletnél !", "Error in a file operation !"),
                5 => L("Nem tudok írni a file-ba !", "I can't write to the file !"),
                _ => "",
            };
            GotoXY(40 - sz.Length / 2, 22); Write(sz, Chr(7));
            await ReadKey();
            if (b == 5)
            {
                GotoXY(1, 22); ClrEol();
                ir = false;
            }
            else
            {
                TextColor(2); TextBackground(0); CursorOn();
                ClrScr();
                Crt.CheckBreak = true;
                KbFlags = KbFlags & 0xef;
                Halt();
            }
        }

        void Kiir()
        {
            TextBackground(0); TextColor(2); ClrScr();
            TextBackground(0); TextColor(2);
            GotoXY(26, 6); Write(L("╔═══ Csúcstartók ═══╗", "╔═══ High scores ═══╗"));
            for (int c = 1; c <= 12; c++)
            {
                GotoXY(26, 6 + c);
                Write("║                   ║");
            }
            GotoXY(26, 19); Write("╚═══════════════════╝");
            TextBackground(0); TextColor(2);
            for (int c = 1; c <= 10; c++)
            {
                GotoXY(28, 7 + c);
                Write(" ", adat[c].Nev, "   ", Fmt(adat[c].Pont, 4));
            }
            if (me != 123)
            {
                TextBackground(0); TextColor(10);
                GotoXY(28, 7 + me); Write(" ", adat[me].Nev, "   ", Fmt(adat[me].Pont, 4));
                GotoXY(29, 7 + me);
            }
        }

        void Feltolt()
        {
            egy = new Ad("        ", 0);
            for (i = 1; i <= 10; i++) f.Write(egy);
        }

        CursorOff();
        ir = true;
        f.Assign("csucstar.tok");
        s = M.Disk.Exists("csucstar.tok") ? "CSUCSTAR.TOK" : ""; // Fsearch('csucstar.tok','')
        // {$I-}
        if (s == "")
        {
            f.Rewrite();
            Feltolt();
            if (IOResult() != 0) await Hiba(1);
        }
        else
        {
            f.Reset();
            if (IOResult() != 0) await Hiba(2);
            egy = f.Read();
            if (IOResult() != 0) await Hiba(3);
            f.Seek(f.FileSize());
            f.Write(egy);
            if (IOResult() != 0) await Hiba(5);
            f.Seek(f.FileSize() - 1); f.Truncate();
            if (IOResult() != 0) await Hiba(4);
        }
        f.Seek(0);
        for (i = 1; i <= 10; i++) adat[i] = f.Read();
        beir = false; me = 123;
        for (i = 1; i <= 10; i++)
        {
            if (beir == false)
                if (adat[i].Pont <= pont)
                {
                    beir = true;
                    for (j = 10; j >= i + 1; j--) adat[j] = adat[j - 1];
                    adat[i] = new Ad("        ", pont);
                    me = i;
                    i = 10;
                }
        }
        Kiir();
        if (beir)
        {
            CursorOn();
            adat[me].Nev = Short(await ReadLn(), 8);
            CursorOff();
            adat[me].Nev = Short(adat[me].Nev + "           ", 8);
        }
        else
        {
            GotoXY(1, 1);
            await ReadKey();
        }
        if (ir)
        {
            f.Rewrite();
            for (i = 1; i <= 10; i++) f.Write(adat[i]);
            f.Close();
        }
        else
        {
            if (beir)
            {
                GotoXY(8, 22);
                Write(L("Sajnos a file nem írható, így nem fogsz felkerülni a listára !", "Sorry, the file can't be written, so you won't get on the list !"), Chr(7));
                await Delay(1000);
            }
            f.Close();
        }
        IOResult(); // {$I+}
        TextColor(2); TextBackground(0); CursorOn();
        ClrScr();
    }

    // --- main program -----------------------------------------------------------

    async Task Main()
    {
        if (ParamStr(1) == "?" || ParamStr(1) == "/?")
        {
            Info();
            Halt();
        }
        else
        {
            (i, j) = Pascal.Val(ParamStr(1));
            if (j == 0) if (i >= 11) hazmax = i;
        }
        Crt.CheckBreak = false;
        KbFlags = KbFlags | 0x10;
        CursorOff();
        TextBackground(Crt.Blue);
        ClrScr();
        GotoXY(1, 3);
        Info();
        WriteLn(L("    Lövés :    Space", "    Fire :     Space"));
        WriteLn(L("    Kilépés :  Esc", "    Quit :     Esc"));
        WriteLn(L("    Hang :     Scroll Lock", "    Sound :    Scroll Lock"));
        WriteLn(L("    Szünet :   Minden egyéb gomb", "    Pause :    Any other key"));
        WriteLn();
        WriteLn();
        WriteLn(L("                    Nyomj ENTER-t ha kezdhetjük !", "                    Press ENTER when you are ready !"));
        await ReadLn();
        job[1] = 6; job[2] = 4; job[3] = 25; job[4] = 157;
        szoveg = Short(L("                                       Copyright (c) Nagy Gáspár, 1992                            ",
                          "                                       Copyright (c) Gáspár Nagy, 1992                            "), 79);
        Randomize();
        gyors = 50;
        elet = 3;
        pont = 0;
        palya = 0;
        do
        {
            palya++;
            tart = 1; mag = 1; bomba = false;
            TextBackground(Crt.Blue); TextColor(15);
            ClrScr();
            for (i = 1; i <= 25; i++) haz[i] = Random(hazmax - 2) + 3;
            for (i = 1; i <= 25; i++) if (haz[i] > 23) haz[i] = 23;
            haz[1] = 0;
            Rajz();
            TextBackground(Crt.Blue);
            GotoXY(English ? 76 : 77, 2);
            Write(L("pont", "score"));
            GotoXY(77, 3);
            Write(pont);
            GotoXY(76, 6);
            Write(L("pálya", "level"));
            GotoXY(76, 7);
            Write(Fmt(palya, 3));
            GotoXY(76, 9);
            Write(" max ");
            GotoXY(77, 10);
            Write(Fmt(hazmax, 2));
            await Delay(500);
            do
            {
                for (i = 1; i <= elet; i++)
                {
                    GotoXY(77, 26 - i * 2);
                    Write("\\>");
                }
                for (i = 1; i <= 3 - elet; i++)
                {
                    GotoXY(77, 18 + i * 2);
                    Write("   ");
                }
                await Delay(gyors);
                if (bomba == false)
                {
                    if (await KeyPressed())
                    {
                        ch = await ReadKey();
                        if (ch == '\0') ch = await ReadKey();
                        switch (ch)
                        {
                            case ' ':
                                bx = tart + 1;
                                by = mag;
                                if (bomba == false) bomba = true;
                                break;
                            case '\x1b':
                                TextBackground(0); TextColor(Crt.LightGray); ClrScr(); CursorOn();
                                Crt.CheckBreak = true; KbFlags = KbFlags & 0xef; Halt();
                                break;
                            default:
                                await Pause();
                                break;
                        }
                    }
                }
                else while (await KeyPressed()) ch = await ReadKey();
                Rep("   ");
                if (tart >= 74) { mag++; tart = 1; }
                else tart = tart + 1;
                Rep("\\>");
                if (25 - haz[tart / 3 + 1] <= mag)
                {
                    while (await KeyPressed()) ch = await ReadKey();
                    GotoXY(1, 2);
                    if (Biztat())
                    {
                        WriteLn(L("             Nekimentél,                ", "             You crashed,"));
                        WriteLn(L("    de bíztatásul kapsz 10 pontot !     ", "  but here are 10 points to cheer you !"));
                        await Delay(900);
                        await Porget(10);
                    }
                    else WriteLn(L("              Nekimentél !              ", "              You crashed !"));
                    elet = elet - 1;
                    switch (elet)
                    {
                        case 1: WriteLn(L("    Vigyázz, ez az utolosó repülöd !    ", "    Careful, this is your last plane !")); break;
                        case 2: WriteLn(L("   Még két repülövel próbálkozhatsz !   ", "   You can still try with two planes !")); break;
                    }
                    if (elet != 0) await ReadLn();
                    mag = 25;
                    goto ende;
                }

                if (bomba)
                {
                    GotoXY(bx, by); Write(" ");
                    by++;
                    GotoXY(bx, by); Write(Chr(bomb));
                    int h = (bx - 1) / 3;
                    if (by >= 25 - haz[h + 1])
                    {
                        GotoXY(h * 3 + 1, by);
                        Write("   ");
                        GotoXY(h * 3 + 1, by + 1);
                        Write("   ");
                        if (haz[h + 1] > 0)
                        {
                            pont = pont + 1;
                            if (pont % 200 == 0) await PluszElet();
                            for (i = 1; i <= 3; i++)
                            {
                                Hang(700);
                                await Delay(5);
                                NoSound();
                                await Delay(1);
                            }
                        }
                        haz[h + 1] -= 2;
                        if (haz[h + 1] < 0) haz[h + 1] = 0;
                        bomba = false;
                        GotoXY(English ? 76 : 77, 2);
                        Write(L("pont", "score"));
                        GotoXY(77, 3);
                        Write(pont);
                        bomb = (byte)job[Random(4) + 1];
                    }
                }
            ende:
                if (tart % 3 == 0)
                {
                    fh = szoveg[0];
                    szoveg = szoveg[1..];
                    szoveg = Short(szoveg + fh, 79);
                    GotoXY(1, 25); Write(szoveg);
                }
            } while (!(Vege() || mag == 25));
            if (Vege())
            {
                if (hazmax < 35) hazmax++;
                else gyors++;
                GotoXY(1, 2);
                WriteLn(L("            Ez sikerült !            ", "            You made it !"));
                WriteLn(L("        Jön a következö menet        ", "        Here comes the next round"));
                WriteLn(L("       Jutalom : 40 plusszpont       ", "       Reward : 40 bonus points"));
                await Delay(800);
                await Porget(40);
                await ReadLn();
            }
        } while (elet != 0);
        GotoXY(1, 1);
        WriteLn("                                           ");
        WriteLn(L("       Elfogyott az összes repülöd !       ", "       You have run out of planes !"));
        WriteLn(L("                 V É G E !                 ", "             G A M E   O V E R !"));
        WriteLn("                                           ");
        await ReadLn();
        await Csucs();
        Crt.CheckBreak = true;
        KbFlags = KbFlags & 0xef;
    }
}
