using Jatek95.Dos;

namespace Jatek95.Games.Bomba;

/// <summary>CSUCSNEZ.PAS: shows the BOMBA high-score list (orig/JATEK/CSUCSNEZ.PAS).</summary>
public sealed class Csucsnez(Machine m) : PascalProgram(m)
{
    public static Task Run(Machine m) => new Csucsnez(m).Main();

    int i;
    readonly Ad[] csucs = new Ad[11];
    readonly string[] ki = new string[11]; // string[18]
    string pot = ""; // string[5]

    void Hiba()
    {
        WriteLn(L("      A \"CSUCSTAR.TOK\" file nem található !", "      The file \"CSUCSTAR.TOK\" was not found !"));
        CursorOn();
        WriteLn(); Halt();
    }

    void Info()
    {
        WriteLn();
        WriteLn(L("                A BOMBA játék csúcstartóinak megnézése. ", "                Shows the high scores of the BOMBA game. "));
        WriteLn();
    }

    void Menu()
    {
        TextBackground(0); TextColor(2);
        TextBackground(0); TextColor(2);
        GotoXY(26, 6); Write(L("╔═══ Csúcstartók ═══╗", "╔═══ High scores ═══╗"));
        for (int a = 1; a <= 12; a++)
        {
            GotoXY(26, 6 + a);
            Write("║                   ║");
        }
        GotoXY(26, 19); Write("╚═══════════════════╝");
        TextBackground(0); TextColor(2);
        for (int a = 1; a <= 10; a++)
        {
            GotoXY(28, 7 + a);
            Write(ki[a]);
        }
    }

    async Task Main()
    {
        if (ParamStr(1) == "?" || ParamStr(1) == "/?")
        {
            Info();
            Halt();
        }
        CursorOff();
        for (i = 1; i <= 10; i++) csucs[i] = new Ad(Short("             ", 8), 0);
        var f = new TypedFile<Ad>(M, AdCodec.Instance);
        f.Assign("csucstar.tok");
        // {$i-}
        f.Reset();
        if (IOResult() != 0) Hiba();
        // {$i+}
        ClrScr();
        Info();
        while (!f.Eof())
        {
            int idx = f.FilePos() + 1;
            csucs[idx] = f.Read();
        }
        for (i = 1; i <= 10; i++)
        {
            pot = Short(Pascal.Str(csucs[i].Pont), 5);
            ki[i] = Short(csucs[i].Nev + pot, 18);
        }
        Menu();
        while (!await KeyPressed()) { }
        while (await KeyPressed()) await ReadKey();
        f.Close();
        CursorOn();
        TextBackground(0); TextColor(2); ClrScr();
    }
}
