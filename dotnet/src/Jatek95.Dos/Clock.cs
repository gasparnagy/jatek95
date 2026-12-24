namespace Jatek95.Dos;

/// <summary>
/// Virtual time for programs written in the blocking DOS style.
/// </summary>
/// <remarks>
/// A DOS program runs straight through its code and only "takes time" inside
/// Delay() or while it waits for a key. Here every Delay(ms) moves the virtual
/// clock forward by exactly ms, and then waits until real time has caught up.
/// Small timer jitter therefore never adds up, and sounds can be scheduled at
/// their exact virtual time.
/// </remarks>
public sealed class Clock
{
    readonly IHost host;
    readonly double realBase;
    double lastYield;

    /// <summary>Virtual milliseconds since the clock started.</summary>
    public double Vt { get; private set; }

    // INT 1Ch comes 18.2 times a second: 1193182 Hz / 65536.
    const double TickMs = 65536 * 1000.0 / 1193182;

    Action? timerInterrupt;
    long lastTick;

    /// <summary>
    /// The handler of the timer interrupt (INT 1Ch), or null. It runs when the program waits:
    /// in Delay(), ReadKey or KeyPressed.
    /// </summary>
    public Action? TimerInterrupt
    {
        get => timerInterrupt;
        set
        {
            timerInterrupt = value;
            lastTick = Tick;
        }
    }

    long Tick => (long)((host.Now - realBase) / TickMs);

    void RunTimer()
    {
        for (; timerInterrupt is not null && lastTick < Tick; lastTick++) timerInterrupt();
    }

    public Clock(IHost host)
    {
        this.host = host;
        realBase = host.Now;
        lastYield = realBase;
    }

    public async Task Delay(double ms)
    {
        Vt += Math.Max(0, ms);
        var wait = realBase + Vt - host.Now;
        if (wait > 0)
        {
            await host.Sleep(wait);
            lastYield = host.Now;
        }
        else if (wait < -250)
        {
            // We fell far behind (tab in the background, debugger...): don't race to catch up.
            Sync();
        }
        else
        {
            await MaybeYield();
        }
        RunTimer();
    }

    /// <summary>Call after the program waited for something outside its control (a key).</summary>
    public void Sync() => Vt = host.Now - realBase;

    /// <summary>Yield now and then so that tight polling loops keep the page alive.</summary>
    public async Task MaybeYield()
    {
        if (host.Now - lastYield > 12)
        {
            await host.Yield();
            lastYield = host.Now;
            RunTimer();
        }
    }

    /// <summary>
    /// One round of a loop that has nothing to do but watch the keys or the timer
    /// (<c>repeat until ...</c>): lets a little time pass, instead of spinning the CPU like DOS did.
    /// </summary>
    public async Task Poll()
    {
        await WaitForInput();
        Sync();
    }

    public async Task WaitForInput()
    {
        await host.WaitForInput();
        lastYield = host.Now;
        RunTimer();
    }
}
