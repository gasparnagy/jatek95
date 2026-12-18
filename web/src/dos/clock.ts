// Virtual time for programs written in the blocking DOS style.
//
// A DOS program runs straight through its code and only "takes time" inside
// Delay() or while it waits for a key. Here the program is an async function:
// every Delay(ms) moves the virtual clock forward by exactly ms, and then waits
// until real time has caught up. Small timer jitter therefore never adds up,
// and sounds can be scheduled at their exact virtual time.

const sleep = (ms: number) => new Promise<void>((r) => setTimeout(r, ms));

/** Yield to the browser's event loop (lets it paint and deliver keys). */
export function yieldToBrowser(): Promise<void> {
  return new Promise((resolve) => {
    const ch = new MessageChannel();
    ch.port1.onmessage = () => resolve();
    ch.port2.postMessage(null);
  });
}

export class Clock {
  /** Virtual milliseconds since the clock started. */
  vt = 0;
  private realBase = performance.now();
  private lastYield = performance.now();

  /** Real (performance.now) time that the current virtual time corresponds to. */
  get realNow(): number {
    return this.realBase + this.vt;
  }

  async delay(ms: number): Promise<void> {
    this.vt += Math.max(0, ms);
    const wait = this.realBase + this.vt - performance.now();
    if (wait > 0) {
      await sleep(wait);
      this.lastYield = performance.now();
    } else if (wait < -250) {
      // We fell far behind (tab in the background, debugger...): don't race to catch up.
      this.sync();
    } else {
      await this.maybeYield();
    }
  }

  /** Call after the program waited for something outside its control (a key). */
  sync(): void {
    this.vt = performance.now() - this.realBase;
  }

  /** Yield now and then so that tight polling loops keep the page alive. */
  async maybeYield(): Promise<void> {
    if (performance.now() - this.lastYield > 12) {
      await yieldToBrowser();
      this.lastYield = performance.now();
    }
  }

  async waitFrame(): Promise<void> {
    await sleep(10);
    this.lastYield = performance.now();
  }
}
