namespace Jatek95.Dos;

/// <summary>
/// PC speaker: a square wave from timer channel 2 of the 8253 PIT.
/// Sound(hz) programs the divisor 1193180 div hz, so the real pitch is
/// 1193180 / divisor, exactly as on the original hardware.
/// </summary>
public sealed class Speaker(IHost host, Clock clock)
{
    public const int PitHz = 1193180;

    /// <summary>The pitch actually playing, or 0 when the speaker is off.</summary>
    public double Playing { get; private set; }

    /// <summary>The pitch the PIT really makes for a requested frequency.</summary>
    public static double PitPitch(double hz)
    {
        var divisor = Math.Clamp(Math.Floor(PitHz / hz), 1, 65535);
        return PitHz / divisor;
    }

    public void Sound(double hz)
    {
        if (hz <= 0) return;
        Playing = PitPitch(hz);
        host.SpeakerOn(Playing, clock.Vt);
    }

    public void NoSound()
    {
        Playing = 0;
        host.SpeakerOff(clock.Vt);
    }

    /// <summary>A beep that does not hold up the program (BIOS-style bell).</summary>
    public void Tone(double hz, double ms) => host.SpeakerTone(PitPitch(hz), ms, clock.Vt);
}
