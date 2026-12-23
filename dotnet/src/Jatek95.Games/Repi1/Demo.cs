using Jatek95.Dos;

namespace Jatek95.Games.Repi1;

/// <summary>DEMO.PAS: the title screen and the plane that flies towards you (orig/REPI/REGI/DEMO.PAS).</summary>
/// <remarks>
/// The credits that follow in the Hercules version (REPIv1H) are commented out in this one.
/// </remarks>
public sealed class Demo(Machine m) : RepiProgram(m)
{
    public static Task Run(Machine m) => new Demo(m).Main();

    int i;

    async Task GombNyom()
    {
        ch = await ReadKey();
        if (ch == '\x1b') await Vege();
        while (await KeyPressed()) await ReadKey();
    }

    async Task Animacio() // procedure demo
    {
        int ac = 0;
        Graph.SetActivePage(0);
        Graph.SetVisualPage(0);
        Graph.ClearViewPort();
        Graph.SetTextJustify(1, 1);
        for (i = 1; i <= 22; i++)
        {
            Graph.SetTextStyle(Graph.DefaultFont, Graph.HorizDir, i);
            ac = 1 - ac;
            Graph.SetActivePage(ac); Graph.ClearViewPort();
            Graph.OutTextXY(Graph.GetMaxX / 2, Graph.GetMaxY / 2, Repulo);
            Graph.SetVisualPage(ac);
            // There is no Delay in the original: drawing took this long.
            await Delay(20 + 5 * i);
            if (await KeyPressed() && i > 3)
            {
                await GombNyom();
                return;
            }
        }
        Graph.SetTextStyle(Graph.DefaultFont, Graph.HorizDir, 2);
        Graph.SetTextJustify(0, 2);
        Graph.MoveTo(0, 0);
        for (i = 1; i <= 5; i++) Graph.OutText("* REPI * ");
        Graph.SetTextJustify(0, 0);
        Graph.MoveTo(0, 347);
        for (i = 1; i <= 4; i++) Graph.OutText(" " + Repulo + " ");
        Graph.OutText("     ");
        for (i = 1; i <= 4; i++) Graph.OutText(" <\u0002/ ");
    }

    async Task Main()
    {
        if (M.ParamCount < 2 || ParamStr(1) != Kulcs) InditasHiba();
        AssignFile(ParamStr(2));
        Graph.InitGraph(Graph.VGA, 1);
        Graph.SetActivePage(1);
        Graph.SetVisualPage(1);
        Graph.ClearViewPort();
        Graph.SetActivePage(0);
        Graph.ClearViewPort();
        Graph.SetTextStyle(0, Graph.HorizDir, 23);
        Graph.SetTextJustify(1, 1);
        Graph.OutTextXY(Graph.GetMaxX / 2, Graph.GetMaxY / 2, Repulo);
        Graph.SetVisualPage(0);
        Graph.SetTextStyle(1, Graph.HorizDir, 0);
        Graph.OutTextXY(Graph.GetMaxX / 2, 15, "» » » R E P I « « «");
        Graph.SetTextJustify(2, 0);
        Graph.SetTextStyle(2, Graph.HorizDir, 5);
        // 719 is the right edge of a Hercules screen, so on a VGA the end of the line is cut off.
        Graph.OutTextXY(719, 340, T("Copyright (C) Nagy Gáspár 1994 ", "Copyright (C) Gáspár Nagy 1994 "));
        ch = await ReadKey();
        if (ch == '\x1b') await Vege();
        await Delay(500);
        Graph.ClearDevice();
        while (await KeyPressed()) await ReadKey();
        await Animacio();
        Graph.CloseGraph();
    }
}
