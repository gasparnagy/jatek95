using System.Text;
using System.Text.Json;
using Jatek95.Dos;

namespace Jatek95.Browser;

/// <summary>The virtual PC's host in a browser page, through <see cref="Interop"/>.</summary>
sealed class BrowserHost : IHost
{
    public double Now => Interop.Now();

    public DateTime LocalTime => DateTime.Now;

    public Task Sleep(double ms) => Interop.Sleep(ms);

    public Task Yield() => Interop.YieldToBrowser();

    // Poll for keys about once a frame while the program waits.
    public Task WaitForInput() => Interop.Sleep(10);

    public void SpeakerOn(double hz, double vt) => Interop.SpeakerOn(hz, vt);

    public void SpeakerOff(double vt) => Interop.SpeakerOff(vt);

    public void SpeakerTone(double hz, double ms, double vt) => Interop.SpeakerTone(hz, ms, vt);

    public void PlaySamples(Span<byte> samples, double hz, bool speaker) => Interop.PlaySamples(samples, hz, speaker);

    public void KeyboardFlagsChanged(int flags) => Interop.SetLeds(flags);

    public string? StorageGet(string key) => Interop.StorageGet(key);

    public void StorageSet(string key, string value) => Interop.StorageSet(key, value);

    public IEnumerable<string> StorageKeys() => Interop.StorageKeys();

    public void ShowTouchKeys(IReadOnlyList<TouchKey> keys, bool typing, string? scrollLock)
    {
        var buffer = new MemoryStream();
        using (var w = new Utf8JsonWriter(buffer))
        {
            w.WriteStartObject();
            w.WriteStartArray("keys");
            foreach (var k in keys)
            {
                w.WriteStartObject();
                w.WriteString("key", k.Key);
                w.WriteString("label", k.Label);
                w.WriteBoolean("wide", k.Wide);
                w.WriteNumber("row", k.Row);
                w.WriteEndObject();
            }
            w.WriteEndArray();
            w.WriteBoolean("typing", typing);
            if (scrollLock is null) w.WriteNull("scrollLock");
            else w.WriteString("scrollLock", scrollLock);
            w.WriteEndObject();
        }
        Interop.ShowTouchKeys(Encoding.UTF8.GetString(buffer.ToArray()));
    }
}
