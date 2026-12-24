using Jatek95.Dos;

namespace Jatek95.Games.Units;

/// <summary>MTIME: Gaspar's own unit for the timer, which is lost. After the machine code in GAME.PRG.</summary>
public static class MTime
{
    const int TimerClock = 1193182;

    /// <summary>
    /// The interrupts a second that the timer really makes: it can only divide its clock by an integer.
    /// (The unit has 1192737 for the clock.)
    /// </summary>
    public static double RealHz(int hz) => (double)TimerClock / (1192737 / hz);

    /// <summary><c>SetIntVec($1C, ...); SetTimerHz(hz)</c>. The interrupt's sample goes out at its end.</summary>
    public static void SetTimerHz(Machine m, int hz, Action interrupt) =>
        m.Clock.SetFastTimer(RealHz(hz), () =>
        {
            interrupt();
            m.Dac.Tick();
        });

    public static void SetDefaultTimer(Machine m) => m.Clock.SetFastTimer(0, null);
}
