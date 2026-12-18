using Jatek95.Dos;

namespace Jatek95.Games.Units;

/// <summary>
/// CRTKIEG ("CRT kiegészítés", CRT extension): Gaspar's own unit, which is lost.
/// Reconstructed from how the games call it. Only what the ported games need.
/// </summary>
public static class CrtKieg
{
    /// <summary>
    /// In ZENE.PAS (Repi) Gaspar's own hang is just Sound(f), and only the tunes
    /// check Scroll Lock, so this does the same. Set it if it turns out that
    /// crtkieg.hang also checked it.
    /// </summary>
    public static bool HangObeysScrollLock { get; set; }

    /// <summary>hang(f): start a tone.</summary>
    public static void Hang(Machine m, double hz)
    {
        if (HangObeysScrollLock && (m.KbFlags & 0x10) == 0) return;
        m.Crt.Sound(hz);
    }

    /// <summary>Hide the text cursor (INT 10h, AH=01h, CX=2000h).</summary>
    public static void CursorOff(Machine m) => m.Screen.CursorHidden = true;

    /// <summary>Show the normal underline cursor again.</summary>
    public static void CursorOn(Machine m)
    {
        m.Screen.CursorHidden = false;
        m.Screen.CursorStart = 13;
        m.Screen.CursorEnd = 14;
    }
}
