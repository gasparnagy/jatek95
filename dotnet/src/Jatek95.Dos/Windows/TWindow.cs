namespace Jatek95.Dos.Windows;

/// <summary>A line of a menu. A line without text is a separator.</summary>
public sealed record TMenuItem(string Text, string Key = "", Func<Task>? Action = null, Func<bool>? Checked = null);

public sealed record TMenu(string Text, IReadOnlyList<TMenuItem> Items);

/// <summary>A push button in the client area of a window.</summary>
public sealed class TButton(int x, int y, int w, int h, string text, Func<Task> action)
{
    public int X { get; } = x;
    public int Y { get; } = y;
    public int W { get; } = w;
    public int H { get; } = h;
    public string Text { get; } = text;
    public Func<Task> Action { get; } = action;
    public bool Visible { get; set; } = true;
    public bool Enabled { get; set; } = true;
    /// <summary>Enter pushes it.</summary>
    public bool Default { get; set; }

    internal bool Contains(int x, int y) => x >= X && x < X + W && y >= Y && y < Y + H;
}

/// <summary>
/// The main window of a Windows 3.1 program, in the style of Borland's ObjectWindows: the messages
/// of Windows arrive in virtual methods. The window is the whole screen of the PC here; the frame,
/// the title bar, the menu and the message boxes are drawn like those of Windows.
/// </summary>
public abstract class TWindow
{
    const int CaptionHeight = 20, MenuHeight = 18;
    const int ClientTop = CaptionHeight + MenuHeight;
    const int ItemHeight = 18, SeparatorHeight = 7;
    const double DoubleClick = 500;

    protected Machine M { get; }
    readonly string title;
    readonly int width, height;
    readonly Bitmap surface;
    readonly List<TMenu> menus = []; // the first one is the system menu, behind the box on the left of the title bar
    readonly Queue<(double Hz, double Ms)> beeps = new();
    double nextBeep, nextTimer, lastBoxClick = double.NegativeInfinity;
    bool dirty = true, closed, iconic, iconPressed;

    int openMenu = -1, selectedItem = -1;
    TButton? pushed;
    bool pushedInside;

    // the message box
    string[]? dialogText;
    string dialogTitle = "";
    TButton[] dialogButtons = [];

    protected List<TButton> Buttons { get; } = [];

    /// <summary>Time between two <see cref="WMTimer"/> calls in ms.</summary>
    protected double TimerInterval { get; set; } = 50;

    protected TWindow(Machine m, string title, int clientWidth, int clientHeight)
    {
        M = m;
        this.title = title;
        (width, height) = (clientWidth, clientHeight + ClientTop);
        surface = new Bitmap(width, height);
        menus.Add(new TMenu("", [
            new(T("Kis méret", "Minimize"), Action: Minimize),
            new(""),
            new(T("Bezárás", "Close"), Action: Close),
        ]));
    }

    protected bool English => M.Language == Language.English;
    protected string T(string hu, string en) => English ? en : hu;

    protected void AddMenu(TMenu menu) => menus.Add(menu);

    // --- the messages ---------------------------------------------------------------

    protected abstract void Paint(DC dc);
    /// <summary>Draw the 32x32 icon of the minimized window.</summary>
    protected abstract void PaintIcon(DC dc);
    protected virtual void WMMouseMove(int x, int y) { }
    protected virtual void WMLButtonDown(int x, int y) { }
    protected virtual Task WMLButtonUp(int x, int y) => Task.CompletedTask;
    protected virtual void WMRButtonDown(int x, int y) { }
    protected virtual Task WMTimer() => Task.CompletedTask;
    protected virtual Task WMKeyDown(Key key) => Task.CompletedTask;
    /// <summary>May the window close?</summary>
    protected virtual Task<bool> CanClose() => Task.FromResult(true);

    /// <summary>The picture has changed: Paint will be called.</summary>
    protected void Invalidate() => dirty = true;

    /// <summary>Tones on the PC speaker, one after the other; the program goes on meanwhile.</summary>
    protected void Beep(params ReadOnlySpan<(double Hz, double Ms)> tones)
    {
        foreach (var t in tones) beeps.Enqueue(t);
    }

    Task Minimize()
    {
        iconic = true;
        iconPressed = false;
        return Task.CompletedTask;
    }

    protected async Task Close()
    {
        if (await CanClose()) closed = true;
    }

    /// <summary>Show the window, and handle its messages until it is closed.</summary>
    public async Task Run()
    {
        M.Graphics = new GraphScreen(width, height, 1, ownPalette: Colors.Palette);
        M.Mouse.Enabled = true;
        try
        {
            await MessageLoop(() => closed);
        }
        finally
        {
            M.Graphics = null;
        }
    }

    async Task MessageLoop(Func<bool> done)
    {
        while (!done())
        {
            while (!done() && M.Mouse.Take() is MouseEvent e)
            {
                await Mouse(e);
                dirty = true;
            }
            M.Keyboard.Pump();
            while (!done() && M.Keyboard.Take() is Key key)
            {
                await KeyDown(key);
                dirty = true;
            }
            if (done()) break;

            double now = M.Host.Now;
            if (now >= nextBeep && beeps.TryDequeue(out var beep))
            {
                M.Speaker.Tone(beep.Hz, beep.Ms);
                nextBeep = now + beep.Ms + 15;
            }
            // The game stands still behind a menu or a message box.
            if (now >= nextTimer && dialogText is null && openMenu < 0 && !iconic)
            {
                nextTimer = Math.Max(nextTimer + TimerInterval, now);
                await WMTimer();
            }
            if (dirty) Redraw();
            await M.Clock.Poll();
        }
    }

    /// <summary>A message box; waits for the answer, which is the number of the button.</summary>
    protected async Task<int> MessageBox(string text, string caption, params string[] buttons)
    {
        int answer = -1;
        dialogText = text.Split('\n');
        dialogTitle = caption;
        const int w = 76, gap = 12;
        var (_, y, _, h) = DialogRect(dialogText.Length);
        int x = (width - buttons.Length * w - (buttons.Length - 1) * gap) / 2;
        dialogButtons = [.. buttons.Select((b, i) => new TButton(x + i * (w + gap), y + h - 38, w, 25, b, () =>
        {
            answer = i;
            return Task.CompletedTask;
        }) { Default = i == 0 })];
        dirty = true;
        await MessageLoop(() => answer >= 0);
        dialogText = null;
        dialogButtons = [];
        dirty = true;
        return answer;
    }

    (int X, int Y, int W, int H) DialogRect(int lines)
    {
        int w = width - 16, h = 24 + 14 + lines * 15 + 52;
        return (8, (height - h) / 2, w, h);
    }

    // --- mouse and keyboard ------------------------------------------------------------

    async Task Mouse(MouseEvent e)
    {
        if (iconic)
        {
            // a click that starts here: not the end of the one that made the icon
            if (e.Action == MouseAction.Down) iconPressed = true;
            else if (e.Action == MouseAction.Up && iconPressed) iconic = false;
            return;
        }
        bool dialog = dialogText is not null;
        if (e.Right)
        {
            if (e.Action == MouseAction.Down && !dialog && openMenu < 0 && e.Y >= ClientTop) WMRButtonDown(e.X, e.Y - ClientTop);
            return;
        }
        if (!dialog && await MenuMouse(e)) return;

        // buttons: of the message box on the whole window, or of the window in its client area
        int bx = e.X, by = dialog ? e.Y : e.Y - ClientTop;
        if (pushed is null && e.Action == MouseAction.Down)
        {
            pushed = (dialog ? dialogButtons : Buttons.AsEnumerable()).FirstOrDefault(b => b is { Visible: true, Enabled: true } && b.Contains(bx, by));
            pushedInside = pushed is not null;
            if (pushed is not null) return;
        }
        if (pushed is not null)
        {
            pushedInside = pushed.Contains(bx, by);
            if (e.Action != MouseAction.Up) return;
            var button = pushed;
            pushed = null;
            if (pushedInside) await button.Action();
            return;
        }
        if (dialog) return;
        switch (e.Action)
        {
            case MouseAction.Move: WMMouseMove(e.X, e.Y - ClientTop); break;
            case MouseAction.Down: WMLButtonDown(e.X, e.Y - ClientTop); break;
            case MouseAction.Up: await WMLButtonUp(e.X, e.Y - ClientTop); break;
        }
    }

    bool menuPressed; // the button is down since it opened the menu

    async Task<bool> MenuMouse(MouseEvent e)
    {
        int title = MenuTitleAt(e.X, e.Y);
        if (openMenu < 0)
        {
            if (e.Action != MouseAction.Down || e.Y is < 0 or >= ClientTop) return false;
            if (title >= 0)
            {
                if (title == 0)
                {
                    // a double click on the box closes the window
                    if (M.Host.Now - lastBoxClick < DoubleClick)
                    {
                        await Close();
                        return true;
                    }
                    lastBoxClick = M.Host.Now;
                }
                (openMenu, selectedItem, menuPressed) = (title, -1, true);
            }
            else if (e.Y < CaptionHeight && e.X >= width - CaptionHeight)
            {
                await Minimize();
            }
            return true;
        }
        switch (e.Action)
        {
            case MouseAction.Move:
                if (menuPressed && title >= 0) openMenu = title;
                selectedItem = ItemAt(e.X, e.Y);
                break;
            case MouseAction.Down:
                menuPressed = true;
                if (title == 0 && openMenu == 0 && M.Host.Now - lastBoxClick < DoubleClick)
                {
                    openMenu = -1;
                    await Close();
                }
                else if (title >= 0 && title != openMenu)
                {
                    openMenu = title;
                }
                else if (ItemAt(e.X, e.Y) < 0)
                {
                    openMenu = -1;
                }
                break;
            case MouseAction.Up:
                menuPressed = false;
                int item = ItemAt(e.X, e.Y);
                if (item >= 0) await Pick(item);
                else if (title < 0 && !InsideMenu(e.X, e.Y)) openMenu = -1;
                break;
        }
        return true;
    }

    async Task Pick(int item)
    {
        var action = menus[openMenu].Items[item].Action;
        openMenu = -1;
        if (action is not null) await action();
    }

    int MenuTitleX(int menu) => 1 + menus.Skip(1).Take(menu - 1).Sum(m => BitmapFont.System.TextWidth(m.Text) + 16);

    int MenuTitleAt(int x, int y)
    {
        if (y is < 0 or >= ClientTop || x < 0) return -1;
        if (y < CaptionHeight) return x < CaptionHeight ? 0 : -1;
        for (int i = 1; i < menus.Count; i++)
        {
            if (x >= MenuTitleX(i) && x < MenuTitleX(i) + BitmapFont.System.TextWidth(menus[i].Text) + 16) return i;
        }
        return -1;
    }

    (int X, int Y, int W, int H) MenuRect()
    {
        var items = menus[openMenu].Items;
        int w = items.Max(i => BitmapFont.System.TextWidth(i.Text) + (i.Key == "" ? 0 : BitmapFont.System.TextWidth(i.Key) + 16)) + 38;
        int h = items.Sum(i => i.Text == "" ? SeparatorHeight : ItemHeight) + 2;
        return (openMenu == 0 ? 0 : MenuTitleX(openMenu) - 1, openMenu == 0 ? CaptionHeight - 1 : ClientTop, w, h);
    }

    bool InsideMenu(int x, int y)
    {
        var r = MenuRect();
        return x >= r.X && x < r.X + r.W && y >= r.Y && y < r.Y + r.H;
    }

    int ItemAt(int x, int y)
    {
        if (!InsideMenu(x, y)) return -1;
        int top = MenuRect().Y + 1;
        var items = menus[openMenu].Items;
        for (int i = 0; i < items.Count; i++)
        {
            int h = items[i].Text == "" ? SeparatorHeight : ItemHeight;
            if (y >= top && y < top + h) return items[i].Text == "" ? -1 : i;
            top += h;
        }
        return -1;
    }

    /// <summary>The scan codes of the keys without a character.</summary>
    protected const byte F1 = 0x3b, F10 = 0x44, Up = 0x48, Left = 0x4b, Right = 0x4d, Down = 0x50;

    async Task KeyDown(Key key)
    {
        if (iconic)
        {
            if (key == Keyboard.Enter) iconic = false;
            return;
        }
        if (dialogText is not null)
        {
            if (key == Keyboard.Enter || key.Ascii == ' ') await dialogButtons[0].Action();
            else if (key == Keyboard.Escape) await dialogButtons[^1].Action();
            return;
        }
        if (openMenu >= 0)
        {
            var items = menus[openMenu].Items;
            if (key == Keyboard.Escape || key is { Ascii: 0, Scan: F10 }) openMenu = -1;
            else if (key == Keyboard.Enter && selectedItem >= 0) await Pick(selectedItem);
            else if (key is { Ascii: 0, Scan: Left or Right })
            {
                openMenu = (openMenu + (key.Scan == Left ? menus.Count - 1 : 1)) % menus.Count;
                selectedItem = 0;
            }
            else if (key is { Ascii: 0, Scan: Up or Down })
            {
                do selectedItem = (Math.Max(selectedItem, key.Scan == Up ? 0 : -1) + (key.Scan == Up ? items.Count - 1 : 1)) % items.Count;
                while (items[selectedItem].Text == "");
            }
            return;
        }
        if (key is { Ascii: 0, Scan: F10 })
        {
            (openMenu, selectedItem) = (1, 0);
            return;
        }
        // the keys that stand in the menus
        foreach (var item in menus.SelectMany(m => m.Items))
        {
            if (key.Ascii != 0 || item.Key != $"F{key.Scan - F1 + 1}" || item.Action is null) continue;
            await item.Action();
            return;
        }
        if (key == Keyboard.Enter && Buttons.FirstOrDefault(b => b is { Visible: true, Enabled: true, Default: true }) is TButton button)
        {
            await button.Action();
            return;
        }
        await WMKeyDown(key);
    }

    // --- drawing -----------------------------------------------------------------------

    void Redraw()
    {
        dirty = false;
        var dc = new DC(surface);
        if (iconic)
        {
            DrawIcon(dc);
        }
        else
        {
            dc.OriginY = ClientTop;
            Paint(dc);
            foreach (var b in Buttons.Where(b => b.Visible))
                dc.Button(b.X, b.Y, b.W, b.H, b.Text, b == pushed && pushedInside, b.Default, b.Enabled);
            dc.OriginY = 0;
            DrawCaption(dc);
            if (openMenu >= 0) DrawMenu(dc);
            if (dialogText is not null) DrawDialog(dc, dialogText);
            dc.FrameRect(0, 0, width, height, Colors.Black);
        }
        M.Graphics?.Load(surface.Pixels);
    }

    void DrawIcon(DC dc)
    {
        dc.FillRect(0, 0, width, height, Colors.LightGray);
        (dc.OriginX, dc.OriginY) = (width / 2 - 16, height - 80);
        PaintIcon(dc);
        (dc.OriginX, dc.OriginY) = (0, 0);
        int w = BitmapFont.Normal.TextWidth(title) + 8;
        dc.FillRect((width - w) / 2, height - 40, w, 16, Colors.Navy);
        dc.DrawText(0, height - 40, width, 16, title, BitmapFont.Normal, Colors.White);
    }

    void DrawCaption(DC dc)
    {
        const int h = CaptionHeight - 1;
        dc.FillRect(0, 0, width, h, dialogText is null ? Colors.Navy : Colors.White);
        dc.DrawText(h, 0, width - 2 * h, h, title, BitmapFont.System, dialogText is null ? Colors.White : Colors.Black);
        // the box of the system menu
        dc.FillRect(1, 1, h - 1, h - 1, Colors.LightGray);
        dc.FillRect(5, 9, 11, 3, Colors.Black);
        dc.FillRect(6, 10, 9, 1, Colors.White);
        dc.FillRect(6, 12, 11, 1, Colors.Gray);
        dc.FillRect(16, 10, 1, 3, Colors.Gray);
        dc.FillRect(h, 0, 1, h, Colors.Black);
        // the button that makes an icon of the window
        int x = width - h;
        dc.FillRect(x - 1, 0, 1, h, Colors.Black);
        dc.FillRect(x, 1, h - 1, h - 1, Colors.LightGray);
        dc.FillRect(x, 1, h - 1, 1, Colors.White);
        dc.FillRect(x, 1, 1, h - 1, Colors.White);
        dc.FillRect(x, h - 1, h - 1, 1, Colors.Gray);
        dc.FillRect(width - 2, 1, 1, h - 1, Colors.Gray);
        for (int i = 0; i < 4; i++) dc.FillRect(x + 5 + i, 8 + i, 7 - 2 * i, 1, Colors.Black);
        dc.FillRect(0, h, width, 1, Colors.Black);

        dc.FillRect(0, CaptionHeight, width, MenuHeight, Colors.White);
        for (int i = 1; i < menus.Count; i++)
        {
            int mx = MenuTitleX(i), mw = BitmapFont.System.TextWidth(menus[i].Text) + 16;
            if (i == openMenu) dc.FillRect(mx, CaptionHeight, mw, MenuHeight, Colors.Navy);
            dc.DrawText(mx, CaptionHeight, mw, MenuHeight, menus[i].Text, BitmapFont.System, i == openMenu ? Colors.White : Colors.Black);
        }
    }

    void DrawMenu(DC dc)
    {
        var (x, y, w, h) = MenuRect();
        dc.FillRect(x, y, w, h, Colors.White);
        dc.FrameRect(x, y, w, h, Colors.Black);
        y++;
        var items = menus[openMenu].Items;
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (item.Text == "")
            {
                dc.FillRect(x + 1, y + SeparatorHeight / 2, w - 2, 1, Colors.Black);
                y += SeparatorHeight;
                continue;
            }
            byte color = i == selectedItem ? Colors.White : Colors.Black;
            if (i == selectedItem) dc.FillRect(x + 1, y, w - 2, ItemHeight, Colors.Navy);
            int ty = y + (ItemHeight - BitmapFont.System.Height) / 2;
            dc.TextOut(x + 20, ty, item.Text, BitmapFont.System, color);
            dc.TextOut(x + w - 12 - BitmapFont.System.TextWidth(item.Key), ty, item.Key, BitmapFont.System, color);
            if (item.Checked?.Invoke() == true)
            {
                for (int t = 0; t < 2; t++)
                {
                    dc.Line(x + 6 + t, y + 9, x + 8 + t, y + 12, color);
                    dc.Line(x + 8 + t, y + 12, x + 13 + t, y + 5, color);
                }
            }
            y += ItemHeight;
        }
    }

    void DrawDialog(DC dc, string[] text)
    {
        var (x, y, w, h) = DialogRect(text.Length);
        dc.FillRect(x, y, w, h, Colors.White);
        for (int i = 0; i < 5; i++) dc.FrameRect(x + i, y + i, w - 2 * i, h - 2 * i, i is 0 or 4 ? Colors.Black : Colors.Navy);
        dc.FillRect(x + 4, y + 4, w - 8, 19, Colors.Navy);
        dc.DrawText(x, y + 4, w, 19, dialogTitle, BitmapFont.System, Colors.White);
        for (int i = 0; i < text.Length; i++) dc.TextOut(x + 16, y + 34 + i * 15, text[i], BitmapFont.Normal);
        foreach (var b in dialogButtons) dc.Button(b.X, b.Y, b.W, b.H, b.Text, b == pushed && pushedInside, b.Default, b.Enabled);
    }
}
