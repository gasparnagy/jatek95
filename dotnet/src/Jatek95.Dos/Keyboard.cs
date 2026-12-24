namespace Jatek95.Dos;

/// <summary>A key in the BIOS buffer: ASCII code (0 for extended keys) and scan code.</summary>
public readonly record struct Key(byte Ascii, byte Scan);

/// <summary>
/// The BIOS keyboard: a 15-key type-ahead buffer of (ASCII, scan code) pairs,
/// typematic repeat at the BIOS default rate, and the shift/lock flags byte
/// at 0040:0017 (= 0000:0417).
/// </summary>
public sealed class Keyboard(IHost host)
{
    public const int RShift = 0x01, LShift = 0x02, Ctrl = 0x04, Alt = 0x08,
        ScrollLock = 0x10, NumLock = 0x20, CapsLock = 0x40, Insert = 0x80;

    // Scan codes of keys that have no ASCII value (they read as #0 + scan code).
    static readonly Dictionary<string, byte> Extended = new()
    {
        ["F1"] = 0x3b, ["F2"] = 0x3c, ["F3"] = 0x3d, ["F4"] = 0x3e, ["F5"] = 0x3f, ["F6"] = 0x40,
        ["F7"] = 0x41, ["F8"] = 0x42, ["F9"] = 0x43, ["F10"] = 0x44, ["F11"] = 0x85, ["F12"] = 0x86,
        ["Home"] = 0x47, ["ArrowUp"] = 0x48, ["PageUp"] = 0x49, ["ArrowLeft"] = 0x4b, ["ArrowRight"] = 0x4d,
        ["End"] = 0x4f, ["ArrowDown"] = 0x50, ["PageDown"] = 0x51, ["Insert"] = 0x52, ["Delete"] = 0x53,
    };

    public static readonly Key Enter = new(13, 0x1c);
    public static readonly Key Escape = new(27, 0x01);
    public static readonly Key Backspace = new(8, 0x0e);
    public static readonly Key Tab = new(9, 0x0f);

    static readonly Dictionary<string, Key> Special = new()
    {
        ["Enter"] = Enter, ["Escape"] = Escape, ["Backspace"] = Backspace, ["Tab"] = Tab,
    };

    // BIOS typematic default: 500 ms delay.
    const double RepeatDelay = 500;

    /// <summary>BIOS default typematic rate, characters per second.</summary>
    public const double DefaultRepeatRate = 10.9;

    /// <summary>Typematic rate in characters per second, as set with MODE CON RATE=.</summary>
    public double RepeatRate { get; set; } = DefaultRepeatRate;

    const int BufferSize = 15;

    readonly Queue<Key> buffer = new();
    Key heldKey;
    string heldId = "";
    double nextRepeat;

    /// <summary>The flags byte at 0000:0417.</summary>
    public int Flags { get; private set; }

    /// <summary>Called when a key is pressed (used to unlock audio).</summary>
    public event Action? Activity;

    public bool HasKey => buffer.Count > 0;

    /// <summary>Take the next key from the buffer, or null.</summary>
    public Key? Take() => buffer.TryDequeue(out var k) ? k : null;

    public void Clear() => buffer.Clear();

    public void SetFlags(int flags)
    {
        Flags = flags & 0xff;
        host.KeyboardFlagsChanged(Flags);
    }

    public void ToggleScrollLock() => SetFlags(Flags ^ ScrollLock);

    public void Push(Key key)
    {
        if (buffer.Count >= BufferSize) return; // full: the BIOS drops it
        buffer.Enqueue(key);
    }

    /// <summary>Put the typematic repeats that are due into the buffer.</summary>
    public void Pump()
    {
        if (heldId == "") return;
        var now = host.Now;
        while (now >= nextRepeat)
        {
            Push(heldKey);
            nextRepeat += 1000 / RepeatRate;
        }
    }

    /// <summary>The BIOS key for a KeyboardEvent.key name, or null if DOS would not see one.</summary>
    public static Key? FromKeyName(string name, bool ctrl = false)
    {
        if (Extended.TryGetValue(name, out var scan)) return new Key(0, scan);
        if (Special.TryGetValue(name, out var special)) return special;
        if (name.Length == 1)
        {
            char c = name[0];
            if (ctrl && char.IsAsciiLetter(c)) return new Key((byte)(char.ToUpperInvariant(c) - 64), 0);
            if (ctrl || !Cwi2.Contains(c)) return null;
            return new Key(Cwi2.ToByte(c), 0);
        }
        return null;
    }

    // --- INT 9 -----------------------------------------------------------------

    // Scan codes by the place of the key (KeyboardEvent.code). The grey arrows and the numeric
    // keypad have the same ones.
    static readonly Dictionary<string, byte[]> ScanCodes = MakeScanCodes();

    static Dictionary<string, byte[]> MakeScanCodes()
    {
        var codes = new Dictionary<string, byte[]>
        {
            ["Pause"] = [29, 69], // the keyboard sends Ctrl + Num Lock for it
        };
        void Row(int first, params string[] names)
        {
            for (int i = 0; i < names.Length; i++) codes[names[i]] = [(byte)(first + i)];
        }
        static string[] Letters(string row) => [.. row.Select(c => $"Key{c}")];
        Row(1, "Escape", "Digit1", "Digit2", "Digit3", "Digit4", "Digit5", "Digit6", "Digit7", "Digit8", "Digit9",
            "Digit0", "Minus", "Equal", "Backspace", "Tab");
        Row(16, [.. Letters("QWERTYUIOP"), "BracketLeft", "BracketRight", "Enter", "ControlLeft"]);
        Row(30, [.. Letters("ASDFGHJKL"), "Semicolon", "Quote", "Backquote", "ShiftLeft", "Backslash"]);
        Row(44, [.. Letters("ZXCVBNM"), "Comma", "Period", "Slash", "ShiftRight", "NumpadMultiply", "AltLeft", "Space",
            "CapsLock", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "NumLock", "ScrollLock"]);
        Row(71, "Numpad7", "Numpad8", "Numpad9", "NumpadSubtract", "Numpad4", "Numpad5", "Numpad6", "NumpadAdd",
            "Numpad1", "Numpad2", "Numpad3", "Numpad0", "NumpadDecimal");
        Row(71, "Home", "ArrowUp", "PageUp");
        Row(79, "End", "ArrowDown", "PageDown", "Insert", "Delete");
        (codes["ArrowLeft"], codes["ArrowRight"]) = ([75], [77]);
        (codes["ControlRight"], codes["AltRight"], codes["NumpadEnter"], codes["NumpadDivide"]) = ([29], [56], [28], [53]);
        return codes;
    }

    // The keys that are down, as the program's own interrupt handler has seen them.
    readonly Dictionary<string, byte[]> down = [];

    /// <summary>
    /// A program's own handler of the keyboard interrupt (INT 9), or null. It gets the scan code
    /// of every key that goes down, and the same + 80h when it goes up. While there is one, the
    /// BIOS sees no keys.
    /// </summary>
    public Action<byte>? Interrupt
    {
        get;
        set
        {
            field = value;
            down.Clear();
            StopRepeat();
        }
    }

    bool InterruptDown(string code, string id)
    {
        if (!ScanCodes.TryGetValue(code, out var scans)) return false;
        down[id] = scans;
        foreach (var scan in scans) Interrupt!(scan);
        return true;
    }

    void InterruptUp(string id)
    {
        if (!down.Remove(id, out var scans)) return;
        foreach (var scan in scans) Interrupt?.Invoke((byte)(scan | 0x80));
    }

    /// <summary>A key goes down on the screen (a touch key), by its KeyboardEvent.key name, until Release(id).</summary>
    public void Press(string name, string id)
    {
        if (Interrupt is not null)
        {
            Activity?.Invoke();
            InterruptDown(name == " " ? "Space" : name.Length == 1 ? $"Key{char.ToUpperInvariant(name[0])}" : name, id);
        }
        else if (FromKeyName(name) is Key k)
        {
            Press(k, id);
        }
    }

    // --- the real keyboard -----------------------------------------------------

    /// <summary>A key went down on the real keyboard. Returns true if the browser should not handle it.</summary>
    public bool KeyDown(string key, string code, bool shift, bool ctrl, bool alt, bool meta, bool repeat)
    {
        Activity?.Invoke();
        UpdateShift(shift, ctrl, alt);
        if (meta) return false; // leave browser shortcuts alone
        if (Interrupt is not null) return InterruptDown(code, code);
        switch (key)
        {
            case "ScrollLock": ToggleScrollLock(); return true;
            case "NumLock": SetFlags(Flags ^ NumLock); return false;
            case "CapsLock": SetFlags(Flags ^ CapsLock); return false;
        }
        if (ctrl && alt) return false; // AltGr combinations are not passed on
        var k = FromKeyName(key, ctrl && !alt);
        if (k is null) return false;
        if (!repeat) Press(k.Value, code); // we do our own typematic repeat at the BIOS rate
        return true;
    }

    public void KeyUp(string code, bool shift, bool ctrl, bool alt)
    {
        UpdateShift(shift, ctrl, alt);
        Release(code);
    }

    void UpdateShift(bool shift, bool ctrl, bool alt)
    {
        int f = Flags & ~(LShift | RShift | Ctrl | Alt);
        if (shift) f |= LShift;
        if (ctrl) f |= Ctrl;
        if (alt) f |= Alt;
        if (f != Flags) SetFlags(f);
    }

    /// <summary>A key goes down and stays down (repeating at the BIOS rate) until Release(id).</summary>
    public void Press(Key key, string id)
    {
        Activity?.Invoke();
        Push(key);
        heldKey = key;
        heldId = id;
        nextRepeat = host.Now + RepeatDelay;
    }

    public void Release(string id)
    {
        if (id == heldId) StopRepeat();
        InterruptUp(id);
    }

    public void StopRepeat() => heldId = "";

    /// <summary>Nothing is held down any more (the page lost the keyboard, so key releases are not seen).</summary>
    public void ReleaseAll()
    {
        StopRepeat();
        foreach (var id in down.Keys.ToList()) InterruptUp(id);
        UpdateShift(false, false, false);
    }

    /// <summary>The Shift key itself went down or up (an on-screen key).</summary>
    public void SetShift(bool down)
    {
        Activity?.Invoke();
        SetFlags(down ? Flags | LShift : Flags & ~LShift);
    }

    /// <summary>Type text that came from somewhere else (the phone's own keyboard).</summary>
    public void TypeText(string text)
    {
        Activity?.Invoke();
        foreach (var c in text)
        {
            if (c == '\n') Push(Enter);
            else if (c >= ' ' && Cwi2.Contains(c)) Push(new Key(Cwi2.ToByte(c), 0));
        }
    }
}
