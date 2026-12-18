// Small helpers that give Pascal's semantics where JavaScript differs.

import { toByte } from "./cp852";
export { chr } from "./cp852";

export const ord = (c: string): number => toByte(c);

/** Write(x:width): right-align in a field of `width` characters. */
export function fmt(v: string | number, width: number): string {
  const s = typeof v === "number" ? String(Math.trunc(v)) : v;
  return s.length >= width ? s : " ".repeat(width - s.length) + s;
}

/** Assignment to a string[n] variable keeps only the first n characters. */
export const short = (s: string, n: number): string => s.slice(0, n);

/** Turbo Pascal's random generator: RandSeed := RandSeed * 134775813 + 1. */
let randSeed = 0;

export function randomize(): void {
  const d = new Date();
  // TP seeds from the DOS clock (hours, minutes, seconds, hundredths).
  randSeed = ((d.getHours() << 24) | (d.getMinutes() << 16) | (d.getSeconds() << 8) | Math.floor(d.getMilliseconds() / 10)) >>> 0;
}

export function random(range: number): number {
  randSeed = (Math.imul(randSeed, 134775813) + 1) >>> 0;
  return Math.floor((randSeed / 4294967296) * range);
}

/** Pascal integer: 16-bit signed wrap-around. */
export const int16 = (v: number): number => ((v << 16) >> 16);
