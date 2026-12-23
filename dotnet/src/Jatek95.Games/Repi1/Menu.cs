using Jatek95.Dos;

namespace Jatek95.Games.Repi1;

/// <summary>MENU.PAS: choose a level and type your name (orig/REPI/REGI/MENU.PAS).</summary>
public sealed class Menu(Machine m) : RepiProgram(m)
{
    public static Task Run(Machine m) => new Menu(m).Main();

    int x1, x2, y1, y2;
    int melyik, regi;
    string snev = ""; // string[10]

    /// <summary>Ask for another level file. True: Esc, back to the menu.</summary>
    async Task<bool> UjNev()
    {
        var g = Graph;
        g.SetViewPort(g.GetMaxX / 2 - 104, g.GetMaxY / 2 - 20, g.GetMaxX / 2 + 104, g.GetMaxY / 2 + 20, true);
        g.ClearViewPort();
        g.Rectangle(0, 0, 208, 40);
        g.SetTextStyle(2, Graph.HorizDir, 5);
        g.SetTextJustify(1, 2);
        g.OutTextXY(104, 3, T("  Add be a képfile nevét ! ", "  Enter the level file ! "));
        if (!English) g.PutPixel(195, 14, 0);
        g.SetTextStyle(0, Graph.HorizDir, 0);
        g.SetTextJustify(1, 0);
        var s = "";
        g.SetViewPort(g.GetMaxX / 2 - 103, g.GetMaxY / 2, g.GetMaxX / 2 + 103, g.GetMaxY / 2 + 19, true);
        for (;;)
        {
            do
            {
                g.ClearViewPort();
                g.OutTextXY(103, 14, s);
                ch = char.ToUpperInvariant(await ReadKey());
                if (ch is >= '\x21' and <= '\x7e') s = Short(s + ch, 25);
                if (ch == '\b' && s != "") s = s[..^1];
                if (ch == '\0') ch = await ReadKey();
            } while (!(ch is '\x1b' or '\r'));
            if (ch == '\x1b')
            {
                g.SetViewPort(0, 0, g.GetMaxX, g.GetMaxY, true);
                return true;
            }
            if (M.Disk.Exists(s)) break;
            g.ClearViewPort();
            g.SetTextStyle(2, Graph.HorizDir, 5);
            g.OutTextXY(103, 14, T("Hibás file név", "No such file"));
            g.SetTextStyle(0, Graph.HorizDir, 0);
            await Hibahang();
            await ReadKey();
        }
        SetFnev(s);
        return false;
    }

    void Kuld(int m)
    {
        switch (m)
        {
            case 1: Graph.MoveTo(x1 + 5 + (x2 - x1 - 5) / 8, y1 + (y2 - y1) / 2); break;
            case 2: Graph.MoveTo(x1 + 5 + (x2 - x1 - 5) / 8 + (x2 - x1 - 5) / 4, y1 + (y2 - y1) / 2); break;
            case 3: Graph.MoveTo(x1 + 5 + (x2 - x1 - 5) / 8 + (x2 - x1 - 5) / 2, y1 + (y2 - y1) / 2); break;
            case 4: Graph.MoveTo(x1 + 5 + (x2 - x1 - 5) / 8 + 3 * (x2 - x1 - 5) / 4, y1 + (y2 - y1) / 2); break;
        }
    }

    async Task Main()
    {
        if (M.ParamCount < 2 || ParamStr(1) != Kulcs) InditasHiba();
        AssignFile(ParamStr(2));
        var g = Graph;
        g.InitGraph(Graph.Detect, 0);
        g.SetActivePage(0);
        g.SetVisualPage(0);
        g.ClearDevice();
        g.SetColor(White);
        g.SetTextStyle(0, Graph.HorizDir, 18);
        g.SetTextJustify(1, 1);
        g.OutTextXY(g.GetMaxX / 2, g.GetMaxY / 3, Repulo);
        g.SetVisualPage(0);
        g.SetTextStyle(1, Graph.HorizDir, 0);
        g.OutTextXY(g.GetMaxX / 2, 15, "» » » R E P I « « «");
        g.SetTextJustify(2, 0);
        g.SetTextStyle(2, 0, 4);
        g.OutTextXY(g.GetMaxX, g.GetMaxY - 7, T("Copyright (C) Nagy Gáspár 1994 ", "Copyright (C) Gáspár Nagy 1994 "));
        g.SetTextStyle(2, 0, 5);
        x1 = 50; y1 = 2 * g.GetMaxY / 3 - 20;
        x2 = g.GetMaxX - 50; y2 = 2 * g.GetMaxY / 3 + 50;
        g.SetTextJustify(1, 1);
        g.OutTextXY(g.GetMaxX / 2, y2 + 15,
            T("Könnyü             Közepes              Nehéz             Egyéb ",
              "Easy               Medium               Hard              Other "));
        g.SetTextStyle(0, Graph.HorizDir, 4);
        g.SetTextJustify(1, 1);
        melyik = 1; snev = GetNev();
        g.Rectangle(x1, y1, x2, y2);
        g.SetFillStyle(11, 1);
        g.Rectangle(x1 + 5, y1 + 3, x1 + 3 + (x2 - x1 - 10) / 4, y2 - 3);
        g.Rectangle(x1 + 8 + (x2 - x1 - 10) / 4, y1 + 3, x1 + 3 + (x2 - x1 - 10) / 2, y2 - 3);
        g.Rectangle(x1 + 8 + (x2 - x1 - 10) / 2, y1 + 3, x1 + 3 + 3 * (x2 - x1 - 10) / 4, y2 - 3);
        g.Rectangle(x2 - 5, y1 + 3, x2 - 3 - (x2 - x1 - 10) / 4, y2 - 3);
        g.Rectangle(x1, y2 + 30, x1 + 3 + (x2 - x1 - 10) / 4, y2 + 45);
    vissza:
        do
        {
            while (await KeyPressed()) await ReadKey();
            g.SetFillStyle(11, 1);
            if (melyik != 5)
            {
                g.Bar(x1 + 6, y1 + 4, x1 + 2 + (x2 - x1 - 10) / 4, y2 - 4);
                g.Bar(x1 + 9 + (x2 - x1 - 10) / 4, y1 + 4, x1 + 2 + (x2 - x1 - 10) / 2, y2 - 4);
                g.Bar(x1 + 9 + (x2 - x1 - 10) / 2, y1 + 4, x1 + 2 + 3 * (x2 - x1 - 10) / 4, y2 - 4);
                g.Bar(x2 - 6, y1 + 4, x2 - 2 - (x2 - x1 - 10) / 4, y2 - 4);
            }
            g.SetFillStyle(0, 0);
            g.SetTextStyle(2, Graph.HorizDir, 5);
            g.SetTextJustify(1, 2);
            g.Bar(x1 + 1, y2 + 31, x1 + 2 + (x2 - x1 - 10) / 4, y2 + 44);
            g.OutTextXY(x1 + 1 + (1 + (x2 - x1 - 10) / 4) / 2, y2 + 29, snev);
            g.SetTextJustify(2, 2);
            g.OutTextXY(x1 - 9, y2 + 29, T("Név :", "Name:"));
            g.SetTextStyle(2, 0, 4);
            g.SetTextJustify(1, 0);
            if (melyik == 5) g.SetColor(White);
            else g.SetColor(0);
            g.Rectangle(x1 - 3, y2 + 28, x1 + 6 + (x2 - x1 - 10) / 4, y2 + 47);
            g.OutTextXY(x1 + 1 + (1 + (x2 - x1 - 10) / 4) / 2, g.GetMaxY - 4,
                T("Ha Demo-t írsz be, a gép játszik.", "Type Demo and the computer plays."));
            g.SetColor(White);
            g.SetTextStyle(0, Graph.HorizDir, 4);
            g.SetTextJustify(1, 1);
            switch (melyik)
            {
                case >= 1 and <= 4: Kuld(melyik); break;
                case 5: Kuld(regi); break;
            }
            g.OutText(Repulo);
            await Lep();
            ch = await ReadKey();
            if (ch == '\0')
            {
                ch = await ReadKey();
                switch ((int)ch)
                {
                    case 77: // right
                        if (melyik == 4) melyik = 1;
                        else if (melyik != 5) melyik++;
                        break;
                    case 75: // left
                        if (melyik == 1) melyik = 4;
                        else if (melyik != 5) melyik--;
                        break;
                    case 71: melyik = 1; break; // Home
                    case 79: melyik = 4; break; // End
                    case 80 or 81: // down, PgDn
                        if (melyik != 5)
                        {
                            regi = melyik;
                            melyik = 5;
                        }
                        break;
                    case 72 or 73: // up, PgUp
                        // The original also does this when no name box is open, and then the
                        // plane goes back to the box it was in when you last typed a name
                        // (or, before that, to no box at all).
                        melyik = regi;
                        break;
                }
            }
            else
            {
                switch (ch)
                {
                    case '\x1b':
                        await Vege();
                        break;
                    case '\t':
                        if (melyik == 5) melyik = 1;
                        else if (melyik == 4)
                        {
                            regi = melyik;
                            melyik = 5;
                        }
                        else melyik++;
                        break;
                }
                if (melyik == 5)
                {
                    if (Cwi2.ToByte(ch) >= 33) snev = Short(snev + ch, 10);
                    else if (ch == '\b' && snev != "") snev = snev[..^1];
                }
            }
            if (regi == 5) regi = 1;
        } while (ch != '\r');
        if (melyik == 5) melyik = regi;
        switch (melyik)
        {
            case 1: SetFnev("PALYA1.KEP"); break;
            case 2: SetFnev("PALYA2.KEP"); break;
            case 3: SetFnev("PALYA3.KEP"); break;
            case 4: if (await UjNev()) goto vissza; break;
        }
        SetNev(snev);
        if (snev.ToUpperInvariant() == "DEMO") SetFnev("demo");
        g.CloseGraph();
    }
}
