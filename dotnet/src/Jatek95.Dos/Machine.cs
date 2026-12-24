using System.Diagnostics.CodeAnalysis;

namespace Jatek95.Dos;

/// <summary>Thrown by Halt(); ends the running program.</summary>
public sealed class HaltException(int code = 0) : Exception("halt")
{
    public int Code { get; } = code;
}

/// <summary>A program for the virtual PC, like an .EXE.</summary>
public delegate Task Program(Machine m);

/// <summary>The virtual PC: screen, keyboard, mouse, speaker, sound card, clock, the CRT unit, a small disk.</summary>
public sealed class Machine
{
    public IHost Host { get; }

    /// <summary>The language of the programs' texts (set before a program starts).</summary>
    public Language Language { get; set; } = Language.Hungarian;

    public Clock Clock { get; }
    public Keyboard Keyboard { get; }
    public Mouse Mouse { get; } = new();
    public Speaker Speaker { get; }
    public Dac Dac { get; }
    public TextScreen Screen { get; } = new();
    public Crt Crt { get; }

    /// <summary>The graphics screen while the card is in a graphics mode, otherwise null.</summary>
    public GraphScreen? Graphics { get; internal set; }

    public Disk Disk { get; }
    public PascalRandom Random { get; } = new();

    /// <summary>ParamStr(0..n) of the running program.</summary>
    public IReadOnlyList<string> Params { get; private set; } = [];

    int lastIoError;

    public Machine(IHost host)
    {
        Host = host;
        Clock = new Clock(host);
        Keyboard = new Keyboard(host);
        Speaker = new Speaker(host, Clock);
        Dac = new Dac(host);
        Crt = new Crt(this);
        Disk = new Disk(host);
    }

    /// <summary>Run a program like DOS would: same screen, fresh CRT state, sound off at the end.</summary>
    public async Task<int> Run(Program program, string name, IEnumerable<string> args)
    {
        var caller = Params;
        Params = [name, .. args];
        Crt.AttachToScreen();
        Crt.CheckBreak = true;
        try
        {
            await program(this);
            return 0;
        }
        catch (HaltException e)
        {
            return e.Code;
        }
        finally
        {
            Speaker.NoSound();
            Clock.TimerInterrupt = null;
            Clock.SetFastTimer(0, null);
            Keyboard.Interrupt = null;
            Mouse.Enabled = false;
            Params = caller; // back to the program that started this one (Exec)
        }
    }

    public string ParamStr(int i) => i < Params.Count ? Params[i] : "";

    public int ParamCount => Params.Count - 1;

    public void Randomize() => Random.Randomize(Host.LocalTime);

    /// <summary>Pascal Random(range).</summary>
    public int Rnd(int range) => Random.Next(range);

    /// <summary>Pascal Halt: ends the program.</summary>
    [DoesNotReturn]
    public void Halt(int code = 0) => throw new HaltException(code);

    /// <summary>Byte at 0000:0417, the BIOS keyboard flags. Other addresses are not emulated.</summary>
    public int KbFlags
    {
        get => Keyboard.Flags;
        set => Keyboard.SetFlags(value);
    }

    public void SetIoError(int code)
    {
        if (lastIoError == 0) lastIoError = code;
    }

    public int IoResult()
    {
        int r = lastIoError;
        lastIoError = 0;
        return r;
    }
}
