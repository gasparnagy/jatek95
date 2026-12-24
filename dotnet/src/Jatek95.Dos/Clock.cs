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

    // --- a reprogrammed timer --------------------------------------------------

    // How far a program with a fast timer may be ahead of real time, before it sleeps. The browser cannot
    // sleep for less than about 4 ms, and such a program asks for less than 2.
    const double FastAhead = 8;
    const double FastSlice = 10;

    Action? fastInterrupt;
    double fastHz, fastStart;
    long fastTicks;

    /// <summary>
    /// The timer reprogrammed to thousands of interrupts a second, to play digital sound (null: back to
    /// the normal one). The interrupts follow the virtual clock exactly, and they come during Delay().
    /// </summary>
    public void SetFastTimer(double hz, Action? interrupt)
    {
        (fastHz, fastInterrupt) = (hz, interrupt);
        (fastStart, fastTicks) = (Vt, 0);
    }

    async Task FastDelay(double ms)
    {
        while (ms > 0)
        {
            double slice = Math.Min(ms, FastSlice);
            ms -= slice;
            Vt += slice;
            // (the small number is for the rounding errors of the many small steps)
            long due = (long)((Vt - fastStart) * fastHz / 1000 + 1e-3);
            for (; fastInterrupt is not null && fastTicks < due; fastTicks++) fastInterrupt();
            var ahead = realBase + Vt - host.Now;
            if (ahead > FastAhead)
            {
                await host.Sleep(ahead);
                lastYield = host.Now;
            }
            else if (ahead < -250)
            {
                Sync();
            }
            else if (host.Now - lastYield > 12)
            {
                await host.Yield();
                lastYield = host.Now;
            }
        }
    }

    public async Task Delay(double ms)
    {
        if (fastInterrupt is not null)
        {
            await FastDelay(ms);
            return;
        }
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
    public void Sync()
    {
        double vt = host.Now - realBase;
        fastStart += vt - Vt; // the fast timer does not make up for the time that was skipped
        Vt = vt;
    }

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
