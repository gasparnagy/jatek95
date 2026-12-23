using Jatek95.Dos;
using static Jatek95.Games.Repi2.RepiUnit;

namespace Jatek95.Games.Repi2;

/// <summary>
/// REPI.PAS, the second Repi (Nagy Gáspár, 1994-1995), ported line by line from orig/REPI/REPI.PAS.
/// </summary>
/// <remarks>
/// <para>
/// The rewrite of the first game with objects. Everything that moves is an object with an address
/// (kind and number), and the background ("hatter") holds, for every place of the screen, the
/// address of what is there. A shot looks up the address at its new place and sends it a message.
/// </para>
/// <para>
/// The structure, names and quirks of the original are kept on purpose. The pictures are characters
/// that REPI.CHR redraws. In a level: <c>┴ ┼</c> wall, <c>ⁿ</c> brick that can be shot, <c>°</c> energy,
/// <c>√</c> a life, <c>· ∙</c> 10 and 50 points, <c>²</c> a wall that hurts, <c>≈ ÷ ⌡ ⌠</c> guns, <c>∩</c> bat,
/// <c>ε</c> crusher ("döngölő"), <c>╡</c> balloon, <c>╘</c> enemy plane.
/// </para>
/// <para>
/// Left out: the level in EMS memory, which the original switches off too (VanEMS:=false).
/// </para>
/// </remarks>
public sealed class TProgram : PascalProgram
{
    public static async Task Run(Machine m)
    {
        var rate = m.Keyboard.RepeatRate;
        m.Keyboard.RepeatRate = RepeatRate;
        try
        {
            var prg = new TProgram(m);
            prg.Init();
            await prg.Futas();
            prg.Done();
        }
        finally
        {
            m.Keyboard.RepeatRate = rate;
            m.Screen.ResetFont(); // visszair
        }
    }

    // The keyboard of Gaspar's PC in 1994, see Repi1.RepiBat.
    const double RepeatRate = 20;

    const int Tick = 10; // the original sets the timer interrupt to 100 a second

    // The BIOS beep of an AT: divisor 1331, 31/64 second. The program waits for its end.
    const double BeepHz = 896.45, BeepMs = 484;

    readonly Tabla screen = new(25, 80, 1);
    public Tabla UresScr { get; } = new(25, 80, 1);
    public Tabla Hatter { get; } = new(25, 91, -5);

    int palette;
    public bool Vege, UgrasLesz;
    bool mozg;
    byte[] f = [];
    int fpos;
    const double O = 100.0 / (20 * 2);

    public TRepi Repi { get; private set; } = null!;
    readonly TTamado?[] tamado = new TTamado?[MaxTamado + 1];
    readonly TDenever?[] denever = new TDenever?[MaxDenever + 1];
    readonly TBalJobb?[] balJobb = new TBalJobb?[MaxBalJobb + 1];
    readonly TFelLe?[] felLe = new TFelLe?[MaxFelLe + 1];
    readonly TTamadoBomb?[] tamadoBomb = new TTamadoBomb?[MaxTamadoBomb + 1];
    public TRepiBomb?[] RepiBomb { get; } = new TRepiBomb?[MaxRepiBomb + 1];
    readonly TDongi?[] dongi = new TDongi?[MaxDongi + 1];
    readonly TBalJobbAll?[] balJobbAll = new TBalJobbAll?[MaxBalJobbAll + 1];
    readonly TFelLeAll?[] felLeAll = new TFelLeAll?[MaxFelLeAll + 1];
    readonly TLeggomb?[] leggomb = new TLeggomb?[MaxLegGomb + 1];

    /// <summary>All the arrays, in the order in which the original goes through them.</summary>
    readonly Mozgo?[][] mind;

    TProgram(Machine m) : base(m)
    {
        mind = [tamado, denever, balJobb, felLe, tamadoBomb, RepiBomb, dongi, balJobbAll, felLeAll, leggomb];
    }

    /// <summary>kep: the video memory.</summary>
    Span<ushort> Kep => M.Screen.Cells;

    public new int Random(int range) => base.Random(range);

    // --- the start of REPIUNIT -----------------------------------------------------------

    void UnitInit()
    {
        TextBackground(0);
        ClrScr();
        TextColor(Crt.LightGreen);
        TextBackground(Crt.Blue);
        Crt.Window(1, 1, 80, 21);
        ClrScr();
        Crt.Window(1, 1, 80, 25);
        M.Screen.LoadFont(M.Disk.Load("REPI.CHR"), first: 1); // chardef
        Randomize();
        CursorOff();
    }

    // --- TProgram ------------------------------------------------------------------------

    void Init()
    {
        UnitInit();
        f = M.Disk.Load("TESZT.KEP")!;
        if (English) f = Szovegek.Angolul(f);
        palette = Kep[0] >> 8;
        screen.Betolt(Kep);
        UresScr.Betolt(Kep);
        Ugras(0);
        Vege = false;
        Repi = new TRepi(this, 5, 20);
        mozg = true;
    }

    void Done()
    {
        CursorOn();
        TextColor(Crt.LightGray);
        TextBackground(0);
        ClrScr();
        WriteLn("Bye Bye !");
    }

    /// <summary>The picture moves on by one column.</summary>
    void Csusztat()
    {
        foreach (var tomb in mind)
            foreach (var t in tomb) t?.Csokk();
        Repi.Csokk();
        var data = Beolvas();
        Hatter.Balra();
        UresScr.Balra();
        Felismer(80, data);
        for (int i = 1; i <= 21; i++) UresScr.SetAlso(i, 80, data[i - 1]);
    }

    async Task Futas()
    {
        do
        {
            mozg = !mozg;
            screen.Masol(UresScr);
            foreach (var t in RepiBomb) t?.Mozg();
            foreach (var t in tamadoBomb) t?.Mozg();
            foreach (var t in balJobb) t?.Mozg();
            foreach (var t in felLe) t?.Mozg();
            foreach (var t in tamado) t?.Mozg();
            foreach (var t in denever) t?.Mozg();
            foreach (var t in dongi) t?.Mozg();
            foreach (var t in balJobbAll) t?.Mozg();
            foreach (var t in felLeAll) t?.Mozg();
            foreach (var t in leggomb) t?.Mozg();
            Repi.Draw();
            if ((KbFlags & 0x10) != 0) HatterKiir();
            EKiIr(Repi.Energia, false);
            PKiIr(Repi.Pont, false);
            ElKiIr(Repi.Elet);
            screen.Kitesz(Kep);
            if (mozg) Csusztat();
            await RepiMukodtet();
            if (UgrasLesz)
            {
                Ugras(fpos > 150 ? fpos - 150 : 0);
                M.Speaker.Tone(BeepHz, BeepMs); // write(#7)
                await M.Clock.Delay(BeepMs);
            }
            Kinyir();
        } while (!Vege);
    }

    /// <summary>With Scroll Lock on, the game shows the kinds of the things in the background.</summary>
    void HatterKiir()
    {
        for (int y = 1; y <= 21; y++)
            for (int x = 1; x <= 80; x++)
            {
                int tip = Hatter.Also(y, x);
                SetCol(tip / 10 + Crt.Yellow);
                KiIrXY(x, y, tip == 0 ? " " : Pascal.Str(tip % 10));
            }
    }

    void MegSemmisit()
    {
        foreach (var tomb in mind)
            for (int i = 1; i < tomb.Length; i++)
            {
                tomb[i]?.Done();
                tomb[i] = null;
            }
    }

    /// <summary>Removes the dead.</summary>
    void Kinyir()
    {
        foreach (var tomb in mind)
            for (int i = 1; i < tomb.Length; i++)
                if (tomb[i] is Mozgo t && !t.GetEl())
                {
                    t.Done();
                    tomb[i] = null;
                }
    }

    /// <summary>The rest of the step, 7/100 s, belongs to the player: one key in every tick.</summary>
    async Task RepiMukodtet()
    {
        int time = 0; // stopperind
        if (mozg) Repi.Mozg(0, 0);
        do
        {
            if (ShiftDown) Repi.Lo();
            await KulsoUzenet();
            if (ShiftDown) Repi.Lo();
            await M.Clock.Delay(Tick);
            time++;
        } while (time < MaxTime);
    }

    bool ShiftDown => (KbFlags & (Keyboard.LShift | Keyboard.RShift)) != 0;

    public ByteHalmaz MiVanAlatta(TeglaTip tegla)
    {
        ByteHalmaz alatta = [];
        for (int x = tegla.X1; x <= tegla.X2; x++)
            for (int y = tegla.Y1; y <= tegla.Y2; y++) alatta = alatta.Plusz(Hatter.Also(y, x));
        return alatta;
    }

    public void SetHatter(int x, int y, AdressTip mi)
    {
        if (x is >= 1 and <= 85 && y is >= 1 and <= 25) Hatter[y, x] = (ushort)(mi.Tip | mi.Num << 8);
    }

    public AdressTip GetHatter(int x, int y)
    {
        ushort h = Hatter[y, x];
        return new((byte)h, (byte)(h >> 8));
    }

    // --- drawing --------------------------------------------------------------------------

    public void KiIrXY(int x, int y, string s)
    {
        for (int i = x; i < x + s.Length; i++)
            if (i is > 0 and < 81) screen[y, i] = (ushort)(Cwi2.ToByte(s[i - x]) | palette << 8);
    }

    /// <summary>The same straight to the video memory, for changes between two pictures.</summary>
    public void KepreIr(int x, int y, char c)
    {
        if (x is > 0 and < 81) Kep[(y - 1) * 80 + x - 1] = (ushort)(Cwi2.ToByte(c) | palette << 8);
    }

    void Ki(int x, int y, string s, bool hova)
    {
        if (!hova) KiIrXY(x, y, s);
        else for (int i = 0; i < s.Length; i++) KepreIr(x + i, y, s[i]);
    }

    /// <summary>The energy.</summary>
    public void EKiIr(int e, bool hova)
    {
        int h = (int)Math.Round(e / O, MidpointRounding.AwayFromZero);
        var s = new string('█', h / 2);
        if (h % 2 == 1) s += '▌';
        s = Short(s.PadRight(20), 20);
        SetCol(CVPiros);
        SetBk(CPiros);
        Ki(1, 24, s, hova);
        SetBk(CKek);
    }

    /// <summary>The points.</summary>
    public void PKiIr(int p, bool hova)
    {
        var s = Fmt(p, 6).Replace(' ', '0');
        SetCol(CSarga);
        SetBk(CFekete);
        Ki(31, 24, s, hova);
        SetBk(CKek);
    }

    /// <summary>The lives.</summary>
    void ElKiIr(int e)
    {
        SetBk(CFekete);
        SetCol(CTurkiz);
        KiIrXY(51, 24, "╥╙π");
        SetCol(e == 1 ? CVTurkiz + CVillog : CVTurkiz);
        KiIrXY(55, 24, string.Concat(Enumerable.Repeat("ê ", e)));
        SetBk(CKek);
    }

    public void SetCol(int col) => palette = palette & 0x70 | col & 0x8f;

    void SetBk(int col) => palette = palette & 0x8f | (col * 16) & 0x70;

    // --- messages -------------------------------------------------------------------------

    void UzenetKuld(AdressTip kinek, AdressTip kitol, byte command)
    {
        var uzenet = new UzenetTip { Command = command, Kitol = kitol };
        Mozgo?[]? tomb = kinek.Tip switch
        {
            MgLeggomb => leggomb,
            MgDenever => denever,
            MgBalJobb => balJobb,
            MgFelLe => felLe,
            MgDongi => dongi,
            MgRepiBomb => RepiBomb,
            MgTamadoBomb => tamadoBomb,
            MgTamado => tamado,
            MgBalJobbAll => balJobbAll,
            MgFelLeAll => felLeAll,
            _ => null,
        };
        if (kinek.Tip == MgRepi) Repi.UzenetNez(uzenet);
        else if (tomb is not null && kinek.Num < tomb.Length) tomb[kinek.Num]?.UzenetNez(uzenet);
    }

    /// <summary>
    /// A message to whatever is at (x, y). The answer comes back in the message: who is there,
    /// and in Command what kind of thing it is.
    /// </summary>
    public void UzenetKezel(ref UzenetTip u)
    {
        int x = u.X, y = u.Y;
        if (u.Kitol.Tip == MgDongi)
        {
            if (Hatter.Also(y, x) is MgLeggomb or MgDenever or MgBalJobb or MgTamado
                or MgFelLe or MgRepiBomb or MgRepi or MgTamadoBomb)
                UzenetKuld(GetHatter(x, y), u.Kitol, u.Command);
            u.Command = CmSemmi;
        }
        switch (Hatter.Also(y, x))
        {
            case Mg0Fal:
                if (u.Kitol.Tip == MgRepi) u.Command = CmSemmi;
                else
                {
                    u.Kitol = GetHatter(x, y);
                    u.Command = CmTargy;
                }
                break;
            case MgECsokk or MgElet or Mg10Pont or Mg50Pont or MgEnergia:
                if (u.Kitol.Tip is MgRepi or MgRepiBomb)
                {
                    u.Kitol = GetHatter(x, y);
                    u.Command = CmAjandek;
                }
                else u.Command = CmSemmi;
                break;
            case MgFal:
                u.Kitol = GetHatter(x, y);
                u.Command = CmTargy;
                break;
            case MgKiloheto:
                if (u.Command == CmLoves)
                {
                    SetHatter(x, y, Semmi);
                    UresScr[y, x] = UresPos;
                    u.Command = CmKilove;
                    M.Speaker.Tone(1000, 2); // katt; its 2 ms are lost in the wait for the next tick
                }
                else u.Command = CmTargy;
                u.Kitol = GetHatter(x, y);
                break;
            case MgLeggomb or MgDenever or MgBalJobb or MgFelLe or MgDongi or MgTamado or MgBalJobbAll or MgFelLeAll:
                Tovabb(ref u);
                break;
            case MgRepi:
                if (u.Kitol.Tip == MgRepiBomb) return;
                Tovabb(ref u);
                break;
            case MgRepiBomb or MgTamadoBomb:
                if (Hatter.Also(y, x) == u.Kitol.Tip) return;
                Tovabb(ref u);
                break;
            default:
                u.Command = CmSemmi;
                break;
        }

        // Somebody is there: it gets the message.
        void Tovabb(ref UzenetTip u)
        {
            UzenetKuld(GetHatter(x, y), u.Kitol, u.Command);
            u.Kitol = GetHatter(x, y);
            u.Command = CmMozgo;
        }
    }

    async Task KulsoUzenet()
    {
        M.Keyboard.Pump();
        if (!M.Keyboard.HasKey) return;
        var ch = await ReadKey();
        if (ch == '\0')
        {
            switch (await ReadKey())
            {
                case 'H': Repi.Mozg(0, -1); break; // #72 fel
                case 'P': Repi.Mozg(0, 1); break;  // #80 le
                case 'M': Repi.Mozg(1, 0); break;  // #77 jobb
                case 'K': Repi.Mozg(-1, 0); break; // #75 bal
            }
        }
        else if (ch == '\x1b') Vege = true;
    }

    // --- new objects ----------------------------------------------------------------------

    static int Uj<T>(T?[] tomb, Func<int, T> init) where T : class
    {
        int i = Array.IndexOf(tomb, null, 1);
        if (i > 0) tomb[i] = init(i);
        return i;
    }

    /// <summary>A new object, if there is room for one more of its kind; it goes to the background by itself.</summary>
    void Uj(int mx, int my, byte milyet, bool irany)
    {
        Hatter[my, mx] = milyet;
        int i = milyet switch
        {
            MgDenever => Uj(denever, i => new TDenever(this, mx, my, i)),
            MgDongi => Uj(dongi, i => new TDongi(this, mx, my, i)),
            MgTamado => Uj(tamado, i => new TTamado(this, mx, my, i)),
            MgBalJobbAll => Uj(balJobbAll, i => new TBalJobbAll(this, mx, my, i, irany)),
            MgFelLeAll => Uj(felLeAll, i => new TFelLeAll(this, mx, my, i, irany)),
            MgLeggomb => Uj(leggomb, i => new TLeggomb(this, mx, my, i)),
            _ => 0,
        };
        if (i > 0) Hatter[my, mx] = (ushort)(Hatter[my, mx] & 0xff | i << 8);
    }

    /// <summary>TLovo.UjGolyo: a new shot.</summary>
    public void UjGolyo(byte milyen, int mx, int my, bool mirany)
    {
        switch (milyen)
        {
            case MgBalJobb: Uj(balJobb, i => new TBalJobb(this, mx, my, i, mirany)); break;
            case MgFelLe: Uj(felLe, i => new TFelLe(this, mx, my, i, mirany)); break;
            case MgTamadoBomb: Uj(tamadoBomb, i => new TTamadoBomb(this, mx, my, i, mirany)); break;
            case MgRepiBomb: Uj(RepiBomb, i => new TRepiBomb(this, mx, my, i)); break;
        }
    }

    // --- the level ------------------------------------------------------------------------

    /// <summary>Recognises what is in a new column of the level.</summary>
    void Felismer(int mx, byte[] data)
    {
        for (int i = 1; i <= 21; i++)
            Hatter[i, mx] = Cwi2.Glyph(data[i - 1]) switch
            {
                '┴' or '┼' => MgFal,
                'ⁿ' => MgKiloheto,
                '°' => MgEnergia,
                '√' => MgElet,
                '·' => Mg10Pont,
                '∙' => Mg50Pont,
                '²' => MgECsokk,
                _ => 0,
            };
        for (int i = 1; i <= 21; i++)
        {
            switch (Cwi2.Glyph(data[i - 1]))
            {
                case '≈': Uj(mx, i, MgBalJobbAll, Bal); break;
                case '÷': Uj(mx, i, MgBalJobbAll, Jobb); break;
                case '⌡': Uj(mx, i, MgFelLeAll, Fel); break;
                case '⌠': Uj(mx, i, MgFelLeAll, Le); break;
                case '∩': Uj(mx, i, MgDenever, true); break;
                case 'ε': Uj(mx, i, MgDongi, true); break;
                case '╡': Uj(mx, i, MgLeggomb, true); break;
                case '╘': Uj(mx, i, MgTamado, true); break;
                default: continue;
            }
            data[i - 1] = (byte)' ';
        }
    }

    /// <summary>The game goes on from another place of the level (after a lost life).</summary>
    void Ugras(int position)
    {
        UgrasLesz = false;
        MegSemmisit();
        fpos = position; // MSeek
        for (int i = 1; i <= 80; i++)
        {
            var data = Beolvas();
            Felismer(i, data);
            for (int j = 1; j <= 21; j++) UresScr.SetAlso(j, i, data[j - 1]);
        }
    }

    /// <remarks>
    /// At the end of the level REPI.EXE (December 1994) quits, so this does the same. In the last
    /// source (April 1995) that line is a comment, and the level goes on with whatever is in random
    /// places of the first 17 KB of the PC's memory, without an end.
    /// </remarks>
    byte[] Beolvas()
    {
        int kezdet = (fpos + FirstData) * Szovegek.OszlopMeret;
        fpos++;
        if (kezdet + Szovegek.OszlopMeret <= f.Length) return f.AsSpan(kezdet, Szovegek.OszlopMeret).ToArray();
        Vege = true;
        return [.. Enumerable.Repeat((byte)' ', Szovegek.OszlopMeret)];
    }
}
