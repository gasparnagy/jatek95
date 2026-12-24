namespace Jatek95.Dos;

/// <summary>
/// Borland Turbo Pascal 7 CRT unit, on top of the virtual text screen.
/// </summary>
/// <remarks>
/// Behaviour follows the original: Write wraps at the window's right edge and
/// scrolls at the bottom, GotoXY outside the window is ignored, ReadKey returns
/// #0 and then the scan code for extended keys, ReadLn echoes and ends with CR LF.
/// </remarks>
public sealed class Crt(Machine m)
{
    public const int Black = 0, Blue = 1, Green = 2, Cyan = 3, Red = 4, Magenta = 5, Brown = 6,
        LightGray = 7, DarkGray = 8, LightBlue = 9, LightGreen = 10, LightCyan = 11,
        LightRed = 12, LightMagenta = 13, Yellow = 14, White = 15, Blink = 128;

    const int Cols = TextScreen.Cols, Rows = TextScreen.Rows;

    /// <summary>Current text attribute. TP takes it from the screen at start-up (normally 07h).</summary>
    public int TextAttr { get; set; } = LightGray;
    public bool CheckBreak { get; set; } = true;

    int winX1, winY1, winX2 = Cols - 1, winY2 = Rows - 1;
    int x, y;
    byte? pendingScan;
    double lastPollVt = -1;

    // --- colours ---------------------------------------------------------------

    public void TextColor(int color)
    {
        // Colours above 15 set the blink bit, like TP: (Attr and $70) or (Color and $8F).
        if ((color & 0xf0) != 0) color = (color & 0x0f) | 0x80;
        TextAttr = (TextAttr & 0x70) | (color & 0x8f);
    }

    public void TextBackground(int color) => TextAttr = (TextAttr & 0x8f) | ((color & 7) << 4);

    // --- window and cursor -----------------------------------------------------

    public void Window(int x1, int y1, int x2, int y2)
    {
        x1--; y1--; x2--; y2--;
        if (x1 < 0 || y1 < 0 || x2 >= Cols || y2 >= Rows || x1 > x2 || y1 > y2) return;
        winX1 = x1; winY1 = y1; winX2 = x2; winY2 = y2;
        GotoXY(1, 1);
    }

    public void GotoXY(int x, int y)
    {
        int nx = winX1 + x - 1, ny = winY1 + y - 1;
        if (x < 1 || y < 1 || nx > winX2 || ny > winY2) return; // ignored, as in TP
        this.x = nx;
        this.y = ny;
        SyncCursor();
    }

    public int WhereX => x - winX1 + 1;
    public int WhereY => y - winY1 + 1;

    /// <summary>Restore the screen state after another program ran (DOS keeps the screen).</summary>
    public void AttachToScreen()
    {
        var s = m.Screen;
        winX1 = 0; winY1 = 0; winX2 = Cols - 1; winY2 = Rows - 1;
        x = s.CursorX;
        y = s.CursorY;
        TextAttr = s.AttrAt(x, y) & 0x7f;
        pendingScan = null;
    }

    void SyncCursor()
    {
        m.Screen.CursorX = x;
        m.Screen.CursorY = y;
    }

    // --- clearing --------------------------------------------------------------

    public void ClrScr()
    {
        for (int yy = winY1; yy <= winY2; yy++)
            for (int xx = winX1; xx <= winX2; xx++) m.Screen.Put(xx, yy, 32, TextAttr);
        x = winX1;
        y = winY1;
        SyncCursor();
    }

    public void ClrEol()
    {
        for (int xx = x; xx <= winX2; xx++) m.Screen.Put(xx, y, 32, TextAttr);
    }

    // --- output ----------------------------------------------------------------

    /// <summary>Pascal Write: strings, chars, integers and booleans, in Pascal's format.</summary>
    public void Write(params object[] values)
    {
        foreach (var v in values)
            foreach (var c in Pascal.Str(v)) WriteByte(Cwi2.ToByte(c));
        SyncCursor();
    }

    public void WriteLn(params object[] values)
    {
        Write(values);
        Write("\r\n");
    }

    void WriteByte(byte b)
    {
        switch (b)
        {
            case 7:
                m.Speaker.Tone(800, 250); // BEL
                return;
            case 8:
                if (x > winX1) x--;
                return;
            case 10:
                LineFeed();
                return;
            case 13:
                x = winX1;
                return;
        }
        m.Screen.Put(x, y, b, TextAttr);
        if (++x > winX2)
        {
            x = winX1;
            LineFeed();
        }
    }

    void LineFeed()
    {
        if (y < winY2)
        {
            y++;
            return;
        }
        var cells = m.Screen.Cells;
        for (int yy = winY1; yy < winY2; yy++)
            for (int xx = winX1; xx <= winX2; xx++) cells[yy * Cols + xx] = cells[(yy + 1) * Cols + xx];
        for (int xx = winX1; xx <= winX2; xx++) m.Screen.Put(xx, winY2, 32, TextAttr);
    }

    // --- input -----------------------------------------------------------------

    public async Task<bool> KeyPressed()
    {
        var kb = m.Keyboard;
        kb.Pump();
        if (pendingScan is not null || kb.HasKey) return true;
        var clock = m.Clock;
        if (clock.Vt == lastPollVt)
        {
            // A "repeat until KeyPressed" loop: no need to spin the CPU like DOS did.
            await clock.WaitForInput();
            clock.Sync();
        }
        else
        {
            await clock.MaybeYield();
        }
        lastPollVt = clock.Vt;
        kb.Pump();
        return kb.HasKey;
    }

    /// <summary><c>while KeyPressed do ReadKey</c>: forget the keys pressed so far.</summary>
    public void ClearKeys()
    {
        m.Keyboard.Pump();
        m.Keyboard.Clear();
        pendingScan = null;
    }

    public async Task<char> ReadKey()
    {
        if (pendingScan is byte s)
        {
            pendingScan = null;
            return Cwi2.Chr(s);
        }
        var kb = m.Keyboard;
        kb.Pump();
        if (!kb.HasKey)
        {
            do
            {
                await m.Clock.WaitForInput();
                kb.Pump();
            } while (!kb.HasKey);
            m.Clock.Sync();
        }
        var k = kb.Take()!.Value;
        if (k.Ascii == 0)
        {
            pendingScan = k.Scan;
            return '\0';
        }
        return Cwi2.Chr(k.Ascii);
    }

    /// <summary>ReadLn into a string (or with no variable: just wait for Enter).</summary>
    public async Task<string> ReadLn()
    {
        var s = "";
        for (;;)
        {
            var c = await ReadKey();
            if (c == '\0') { await ReadKey(); continue; } // extended keys are ignored
            if (c == '\r') break;
            if (c == '\b')
            {
                if (s.Length > 0) { s = s[..^1]; Write("\b \b"); }
                continue;
            }
            if (Cwi2.ToByte(c) < 32) continue;
            if (s.Length < 126) { s += c; Write(c); }
        }
        WriteLn();
        return s;
    }

    // --- time and sound --------------------------------------------------------

    public Task Delay(double ms) => m.Clock.Delay(ms);

    public void Sound(double hz) => m.Speaker.Sound(hz);

    public void NoSound() => m.Speaker.NoSound();
}
