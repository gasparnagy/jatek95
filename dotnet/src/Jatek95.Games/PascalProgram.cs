using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games;

/// <summary>
/// Base for a ported Turbo Pascal program: the CRT unit and System routines under
/// their Pascal names, so the port can read like the original source.
/// </summary>
public abstract class PascalProgram(Machine m)
{
    protected Machine M { get; } = m;
    protected Crt Crt => M.Crt;

    protected void GotoXY(int x, int y) => Crt.GotoXY(x, y);
    protected void Write(params object[] v) => Crt.Write(v);
    protected void WriteLn(params object[] v) => Crt.WriteLn(v);
    protected void TextColor(int c) => Crt.TextColor(c);
    protected void TextBackground(int c) => Crt.TextBackground(c);
    protected void ClrScr() => Crt.ClrScr();
    protected void ClrEol() => Crt.ClrEol();
    protected Task Delay(int ms) => Crt.Delay(ms);
    protected Task<char> ReadKey() => Crt.ReadKey();
    protected Task<bool> KeyPressed() => Crt.KeyPressed();
    /// <summary><c>while keypressed do readkey</c></summary>
    protected void ClearKeys() => Crt.ClearKeys();
    protected Task<string> ReadLn() => Crt.ReadLn();
    protected void NoSound() => Crt.NoSound();
    protected int Random(int range) => M.Rnd(range);
    protected void Randomize() => M.Randomize();
    protected string ParamStr(int i) => M.ParamStr(i);
    protected int IOResult() => M.IoResult();
    protected static char Chr(int b) => Cwi2.Chr(b);

    /// <summary>Is the program running in English?</summary>
    protected bool English => M.Language == Language.English;

    /// <summary>
    /// The original Hungarian text, or its English translation when the program runs in
    /// English. A shorter translation is padded to the length of the original, so it
    /// overwrites the same part of the screen.
    /// </summary>
    protected string L(string hu, string en) => English ? en.PadRight(hu.Length) : hu;

    /// <summary>The same without padding, for graphics text, which is placed by its real width.</summary>
    protected string T(string hu, string en) => English ? en : hu;

    protected static string Fmt(object v, int width) => Pascal.Fmt(v, width);
    protected static string Short(string s, int n) => Pascal.Short(s, n);

    /// <summary>Mem[0:$417], the BIOS keyboard flags.</summary>
    protected int KbFlags
    {
        get => M.KbFlags;
        set => M.KbFlags = value;
    }

    /// <summary>SetIntVec($1C, ...): the timer interrupt, 18.2 times a second (null: the original one).</summary>
    protected void SetTimer(Action? stopper) => M.Clock.TimerInterrupt = stopper;

    // crtkieg
    protected void Hang(int hz) => CrtKieg.Hang(M, hz);
    protected void CursorOff() => CrtKieg.CursorOff(M);
    protected void CursorOn() => CrtKieg.CursorOn(M);

    /// <summary>Exec: run another program and come back when it ends.</summary>
    protected Task Exec(Dos.Program program, string name, params string[] args) =>
        M.Run(program, $"C:\\JATEK\\{name}", args.Where(a => a != "")); // an empty one is nothing on a command line

    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    protected void Halt() => M.Halt();
}
