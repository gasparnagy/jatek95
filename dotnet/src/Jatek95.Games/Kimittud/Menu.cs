using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>MENU.PAS (orig/KIMITTUD, 1996): the intro, and the menu with 38 worms that run around it.</summary>
public sealed class Menu(Machine m) : KimittudProgram(m)
{
    public static Task Run(Machine m) => new Menu(m).Main();

    const int KukacDb = 38;

    // "Place": where the smiley stands for each menu item. The last one is its pair at START.
    static readonly (int X, int Y)[] hely = [(0, 0), (82, 73), (165, 73), (82, 97), (165, 97), (128, 122), (181, 122)];

    readonly MyImage[,] k = new MyImage[5, 3]; // [1..4, 1..2]: head and body in four colours
    MyImage kiMitTud = null!, gandB = null!, hatter = null!;
    readonly TKukac[] kukac = new TKukac[KukacDb + 1];
    int count;
    MusicType music = MusicType.Nincs;
    int time, p;
    bool player2;
    (int X, int Y)[] dd = []; // [1..304]: the steps of the way around, from MENET.DAT

    /// <summary>A worm of 6 parts. t[7] is the place that it has just left.</summary>
    sealed class TKukac(Menu menu)
    {
        readonly (int X, int Y)[] t = new (int, int)[8]; // [1..7]
        int count, szin;

        void Put((int X, int Y) hely, MyImage kep) =>
            menu.Mg.PutMyImage(4 + (hely.X - 1) * 10, 5 + (hely.Y - 1) * 10, kep, true);

        public void Init(int mCount, int mSzin)
        {
            (count, szin) = (mCount, mSzin);
            int x = 1, y = 1;
            for (int i = 1; i <= count; i++)
            {
                x += menu.dd[i].X;
                y += menu.dd[i].Y;
            }
            for (int i = 1; i <= 7; i++) t[i] = (x, y);
            Put(t[1], menu.k[szin, 1]);
        }

        public void Mozg()
        {
            for (int i = 7; i >= 2; i--)
            {
                if (i == 7 && t[7] != t[6]) Put(t[i], menu.hatter);
                t[i] = t[i - 1];
                if (i == 2) Put(t[i], menu.k[szin, 2]);
            }
            count++;
            t[1] = (t[1].X + menu.dd[count].X, t[1].Y + menu.dd[count].Y);
            if (count == 304) count = 0;
            Put(t[1], menu.k[szin, 1]);
        }
    }

    /// <summary>Timer interrupt of the intro: the sound.</summary>
    void Ora2()
    {
        if (music.MusicLen == 0 || count == music.MusicLen - 2) return;
        SoundOut(music.Samples[count]);
        count++;
    }

    /// <summary>Timer interrupt of the menu ("clock"): every fifth tick the worms move.</summary>
    void Ora()
    {
        time++;
        if (time > 4)
        {
            for (int i = 1; i <= KukacDb; i++) kukac[i].Mozg();
            time = 0;
        }
    }

    /// <summary>The intro: "G&amp;B Soft presents", and a worm goes by.</summary>
    async Task MDemo()
    {
        InitSound();
        music = Data.Sound != Filer.Csend ? MMusic.ReadAll(Mg.Betolt("KIMITTUD.SFX"))[5 - 1] : MusicType.Nincs;
        count = 0;

        Mg.SetRgbPal(252, 63, 60, 7);
        Mg.SetRgbPal(253, 38, 38, 63);
        Mg.SetRgbPal(254, 84, 7, 62);
        await Delay(50);
        G.SetColor(0);
        for (int i = 0; i <= 48; i++)
        {
            G.Line(113, i - 1, 120, i - 1);
            Mg.PutMyImage(90, i, gandB, true);
            await Delay(13);
        }
        await Delay(250);
        Mg.PutMyImage(76, 92, kiMitTud, true);
        MTime.SetTimerHz(M, SampleHz, Ora2);
        await Delay(10);
        for (int i = 0; i <= 36; i++)
        {
            if (i is > 0 and < 33) Mg.PutMyImage((i - 1) * 10, 150, k[1, 1], true);
            for (int j = i - 1; j >= i - 3; j--)
                if (j is > 0 and < 33) Mg.PutMyImage((j - 1) * 10, 150, k[1, 2], true);
            if (i - 4 is > 0 and < 33) Mg.PutMyImage((i - 4 - 1) * 10, 150, hatter, true);
            await Delay(10);
        }
        await Delay(1000);
        MTime.SetDefaultTimer(M);
    }

    /// <summary>The underline of "1 player" or "2 players". It makes room for the tail of the J (or the y).</summary>
    void Alahuz(int jatekos, bool jelolt)
    {
        G.SetColor(jelolt ? 78 : 0);
        int[] x = (English, jatekos) switch
        {
            (false, 1) => [95, 109, 115, 153],
            (false, _) => [177, 191, 197, 235],
            (true, 1) => [95, 127, 135, 147],
            (true, _) => [177, 209, 217, 234],
        };
        G.Line(x[0], 83, x[1], 83);
        G.Line(x[2], 83, x[3], 83);
    }

    void Smiley(MyImage kep)
    {
        Mg.PutMyImage(hely[p].X, hely[p].Y, kep, true);
        if (p == 5) Mg.PutMyImage(hely[6].X, hely[6].Y, kep, true);
    }

    async Task Init()
    {
        G.InitGraph(Graph.SVGA256, 0);
        var kepek = Kepek("MENU.DAT");
        for (int i = 1; i <= 4; i++)
        {
            k[i, 1] = kepek[(i - 1) * 2];
            k[i, 2] = kepek[(i - 1) * 2 + 1];
        }
        (gandB, kiMitTud) = (kepek[8], kepek[9]);
        hatter = Mg.GetMyImage(0, 0, 9, 9);
        var menet = Mg.Betolt("MENET.DAT"); // array[1..304] of array[1..2] of shortint
        dd = [(0, 0), .. Enumerable.Range(0, menet.Length / 2).Select(i => ((int)(sbyte)menet[i * 2], (int)(sbyte)menet[i * 2 + 1]))];

        if (p == 0)
        {
            await MDemo();
            p = 1;
        }
        PcxView("DEMO.KPC");
        Alahuz(player2 ? 2 : 1, true);
        Smiley(k[1, 1]);
        Randomize();
        for (int i = 1; i <= KukacDb; i++)
        {
            kukac[i] = new TKukac(this);
            kukac[i].Init((i - 1) * 8, Random(4) + 1);
        }
        SetTimer(Ora);
    }

    async Task Main()
    {
        player2 = Data.Players == 2;
        p = Data.MenuExitCode;
        await Init();
        char ch;
        do
        {
            ch = await ReadKey();
            Smiley(hatter);
            if (ch == '\0')
            {
                ch = await ReadKey();
                p = ((int)ch, p) switch
                {
                    (80, 1) => 3, (80, 2) => 4, (80, 3 or 4) => 5, // down
                    (72, 3) => 1, (72, 4) => 2, (72, 5) => 3, // up
                    (77, 1) => 2, (77, 3) => 4, // right
                    (75, 2) => 1, (75, 4) => 3, // left
                    _ => p,
                };
            }
            else if (ch == '\t')
            {
                p = p < 5 ? p + 1 : 1;
            }
            else if (ch is ' ' or '\r')
            {
                if (p is 1 or 2)
                {
                    ch = (char)1; // stay in the menu
                    player2 = p == 2;
                    Alahuz(1, p == 1);
                    Alahuz(2, p == 2);
                }
            }
            else if (ch == (char)27)
            {
                p = 0;
                break;
            }
            Smiley(k[1, 1]);
        } while (ch != '\r');
        SetTimer(null);
        Data.Players = player2 ? 2 : 1;
        Data.MenuExitCode = p;
        Data.Done();
    }
}
