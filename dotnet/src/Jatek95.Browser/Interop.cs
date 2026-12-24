using System.Runtime.InteropServices.JavaScript;
using Jatek95.Dos;

namespace Jatek95.Browser;

/// <summary>
/// The thin seam between .NET and the page. Imports are implemented in main.js;
/// exports are called from main.js for keys, touch buttons and animation frames.
/// </summary>
public static partial class Interop
{
    const string Module = "main.js";

    // --- imports (JavaScript side) -------------------------------------------------

    [JSImport("now", Module)]
    internal static partial double Now();

    [JSImport("sleep", Module)]
    [return: JSMarshalAs<JSType.Promise<JSType.Void>>]
    internal static partial Task Sleep(double ms);

    [JSImport("yieldToBrowser", Module)]
    [return: JSMarshalAs<JSType.Promise<JSType.Void>>]
    internal static partial Task YieldToBrowser();

    [JSImport("present", Module)]
    internal static partial void Present([JSMarshalAs<JSType.MemoryView>] Span<byte> rgba, int width, int height);

    [JSImport("speaker.on", Module)]
    internal static partial void SpeakerOn(double hz, double vt);

    [JSImport("speaker.off", Module)]
    internal static partial void SpeakerOff(double vt);

    [JSImport("speaker.tone", Module)]
    internal static partial void SpeakerTone(double hz, double ms, double vt);

    [JSImport("speaker.samples", Module)]
    internal static partial void PlaySamples([JSMarshalAs<JSType.MemoryView>] Span<byte> samples, double hz, bool speaker);

    [JSImport("setLeds", Module)]
    internal static partial void SetLeds(int flags);

    [JSImport("storage.get", Module)]
    internal static partial string? StorageGet(string key);

    [JSImport("storage.set", Module)]
    internal static partial void StorageSet(string key, string value);

    [JSImport("storage.keys", Module)]
    internal static partial string[] StorageKeys();

    [JSImport("touch.show", Module)]
    internal static partial void ShowTouchKeys(string json);

    // --- exports (called by JavaScript) ----------------------------------------------

    internal static Machine? Machine { get; set; }

    static readonly byte[] Pixels = new byte[640 * 480 * 4]; // the biggest screen
    static GraphScreen? shown;

    /// <summary>One animation frame: redraw what changed and hand the pixels to the canvas.</summary>
    [JSExport]
    public static void Frame(double now)
    {
        if (Machine is null) return;
        if (Machine.Graphics is GraphScreen g)
        {
            shown = g;
            if (g.Render(Pixels)) Present(Pixels.AsSpan(0, g.Width * g.Height * 4), g.Width, g.Height);
            return;
        }
        if (shown is not null)
        {
            // Back from a graphics mode, which used the same buffer.
            shown = null;
            Machine.Screen.Invalidate();
        }
        if (Machine.Screen.Render((int)(now / (1000.0 / 70)), Pixels))
            Present(Pixels.AsSpan(0, TextScreen.Width * TextScreen.Height * 4), TextScreen.Width, TextScreen.Height);
    }

    [JSExport]
    public static bool KeyDown(string key, string code, bool shift, bool ctrl, bool alt, bool meta, bool repeat) =>
        Machine?.Keyboard.KeyDown(key, code, shift, ctrl, alt, meta, repeat) ?? false;

    [JSExport]
    public static void KeyUp(string code, bool shift, bool ctrl, bool alt) => Machine?.Keyboard.KeyUp(code, shift, ctrl, alt);

    [JSExport]
    public static void Blur() => Machine?.Keyboard.ReleaseAll();

    /// <summary>The mouse (or a finger) at a pixel of the screen. Action: 0 move, 1 down, 2 up.</summary>
    [JSExport]
    public static void Mouse(int action, int x, int y, bool right) => Machine?.Mouse.Post(new((MouseAction)action, x, y, right));

    /// <summary>Does the running program use the mouse?</summary>
    [JSExport]
    public static bool UsesMouse() => Machine?.Mouse.Enabled ?? false;

    /// <summary>An on-screen key went down (id identifies the button, for the release).</summary>
    [JSExport]
    public static void TouchDown(string key, string id)
    {
        if (key == "Shift") Machine?.Keyboard.SetShift(true);
        else Machine?.Keyboard.Press(key, id);
    }

    [JSExport]
    public static void TouchUp(string key, string id)
    {
        if (key == "Shift") Machine?.Keyboard.SetShift(false);
        else Machine?.Keyboard.Release(id);
    }

    [JSExport]
    public static void TypeText(string text) => Machine?.Keyboard.TypeText(text);

    [JSExport]
    public static void ToggleScrollLock() => Machine?.Keyboard.ToggleScrollLock();

    /// <summary>The screen as text, for debugging and automated checks.</summary>
    [JSExport]
    public static string ScreenText() => Machine?.Screen.Text() ?? "";
}
