// PC speaker: a square wave from timer channel 2 of the 8253 PIT.
// Sound(hz) programs the divisor 1193180 div hz, so the real pitch is
// 1193180 / divisor, exactly as on the original hardware.

import type { Clock } from "./clock";

const PIT_HZ = 1193180;
const LEAD = 0.03; // seconds of scheduling headroom

export class Speaker {
  private ctx: AudioContext | null = null;
  private osc: OscillatorNode | null = null;
  private gate: GainNode | null = null;
  private lastT = 0;
  volume = 0.06;
  muted = false;

  constructor(private clock: Clock) {}

  /** Must be called from a user gesture (key press or click) the first time. */
  unlock(): void {
    if (!this.ctx) {
      const ctx = new AudioContext();
      const osc = ctx.createOscillator();
      osc.type = "square";
      const gate = ctx.createGain();
      gate.gain.value = 0;
      // A tiny speaker in a metal box: take the harshest top end off.
      const lp = ctx.createBiquadFilter();
      lp.type = "lowpass";
      lp.frequency.value = 7000;
      osc.connect(gate).connect(lp).connect(ctx.destination);
      osc.start();
      this.ctx = ctx;
      this.osc = osc;
      this.gate = gate;
    }
    if (this.ctx.state === "suspended") void this.ctx.resume();
  }

  /** Audio-clock time for the program's current virtual time. */
  private at(): number {
    const ctx = this.ctx!;
    const vt = this.clock.vt / 1000;
    let t = this.base + vt;
    // Re-anchor when the audio clock and the virtual clock have drifted apart
    // (first sound, a pause for a key press, a background tab...).
    if (t < ctx.currentTime + 0.005 || t > ctx.currentTime + LEAD + 0.1) {
      this.base = ctx.currentTime + LEAD - vt;
      t = this.base + vt;
    }
    if (t < this.lastT) t = this.lastT;
    this.lastT = t;
    return t;
  }

  private base = -1e9;

  sound(hz: number): void {
    if (!this.ctx || hz <= 0) return;
    const divisor = Math.max(1, Math.min(65535, Math.floor(PIT_HZ / hz)));
    const t = this.at();
    this.osc!.frequency.setValueAtTime(PIT_HZ / divisor, t);
    this.gate!.gain.setValueAtTime(this.muted ? 0 : this.volume, t);
  }

  /** A beep that does not hold up the program (BIOS-style bell). */
  tone(hz: number, ms: number): void {
    if (!this.ctx) return;
    this.sound(hz);
    this.gate!.gain.setValueAtTime(0, this.lastT + ms / 1000);
  }

  noSound(): void {
    if (!this.ctx) return;
    this.gate!.gain.setValueAtTime(0, this.at());
  }
}
