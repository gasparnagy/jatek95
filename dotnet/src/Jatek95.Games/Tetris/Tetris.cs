using System.Buffers.Binary;
using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Tetris;

/// <summary>A line of the top 10: <c>dattype = record name: string[6]; score: longint; end;</c>, both encoded.</summary>
public readonly record struct Dat(string Name, int Score);

public sealed class DatCodec : IRecordCodec<Dat>
{
    public static readonly DatCodec Instance = new();

    public int Size => 11;

    public void Encode(Dat v, Span<byte> output)
    {
        var name = Pascal.Short(v.Name, 6);
        output[0] = (byte)name.Length;
        for (int i = 0; i < name.Length; i++) output[1 + i] = Cwi2.ToByte(name[i]);
        BinaryPrimitives.WriteInt32LittleEndian(output[7..], v.Score);
    }

    public Dat Decode(ReadOnlySpan<byte> b)
    {
        var name = new char[Math.Min((int)b[0], 6)];
        for (int i = 0; i < name.Length; i++) name[i] = Cwi2.Chr(b[1 + i]);
        return new Dat(new string(name), BinaryPrimitives.ReadInt32LittleEndian(b[7..]));
    }
}

/// <summary>TETRIS.PAS (orig/TETRIS/TETRIS.PAS, 1995).</summary>
/// <remarks>All its texts are in English in the original too, so there is nothing to translate.</remarks>
public sealed class Tetris : PascalProgram
{
    public static Task Run(Machine m) => new Tetris(m).Main();

    const bool Bal = true, Jobb = false;

    // Some of the drawing has no Delay in the original: it was as fast as the PC could draw. These are
    // estimates for a 486, from the number of machine instructions.
    /// <summary>"Game over" slides down by 2 lines.</summary>
    const int GameOverIdo = 25;
    /// <summary>A full board above a completed row moves down by 1 line (a lower one is faster).</summary>
    const double SorIdo = 10;

    static readonly int[] PontErtek = [0, 18, 18, 20, 20, 15, 17, 19]; // points for a piece
    static readonly (int X, int Y)[] hely = [(0, 0), (0, 1), (2, 1), (1, 2), (1, 2), (0, 1), (0, 0), (1, 2)]; // place in NEXT

    readonly Graph g;
    readonly MGraph mg;
    readonly KeyInt keyint;

    int maxTime = 10; // timer ticks for a step down
    readonly char[,] tabla = new char[11, 17]; // [1..10, 1..16], 'X' is a brick
    readonly MyImage[,] alak = new MyImage[8, 5]; // the pictures of the 7 pieces in 4 positions
    readonly string[,][] form = new string[8, 5][]; // and their shapes
    int time, fordTime, tolTime;
    int oLine;
    int score;
    int level;
    MyImage ptabla = null!, gameower = null!;
    int next;

    Tetris(Machine m) : base(m)
    {
        g = new Graph(m);
        mg = new MGraph(m);
        keyint = new KeyInt(m);
    }

    bool[] Key => keyint.Key;

    /// <summary>One round of a loop that waits for a key or for the timer.</summary>
    Task Var() => M.Clock.Poll();

    /// <summary>Timer interrupt at the end: the colours of the "Game over" run around.</summary>
    void ColorInt()
    {
        var (r, gr, b) = mg.GetRgbPal(254);
        for (int i = 253; i >= 240; i--)
        {
            var c = mg.GetRgbPal(i);
            mg.SetRgbPal(i + 1, c.R, c.G, c.B);
        }
        mg.SetRgbPal(240, r, gr, b);
    }

    void TimerInt()
    {
        time++;
        if (fordTime > 0) fordTime--;
        if (tolTime > 0) tolTime--;
    }

    bool PauseKey => Key[29] && Key[69] || Key[KeyInt.PKey]; // the Pause key is Ctrl + Num Lock

    async Task Pause()
    {
        var ment = mg.GetMyImage(120, 80, 200, 120);
        g.SetFillStyle(1, 99);
        g.SetColor(109);
        g.Bar(120, 80, 200, 120);
        g.Rectangle(120, 80, 200, 120);
        g.Rectangle(123, 83, 197, 117);
        g.SetColor(141);
        g.SetTextJustify(Graph.CenterText, Graph.CenterText);
        g.OutTextXY(160, 100, "PAUSED");
        g.SetTextJustify(Graph.RightText, Graph.TopText);
        while (PauseKey) await Var();
        keyint.PressedKey();
        while (!keyint.PressedKey()) await Var();
        mg.PutMyImage(120, 80, ment, true);
        while (PauseKey) await Var();
    }

    /// <summary>"Error sound": a falling tone.</summary>
    async Task Hibahang()
    {
        for (int i = 1; i <= 20; i++)
        {
            Crt.Sound(440 - i * 20);
            await Delay(3);
        }
        NoSound();
    }

    /// <summary>"Lightning": the black background flashes three times.</summary>
    async Task Villam()
    {
        int r = 0, b = 0;
        switch (Random(3))
        {
            case 0: r = 26; b = 45; break;
            case 1: r = 26; break;
            case 2: b = 25; break;
        }
        for (int i = 1; i <= 3; i++)
        {
            mg.SetRgbPal(0, r + i * 5, 0, b + i * 5);
            await Hibahang();
            mg.SetRgbPal(0, 0, 0, 0);
            await Delay(30);
        }
    }

    /// <summary>
    /// "Tune", for an empty board. The original starts with <c>VILLAM; EXIT;</c>, so the tune and the
    /// colours that follow there are never played.
    /// </summary>
    Task Dallam() => Villam();

    /// <summary>"Flows up": the board fills up, and "Game over" comes down.</summary>
    async Task Felfoly()
    {
        for (int y = 190; y >= 10; y--)
        {
            Crt.Sound(1500 - y * 4);
            for (int x = 189; x <= 300; x++)
                if (mg.Kep[y * 320 + x] == 0) mg.Kep[y * 320 + x] = 226;
            mg.KepValtozott();
            await Delay(1);
        }
        NoSound();
        await Delay(300);
        SetTimer(ColorInt);
        var pot = mg.GetMyImage(120, 0, 200, 120);
        var scr = mg.Kep[..(320 * 200)];
        mg.OutputScreen = scr;
        for (int i = -20; i <= 40; i++)
        {
            mg.PutMyImage(120, 0, pot, true);
            mg.PutMyImage(122, i * 2, gameower, false);
            scr.CopyTo(mg.Kep, 0);
            mg.KepValtozott();
            await Delay(GameOverIdo);
        }
        mg.OutputScreen = null;
        await Delay(800);
        SetTimer(null);
        NoSound();
    }

    async Task Top10()
    {
        var top = new Dat[11]; // [1..10]; place 0 is for a score that is not in the list

        // The file is encoded, so that nobody can write a better score in it.
        static int GetPont(int dat) => unchecked(~dat + 1995);
        static int GetDat(int pont) => unchecked(~(pont - 1995));
        static string GetSs(string s) => string.Concat(s.Select(c => Chr(~Cwi2.ToByte(c))));

        // The original writes the 10 lines as one record; the file is the same.
        var f = new TypedFile<Dat>(M, DatCodec.Instance);
        f.Assign("tetris.hi");
        f.Reset();
        if (IOResult() != 0)
        {
            f.Rewrite();
            for (int i = 1; i <= 10; i++) f.Write(new Dat("", GetDat(0)));
            f.Seek(0);
        }
        for (int i = 1; i <= 10; i++)
        {
            var d = f.Read();
            top[i] = new Dat(GetSs(d.Name), GetPont(d.Score));
        }
        f.Close();
        int phely = 0;
        for (int i = 1; i <= 10; i++)
            if (top[i].Score <= score)
            {
                phely = i;
                break;
            }
        if (phely != 0)
            for (int i = 10; i >= phely + 1; i--) top[i] = top[i - 1];
        string name = "";
        top[phely] = new Dat(name, score);
        mg.PutMyImage(104, 18, ptabla, true);
        for (int i = 1; i <= 10; i++)
        {
            g.SetColor(i == phely ? 141 : 109);
            g.SetTextJustify(Graph.LeftText, Graph.BottomText);
            g.OutTextXY(135, 52 + (i - 1) * 13, top[i].Name);
            g.SetTextJustify(Graph.RightText, Graph.BottomText);
            g.OutTextXY(217, 52 + (i - 1) * 13, Fmt(top[i].Score, 0));
        }
        g.SetFillStyle(1, 99);
        g.SetColor(141);
        g.SetTextJustify(Graph.LeftText, Graph.BottomText);
        if (phely != 0)
        {
            char ch;
            do
            {
                g.SetColor(99);
                g.Line(135, 53 + (phely - 1) * 13, 135 + 34, 53 + (phely - 1) * 13);
                g.SetColor(141);
                g.OutTextXY(135, 52 + (phely - 1) * 13, name.Length < 6 ? name + "_" : name);
                ch = UpCase(await ReadKey());
                if (ch == '\0')
                {
                    ch = await ReadKey();
                }
                else if (ch >= ' ')
                {
                    name = Short(name + ch, 6);
                }
                else if (ch == '\b')
                {
                    if (name != "") name = name[..^1];
                    g.Bar(135, 52 + (phely - 2) * 13 + 3, 135 + 34, 52 + (phely - 1) * 13);
                }
            } while (ch != '\r');
        }
        else
        {
            await ReadKey();
        }
        g.SetColor(99);
        g.Line(135, 53 + (phely - 1) * 13, 135 + 34, 53 + (phely - 1) * 13);
        top[phely] = top[phely] with { Name = name };
        f.Reset();
        for (int i = 1; i <= 10; i++) f.Write(new Dat(GetSs(top[i].Name), GetDat(top[i].Score)));
        f.Close();
    }

    static char UpCase(char c) => char.IsAsciiLetterLower(c) ? char.ToUpperInvariant(c) : c;

    void SetLevel(int mlevel)
    {
        maxTime = 11 - mlevel;
        if (maxTime < 1) maxTime = 1;
        level = 11 - maxTime;
        Kiir(178, 11 - maxTime);
    }

    void SetLine(int mline)
    {
        oLine = mline;
        Kiir(153, oLine);
    }

    void SetScore(int mscore)
    {
        if (score < (11 - maxTime) * 2000 && mscore >= (11 - maxTime) * 2000) SetLevel(11 - maxTime + 1);
        score = mscore;
        Kiir(128, score);
    }

    /// <summary>A number in one of the boxes on the left (the same lines three times in the original).</summary>
    void Kiir(int y, int szam)
    {
        g.SetColor(Crt.Yellow);
        g.SetFillStyle(1, 9 * 16 + 9);
        g.Bar(34, y, 79, y + 10);
        g.OutTextXY(79, y - 1, Fmt(szam, 0));
    }

    /// <summary>The falling piece.</summary>
    sealed class Matrix(Tetris t)
    {
        string[] mat = [];
        int x, y;
        int ox, oy; // where it is drawn
        int num, ford; // which piece, and how it is turned
        MyImage? alatt; // the background under it; null when it has landed

        // The original still listens to the keys between the landing and the next timer step. A move
        // then ends the program with runtime error 204, because it needs the background that is
        // already freed, and a second landing gives points again. Here a landed piece stays.
        bool Landolt => alatt is null;

        MyImage Alak => t.alak[num, ford];

        public bool Init(int mnum)
        {
            num = mnum;
            ford = 1;
            mat = t.form[num, ford];
            x = 4;
            int dy = Array.FindIndex(mat, sor => sor.Contains('X')) + 1;
            y = 2 - dy;
            bool init = Befer(x, y);
            Kirajz(true);
            return init;
        }

        /// <summary>"Falls": one step down. False if it has landed; then the full rows go too.</summary>
        public async Task<bool> Esik()
        {
            if (Landolt) return false;
            if (Befer(x, y + 1))
            {
                y++;
                Kirajz(false);
                Kirajz(true);
                return true;
            }
            var tabla = t.tabla;
            Berak();
            alatt = null;
            int my = 16, tor = 0;
            do
            {
                bool teltsor = true;
                for (int i = 1; i <= 10; i++)
                    if (tabla[i, my] != 'X') teltsor = false;
                if (!teltsor)
                {
                    my--;
                    continue;
                }
                for (int i = my - 1; i >= 1; i--)
                    for (int j = 1; j <= 10; j++) tabla[j, i + 1] = tabla[j, i];
                for (int i = 1; i <= 10; i++) tabla[i, 1] = ' ';
                var pot = my > 1 ? t.mg.GetMyImage(190, 14, 299, 12 + (my - 1) * 11) : null;
                t.g.SetColor(0);
                for (int i = 1; i <= 11; i++)
                {
                    if (pot is not null) t.mg.PutMyImage(190, 14 + i, pot, true);
                    t.g.Line(190, 13 + i, 299, 13 + i);
                    await t.Crt.Delay(SorIdo * (my - 1) / 15);
                }
                tor++;
                t.SetLine(t.oLine + 1);
                t.SetScore(t.score + 100 + (tor - 1) * 30);
                if (tor >= Hossz())
                {
                    // Every row of the piece is gone.
                    teltsor = true;
                    for (int i = 1; i <= 10; i++)
                        if (tabla[i, 16] == 'X') teltsor = false;
                    if (teltsor)
                    {
                        await t.Dallam();
                        t.SetScore(t.score + 750);
                    }
                    else
                    {
                        await t.Villam();
                        t.SetScore(t.score + 250);
                    }
                }
                else
                {
                    await t.Hibahang();
                }
            } while (my != 0);
            if (tor == 0)
                t.SetScore(t.score + Round((PontErtek[num] + Round(y * 0.4)) * ((t.level + 3) * 0.25)));
            return false;
        }

        static int Round(double v) => (int)Math.Round(v, MidpointRounding.AwayFromZero);

        /// <summary>"Push": one step to the left or right.</summary>
        public bool Eltol(bool irany)
        {
            int mdx = irany == Bal ? -1 : 1;
            if (Landolt || !Befer(x + mdx, y)) return false;
            x += mdx;
            Kirajz(false);
            Kirajz(true);
            return true;
        }

        /// <summary>"Turn".</summary>
        public bool Forgat(bool irany)
        {
            if (Landolt) return false;
            int uford = irany == Bal ? (ford == 1 ? 4 : ford - 1) : (ford == 4 ? 1 : ford + 1);
            var umat = t.form[num, uford];
            (umat, mat) = (mat, umat);
            if (!Befer(x, y))
            {
                (umat, mat) = (mat, umat);
                return false;
            }
            ford = uford;
            Kirajz(false);
            Kirajz(true);
            return true;
        }

        /// <summary>"Fits in".</summary>
        bool Befer(int mx, int my)
        {
            for (int i = 1; i <= 4; i++)
                for (int j = 1; j <= 4; j++)
                {
                    if (mat[i - 1][j - 1] != 'X') continue;
                    int tx = mx + j - 1, ty = my + i - 1;
                    if (tx is < 1 or > 10 || ty is < 1 or > 16 || t.tabla[tx, ty] == 'X') return false;
                }
            return true;
        }

        /// <summary>"Length": the number of rows it takes up.</summary>
        int Hossz() => mat.Count(sor => sor.Contains('X'));

        /// <summary>"Put in": it becomes a part of the board.</summary>
        void Berak()
        {
            for (int i = 1; i <= 4; i++)
                for (int j = 1; j <= 4; j++)
                    if (mat[i - 1][j - 1] == 'X') t.tabla[x + j - 1, y + i - 1] = 'X';
        }

        /// <summary>Draw it, or put back the background.</summary>
        void Kirajz(bool ki)
        {
            if (ki)
            {
                ox = 190 + (x - 1) * 11;
                oy = 14 + (y - 1) * 11;
                alatt = t.mg.GetMyImage(ox, oy, ox + Alak.Sx - 1, oy + Alak.Sy - 1);
                t.mg.PutMyImage(ox, oy, Alak, false);
            }
            else
            {
                t.mg.PutMyImage(ox, oy, alatt!, true);
            }
        }
    }

    void Betolt()
    {
        var kepek = MyImage.ReadAll(mg.Betolt("elemek.dat")).ToList();
        var formak = mg.Betolt("mat.dat"); // array[1..7, 1..4, 1..4] of string[4]
        for (int i = 1; i <= 7; i++)
            for (int j = 1; j <= 4; j++)
            {
                int n = (i - 1) * 4 + j - 1;
                alak[i, j] = kepek[n];
                form[i, j] = [.. Enumerable.Range(0, 4).Select(sor =>
                    System.Text.Encoding.ASCII.GetString(formak, (n * 4 + sor) * 5 + 1, 4))];
            }
        ptabla = kepek[28];
        gameower = kepek[29];
        SetTimer(TimerInt);
        keyint.InitKey();
    }

    void Done()
    {
        SetTimer(null);
        keyint.EndKey();
    }

    /// <summary>The game's own <c>delay</c>: ends early when the piece has to fall.</summary>
    async Task KisDelay(int w)
    {
        for (int ww = 1; ww <= w && time < maxTime; ww++) await Delay(1);
    }

    /// <summary>Choose the next piece, and show it.</summary>
    void KovetkezoElem()
    {
        next = Random(7) + 1;
        g.SetFillStyle(1, 9 * 16 + 9);
        g.Bar(93, 136, 136, 180);
        mg.PutMyImage(93 + hely[next].X * 5, 136 + hely[next].Y * 5, alak[next, 1], false);
    }

    async Task Main()
    {
        await new Demo(M, g, mg).DemoPlay();
        g.ClearDevice();
        g.SetTextStyle(Graph.SmallFont, Graph.HorizDir, 4);
        g.SetTextJustify(Graph.RightText, Graph.TopText);
        mg.MpcView("alap.mpc");

        SetLevel(1);
        SetLine(0);
        SetScore(0);
        for (int i = 1; i <= 10; i++)
            for (int j = 1; j <= 16; j++) tabla[i, j] = ' ';
        Betolt();
        Randomize();
        next = Random(7) + 1;
        var mmatrix = new Matrix(this);
        for (;;)
        {
            if (!mmatrix.Init(next))
            {
                for (int i = 1; i <= 6; i++)
                {
                    mmatrix.Init(next);
                    KovetkezoElem();
                    await Delay(200 + maxTime - i * 5);
                }
                await Felfoly();
                Done();
                await Top10();
                g.CloseGraph();
                return;
            }
            KovetkezoElem();
            bool es = false;
            fordTime = 0;
            tolTime = 0;
            do
            {
                time = 0;
                do
                {
                    await Var();
                    if (Key[77] && tolTime == 0)
                    {
                        mmatrix.Eltol(Jobb);
                        fordTime = 3;
                        await Delay(80);
                        await KisDelay(70);
                    }
                    if (Key[75] && tolTime == 0)
                    {
                        mmatrix.Eltol(Bal);
                        fordTime = 3;
                        await Delay(80);
                        await KisDelay(70);
                    }
                    if (Key[72] && fordTime == 0)
                    {
                        mmatrix.Forgat(Bal);
                        fordTime = 4;
                        await Delay(100);
                        await KisDelay(100);
                    }
                    if (Key[80])
                    {
                        if (!await mmatrix.Esik())
                        {
                            es = true;
                            while (time < maxTime) await Var();
                        }
                        else
                        {
                            await KisDelay(maxTime);
                        }
                    }
                    if (Key[KeyInt.Space])
                    {
                        while (await mmatrix.Esik()) { }
                        es = true;
                        while (Key[KeyInt.Space]) await Var();
                    }
                    if (Key[KeyInt.PgUp])
                    {
                        SetLevel(level + 1);
                        while (Key[KeyInt.PgUp]) await Var();
                    }
                    if (PauseKey) await Pause();
                    if (Key[1])
                    {
                        Done();
                        g.CloseGraph();
                        return;
                    }
                } while (time < maxTime);
            } while (!es && await mmatrix.Esik());
            await Delay(250);
        }
    }
}
