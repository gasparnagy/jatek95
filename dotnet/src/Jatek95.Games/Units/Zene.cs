using Jatek95.Dos;

namespace Jatek95.Games.Units;

/// <summary>ZENE.PAS ("music"), from orig/REPI/ZENE.PAS: the PC speaker sounds that REPIv1 uses.</summary>
public static class Zene
{
    /// <summary>"Error sound": a falling tone.</summary>
    public static async Task Hibahang(Machine m)
    {
        for (int i = 1; i <= 20; i++)
        {
            m.Crt.Sound(440 - i * 20);
            await m.Crt.Delay(10);
        }
        m.Crt.NoSound();
    }

    /// <summary>"Click".</summary>
    public static async Task Katt(Machine m)
    {
        m.Crt.Sound(1000); await m.Crt.Delay(2); m.Crt.NoSound();
    }

    /// <summary>"Step": a move in the menu.</summary>
    public static async Task Lep(Machine m)
    {
        for (int i = 3; i >= 1; i--)
        {
            m.Crt.Sound(200 + i * 30);
            await m.Crt.Delay(8);
            m.Crt.NoSound();
            await m.Crt.Delay(3);
        }
    }
}
