namespace Jatek95.Dos;

/// <summary>
/// Everything the virtual PC needs from the world around it. The browser app
/// implements it with JavaScript interop; tests implement it with a fake clock.
/// </summary>
public interface IHost
{
    /// <summary>Monotonic real time in milliseconds (performance.now in a browser).</summary>
    double Now { get; }

    /// <summary>Wall-clock time, for Randomize and GetTime.</summary>
    DateTime LocalTime { get; }

    /// <summary>Wait about <paramref name="ms"/> milliseconds of real time.</summary>
    Task Sleep(double ms);

    /// <summary>Give the host a moment (paint, deliver keys) without waiting.</summary>
    Task Yield();

    /// <summary>The program has nothing to do until a key arrives (ReadKey, an idle KeyPressed loop).</summary>
    Task WaitForInput();

    /// <summary>PC speaker on at <paramref name="hz"/> from virtual time <paramref name="vt"/> (ms).</summary>
    void SpeakerOn(double hz, double vt);

    /// <summary>PC speaker off from virtual time <paramref name="vt"/> (ms).</summary>
    void SpeakerOff(double vt);

    /// <summary>A beep of <paramref name="ms"/> that does not hold up the program (BEL).</summary>
    void SpeakerTone(double hz, double ms, double vt);

    /// <summary>
    /// The next piece of digital sound: 8-bit samples, <paramref name="hz"/> of them a second, following the
    /// last piece without a gap. <paramref name="speaker"/>: they come from the PC speaker, not from a sound card.
    /// </summary>
    void PlaySamples(Span<byte> samples, double hz, bool speaker) { }

    /// <summary>The BIOS keyboard flags changed (lock lights).</summary>
    void KeyboardFlagsChanged(int flags) { }

    /// <summary>Persistent key/value storage (localStorage in a browser).</summary>
    string? StorageGet(string key);

    void StorageSet(string key, string value);

    IEnumerable<string> StorageKeys();

    /// <summary>Show on-screen keys for touch screens.</summary>
    void ShowTouchKeys(IReadOnlyList<TouchKey> keys, bool typing, string? scrollLock) { }
}

/// <summary>
/// One on-screen key. <see cref="Key"/> is a KeyboardEvent.key name ("Enter", " ", "ArrowUp", "p", "Shift"...).
/// Keys with the same <see cref="Row"/> stand next to each other.
/// </summary>
public sealed record TouchKey(string Key, string Label, bool Wide = false, int Row = 0);
