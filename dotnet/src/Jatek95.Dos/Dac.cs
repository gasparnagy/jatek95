namespace Jatek95.Dos;

/// <summary>
/// Digital sound, one sample at a time: a Sound Blaster in its "direct" mode, or the PC speaker used as a
/// one-bit converter (pulse width modulation).
/// </summary>
/// <remarks>
/// The program's fast timer interrupt puts out a sample and then calls <see cref="Tick"/>. A converter holds
/// its last level, so a tick without a new sample is a part of the sound too.
/// </remarks>
public sealed class Dac(IHost host)
{
    /// <summary>The level of silence.</summary>
    public const byte Middle = 128;

    readonly byte[] buffer = new byte[110]; // about 10 ms
    int count;
    double hz;
    bool speaker;
    byte level;
    bool pulse;

    /// <summary>Start to use the Sound Blaster, or the speaker, with this many ticks a second.</summary>
    public void Start(double hz, bool speaker)
    {
        (this.hz, this.speaker) = (hz, speaker);
        (count, level, pulse) = (0, Middle, false);
    }

    /// <summary>A sample for the Sound Blaster (command 10h on port 22Ch).</summary>
    public void Out(byte sample) => level = sample;

    /// <summary>
    /// A pulse for the speaker (port 42h, timer channel 2 in mode 0): the output is low for this many
    /// periods of the 1.19 MHz clock, and high for the rest of the tick.
    /// </summary>
    public void Pulse(int length)
    {
        level = (byte)(255 - Math.Min(255, length * hz * 255 / Speaker.PitHz));
        pulse = true;
    }

    /// <summary>The end of a tick (nothing before <see cref="Start"/>): the sample is as long as the time between two of them.</summary>
    public void Tick()
    {
        if (hz == 0) return;
        if (speaker && !pulse) level = 255; // no new pulse: the output stays high
        pulse = false;
        buffer[count++] = level;
        if (count < buffer.Length) return;
        host.PlaySamples(buffer, hz, speaker);
        count = 0;
    }
}
