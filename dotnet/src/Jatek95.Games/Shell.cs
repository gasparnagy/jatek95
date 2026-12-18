using Jatek95.Dos;

namespace Jatek95.Games;

/// <summary>A program on the C:\JATEK disk, with its on-screen keys for phones.</summary>
public sealed record ProgramEntry(Dos.Program Run, string About, IReadOnlyList<TouchKey> Keys, string? ScrollLock = null);

/// <summary>A very small COMMAND.COM: a prompt in C:\JATEK that starts the ported programs.</summary>
public static class Shell
{
    public static readonly IReadOnlyDictionary<string, ProgramEntry> Programs = new Dictionary<string, ProgramEntry>
    {
        ["BOMBA"] = new(Bomba.Bomba.Run, "bombázós játék (1992)   BOMBA [max. házmagasság]  BOMBA /?",
            [new("Escape", "Esc"), new("p", "Szünet"), new("Enter", "Enter"), new(" ", "Lövés", Wide: true)],
            ScrollLock: "Hang"),
        ["CSUCSNEZ"] = new(Bomba.Csucsnez.Run, "a BOMBA csúcstartói", [new("Enter", "Tovább")]),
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
        // Typing is offered too: the high-score list asks for a name.
        m.Host.ShowTouchKeys(p.Keys, typing: true, p.ScrollLock);
        return await m.Run(p.Run, $"C:\\JATEK\\{cmd}.EXE", words.Skip(1));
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
                foreach (var (name, p) in Programs) crt.WriteLn($"  {name,-9} {p.About}");
                crt.WriteLn($"  {"CLS",-9} képernyőtörlés");
            }
            else
            {
                crt.WriteLn("Bad command or file name");
            }
            crt.WriteLn();
        }
    }
}
