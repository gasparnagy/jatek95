using Jatek95.Dos;

namespace Jatek95.Games;

/// <summary>A program on the C:\JATEK disk, with its on-screen keys for phones.</summary>
public sealed record ProgramEntry(Dos.Program Run, Text About, IReadOnlyList<ProgramKey> Keys, Text? ScrollLock = null, bool Typing = true);

/// <summary>An on-screen key of a program: the key it presses and its label.</summary>
public sealed record ProgramKey(string Key, Text Label, bool Wide = false, int Row = 0)
{
    public TouchKey In(Language language) => new(Key, Label.In(language), Wide, Row);
}

/// <summary>A very small COMMAND.COM: a prompt in C:\JATEK that starts the ported programs.</summary>
public static class Shell
{
    public static readonly IReadOnlyDictionary<string, ProgramEntry> Programs = new Dictionary<string, ProgramEntry>
    {
        ["BOMBA"] = new(Bomba.Bomba.Run,
            new("bombázós játék (1992)   BOMBA [max. házmagasság]  BOMBA /?",
                "Bomb, a bombing game (1992)   BOMBA [max. house height]  BOMBA /?"),
            [new("Escape", new("Esc", "Esc")), new("p", new("Szünet", "Pause")), new("Enter", new("Enter", "Enter")),
             new(" ", new("Lövés", "Fire"), Wide: true)],
            ScrollLock: new("Hang", "Sound")),
        ["CSUCSNEZ"] = new(Bomba.Csucsnez.Run, new("a BOMBA csúcstartói", "the BOMBA high scores"),
            [new("Enter", new("Tovább", "Next"))]),
        ["REPIBAT"] = new(Repi1.RepiBat.Run,
            new("REPI, repülős lövöldözős játék (1994)", "REPI (Plane), a side-scrolling shooter (1994)"),
            [new("Escape", new("Esc", "Esc")), new("Enter", new("Enter", "Enter")),
             new("ArrowLeft", new("←", "←"), Row: 1), new("ArrowUp", new("↑", "↑"), Row: 1),
             new("ArrowDown", new("↓", "↓"), Row: 1), new("ArrowRight", new("→", "→"), Row: 1),
             new("Shift", new("Lövés", "Fire"), Wide: true)]),
        ["REPIV2"] = new(Repi2.TProgram.Run,
            new("REPI, a második változat (1994-95)", "REPI (Plane), the second version (1994-95)"),
            [new("Escape", new("Esc", "Esc")),
             new("ArrowLeft", new("←", "←"), Row: 1), new("ArrowUp", new("↑", "↑"), Row: 1),
             new("ArrowDown", new("↓", "↓"), Row: 1), new("ArrowRight", new("→", "→"), Row: 1),
             new("Shift", new("Lövés", "Fire"), Wide: true)]),
        ["LABIRINT"] = new(Labirintus.Labirint.Run,
            new("Labirintus, felülnézetben (1994)", "Labirintus (Labyrinth), a maze from above (1994)"),
            [new("Escape", new("Esc", "Esc")), new("F1", new("F1", "F1")), new("d", new("Demo", "Demo")),
             new("u", new("Új", "New")), new("Enter", new("Enter", "Enter")),
             new("ArrowLeft", new("←", "←"), Row: 1), new("ArrowUp", new("↑", "↑"), Row: 1),
             new("ArrowDown", new("↓", "↓"), Row: 1), new("ArrowRight", new("→", "→"), Row: 1),
             new("Shift", new("Gyorsítás", "Faster"), Wide: true)]),
        ["TERLAB10"] = new(Labirintus.Terlab10.Run,
            new("térbeli labirintus (1994)", "3D maze (1994)"),
            [new("Escape", new("Esc", "Esc")), new("F3", new("Térkép", "Map")),
             new("ArrowLeft", new("←", "←"), Row: 1), new("ArrowDown", new("↓", "↓"), Row: 1),
             new("ArrowRight", new("→", "→"), Row: 1),
             new("ArrowUp", new("↑", "↑"), Wide: true)]),
        ["TETRIS"] = new(Tetris.Tetris.Run,
            new("Tetris (1995)", "Tetris (1995)"),
            [new("Escape", new("Esc", "Esc")), new("p", new("Szünet", "Pause")), new("PageUp", new("Szint+", "Level+")),
             new("Enter", new("Enter", "Enter")),
             new("ArrowLeft", new("←", "←"), Row: 1), new("ArrowUp", new("Forgat", "Turn"), Row: 1),
             new("ArrowDown", new("↓", "↓"), Row: 1), new("ArrowRight", new("→", "→"), Row: 1),
             new(" ", new("Ledob", "Drop"), Wide: true)]),
        ["KIMITTUD"] = new(Kimittud.Kimittud.Run,
            new("Kimittud, kukacos játék (1995)", "Kimittud (Who Knows What), a worm game (1995)"),
            [new("Escape", new("Esc", "Esc")), new("p", new("Szünet", "Pause")), new("m", new("Zene", "Music")),
             new("Enter", new("Enter", "Enter")),
             new("ArrowLeft", new("←", "←"), Row: 1), new("ArrowUp", new("↑", "↑"), Row: 1),
             new("ArrowDown", new("↓", "↓"), Row: 1), new("ArrowRight", new("→", "→"), Row: 1),
             new(" ", new("Fordulás", "Turn back"), Wide: true)]),
        ["TORPEDO"] = new(Torpedo.TMyWindow.Run,
            new("Torpedó, Windows-játék (1995, befejezve 2026)", "Torpedó (Battleship), for Windows (1995, finished 2026)"),
            [], Typing: false), // played with the mouse or a finger
        ["REPI"] = new(Repi1.Repi.Run, new("a REPI egy része, a REPIBAT indítja", "a part of REPI, started by REPIBAT"), []),
        ["CSUCS"] = new(Repi1.Csucs.Run, new("a REPI csúcstartói", "the REPI high scores"),
            [new("Enter", new("Tovább", "Next"))]),
    };

    const string Prompt = "C:\\JATEK>";

    static readonly TouchKey[] PromptKeys = [new("Enter", "Enter")];

    /// <summary>The command name of a command line, if it is a known program.</summary>
    public static string? ProgramName(string line)
    {
        var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0) return null;
        var cmd = words[0].ToUpperInvariant();
        if (cmd.EndsWith(".EXE") || cmd.EndsWith(".COM")) cmd = cmd[..^4];
        return Programs.ContainsKey(cmd) ? cmd : null;
    }

    /// <summary>Run one command line the way the prompt would (without echoing it).</summary>
    public static async Task<int> Start(Machine m, string line)
    {
        var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var cmd = ProgramName(line) ?? throw new ArgumentException($"unknown program: {line}");
        var p = Programs[cmd];
        m.Disk.GameFiles = GameFile;
        // Typing is offered too, for the games whose high-score list asks for a name.
        m.Host.ShowTouchKeys([.. p.Keys.Select(k => k.In(m.Language))], typing: p.Typing, p.ScrollLock?.In(m.Language));
        return await m.Run(p.Run, $"C:\\JATEK\\{cmd}.EXE", words.Skip(1));
    }

    /// <summary>A file that came with a game (a resource of this library).</summary>
    static byte[]? GameFile(string name)
    {
        using var s = typeof(Shell).Assembly.GetManifestResourceStream(name);
        if (s is null) return null;
        var data = new byte[s.Length];
        s.ReadExactly(data);
        return data;
    }

    public static async Task Run(Machine m, IEnumerable<string>? autorun = null)
    {
        var queue = new Queue<string>(autorun ?? []);
        var crt = m.Crt;
        void ShowPromptKeys() => m.Host.ShowTouchKeys(PromptKeys, typing: true, null);
        ShowPromptKeys();
        crt.AttachToScreen();
        m.Screen.CursorHidden = false;
        for (;;)
        {
            crt.Write(Prompt);
            string line;
            if (queue.TryDequeue(out var next))
            {
                await crt.Delay(400);
                foreach (var c in next) { crt.Write(c); await crt.Delay(90); }
                await crt.Delay(250);
                crt.WriteLn();
                line = next;
            }
            else
            {
                line = await crt.ReadLn();
            }
            var words = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (words.Length == 0) continue;
            var cmd = words[0].ToUpperInvariant();
            if (ProgramName(line) is not null)
            {
                await Start(m, line);
                crt.AttachToScreen();
                m.Screen.CursorHidden = false;
                ShowPromptKeys();
            }
            else if (cmd == "CLS")
            {
                crt.ClrScr();
                continue;
            }
            else if (cmd is "DIR" or "HELP" or "?")
            {
                crt.WriteLn();
                foreach (var (name, p) in Programs) crt.WriteLn($"  {name,-9} {p.About.In(m.Language)}");
                crt.WriteLn($"  {"CLS",-9} {new Text("képernyőtörlés", "clear the screen").In(m.Language)}");
            }
            else
            {
                crt.WriteLn("Bad command or file name");
            }
            crt.WriteLn();
        }
    }
}
