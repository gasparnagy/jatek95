using Jatek95.Dos;
using Jatek95.Dos.Windows;
using static Jatek95.Games.Torpedo.Rajzok;

namespace Jatek95.Games.Torpedo;

/// <summary>
/// The window of Torpedó. This part is new (2026): in 1995 it only wrote the numbers of the two
/// tables <c>Pl2</c> and <c>T</c>, and every click made the computer shoot once.
/// </summary>
/// <remarks>
/// The upper board, next to the radar, is the enemy's; the lower one is the player's.
/// </remarks>
public sealed class TMyWindow : TWindow
{
    enum Fazis { Elhelyezes, Jatekos, Gep, Vege }

    // the harbour: the ships that are not on the board yet stand next to it
    const int KikotoX = 209, KikotoLepes = 21, OldalX = 211;
    static readonly int[] Sorrend = [5, 4, 3, 2, 1];

    const double GepIdeje = 1000; // the computer "thinks" this long
    const int Kattintas = 4; // a move shorter than this is a click

    readonly Jatek jatek;
    readonly Rajzok rajzok;
    readonly TButton veletlen, kezdes, ujJatek;

    Fazis fazis;
    double gepKezd;
    int radar = 330; // the angle of its hand in degrees; it starts as in the design

    // the mouse over the enemy's board, or the cursor of the keyboard: a square, or 0
    int cx, cy;
    bool lenyomva;
    (int X, int Y) billentyu = (5, 5);

    // the last shots
    (int X, int Y) embere, gepe;
    string[] emberUzenet = [], gepUzenet = [];
    bool nyert;

    // the ship in the player's hand
    int fogott;
    bool fekvo, mozdult, vizrol;
    int mx, my, fogasX, fogasY;
    (int X, int Y) lenyomasnal, eredeti;
    bool eredetiFekvo;

    bool hang = true, gondolatok;

    public TMyWindow(Machine m) : base(m, m.Language == Language.English ? "TORPEDÓ (Battleship)" : "TORPEDÓ", W, H)
    {
        jatek = new Jatek(m);
        rajzok = new Rajzok(m.Disk.GameFiles?.Invoke("TORP.PCX") ?? throw new FileNotFoundException("TORP.PCX"));

        AddMenu(new(T("Játék", "Game"), [
            new(T("Új játék", "New game"), "F2", UjJatekKerdes),
            new(""),
            new(T("Hang", "Sound"), Action: () => Kapcsol(ref hang), Checked: () => hang),
            new(T("A gép gondolatai", "Computer's thoughts"), "F3", () => Kapcsol(ref gondolatok), () => gondolatok),
            new(""),
            new(T("Kilépés", "Exit"), Action: Close),
        ]));
        AddMenu(new(T("Súgó", "Help"), [
            new(T("Játékszabály", "How to play"), "F1", Szabalyok),
            new(T("A gép gondolatai", "Computer's thoughts"), Action: GondolatokSugo),
            new(""),
            new(T("Névjegy", "About"), Action: Nevjegy),
        ]));
        veletlen = new(OldalX, 344, 102, 24, T("Véletlen", "Random"), Veletlen);
        kezdes = new(OldalX, 374, 102, 24, T("Kezdés", "Start"), Kezdes);
        ujJatek = new(OldalX, 374, 102, 24, T("Új játék", "New game"), UjJatek) { Default = true };
        Buttons.AddRange([veletlen, kezdes, ujJatek]);
        UjJatek();
    }

    public static Task Run(Machine m)
    {
        m.Randomize();
        return new TMyWindow(m).Run();
    }

    static Task Kapcsol(ref bool mit)
    {
        mit = !mit;
        return Task.CompletedTask;
    }

    // --- the course of the game ---------------------------------------------------------

    Task UjJatek()
    {
        jatek.UjGame();
        fazis = Fazis.Elhelyezes;
        fogott = cx = cy = 0;
        lenyomva = false;
        embere = gepe = default;
        emberUzenet = gepUzenet = [];
        Gombok();
        return Task.CompletedTask;
    }

    async Task UjJatekKerdes()
    {
        if (await Abbahagyja()) await UjJatek();
    }

    /// <summary>Ask before a game that is going on is thrown away.</summary>
    async Task<bool> Abbahagyja() =>
        fazis is Fazis.Elhelyezes or Fazis.Vege || jatek.Loves[Jatek.Ember] == 0 ||
        await MessageBox(T("Abbahagyod ezt a játékot?", "Do you want to give up this game?"), "TORPEDÓ", T("Igen", "Yes"), T("Nem", "No")) == 0;

    protected override Task<bool> CanClose() => Abbahagyja();

    void Gombok()
    {
        veletlen.Visible = kezdes.Visible = fazis == Fazis.Elhelyezes;
        kezdes.Enabled = kezdes.Default = Sorrend.All(i => Hol(jatek.Pl2, i) is not null);
        veletlen.Enabled = fogott == 0; // not with a ship in the hand (Enter pushes it too)
        veletlen.Default = !kezdes.Enabled;
        ujJatek.Visible = fazis == Fazis.Vege;
    }

    Task Veletlen()
    {
        Array.Clear(jatek.Pl2);
        jatek.Elhelyez(jatek.Pl2);
        Gombok();
        return Task.CompletedTask;
    }

    Task Kezdes()
    {
        jatek.Elhelyez(jatek.Pl1);
        fazis = Fazis.Jatekos;
        Gombok();
        return Task.CompletedTask;
    }

    async Task Lo(int x, int y)
    {
        if (fazis != Fazis.Jatekos || jatek.Pl1[x, y] >= 10) return;
        int mezo = jatek.EmberLo(x, y);
        embere = (x, y);
        emberUzenet = Uzenet(x, y, mezo);
        LovesHang(mezo);
        if (jatek.ElSully[Jatek.Ember] == 5)
        {
            await Vege(true);
            return;
        }
        fazis = Fazis.Gep;
        gepKezd = M.Host.Now;
    }

    async Task GepLo()
    {
        var (x, y) = jatek.GepLo();
        gepe = (x, y);
        gepUzenet = Uzenet(x, y, jatek.Pl2[x, y]);
        LovesHang(jatek.Pl2[x, y]);
        fazis = Fazis.Jatekos;
        if (jatek.ElSully[Jatek.Gep] == 5) await Vege(false);
    }

    async Task Vege(bool nyert)
    {
        this.nyert = nyert;
        fazis = Fazis.Vege;
        lenyomva = false;
        Gombok();
        if (hang)
        {
            if (nyert) Beep((523, 110), (659, 110), (784, 110), (1047, 300));
            else Beep((392, 200), (330, 200), (262, 400));
        }
        int loves = jatek.Loves[nyert ? Jatek.Ember : Jatek.Gep];
        int valasz = await MessageBox(nyert
            ? T($"Győztél!\n\n{loves} lövéssel elsüllyesztetted\naz összes hajómat.\n\nJátszunk még egyet?",
                $"You win!\n\nYou have sunk all my ships\nwith {loves} shots.\n\nAnother game?")
            : T($"Vesztettél!\n\n{loves} lövéssel elsüllyesztettem\naz összes hajódat.\n\nJátszunk még egyet?",
                $"You lose!\n\nI have sunk all your ships\nwith {loves} shots.\n\nAnother game?"),
            "TORPEDÓ", T("Igen", "Yes"), T("Nem", "No"));
        if (valasz == 0) await UjJatek();
    }

    /// <summary>The original beeped at every shot, and played the "question" sound when a ship sank.</summary>
    void LovesHang(int mezo)
    {
        if (!hang) return;
        if (mezo > 20) Beep((880, 90), (660, 90), (440, 90), (220, 260));
        else if (mezo > 10) Beep((880, 120));
        else Beep((220, 60));
    }

    static string Nev(int x, int y) => $"{(char)('A' + y - 1)}{x}";

    string[] Uzenet(int x, int y, int mezo)
    {
        var hol = Nev(x, y);
        if (mezo == 10) return [T($"{hol}: nem talált", $"{hol}: miss")];
        if (mezo < 20) return [T($"{hol}: talált!", $"{hol}: hit!")];
        return
        [
            T($"{hol}: talált,", $"{hol}: hit and"),
            T("süllyedt!", "sunk!"),
            (mezo - 20) switch
            {
                1 => T("(őrnaszád)", "(patrol boat)"),
                2 => T("(cirkáló)", "(cruiser)"),
                3 => T("(tengeralattjáró)", "(submarine)"),
                4 => T("(csatahajó)", "(battleship)"),
                _ => T("(anyahajó)", "(aircraft carrier)"),
            },
        ];
    }

    protected override async Task WMTimer()
    {
        if (fazis is Fazis.Elhelyezes or Fazis.Vege) return;
        radar = (radar + 6) % 360;
        Invalidate();
        if (fazis == Fazis.Gep && M.Host.Now - gepKezd >= GepIdeje) await GepLo();
    }

    // --- placing the ships --------------------------------------------------------------

    /// <summary>The place of a ship on a board: its first square, and is it horizontal? Null: it is not there.</summary>
    static (int X, int Y, bool Fekvo)? Hol(int[,] pl, int hajo)
    {
        for (int y = 1; y <= 10; y++)
            for (int x = 1; x <= 10; x++)
                if (pl[x, y] % 10 == hajo) return (x, y, x < 10 && pl[x + 1, y] % 10 == hajo);
        return null;
    }

    static bool Elfer(int[,] pl, int x, int y, int hajo, bool fekvo)
    {
        int h = Jatek.H[hajo] - 1;
        return Jatek.JoHely(pl, x, y, fekvo ? x + h : x, fekvo ? y : y + h);
    }

    void Lerak(int x, int y, int hajo, bool fekvo)
    {
        for (int i = 0; i < Jatek.H[hajo]; i++) jatek.Pl2[fekvo ? x + i : x, fekvo ? y : y + i] = hajo;
    }

    void Felvesz(int hajo)
    {
        for (int x = 1; x <= 10; x++)
            for (int y = 1; y <= 10; y++)
                if (jatek.Pl2[x, y] == hajo) jatek.Pl2[x, y] = 0;
    }

    static int Mezore(int pixel, int eredet) => (int)Math.Floor((double)(pixel - eredet) / Mezo) + 1;

    static (int X, int Y) MezoAlatt(int px, int py, int tablaY)
    {
        int x = Mezore(px, TablaX), y = Mezore(py, tablaY);
        return x is >= 1 and <= 10 && y is >= 1 and <= 10 ? (x, y) : default;
    }

    /// <summary>The square where the ship in the hand would go.</summary>
    (int X, int Y) Cel() => (Mezore(mx - fogasX + Mezo / 2, TablaX), Mezore(my - fogasY + Mezo / 2, AlsoY));

    void HajotFog(int px, int py)
    {
        var (x, y) = MezoAlatt(px, py, AlsoY);
        if (x > 0)
        {
            fogott = jatek.Pl2[x, y];
            if (fogott == 0) return;
            var (hx, hy, f) = Hol(jatek.Pl2, fogott)!.Value;
            (fekvo, vizrol, eredeti) = (f, true, (hx, hy));
            (fogasX, fogasY) = (px - TablaX - (hx - 1) * Mezo, py - AlsoY - (hy - 1) * Mezo);
            Felvesz(fogott);
        }
        else
        {
            int i = (int)Math.Floor((double)(px - KikotoX) / KikotoLepes);
            if (i is < 0 or > 4 || py < AlsoY || py > AlsoY + Jatek.H[Sorrend[i]] * Mezo || Hol(jatek.Pl2, Sorrend[i]) is not null) return;
            (fogott, fekvo, vizrol) = (Sorrend[i], false, false);
            (fogasX, fogasY) = (px - KikotoX - i * KikotoLepes, py - AlsoY);
        }
        eredetiFekvo = fekvo;
        lenyomasnal = (mx, my) = (px, py);
        mozdult = false;
        Gombok();
    }

    void Fordit()
    {
        fekvo = !fekvo;
        (fogasX, fogasY) = (fogasY, fogasX);
        mozdult = true;
    }

    void HajotElenged()
    {
        int hajo = fogott;
        fogott = 0;
        if (!mozdult)
        {
            // a click turns the ship on the board, around the square that was clicked; if there is no room, to the nearest place
            if (!vizrol) return;
            int fx = eredeti.X + (fekvo ? fogasX / Mezo : 0), fy = eredeti.Y + (fekvo ? 0 : fogasY / Mezo);
            int d = (fekvo ? fogasX : fogasY) / Mezo;
            Legkozelebb(hajo, !fekvo, fekvo ? fx : fx - d, fekvo ? fy - d : fy);
        }
        else if (Cel() is var (x, y) && Elfer(jatek.Pl2, x, y, hajo, fekvo))
        {
            Lerak(x, y, hajo, fekvo);
        }
        else if (vizrol && MezoAlatt(mx, my, AlsoY).X > 0)
        {
            Lerak(eredeti.X, eredeti.Y, hajo, eredetiFekvo); // no room there: back to where it was
        }
        Gombok(); // (dropped off the board: back to the harbour)
    }

    void Legkozelebb(int hajo, bool fekvo, int x, int y)
    {
        var hely = (from hx in Enumerable.Range(1, 10)
                    from hy in Enumerable.Range(1, 10)
                    where Elfer(jatek.Pl2, hx, hy, hajo, fekvo)
                    orderby (hx - x) * (hx - x) + (hy - y) * (hy - y)
                    select ((int X, int Y)?)(hx, hy)).FirstOrDefault();
        if (hely is (int X, int Y) h) Lerak(h.X, h.Y, hajo, fekvo);
        else Lerak(eredeti.X, eredeti.Y, hajo, !fekvo);
    }

    // --- mouse and keyboard ---------------------------------------------------------------

    protected override void WMLButtonDown(int x, int y)
    {
        if (fazis == Fazis.Elhelyezes)
        {
            if (fogott == 0) HajotFog(x, y);
            return;
        }
        WMMouseMove(x, y);
        lenyomva = cx > 0;
    }

    protected override void WMMouseMove(int x, int y)
    {
        if (fogott > 0)
        {
            (mx, my) = (x, y);
            if (Math.Abs(x - lenyomasnal.X) + Math.Abs(y - lenyomasnal.Y) >= Kattintas) mozdult = true;
            return;
        }
        (cx, cy) = MezoAlatt(x, y, FelsoY);
    }

    // The shot goes when the button is released, as in 1995. So a finger can look for the square first.
    protected override async Task WMLButtonUp(int x, int y)
    {
        if (fogott > 0)
        {
            (mx, my) = (x, y);
            HajotElenged();
            return;
        }
        WMMouseMove(x, y);
        bool lo = lenyomva && cx > 0;
        lenyomva = false;
        if (lo) await Lo(cx, cy);
    }

    protected override void WMRButtonDown(int x, int y)
    {
        if (fazis != Fazis.Elhelyezes) return;
        if (fogott == 0)
        {
            HajotFog(x, y);
            if (fogott > 0) HajotElenged();
        }
        else
        {
            Fordit();
        }
    }

    protected override async Task WMKeyDown(Key key)
    {
        if (fazis == Fazis.Elhelyezes)
        {
            if (key.Ascii != ' ') return;
            if (fogott > 0) Fordit();
            else await Veletlen();
            return;
        }
        if (fazis == Fazis.Vege) return;
        if (key.Ascii == 0)
        {
            var (dx, dy) = key.Scan switch { Left => (-1, 0), Right => (1, 0), Up => (0, -1), Down => (0, 1), _ => (0, 0) };
            if (dx == 0 && dy == 0) return;
            if (cx > 0) billentyu = (cx, cy);
            // (the first arrow only shows the cursor)
            billentyu = cx == 0 ? billentyu : (Math.Clamp(billentyu.X + dx, 1, 10), Math.Clamp(billentyu.Y + dy, 1, 10));
            (cx, cy) = billentyu;
        }
        else if ((key == Keyboard.Enter || key.Ascii == ' ') && cx > 0)
        {
            await Lo(cx, cy);
        }
    }

    // --- drawing --------------------------------------------------------------------------

    static int PX(int x) => TablaX + (x - 1) * Mezo;
    static int PY(int tabla, int y) => tabla + (y - 1) * Mezo;

    protected override void Paint(DC dc)
    {
        rajzok.Ablak(dc);
        Radar(dc);
        Tabla(dc, jatek.Pl1, FelsoY, latszik: fazis == Fazis.Vege);
        Tabla(dc, jatek.Pl2, AlsoY, latszik: true);
        if (gondolatok && gepe.X > 0) Gondolatok(dc);
        if (embere.X > 0) dc.FrameRect(PX(embere.X), PY(FelsoY, embere.Y), Mezo + 1, Mezo + 1, Colors.Yellow);
        if (gepe.X > 0) dc.FrameRect(PX(gepe.X), PY(AlsoY, gepe.Y), Mezo + 1, Mezo + 1, Colors.Yellow);
        if (fazis == Fazis.Elhelyezes) Kikoto(dc);
        else Eredmeny(dc);
        Celkereszt(dc);
        Allapot(dc);
        if (fogott > 0) Kezben(dc);
    }

    void Tabla(DC dc, int[,] pl, int tablaY, bool latszik)
    {
        for (int hajo = 1; hajo <= 5; hajo++)
        {
            if (Hol(pl, hajo) is not var (hx, hy, f)) continue;
            int tuz = 0;
            for (int i = 0; i < Jatek.H[hajo]; i++)
                if (pl[f ? hx + i : hx, f ? hy : hy + i] > 10) tuz |= 1 << i;
            // an enemy ship can only be seen when it has sunk
            if (latszik || pl[hx, hy] > 20) rajzok.Hajo(dc, PX(hx), PY(tablaY, hy), hajo, f, tuz);
        }
        for (int x = 1; x <= 10; x++)
        {
            for (int y = 1; y <= 10; y++)
            {
                if (pl[x, y] == 10) rajzok.Melle(dc, PX(x), PY(tablaY, y));
                else if (pl[x, y] is > 10 and < 20 && !latszik) rajzok.Talalat(dc, PX(x), PY(tablaY, y));
            }
        }
    }

    /// <summary>
    /// The numbers behind the computer's last shot. The 1995 program showed them in place of a second
    /// board: this was its whole display.
    /// </summary>
    void Gondolatok(DC dc)
    {
        var t = jatek.UtolsoMetod == 0 ? jatek.MT : jatek.T;
        for (int x = 1; x <= 10; x++)
        {
            for (int y = 1; y <= 10; y++)
            {
                if (jatek.Pl2[x, y] >= 10 || t[x, y] <= 0) continue;
                var s = t[x, y].ToString();
                int w = BitmapFont.Small.TextWidth(s);
                if (jatek.Pl2[x, y] > 0) dc.FillRect(PX(x) + 10 - w / 2 - 1, PY(AlsoY, y) + 5, w + 1, 9, Colors.Blue);
                dc.DrawText(PX(x) + 1, PY(AlsoY, y) + 1, Mezo, Mezo - 1, s, BitmapFont.Small, Colors.White);
            }
        }
    }

    void Radar(DC dc)
    {
        double a = radar * Math.PI / 180, c = Math.Cos(a), s = Math.Sin(a);
        double x = RadarX + RadarR * c, y = RadarY + RadarR * s;
        // a line that gets wider outwards, like the one in the design
        foreach (int d in (int[])[-1, 0, 1])
            dc.Line(RadarX, RadarY, (int)Math.Round(x - d * s), (int)Math.Round(y + d * c), Colors.Lime);
    }

    void Kikoto(DC dc)
    {
        for (int i = 0; i < Sorrend.Length; i++)
        {
            int hajo = Sorrend[i];
            if (fogott != hajo && Hol(jatek.Pl2, hajo) is null) rajzok.Hajo(dc, KikotoX + i * KikotoLepes, AlsoY, hajo, false);
        }
        string[] sorok = English
            ? ["Drag your ships to", "the lower board.", "", "Click a ship there", "to turn it."]
            : ["Húzd a hajóidat", "az alsó táblára!", "", "Ott kattints rájuk,", "ha fordítanád őket."];
        for (int i = 0; i < sorok.Length; i++) dc.TextOut(OldalX, 112 + i * 14, sorok[i], BitmapFont.Normal);
    }

    void Eredmeny(DC dc)
    {
        Oldal(108, T("A te lövéseid", "Your shots"), Jatek.Ember, emberUzenet);
        Oldal(AlsoY, T("A gép lövései", "Computer's shots"), Jatek.Gep, gepUzenet);

        void Oldal(int y, string cim, int ki, string[] uzenet)
        {
            dc.TextOut(OldalX, y, cim, BitmapFont.Bold);
            Sor(1, T("Lövés:", "Shots:"), $"{jatek.Loves[ki]}");
            Sor(2, T("Találat:", "Hits:"), $"{jatek.Talalat[ki]}");
            Sor(3, T("Elsüllyedt:", "Sunk:"), $"{jatek.ElSully[ki]} / 5");
            for (int i = 0; i < uzenet.Length; i++)
                dc.TextOut(OldalX, y + 62 + i * 13, uzenet[i], i < 2 ? BitmapFont.Bold : BitmapFont.Normal);

            void Sor(int i, string nev, string ertek)
            {
                dc.TextOut(OldalX, y + 2 + i * 14, nev, BitmapFont.Normal);
                dc.TextOut(OldalX + 62, y + 2 + i * 14, ertek, BitmapFont.Normal);
            }
        }
    }

    void Celkereszt(DC dc)
    {
        if (cx == 0 || fazis is Fazis.Elhelyezes or Fazis.Vege) return;
        int x = PX(cx), y = PY(FelsoY, cy);
        bool lehet = jatek.Pl1[cx, cy] < 10;
        byte szin = lehet ? Colors.Lime : Colors.Gray;
        if (lenyomva)
        {
            // lines to the edges, because a finger covers the square itself
            const int veg = 10 * Mezo;
            dc.FillRect(TablaX, y + Mezo / 2, x - TablaX, 1, szin);
            dc.FillRect(x + Mezo, y + Mezo / 2, TablaX + veg - x - Mezo, 1, szin);
            dc.FillRect(x + Mezo / 2, FelsoY, 1, y - FelsoY, szin);
            dc.FillRect(x + Mezo / 2, y + Mezo, 1, FelsoY + veg - y - Mezo, szin);
        }
        dc.FrameRect(x, y, Mezo + 1, Mezo + 1, szin);
        dc.FrameRect(x + 1, y + 1, Mezo - 1, Mezo - 1, szin);
    }

    void Allapot(DC dc)
    {
        const int x = 8, y = 425, w = W - 16, h = 17;
        dc.FillRect(x, y, w, 1, Colors.Gray);
        dc.FillRect(x, y, 1, h, Colors.Gray);
        dc.FillRect(x, y + h - 1, w, 1, Colors.White);
        dc.FillRect(x + w - 1, y, 1, h, Colors.White);
        var s = fazis switch
        {
            Fazis.Elhelyezes => kezdes.Enabled
                ? T("Minden hajó a helyén van. Kezdhetjük!", "All ships are in place. Ready to start!")
                : T("Rakd a hajóidat a táblára!", "Put your ships on the board!"),
            Fazis.Jatekos => cx > 0
                ? T($"Te jössz! Célpont: {Nev(cx, cy)}", $"Your turn! Target: {Nev(cx, cy)}")
                : T("Te jössz! Lőj a felső táblára!", "Your turn! Shoot at the upper board!"),
            Fazis.Gep => T("A gép céloz...", "The computer is aiming..."),
            _ => nyert ? T("Győztél!", "You win!") : T("Vesztettél! Fent látod az ellenség hajóit.", "You lose! Above you can see the enemy's ships."),
        };
        dc.DrawText(x, y, w, h, s, BitmapFont.Normal);
    }

    void Kezben(DC dc)
    {
        var (x, y) = Cel();
        bool jo = Elfer(jatek.Pl2, x, y, fogott, fekvo);
        var (px, py) = jo ? (PX(x), PY(AlsoY, y)) : (mx - fogasX, my - fogasY);
        int h = Jatek.H[fogott] * Mezo + 1;
        rajzok.Hajo(dc, px, py, fogott, fekvo);
        dc.FrameRect(px, py, fekvo ? h : Mezo + 1, fekvo ? Mezo + 1 : h, jo ? Colors.Lime : Colors.Red);
    }

    protected override void PaintIcon(DC dc)
    {
        rajzok.Hajo(dc, -2, 7, 1, fekvo: true); // the smallest ship
    }

    // --- help -------------------------------------------------------------------------------

    Task Szabalyok() => MessageBox(T(
        """
        Mindkét játékosnak öt hajója van: 5, 4, 3, 3
        és 2 mező hosszúak. A hajók össze is érhetnek.

        Felváltva lőtök, mindig egyet. Az ellenség a
        felső táblán van: kattints egy mezőre! Ha egy
        hajó minden mezőjét eltalálod, elsüllyed.

        Az nyer, aki előbb süllyeszti el a másik
        összes hajóját.

        Billentyűkkel: szóköz a véletlen elhelyezés,
        nyilak és Enter a lövés.
        """,
        """
        Both players have five ships: they are 5, 4,
        3, 3 and 2 squares long. Ships may touch.

        You take turns, one shot each. The enemy is on
        the upper board: click a square to shoot. When
        all squares of a ship are hit, it sinks.

        The first one to sink all the ships of the
        other wins.

        With the keyboard: Space places the ships at
        random, arrows and Enter shoot.
        """), T("Játékszabály", "How to play"), "OK");

    Task GondolatokSugo() => MessageBox(T(
        """
        F3-ra a tábládon megjelennek a számok, amikből
        a gép az utolsó lövését választotta.

        Amíg keres: hányféleképpen lehet ott még hajó.
        Találat után: a szomszédos mezők pontjai.
        Az első tíz lövése még véletlen.

        1995-ben a játék csak ezeket a számokat
        mutatta. A gép nem csal: a hajóidat nem nézi
        meg, csak a lövések eredményét.
        """,
        """
        F3 shows the numbers on your board that the
        computer chose its last shot from.

        While searching: in how many ways a ship can
        still be there. After a hit: the points of the
        squares around it. Its first ten shots are
        random.

        In 1995 the game showed nothing but these
        numbers. The computer does not cheat: it only
        knows the results of its shots.
        """), T("A gép gondolatai", "Computer's thoughts"), "OK");

    Task Nevjegy() => MessageBox(T(
        """
        TORPEDÓ

        1995: Nagy Gáspár
        a gép gondolkodása, a rajzok és az ablak terve
        (Turbo Pascal for Windows)

        2026: a befejezés, Claude-dal
        a hajók elhelyezése, a játékos lövései,
        a győzelem és a vereség, a hangok
        """,
        """
        TORPEDÓ (Battleship)

        1995: Gaspar Nagy
        the computer's thinking, the drawings and the
        design of the window (Turbo Pascal for Windows)

        2026: finished with Claude
        placing the ships, the player's shots,
        winning and losing, the sounds
        """), T("Névjegy", "About"), "OK");
}
