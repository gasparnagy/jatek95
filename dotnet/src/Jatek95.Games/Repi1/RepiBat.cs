using Jatek95.Dos;

namespace Jatek95.Games.Repi1;

/// <summary>REPIBAT.PAS: starts the parts of REPIv1 one after the other (orig/REPI/REGI/REPIBAT.PAS).</summary>
public sealed class RepiBat(Machine m) : RepiProgram(m)
{
    public static Task Run(Machine m) => new RepiBat(m).Main();

    // Gaspar's PC in 1994 repeated a held key about 20 times a second, not the BIOS default
    // 10.9: that is what the recorded key presses in DEMOPLAY.DAT show. The plane is flown
    // with repeating arrow keys, so the game needs it.
    const double RepeatRate = 20;

    string mely = "";

    void Ende()
    {
        KbFlags = KbFlags & 0xef;
        Halt();
    }

    async Task Main()
    {
        KbFlags = KbFlags | 0x10;
        M.Keyboard.RepeatRate = RepeatRate;
        try
        {
            mely = InitFile();
            AssignFile(mely);
            SetPont(0);
            SetFnev("");
            SetNev("");
            await Exec(Demo.Run, "DEMO.EXE", Kulcs, mely);
            if (VegeVan(mely)) Ende();
            for (;;)
            {
                await Exec(Menu.Run, "MENU.EXE", Kulcs, mely);
                if (VegeVan(mely)) Ende();
                await Exec(Repi.Run, "REPI.EXE", GetFnev().Trim(), Kulcs, mely);
                await Exec(Csucs.Run, "CSUCS.EXE", Kulcs, mely);
            }
        }
        finally
        {
            M.Keyboard.RepeatRate = Keyboard.DefaultRepeatRate;
        }
    }
}
