using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>
/// GAME7.PAS (orig/KIMITTUD, 1996), the last version of the game, which is GAME.PRG: two worms of the
/// computer hunt the one or two worms of the players, among presents that help or harm.
/// </summary>
/// <remarks>
/// Worms: 1 and 2 are the computer's, 3 is the first player's, 4 is the second player's. On the board
/// (<see cref="tabla"/>) 0 is empty, 1..4 is a part of a worm, 5..15 is a present and 100 is a wall.
/// </remarks>
public sealed class Game : KimittudProgram
{
    public static Task Run(Machine m) => new Game(m).Main();

    // --- AJANDEK.INC -------------------------------------------------------------

    const int MaxX = 32, MaxY = 17;
    const int KisKukacNo = 8;
    const int Fal = 100;
    const int MaxHossz = 250;

    // The time of a step for each worm, in ticks (see Var).
    static readonly int[] normalLepes = [0, 120, 120, 97, 97];

    // Where the worms start: head, body, tail.
    static readonly (int X, int Y)[][] alapPos =
    [
        [],
        [(0, 0), (4, 2), (3, 2), (2, 2)],
        [(0, 0), (4, 16), (3, 16), (2, 16)],
        [(0, 0), (29, 16), (30, 16), (31, 16)],
        [(0, 0), (29, 2), (30, 2), (31, 2)],
    ];

    // Directions: 1 right, 2 up, 3 left, 4 down; 0 is "turn back" and 5 is "no step".
    static readonly int[] dx = [0, 1, 0, -1, 0, 0], dy = [0, 0, -1, 0, 1, 0];

    const int Semmi = 65535; // "nothing": this present does not change it

    /// <summary>A present ("ajándék"): what it does to the worm that eats it.</summary>
    sealed record AjandekType(int Szam)
    {
        /// <summary>The writing at the bottom, and how many times it flashes.</summary>
        public MyImage? Szoveg { get; set; }
        public int Kiiras { get; init; } = 5;
        /// <summary>The new time of a step, or what to multiply it by, for <see cref="Szivas"/> ticks.</summary>
        public int Lepes { get; init; } = Semmi;
        public decimal LepesSz { get; init; } = -1;
        public int Szivas { get; init; } = Semmi;
        /// <summary>Changes of length, lives and points.</summary>
        public int DHossz { get; init; }
        public int DElet { get; init; }
        public int DPont { get; init; } = 100;
        public MyImage Kep { get; set; } = null!;
        public Action<int>? EgyebProc { get; init; }
        public MusicType Music { get; set; } = MusicType.Nincs;
    }

    readonly AjandekType[] ajandek; // [5..15]

    AjandekType[] MakeAjandek() =>
    [
        null!, null!, null!, null!, null!,
        new(5) { LepesSz = 2.1m, Szivas = 6000 }, // cheese
        new(6) { DHossz = 1 }, // apple
        new(7) { LepesSz = 0.7m, DHossz = -1 }, // egg
        new(8) { Lepes = 65534, Szivas = 2000 }, // snow
        new(9) { EgyebProc = Spree }, // spray
        new(10) { DElet = 1 }, // new life
        new(11) { DElet = -1 }, // fire
        new(12) { Lepes = 65534, Szivas = 1000, EgyebProc = Kod }, // fog
        new(13) { LepesSz = 0.47m, Szivas = 6000 }, // Fabulon
        new(14) { Kiiras = 3, Lepes = 0, Szivas = 1000 }, // soup
        new(15) { Kiiras = 3, DPont = 10000 }, // "ten thousand again"
    ];

    // --- the variables -------------------------------------------------------------

    /// <summary>A "small worm": one of the 8 caterpillars that crawl along the bottom.</summary>
    sealed class TKisKukac(Game g)
    {
        int kx, ky, ki, kTimer, kMode, kMax;

        public void Init(int ax, int ay)
        {
            (kx, ky) = (ax, ay);
            ki = 1 + g.Random(7);
            kTimer = 0;
            kMode = 0;
            kMax = 20 + g.Random(60);
        }

        public void Leptet()
        {
            if (kTimer < 65000) kTimer++;
        }

        public void Kirak() => g.Mg.PutMyImage(kx, ky - ki, g.kisKep[ki + 2], false);

        public void Mozg()
        {
            if (kTimer < kMax) return;
            g.Valt();
            if (kMode == 0) // gets longer, to the right
            {
                if (ki == 7)
                {
                    ki = 6;
                    kMode = 1;
                }
                else
                {
                    ki++;
                    kx = kx < 295 ? kx + 1 : 0;
                }
            }
            else // pulls itself together
            {
                if (ki == 2)
                {
                    ki = 1;
                    kMode = 0;
                }
                else
                {
                    ki--;
                }
            }
            kTimer = 0;
            kMax = Math.Max(5, kMax + g.Random(13) - 6);
        }
    }

    readonly KeyInt keyint;
    readonly byte[][] keys = new byte[5][]; // [3..4]
    CountLej? country;

    // The four sound effects that can be heard at the same time.
    readonly MusicType[] musicP = [.. Enumerable.Repeat(MusicType.Nincs, 5)]; // [1..4]
    readonly int[] musicCount = new int[5]; // samples that are left
    readonly MusicType[] plusMusic = [.. Enumerable.Repeat(MusicType.Nincs, 4)]; // silence, start, end, "aaaa"

    int bonusNo; // number of ten thousands on the board
    readonly int[] kukacTimer = new int[5], szivasTimer = new int[5], szivasMax = new int[5], lepesTime = new int[5];
    readonly bool[] szivas = new bool[5]; // slowed, frozen or sped up for some time
    int maxAjandek, ajandekTimer;
    readonly int[] kElet = new int[5], koElet = new int[5]; // lives, and what the screen shows
    readonly int[] kPont = new int[5], koPont = new int[5]; // points
    ushort timer;
    int kiirasTimer, kiiras, musicTimer;
    bool paused, kezdes, kezdes2;
    MyImage kiirt = null!;
    readonly byte[,] tabla = new byte[MaxX + 1, MaxY + 1];
    readonly MyImage[] kisKep = new MyImage[12]; // [1..11]
    readonly MyImage[,] kKep = new MyImage[5, 5]; // [1..4, 1..4]: head, body, dead head, dead body
    readonly (int X, int Y)[,] kPos = new (int, int)[5, MaxHossz + 1];
    readonly int[] kHossz = new int[5];
    MyImage hatter = null!;
    bool valtott; // the bottom line has changed
    readonly byte[] alsoCsik = new byte[13 * MGraph.Sorhossz]; // "bottom strip", drawn here first
    bool player2;
    readonly TKisKukac[] kisKukac = new TKisKukac[KisKukacNo + 1];

    Game(Machine m) : base(m)
    {
        keyint = new KeyInt(m);
        ajandek = MakeAjandek();
    }

    bool[] Key => keyint.Key;

    bool VanZene => country is not null; // DataMusic > 0

    // --- time and sound --------------------------------------------------------------

    /// <summary>
    /// The time that passes in one round of the loops, which never wait in the original. All the
    /// counters of the game step together, at every 18th interrupt (614 times a second), so nothing can
    /// happen between two steps.
    /// </summary>
    Task Var() => Crt.Delay(18 * 1000 / MTime.RealHz(SampleHz));

    void SetMusic(MusicType music, int ma)
    {
        int a = ma;
        if (ma == 0)
        {
            // A free one, or the one that ends first.
            a = Array.FindIndex(musicCount, 1, c => c == 0);
            if (a < 0)
            {
                a = 1;
                for (int i = 2; i <= 4; i++)
                    if (musicCount[i] < musicCount[a]) a = i;
            }
        }
        musicP[a] = music;
        musicCount[a] = music.MusicLen;
    }

    void KisKukacLeptet()
    {
        for (int a = 1; a <= KisKukacNo; a++) kisKukac[a].Leptet();
        if (bonusNo > 0 && timer % 25 == 0) Mg.SetRgbPal(Crt.Brown, Random(64), Random(64), Random(64));
    }

    /// <summary>
    /// The timer interrupt ("clock"), 11 thousand times a second: mixes a sample from the music and the
    /// effects, and at every 18th time it steps the counters. (Assembly in the original.)
    /// </summary>
    void Ora()
    {
        int sum = 0, db = 0;
        if (country is { Stopped: false })
        {
            sum = country.GetNextSound();
            db = 1;
        }
        if (Data.Sound != Filer.Csend)
        {
            for (int a = 1; a <= 4; a++)
            {
                if (musicCount[a] == 0) continue;
                sum += musicP[a].Samples[^musicCount[a]];
                db++;
                musicCount[a]--;
            }
            if (db > 0) SoundOut((byte)(sum / db));
        }
        if (++musicTimer < 18) return;
        musicTimer = 0;
        timer++;
        if (kiiras != 0) kiirasTimer++;
        KisKukacLeptet();
        for (int a = 1; a <= 4; a++)
            if (kukacTimer[a] < 65535) kukacTimer[a]++;
        if (paused) return;
        ajandekTimer++;
        for (int a = 1; a <= 4; a++) szivasTimer[a] = szivasTimer[a] + 1 & 0xffff;
    }

    // --- drawing ---------------------------------------------------------------------

    /// <summary>The bottom strip will be drawn again, from an empty one.</summary>
    void Valt()
    {
        if (valtott) return;
        valtott = true;
        Mg.OutputScreen = alsoCsik;
        Array.Clear(alsoCsik);
    }

    void AlsoCsikKirak()
    {
        for (int i = 1; i <= KisKukacNo; i++) kisKukac[i].Kirak();
        Kiir();
        valtott = false;
        alsoCsik.CopyTo(Mg.Kep, MGraph.Sorhossz * 188);
        Mg.KepValtozott();
        Mg.OutputScreen = null;
    }

    /// <summary>The writing at the bottom, which flashes.</summary>
    void Kiir()
    {
        if (kiiras == 0) return;
        if (kiiras % 2 == 0) Mg.SetRgbPal(248, 19, 0, 0);
        else Mg.SetRgbPal(248, 63, 10, 10);
        Mg.PutMyImage(160 - kiirt.Sx / 2, 0, kiirt, false);
    }

    /// <summary>"Has to be written": the next flash.</summary>
    void KellKiiras()
    {
        if (kiiras == 0 || kiirasTimer < 400) return;
        Valt();
        kiiras--;
        if (kiiras == 0) Mg.SetRgbPal(248, 63, 10, 10);
        kiirasTimer = 0;
    }

    void Kiirat(MyImage szoveg, int villanas)
    {
        kiirt = szoveg;
        kiiras = villanas;
        kiirasTimer = 0;
    }

    static string Get8Char(int i) => i.ToString("00000000", System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Points and lives, if they have changed.</summary>
    void InfoLine(bool mind)
    {
        G.SetColor(69);
        G.SetFillStyle(1, 0);
        InfoLine(mind, 3);
        if (player2) InfoLine(mind, 4);
    }

    void InfoLine(bool mind, int k)
    {
        bool bal = k == 3; // player 1 is on the left
        if (mind || koPont[k] != kPont[k])
        {
            G.SetTextJustify(bal ? Graph.LeftText : Graph.RightText, Graph.TopText);
            G.Bar(bal ? 60 : 190, 170, bal ? 130 : 260, 180);
            G.OutTextXY(bal ? 60 : 258, 172, Get8Char(kPont[k]));
            koPont[k] = kPont[k];
        }
        if (!mind && koElet[k] == kElet[k]) return;
        if (mind) koElet[k] = 0;
        int X(int i) => bal ? (i - 1) * 10 + 60 : 248 - (i - 1) * 10;
        for (int i = koElet[k] + 1; i <= kElet[k]; i++) Mg.PutMyImage(X(i), 179, ajandek[10].Kep, true);
        for (int i = kElet[k] + 1; i <= koElet[k]; i++) Mg.PutMyImage(X(i), 179, hatter, true);
        koElet[k] = kElet[k];
    }

    void Mezo((int X, int Y) hely, MyImage kep, bool mind = true) =>
        Mg.PutMyImage((hely.X - 1) * 10, (hely.Y - 1) * 10, kep, mind);

    void PutKukac(int k)
    {
        Mezo(kPos[k, 1], kKep[k, 1]);
        for (int i = 2; i <= kHossz[k]; i++) Mezo(kPos[k, i], kKep[k, 2]);
    }

    void MoveKukac(int k, (int X, int Y) o)
    {
        Mezo(o, hatter);
        Mezo(kPos[k, 1], kKep[k, 1], false); // on what was there
        if (kHossz[k] > 1) Mezo(kPos[k, 2], kKep[k, 2]);
    }

    /// <summary>"Reverse": the head and the tail change places.</summary>
    void RukvercKukac(int k)
    {
        Mezo(kPos[k, 1], kKep[k, 1]);
        Mezo(kPos[k, kHossz[k]], kKep[k, 2]);
    }

    /// <summary>"Kicks the bucket": a part of a worm that is dead now. It becomes an apple (6).</summary>
    void Kinyul(int k, (int X, int Y) hely, int p) =>
        Mg.PutMyImage((hely.X - 1) * 10 + 1, (hely.Y - 1) * 10 + 1, kKep[k, p == 1 ? 3 : 4], true);

    // --- the worms -------------------------------------------------------------------

    /// <summary>"Good direction": no wall there, and nothing of the worm itself (or of the computer's other worm).</summary>
    bool JoIrany(int k, int ir)
    {
        if (ir == 0) return true;
        int t = tabla[kPos[k, 1].X + dx[ir], kPos[k, 1].Y + dy[ir]];
        return t != Fal && t != k && !(k <= 2 && t is (1 or 2));
    }

    /// <summary>"The worm goes": one step.</summary>
    async Task KukacMegy(int k, int ir)
    {
        if (ir == 5) return;
        if (ir == 0)
        {
            for (int n = 1; n <= kHossz[k] / 2; n++)
                (kPos[k, n], kPos[k, kHossz[k] - n + 1]) = (kPos[k, kHossz[k] - n + 1], kPos[k, n]);
            RukvercKukac(k);
            return;
        }
        var f = (X: kPos[k, 1].X + dx[ir], Y: kPos[k, 1].Y + dy[ir]);
        int r = tabla[f.X, f.Y];
        tabla[f.X, f.Y] = (byte)k;
        var o = kPos[k, kHossz[k]];
        tabla[o.X, o.Y] = 0;
        for (int n = kHossz[k] - 1; n >= 1; n--) kPos[k, n + 1] = kPos[k, n];
        kPos[k, 1] = f;
        MoveKukac(k, o);
        if (r == 0) return;
        // One thing can lead to another ("goto vissza", back): r is what happens to worm k next.
        while (r != 0) (k, r) = await Tortenik(k, f, r);
        InfoLine(false);
    }

    /// <summary>
    /// What happens to worm k when it steps on r. Gives back the worm and the thing that comes after this:
    /// 6 (the apple of a bitten part), 100 (death), or 0 when that was all.
    /// </summary>
    async Task<(int K, int R)> Tortenik(int k, (int X, int Y) f, int r)
    {
        switch (r)
        {
            case >= 1 and <= 4: // another worm
                if (kPos[r, 1] == f)
                {
                    // Its head: that worm dies.
                    kPont[k] += 500;
                    Kiirat(kisKep[10], 1);
                    if (Random(30) == 0 && k > 2)
                    {
                        kElet[k]++;
                        Kiirat(ajandek[10].Szoveg!, 3);
                        SetMusic(ajandek[10].Music, 0);
                        SetMusic(ajandek[10].Music, 0);
                    }
                    return (r, 100);
                }
                // Its body: the rest falls off, and becomes apples.
                int i = 2;
                while (i < kHossz[r] && kPos[r, i] != f) i++;
                for (int j = i + 1; j <= kHossz[r]; j++) tabla[kPos[r, j].X, kPos[r, j].Y] = 6;
                for (int j = i + 1; j <= kHossz[r]; j++) Kinyul(r, kPos[r, j], 2);
                kHossz[r] = i - 1;
                return (k, 6);
            case >= 5 and <= 15:
                return Megeszi(k, f, r);
            case 100:
                await Meghal(k);
                return (k, 0);
            default:
                return (k, 0);
        }
    }

    /// <summary>The worm eats a present.</summary>
    (int K, int R) Megeszi(int k, (int X, int Y) f, int r)
    {
        var a = ajandek[r];
        if (r == 15) bonusNo--;
        if (a.Music.MusicLen != 0) SetMusic(a.Music, 0);
        if (a.Szoveg is not null)
        {
            Kiirat(a.Szoveg, a.Kiiras);
            if (k < 2 && r is (10 or 15)) kiiras = 0;
        }
        kPont[k] += a.DPont;
        if (a.Lepes != Semmi) lepesTime[k] = a.Lepes;
        if (a.LepesSz != -1) lepesTime[k] = (int)Math.Round(lepesTime[k] * a.LepesSz, MidpointRounding.AwayFromZero) & 0xffff;
        if (a.Szivas != Semmi)
        {
            szivas[k] = true;
            szivasMax[k] = a.Szivas;
            szivasTimer[k] = 0;
        }
        int hossz = kHossz[k] + a.DHossz;
        if (a.DHossz > 0)
        {
            // (The original has no limit: a longer worm would continue in the memory of the next one.)
            hossz = Math.Min(hossz, MaxHossz);
            for (int i = kHossz[k] + 1; i <= hossz; i++) kPos[k, i] = kPos[k, i - 1];
        }
        if (a.DHossz < 0)
        {
            if (hossz <= 1)
            {
                // Too short: only a head is left of it.
                tabla[f.X, f.Y] = 6;
                Kinyul(k, f, 1);
                return (k, 100);
            }
            for (int i = kHossz[k]; i >= hossz + 1; i--) tabla[kPos[k, i].X, kPos[k, i].Y] = 6;
            for (int i = kHossz[k]; i >= hossz + 1; i--) Kinyul(k, kPos[k, i], i);
        }
        kHossz[k] = hossz;
        if (a.DElet > 0) kElet[k] += a.DElet;
        if (a.DElet < 0)
        {
            kElet[k] += a.DElet + 1; // the death takes one
            tabla[f.X, f.Y] = 6;
            Kinyul(k, f, 1);
            return (k, 100);
        }
        a.EgyebProc?.Invoke(k);
        return (k, 0);
    }

    /// <summary>The worm dies: it becomes apples, and starts again in a corner. Without a life this is the end.</summary>
    async Task Meghal(int k)
    {
        SetMusic(plusMusic[3], 0);
        if (k > 2 && kElet[k] <= 0) await Vege();
        if (kElet[k] > 0) kElet[k]--;
        // A corner without a worm, if it finds one.
        bool Szabad(int n) => alapPos[n].Skip(1).All(p => tabla[p.X, p.Y] is not (>= 1 and <= 4));
        int i, proba = 0;
        do
        {
            i = Random(4) + 1;
            proba++;
        } while (!Szabad(i) && proba <= 50);
        for (int j = 2; j <= kHossz[k]; j++) tabla[kPos[k, j].X, kPos[k, j].Y] = 6;
        for (int j = 2; j <= kHossz[k]; j++) Kinyul(k, kPos[k, j], 2);
        kHossz[k] = 3;
        for (int j = 1; j <= 3; j++)
        {
            kPos[k, j] = alapPos[i][j];
            tabla[kPos[k, j].X, kPos[k, j].Y] = (byte)k;
        }
        lepesTime[k] = normalLepes[k];
        szivas[k] = false;
        PutKukac(k);
    }

    /// <summary>"Put out a present", on an empty field.</summary>
    void AjandekKirak(int i)
    {
        int x, y, l = 0;
        do
        {
            x = Random(MaxX) + 1;
            y = Random(MaxY) + 1;
            if (++l >= 10000) return;
        } while (tabla[x, y] != 0);
        tabla[x, y] = (byte)ajandek[i].Szam;
        if (i == 15) bonusNo++;
        Mezo((x, y), ajandek[i].Kep);
    }

    /// <summary>The spray: 15 pieces of fog.</summary>
    void Spree(int kukac)
    {
        for (int i = 1; i <= 15; i++) AjandekKirak(12);
    }

    /// <summary>Fog holds up the players only for half the time.</summary>
    void Kod(int kukac)
    {
        if (kukac > 2) szivasMax[kukac] = 500;
    }

    /// <summary>The direction of a computer worm: towards the nearest part of a player, in a straight line.</summary>
    int GetGepKukacIrany(int k)
    {
        int max = 2000, irany = 0;
        for (int m = 3; m <= (player2 ? 4 : 3); m++)
            for (int i = 1; i <= kHossz[m]; i++)
                for (int j = 1; j <= 4; j++)
                {
                    if (!JoIrany(k, j)) continue;
                    int tx = kPos[k, 1].X + dx[j] - kPos[m, i].X, ty = kPos[k, 1].Y + dy[j] - kPos[m, i].Y;
                    int t = tx * tx + ty * ty;
                    if (t > max) continue;
                    irany = j;
                    max = t;
                }
        kukacTimer[k] = 0;
        return irany;
    }

    async Task<int> GetPlayerIrany(int k)
    {
        if (Key[keys[k][4]])
        {
            // Turn back. The time stops until the key is up.
            paused = true;
            await Felenged(keys[k][4]);
            paused = false;
            kukacTimer[k] = 0;
            return 0;
        }
        for (int i = 1; i <= 4; i++)
            if (Key[keys[k][i - 1]] && JoIrany(k, i))
            {
                kukacTimer[k] = 0;
                return i;
            }
        return 5;
    }

    // --- the program -----------------------------------------------------------------

    /// <summary><c>repeat until not Key[k]</c>: wait until the key is up.</summary>
    async Task Felenged(int k)
    {
        do await Var(); while (Key[k]);
    }

    async Task KeyProc()
    {
        if (country is not null)
        {
            (int Key, Action Proc)[] zene =
            [
                (KeyInt.MKey, country.Mute), (KeyInt.GPlus, country.IncVolume), (KeyInt.GMinus, country.DecVolume),
                (KeyInt.PgUp, country.IncQuality), (KeyInt.PgDn, country.DecQuality),
            ];
            foreach (var (k, proc) in zene)
            {
                if (!Key[k]) continue;
                bool pot = paused;
                paused = true;
                proc();
                await Felenged(k);
                paused = pot;
            }
        }
        if (!Key[KeyInt.PKey]) return;
        if (paused)
        {
            await Felenged(KeyInt.PKey);
            if (kezdes) kezdes = false;
            else paused = false;
        }
        else
        {
            paused = true;
            await Felenged(KeyInt.PKey);
        }
    }

    void InitPictures()
    {
        G.InitGraph(Graph.SVGA256, 0);
        for (int i = 0; i <= 255; i++) Mg.SetRgbPal(i, 0, 0, 0);

        // The board.
        var sorok = System.Text.Encoding.ASCII.GetString(Mg.Betolt("TABLA.DAT")).Split('\n');
        for (int y = 1; y <= MaxY; y++)
            for (int x = 1; x <= MaxX; x++)
                if (sorok[y - 1][x * 2 - 1] == '#') tabla[x, y] = Fal;

        // The pictures, in the order of the file.
        var kepek = new Queue<MyImage>(Kepek("PIC.DAT"));
        var fal = kepek.Dequeue();
        hatter = kepek.Dequeue();
        for (int x = 1; x <= MaxX; x++)
            for (int y = 1; y <= MaxY; y++)
                if (tabla[x, y] == Fal) Mezo((x, y), fal);
        kisKep[1] = kepek.Dequeue();
        kisKep[2] = kepek.Dequeue();
        for (int i = 1; i <= 4; i++)
            for (int j = 1; j <= 4; j++) kKep[i, j] = kepek.Dequeue();
        for (int i = 5; i <= 15; i++) ajandek[i].Kep = kepek.Dequeue();
        for (int i = 3; i <= 9; i++) kisKep[i] = kepek.Dequeue();
        Mg.OutputScreen = alsoCsik;
        AlsoCsikKirak();
        foreach (int i in (int[])[5, 14, 13, 11, 10]) ajandek[i].Szoveg = kepek.Dequeue();
        kisKep[10] = kepek.Dequeue();
        ajandek[15].Szoveg = kepek.Dequeue();
        kisKep[11] = kepek.Dequeue();

        // The information at the bottom.
        G.SetColor(58);
        Mg.PutMyImage(0, 172, kisKep[1], false);
        G.SetTextJustify(Graph.LeftText, Graph.TopText);
        G.OutTextXY(20, 172, T("pont:", "pts:"));
        G.OutTextXY(20, 181, T("élet:", "life:"));
        if (player2)
        {
            Mg.PutMyImage(304, 172, kisKep[2], false);
            G.SetTextJustify(Graph.RightText, Graph.TopText);
            G.OutTextXY(300, 172, T(":pont", ":pts"));
            G.OutTextXY(300, 181, T(":élet", ":life"));
        }
        Mg.SetRgbPal(248, 63, 10, 10);
        InfoLine(true);

        for (int k = 1; k <= (player2 ? 4 : 3); k++) PutKukac(k);
        Mg.LoadPalette("KIMITTUD.PAL");
    }

    void InitMusic()
    {
        if (Data.Sound == Filer.Csend)
        {
            kezdes = false;
            paused = false;
            return;
        }
        var sfx = MMusic.ReadAll(Mg.Betolt("KIMITTUD.SFX"));
        plusMusic[1] = sfx[0]; // "KEZD(Count)", start
        plusMusic[2] = sfx[1]; // "VEGE(Baby)", end
        ajandek[6].Music = sfx[2]; // "BARMI(Cluck)", anything
        ajandek[15].Music = sfx[3]; // "MEGINTIZEZER"
        ajandek[14].Music = sfx[4]; // "FEKLEV(MeepMeep)", black soup
        ajandek[7].Music = ajandek[13].Music = sfx[5]; // "JOPONT(Hi)", good point
        ajandek[8].Music = ajandek[12].Music = ajandek[9].Music = sfx[6]; // "FAGYI(Open)", ice cream
        ajandek[10].Music = sfx[7]; // "EXTRALIFE(Sfx4)"
        plusMusic[3] = sfx[8]; // "KINYUL(Aaaa)"
        ajandek[5].Music = sfx[9]; // "SAAAJT", cheese
        SetMusic(plusMusic[1], 1);
    }

    void Start()
    {
        InitSound();
        Data.ExitCode = 0;
        Array.Fill(kHossz, 3);
        Array.Fill(kElet, 3);
        Randomize();
        musicTimer = 1;
        paused = true;
        kezdes = true;
        keys[3] = Data.Keys1;
        keys[4] = Data.Keys2;
        player2 = Data.Players == 2;
        normalLepes.CopyTo(lepesTime, 0);
        maxAjandek = 7000;
        for (int i = 1; i <= KisKukacNo; i++)
        {
            kisKukac[i] = new TKisKukac(this);
            kisKukac[i].Init(i * 30, 7);
        }
        for (int i = 1; i <= 4; i++)
            for (int j = 1; j <= 3; j++) kPos[i, j] = alapPos[i][j];
        InitPictures();
        for (int i = 1; i <= (player2 ? 4 : 3); i++)
            for (int j = 1; j <= 3; j++) tabla[kPos[i, j].X, kPos[i, j].Y] = (byte)i;
        if (Data.Sound != Filer.Csend && Data.Music > 0)
        {
            country = new CountLej(Mg.Betolt("COUNTRY.MOD")) { ModVolumeMax = Data.MusicVol };
            country.SetQuality(Data.MusicQ);
        }
        kezdes2 = VanZene;
        MTime.SetTimerHz(M, SampleHz, Ora);
        InitMusic();
        keyint.InitKey();
    }

    /// <summary>"End": game over. The program stops here.</summary>
    async Task Vege()
    {
        Mg.PutMyImage(160 - kisKep[11].Sx / 2, 188, kisKep[11], false);
        keyint.EndKey();
        if (country is not null)
        {
            country.Stop();
            Data.MusicQ = country.MusicQuality;
            Data.MusicVol = country.ModVolumeMax;
        }
        SetMusic(plusMusic[2], 1);
        do await Var(); while (musicCount[1] > plusMusic[2].MusicLen - 7000 && Data.Sound != Filer.Csend);
        for (int a = 2; a <= 4; a++) SetMusic(MusicType.Nincs, a);
        ClearKeys();
        do await Var(); while (!await KeyPressed() && musicCount[1] != 0 && Data.Sound != Filer.Csend);
        SetMusic(MusicType.Nincs, 1);
        ClearKeys();
        MTime.SetDefaultTimer(M);
        Data.Pont1 = kPont[3];
        Data.Pont2 = kPont[4];
        Data.Done();
        Halt();
    }

    async Task Main()
    {
        Start();
        var mk = new List<int>();
        do
        {
            await Var();
            for (int i = 1; i <= KisKukacNo; i++) kisKukac[i].Mozg();
            KellKiiras();
            if (valtott) AlsoCsikKirak();
            if (ajandekTimer >= maxAjandek)
            {
                maxAjandek = Random(11000) + 100;
                ajandekTimer = 0;
                int mi = Random(11) + 5;
                if (mi == 15 && Random(3) != 0) mi = Random(11) + 5;
                AjandekKirak(mi);
            }
            for (int i = 1; i <= 4; i++)
                if (szivas[i] && szivasTimer[i] >= szivasMax[i])
                {
                    lepesTime[i] = normalLepes[i];
                    szivas[i] = false;
                }
            // The worms whose time has come step in a random order.
            mk.Clear();
            for (int i = 1; i <= (player2 ? 4 : 3); i++)
                if (kukacTimer[i] >= lepesTime[i]) mk.Add(i);
            while (mk.Count > 0 && !paused)
            {
                int mp = Random(mk.Count), k = mk[mp];
                await KukacMegy(k, k < 3 ? GetGepKukacIrany(k) : await GetPlayerIrany(k));
                mk.RemoveAt(mp);
            }
            if (kezdes && musicCount[1] <= plusMusic[1].MusicLen - 6000)
            {
                paused = false;
                kezdes = false;
            }
            if (kezdes2 && timer >= 1100)
            {
                country?.Play();
                kezdes2 = false;
            }
            await KeyProc();
        } while (!Key[KeyInt.Esc]);
        Data.ExitCode = 1;
        await Vege();
    }
}
