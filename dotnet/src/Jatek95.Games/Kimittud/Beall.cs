using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>BEALL.PAS ("beállítások", settings; orig/KIMITTUD, 1996).</summary>
/// <remarks>Every line has its own colour register (1..7, its value 11..13), and they fade by changing it.</remarks>
public sealed class Beall : KimittudProgram
{
    public static Task Run(Machine m) => new Beall(m).Main();

    static readonly Text[] szoveg =
    [
        new("", ""), new("Hang:", "Sound:"), new("Zene:", "Music:"), new("Hangminőség:", "Quality:"),
        new("Billentyűzet1", "Keyboard 1"), new("Billentyűzet2", "Keyboard 2"), new("", ""), new("VÉGE", "DONE"),
    ];

    static readonly Text[] ksz =
    [
        new("", ""), new("Fel:", "Up:"), new("Le:", "Down:"), new("Ballra:", "Left:"), new("Jobbra:", "Right:"),
        new("Fordulás:", "U-turn:"),
    ];

    // Colours: a line and the chosen line, a value and the chosen value, and the same when they cannot be used.
    readonly record struct RgbTip(int R, int G, int B);
    static readonly RgbTip sz1 = new(0, 16, 62), sz2 = new(0, 47, 62), sz3 = new(0, 30, 16), sz4 = new(0, 62, 47),
        sz5 = new(0, 5, 45), sz6 = new(0, 15, 5);

    static readonly (int Min, int Max)[] mm = [(0, 0), (0, 2), (0, 1), (1, 5)];

    readonly int[] szX; // where the values are
    readonly int[] e = new int[4]; // [1..3]: sound, music, quality
    readonly Kiiro kiiro;
    readonly KeyInt keyint;
    MyImage p = null!;
    int pp;
    bool kussol; // "shuts up": without sound there is no music either

    Beall(Machine m) : base(m)
    {
        keyint = new KeyInt(m);
        szX = English ? [0, 138, 138, 138] : [0, 125, 125, 175];
        kiiro = new Kiiro(Mg, G, [.. MyImage.ReadAll(Mg.Betolt("BETU.DAT"))]);
    }

    string S(int i) => (i switch
    {
        1 => Filer.SoundNames[e[1]],
        2 => Filer.MusicNames[e[2]],
        _ => Filer.QualityNames[e[3]],
    }).In(M.Language);

    static int Round(double v) => (int)Math.Round(v, MidpointRounding.AwayFromZero);

    void SetPal(int c, RgbTip sz) => Mg.SetRgbPal(c, sz.R, sz.G, sz.B);

    /// <summary>A colour at some percent of its brightness.</summary>
    void SetPal(int c, RgbTip sz, int szazalek) =>
        Mg.SetRgbPal(c, Round(szazalek * sz.R / 100.0), Round(szazalek * sz.G / 100.0), Round(szazalek * sz.B / 100.0));

    /// <summary>A colour on the way from one to another (100: still the first one).</summary>
    void SetPal(int c, RgbTip to, RgbTip from, int i) => Mg.SetRgbPal(c,
        to.R + Round(i * (from.R - to.R) / 100.0),
        to.G + Round(i * (from.G - to.G) / 100.0),
        to.B + Round(i * (from.B - to.B) / 100.0));

    /// <summary>A text in the colour of a register: a bar, with black around the letters.</summary>
    void Kiir(int x, int y, string s, int szin)
    {
        G.SetFillStyle(1, szin);
        G.Bar(x, y, x + kiiro.GetTextLen(s) - 1, y + 11);
        kiiro.MOutTextXY(x, y, s, 14);
    }

    async Task SetKey(byte[] k)
    {
        // "Taken": the keys that have a role in the game. 0: no key yet.
        var foglalt = new HashSet<int>
        {
            0, 1, KeyInt.PKey, KeyInt.MKey, KeyInt.GPlus, KeyInt.GMinus, KeyInt.PgDn, KeyInt.PgUp, KeyInt.ShLeft,
        };
        int[] konv = [0, 2, 4, 3, 1, 5];
        for (int a = 100; a >= 0; a--)
        {
            for (int b = 1; b <= 7; b++) SetPal(b, b == 2 && kussol ? sz5 : sz1, a);
            SetPal(pp, sz2, a);
            for (int b = 1; b <= 7; b++) SetPal(b + 10, b == 2 && kussol ? sz6 : sz3, a);
            await Delay(2);
        }
        await Delay(40);
        G.SetFillStyle(1, 0);
        G.Bar(60, 45, 280, 160);
        Mg.SetRgbPal(7, 0, 0, 0);
        await Delay(40);
        Kiir(81, 45 + 14, T("Irányítóbillenyűk", "Control keys"), 7);
        for (int i = 0; i <= 100; i++)
        {
            SetPal(7, sz2, i);
            await Delay(3);
        }
        for (int a = 1; a <= 5; a++) Mg.SetRgbPal(a, 0, 0, 0);
        // (and "for a:=21 to 15 do SetRGBPal(a,0,0,0)", which does nothing)
        await Delay(40);
        keyint.InitKey();
        for (int a = 1; a <= 5; a++)
        {
            int b = k[konv[a] - 1], y = 45 + 28 + a * 14;
            string ms = "[" + Filer.KeyNames[b] + "]";
            Kiir(70 + 81, y, ms, a + 20);
            Kiir(81, y, ksz[a].In(M.Language), a);
            for (int i = 0; i <= 100; i++)
            {
                SetPal(a, sz1, i);
                SetPal(a + 20, sz3, i);
                await Delay(3);
            }
            do await M.Clock.Poll(); while (foglalt.Contains(keyint.LastKey));
            for (int i = 100; i >= 0; i--)
            {
                SetPal(a + 20, sz3, i);
                await Delay(2);
            }
            await Delay(40);
            G.SetFillStyle(0, 0);
            G.Bar(70 + 81, y, 70 + 81 + kiiro.GetTextLen(ms) - 1, y + 11);
            b = keyint.LastKey;
            foglalt.Add(b);
            k[konv[a] - 1] = (byte)b;
            Kiir(70 + 81, y, Filer.KeyNames[b], a + 20);
            for (int i = 0; i <= 100; i++)
            {
                SetPal(a + 20, sz3, i);
                await Delay(4);
            }
            await Delay(40);
            do await M.Clock.Poll(); while (keyint.Key[b]);
            keyint.LastKey = 0;
        }
        keyint.EndKey();
        for (int a = 100; a >= 0; a--)
        {
            for (int b = 1; b <= 5; b++) SetPal(b, sz1, a);
            SetPal(7, sz2, a);
            for (int b = 1; b <= 5; b++) SetPal(b + 20, sz3, a);
            await Delay(2);
        }
        await Delay(40);
        ClearKeys();
    }

    /// <summary>The next or the previous value of the chosen line. (The same lines twice in the original.)</summary>
    async Task Valt(bool fel)
    {
        var (min, max) = mm[pp];
        if (fel) e[pp] = e[pp] < max ? e[pp] + 1 : min;
        else e[pp] = e[pp] > min ? e[pp] - 1 : max;
        for (int i = 100; i >= 0; i--)
        {
            SetPal(pp + 10, sz4, i);
            await Delay(5);
        }
        await Delay(40);
        G.SetFillStyle(1, 0);
        G.Bar(szX[pp], 45 + pp * 14, 290, 55 + pp * 14 + 1);
        Kiir(szX[pp], 45 + pp * 14, S(pp), pp + 10);
        for (int i = 0; i <= 100; i++)
        {
            SetPal(pp + 10, sz4, i);
            await Delay(5);
        }
        if (pp == 1 && e[pp] == 0)
        {
            SetPal(2, sz5);
            SetPal(12, sz6);
            kussol = true;
        }
        if (pp == 1 && kussol && e[pp] != 0)
        {
            kussol = false;
            SetPal(2, sz1);
            SetPal(12, sz3);
        }
        await Delay(40);
    }

    /// <summary>The page itself (from the label <c>vissza</c>, "back").</summary>
    async Task Kirak()
    {
        Mg.PutMyImage(66, 60 + (pp - 1) * 14, p, true);
        for (int i = 1; i <= 7; i++) Mg.SetRgbPal(i, 0, 0, 0);
        for (int i = 11; i <= 13; i++) Mg.SetRgbPal(i, 0, 0, 0);
        await Delay(40);
        for (int i = 1; i <= 7; i++)
        {
            if (i == 6) continue;
            Kiir(81, 45 + i * 14, szoveg[i].In(M.Language), i);
            if (i < 4) Kiir(szX[i], 45 + i * 14, S(i), i + 10);
        }
        for (int i = 1; i <= 7; i++) SetPal(i, sz1);
        SetPal(pp, sz2);
        for (int i = 11; i <= 13; i++) SetPal(i, sz3);
        if (pp < 4) SetPal(pp + 10, sz4);
        if (kussol)
        {
            SetPal(2, sz5);
            SetPal(12, sz6);
        }
        await Delay(40);
    }

    async Task Main()
    {
        kussol = Data.Sound == Filer.Csend;
        e[1] = Data.Sound;
        e[2] = Data.Music;
        e[3] = Data.MusicQ;
        byte[] keys1 = Data.Keys1, keys2 = Data.Keys2;
        p = MyImage.ReadAll(Mg.Betolt("PIC.DAT")).ElementAt(13 - 1);
        G.InitGraph(Graph.SVGA256, 0);
        PcxView("BEALL.KPC");
        pp = 1;
        await Kirak();
        for (;;)
        {
            // Extended keys lose their 0 here, so H, P, I and Q work as well as Up, Down, PgUp and PgDn.
            char ch = char.ToUpperInvariant(await ReadKey());
            if (ch == '\0') ch = await ReadKey();
            int op = pp;
            switch (ch)
            {
                case (char)80: // down
                    pp = pp < 7 ? pp + 1 : 1;
                    if (pp == 6) pp++;
                    if (kussol && pp == 2) pp++;
                    break;
                case (char)72: // up
                    pp = pp > 1 ? pp - 1 : 7;
                    if (pp == 6) pp--;
                    if (kussol && pp == 2) pp--;
                    break;
                case (char)73: // PgUp
                    if (pp < 4) await Valt(true);
                    break;
                case ' ' or (char)81 or '\r': // PgDn
                    if (pp < 4)
                    {
                        await Valt(false);
                    }
                    else if (ch == '\r')
                    {
                        if (pp == 7)
                        {
                            Data.Sound = e[1];
                            Data.Music = e[2];
                            Data.MusicQ = e[3];
                            Data.Keys1 = keys1;
                            Data.Keys2 = keys2;
                            Data.Done();
                            return;
                        }
                        await SetKey(pp == 4 ? keys1 : keys2);
                        G.SetFillStyle(1, 0);
                        G.Bar(60, 45, 280, 160);
                        await Kirak();
                        continue;
                    }
                    break;
                case (char)27:
                    return; // nothing is saved
            }
            if (pp != op)
            {
                for (int i = 100; i >= 0; i--)
                {
                    SetPal(op, sz1, sz2, i);
                    SetPal(pp, sz2, sz1, i);
                    if (op < 4) SetPal(op + 10, sz3, sz4, i);
                    if (pp < 4) SetPal(pp + 10, sz4, sz3, i);
                    Mg.PutMyImage(66, 60 + (pp - 1) * 14 + Round(14 * i * (op - pp) / 100.0), p, true);
                    await Delay(2);
                }
                await Delay(40);
            }
            ClearKeys();
        }
    }
}
