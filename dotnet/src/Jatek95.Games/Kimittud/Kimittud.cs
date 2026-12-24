using Jatek95.Dos;

namespace Jatek95.Games.Kimittud;

/// <summary>
/// KIMITTUD.PAS (orig/KIMITTUD, 1996): the small program that starts the big ones, MENU, GAME, BEALL (settings) and
/// INFO, one after the other, so that only one of them is in the memory.
/// </summary>
public sealed class Kimittud(Machine m) : PascalProgram(m)
{
    public static Task Run(Machine m) => new Kimittud(m).Main();

    // The .PRG files are .EXE files that only start with this parameter.
    const string Jelszo = "·⌡≡δµß▄╫╥═╚";

    async Task Main()
    {
        var data = new Filer(M) { MenuExitCode = 0 };
        data.Done();
        for (;;)
        {
            await Exec(Menu.Run, "MENU.PRG", Jelszo);
            data = new Filer(M);
            switch (data.MenuExitCode)
            {
                case 0:
                    new Graph(M).RestoreCrtMode(); // MOV AX,0003h / INT 10h
                    WriteLn();
                    WriteLn("            Programmed by");
                    WriteLn();
                    // The original has an address and a phone number after the name.
                    WriteLn("             ════   ╔═══");
                    WriteLn("            ║       ║   ║");
                    WriteLn("            ║  ═╗ & ╠═══    ┌─    ┌┐       NAGY GASPAR");
                    WriteLn("            ║   ║   ║   ║   └─┐┌─┐┼ ┼");
                    WriteLn("             ═══╝   ╚═══    ──┘└─┘│ └");
                    WriteLn();
                    WriteLn("            ß tester: Nagy Bence");
                    WriteLn();
                    Halt();
                    break;
                case 3: await Exec(Beall.Run, "BEALL.PRG", Jelszo); break;
                case 4: await Exec(Info.Run, "INFO.PRG", Jelszo); break;
                case 5: await Exec(Game.Run, "GAME.PRG", Jelszo); break;
            }
        }
    }
}

/// <summary>INFO.PAS: one picture with the rules.</summary>
public sealed class Info(Machine m) : KimittudProgram(m)
{
    public static async Task Run(Machine m)
    {
        var info = new Info(m);
        info.G.InitGraph(Graph.SVGA256, 0);
        info.PcxView("INFO.KPC");
        await info.ReadKey();
    }
}
