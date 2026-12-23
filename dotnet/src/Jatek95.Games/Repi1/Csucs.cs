using Jatek95.Dos;

namespace Jatek95.Games.Repi1;

/// <summary>
/// A line of the high-score list: <c>mentett = record nev: string[10]; pont: longint; end;</c>
/// (15 bytes in CSUCS.REP).
/// </summary>
public readonly record struct Mentett(string Nev, int Pont);

public sealed class MentettCodec : IRecordCodec<Mentett>
{
    public static readonly MentettCodec Instance = new();

    public int Size => 15;

    public void Encode(Mentett v, Span<byte> output)
    {
        var nev = Pascal.Short(v.Nev, 10);
        output[0] = (byte)nev.Length;
        for (int i = 0; i < nev.Length; i++) output[1 + i] = Cwi2.ToByte(nev[i]);
        BitConverter.TryWriteBytes(output[11..], v.Pont);
    }

    public Mentett Decode(ReadOnlySpan<byte> b)
    {
        var nev = new char[Math.Min((int)b[0], 10)];
        for (int i = 0; i < nev.Length; i++) nev[i] = Cwi2.Chr(b[1 + i]);
        return new Mentett(new string(nev), BitConverter.ToInt32(b[11..]));
    }
}

/// <summary>CSUCS.PAS: the high scores, 10 for each of the three levels (orig/REPI/REGI/CSUCS.PAS).</summary>
public sealed class Csucs(Machine m) : RepiProgram(m)
{
    public static Task Run(Machine m) => new Csucs(m).Main();

    readonly Mentett[] adat = new Mentett[31]; // [1..30]
    int a, me, i, j;
    bool beir;

    async Task Kiir(int b)
    {
        var g = Graph;
        g.InitGraph(Graph.VGA, 1);
        g.SetVisualPage(1);
        g.SetActivePage(0);
        g.ClearViewPort();
        g.SetTextJustify(1, 1);
        g.SetTextStyle(2, Graph.HorizDir, 7);
        // The frame and the title are white (15), but FloodFill stops only at colour 1. On a
        // Hercules card white is 1; on a VGA the pattern runs over them, and they are gone.
        g.Rectangle(g.GetMaxX / 4, 0, 3 * g.GetMaxX / 4, g.GetMaxY);
        g.Rectangle(g.GetMaxX / 2 - 120, 0, g.GetMaxX / 2 + 120, 25);
        g.OutTextXY(g.GetMaxX / 2, 10, T("» » REKORDEREK « «", "» » HIGH SCORES « «"));
        g.SetTextStyle(3, 1, 1);
        g.SetTextJustify(2, 0);
        g.SetFillStyle(11, 1); g.FloodFill(0, 0, 1); g.FloodFill(g.GetMaxX, g.GetMaxY, 1);
        g.OutTextXY(g.GetMaxX - 5, g.GetMaxY - 2, T("Copyright (C) Nagy Gáspár", "Copyright (C) Gáspár Nagy"));
        g.SetTextStyle(0, Graph.HorizDir, 5);
        g.SetTextJustify(0, 2);
        g.OutTextXY(0, 20, " " + Repulo);
        g.SetTextJustify(2, 2);
        g.OutTextXY(g.GetMaxX, 20, "<\u0002/ ");
        g.SetTextJustify(1, 1);
        while (await KeyPressed()) await ReadKey();
        g.SetVisualPage(0);
        g.SetTextStyle(1, Graph.HorizDir, 0);
        for (int c = b; c <= b + 9; c++)
            g.OutTextXY(g.GetMaxX / 2, (c - b) * 30 + 50, adat[c].Nev + "  " + Fmt(adat[c].Pont, 6));
        if (me != 123)
        {
            var pot = Fmt(adat[me].Pont, 6);
            g.OutTextXY(g.GetMaxX / 2 + 1, (me - b) * 30 + 50, adat[me].Nev + "  " + pot);
            g.OutTextXY(g.GetMaxX / 2 + 2, (me - b) * 30 + 50, adat[me].Nev + "  " + pot);
        }
        await ReadKey();
        g.CloseGraph();
    }

    async Task Main()
    {
        string nev, s2;
        int pont;
        while (await KeyPressed()) await ReadKey();
        if (M.ParamCount < 1 || ParamStr(1) != Kulcs)
        {
            nev = "";
            pont = 0;
            s2 = "palya1.kep";
        }
        else
        {
            AssignFile(ParamStr(2));
            nev = GetNev();
            pont = GetPont() & 0xffff; // var pont: word
            s2 = GetFnev();
        }
        a = s2.ToUpperInvariant() switch
        {
            "PALYA1.KEP" => 1,
            "PALYA2.KEP" => 11,
            "PALYA3.KEP" => 21,
            _ => 0,
        };
        if (a == 0) Halt(); // no list for the demo and for other levels

        // The list starts from the CSUCS.REP that came with the game, so "feltolt" (fill up) is not needed.
        var f = new TypedFile<Mentett>(M, MentettCodec.Instance);
        f.Assign("csucs.rep");
        f.Reset();
        if (IOResult() != 0) Halt();
        for (i = 1; i <= 30; i++) adat[i] = f.Read();
        beir = false; me = 123;
        for (i = a; i <= a + 9; i++)
        {
            if (!beir && adat[i].Pont <= pont)
            {
                beir = true;
                for (j = a + 9; j >= i + 1; j--) adat[j] = adat[j - 1];
                adat[i] = new Mentett(Short(nev.PadRight(10), 10), pont);
                me = i;
            }
        }
        // The original saves the list after the screen is closed. Here it is saved first,
        // because a page may be closed while the list is on the screen.
        f.Rewrite();
        for (i = 1; i <= 30; i++) f.Write(adat[i]);
        f.Close();
        await Kiir(a);
    }
}
