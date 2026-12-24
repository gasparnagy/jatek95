// Plays the digital sound of the virtual PC (see Dac.cs): 8-bit samples that .NET sends in blocks of
// about 10 ms, at the PC's rate. This runs on the browser's audio thread.

const TARGET = 0.06; // seconds of sound to keep in the buffer
const TOO_MUCH = 0.3; // more than this (the page was asleep): skip to the newest sound
const CORRECTION = 0.005; // the PC's clock and the sound card's are not the same: play this much faster or slower

registerProcessor("pcm", class extends AudioWorkletProcessor {
  size = 1 << 15;
  ring = new Float32Array(this.size);
  read = 0; // positions grow for ever; the ring index is position % size
  write = 0;
  hz = 11025;
  waiting = true; // for enough sound to start
  fill = 0; // smoothed
  level = 0;
  dcIn = 0;
  dcOut = 0;

  constructor() {
    super();
    this.port.onmessage = ({ data: { samples, hz, speaker } }) => {
      this.hz = hz;
      const gain = speaker ? 0.16 / 255 : 0.32 / 128;
      for (const s of samples) this.ring[this.write++ % this.size] = (s - 128) * gain;
      if (this.write - this.read > TOO_MUCH * hz) this.read = this.write - TARGET * hz;
    };
  }

  process(inputs, [[out]]) {
    const target = TARGET * this.hz;
    const available = this.write - this.read;
    if (this.waiting && available >= target) {
      this.waiting = false;
      this.fill = available;
    }
    this.fill += (available - this.fill) * 0.01;
    const off = Math.max(-1, Math.min(1, (this.fill - target) / target));
    const step = (this.hz / sampleRate) * (1 + off * CORRECTION);
    for (let i = 0; i < out.length; i++) {
      if (!this.waiting) {
        const at = Math.floor(this.read);
        if (at + 1 >= this.write) {
          this.waiting = true; // the last level stays, like on the real converter
        } else {
          const a = this.ring[at % this.size], b = this.ring[(at + 1) % this.size];
          this.level = a + (b - a) * (this.read - at);
          this.read += step;
        }
      }
      // The capacitor on the way to the loudspeaker: no constant level gets through.
      this.dcOut = this.level - this.dcIn + 0.998 * this.dcOut;
      this.dcIn = this.level;
      out[i] = this.dcOut;
    }
    return true;
  }
});
