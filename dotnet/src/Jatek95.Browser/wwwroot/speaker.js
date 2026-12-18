// PC speaker output: a square wave scheduled on the Web Audio clock.
// .NET decides the pitch (PIT divisor) and the virtual time (ms) of each change;
// this maps virtual time onto the audio clock.

const LEAD = 0.03; // seconds of scheduling headroom

export class Speaker {
  ctx = null;
  osc = null;
  gate = null;
  base = -1e9;
  lastT = 0;
  volume = 0.06;

  /** Must be called from a user gesture (key press or click) the first time. */
  unlock() {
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

  /** Audio-clock time for a virtual time in ms. */
  at(vtMs) {
    const ctx = this.ctx;
    const vt = vtMs / 1000;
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

  on(hz, vt) {
    if (!this.ctx) return;
    const t = this.at(vt);
    this.osc.frequency.setValueAtTime(hz, t);
    this.gate.gain.setValueAtTime(this.volume, t);
  }

  off(vt) {
    if (!this.ctx) return;
    this.gate.gain.setValueAtTime(0, this.at(vt));
  }

  tone(hz, ms, vt) {
    if (!this.ctx) return;
    this.on(hz, vt);
    this.gate.gain.setValueAtTime(0, this.lastT + ms / 1000);
  }
}
