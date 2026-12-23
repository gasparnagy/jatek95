using Jatek95.Dos;
using Jatek95.Games;

namespace Jatek95.Specs.Support;

/// <summary>
/// Runs a program on the virtual PC with simulated time, so a scenario can drive
/// it step by step: the program runs on its own thread and stops whenever it
/// needs a key or reaches the end of the time the scenario let pass.
/// </summary>
/// <remarks>
/// Nothing waits for real time: a 3 second game step takes microseconds.
/// Only one of the two threads runs at any moment, so the scenario can look at
/// the screen and press keys safely while the program is stopped.
/// </remarks>
public sealed class VirtualPc : IHost, IDisposable
{
    readonly object gate = new();
    readonly Dictionary<string, string> storage = new();
    Thread? thread;
    bool programRuns;
    bool finished;
    bool disposed;
    Exception? failure;

    // How far the program may run: until this time, and/or until it needs a key.
    double horizon;
    bool stopWhenWaitingForKey;
    int idlePolls;

    public Machine Machine { get; }

    /// <summary>Exit code of the program, once it ended.</summary>
    public int? ExitCode { get; private set; }

    /// <summary>The program is stopped because it waits for a key.</summary>
    public bool WaitsForKey { get; private set; }

    public List<(double Vt, double Hz)> Sounds { get; } = [];

    public VirtualPc()
    {
        Machine = new Machine(this);
    }

    // --- IHost ---------------------------------------------------------------------

    public double Now { get; private set; }

    public DateTime LocalTime { get; set; } = new(1994, 4, 1, 14, 30, 0);

    public Task Sleep(double ms)
    {
        idlePolls = 0;
        var until = Now + Math.Max(0, ms);
        while (until > horizon)
        {
            Now = Math.Max(Now, horizon); // so that many short steps add up to a long one
            StopHere(waitsForKey: false);
        }
        Now = until;
        return Task.CompletedTask;
    }

    public Task Yield() => Task.CompletedTask;

    public Task WaitForInput()
    {
        if (Machine.Keyboard.HasKey) return Task.CompletedTask;
        // A single idle poll is a KeyPressed check that finds nothing (the game goes on);
        // polling again without any Delay in between means the program waits for a key.
        if (stopWhenWaitingForKey && ++idlePolls >= 2)
        {
            StopHere(waitsForKey: true);
            return Task.CompletedTask;
        }
        // Otherwise time goes on, like a real poll about once a frame.
        while (Now + 10 > horizon)
        {
            StopHere(waitsForKey: true);
            if (Machine.Keyboard.HasKey) return Task.CompletedTask;
        }
        Now += 10;
        return Task.CompletedTask;
    }

    public void SpeakerOn(double hz, double vt) => Sounds.Add((vt, hz));

    public void SpeakerOff(double vt) { }

    public void SpeakerTone(double hz, double ms, double vt) => Sounds.Add((vt, hz));

    public string? StorageGet(string key) => storage.GetValueOrDefault(key);

    public void StorageSet(string key, string value) => storage[key] = value;

    public IEnumerable<string> StorageKeys() => storage.Keys.ToList();

    // --- driving the program ----------------------------------------------------------

    /// <summary>Start a command line (e.g. "BOMBA /?") and run it until it needs a key.</summary>
    public void Start(string commandLine)
    {
        if (thread is not null) throw new InvalidOperationException("a program is already running");
        horizon = double.PositiveInfinity;
        stopWhenWaitingForKey = true;
        programRuns = true;
        thread = new Thread(() =>
        {
            try
            {
                ExitCode = Shell.Start(Machine, commandLine).GetAwaiter().GetResult();
            }
            catch (Exception e) when (e is not StopException)
            {
                failure = e;
            }
            catch (StopException)
            {
            }
            finally
            {
                lock (gate)
                {
                    finished = true;
                    programRuns = false;
                    Monitor.PulseAll(gate);
                }
            }
        }) { IsBackground = true, Name = commandLine };
        thread.Start();
        WaitUntilStopped();
    }

    public bool Finished => finished;

    /// <summary>Let the program run for some time (it may also stop earlier to wait for a key).</summary>
    public void RunFor(double ms) => Resume(Now + ms, stopWhenWaitingForKey: false);

    /// <summary>Let the program run until it waits for a key or ends.</summary>
    public void RunUntilWaitingForKey() => Resume(double.PositiveInfinity, stopWhenWaitingForKey: true);

    /// <summary>A key goes down and up again, as a short tap.</summary>
    public void Press(string keyName)
    {
        var key = Keyboard.FromKeyName(keyName) ?? throw new ArgumentException($"no such key: {keyName}");
        Machine.Keyboard.Press(key, "spec");
        Machine.Keyboard.Release("spec");
        Resume(Now, stopWhenWaitingForKey: true);
    }

    public void Type(string text)
    {
        foreach (var c in text) Press(c.ToString());
    }

    void Resume(double until, bool stopWhenWaitingForKey)
    {
        lock (gate)
        {
            if (finished) return;
            horizon = until;
            this.stopWhenWaitingForKey = stopWhenWaitingForKey;
            programRuns = true;
            Monitor.PulseAll(gate);
        }
        WaitUntilStopped();
    }

    void WaitUntilStopped()
    {
        lock (gate)
        {
            while (programRuns)
            {
                if (!Monitor.Wait(gate, TimeSpan.FromSeconds(10)))
                    throw new TimeoutException("the program did not stop (endless loop without Delay or ReadKey?)");
            }
        }
        if (failure is not null) throw new InvalidOperationException("the program failed", failure);
    }

    // Called on the program's thread: hand control back to the scenario and wait.
    void StopHere(bool waitsForKey)
    {
        lock (gate)
        {
            WaitsForKey = waitsForKey;
            programRuns = false;
            Monitor.PulseAll(gate);
            while (!programRuns)
            {
                if (disposed) throw new StopException();
                Monitor.Wait(gate);
            }
            WaitsForKey = false;
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            disposed = true;
            Monitor.PulseAll(gate);
        }
    }

    sealed class StopException : Exception;
}
