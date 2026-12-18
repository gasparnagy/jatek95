// CRTKIEG ("CRT kiegészítés", CRT extension): Gaspar's own unit, which is lost.
// Reconstructed from how the games call it. Only what the ported games need.

import type { Machine } from "../dos/machine";

/**
 * hang(f): start a tone. In ZENE.PAS (Repi) Gaspar's own hang is just Sound(f),
 * and only the tunes check Scroll Lock, so this does the same.
 * Set HANG_OBEYS_SCROLL_LOCK if it turns out that crtkieg.hang also checked it.
 */
export const HANG_OBEYS_SCROLL_LOCK = false;

export function hang(m: Machine, hz: number): void {
  if (HANG_OBEYS_SCROLL_LOCK && !(m.kbFlags & 0x10)) return;
  m.crt.sound(hz);
}

/** Hide the text cursor (INT 10h, AH=01h, CX=2000h). */
export function cursoroff(m: Machine): void {
  m.screen.cursorHidden = true;
}

/** Show the normal underline cursor again. */
export function cursoron(m: Machine): void {
  m.screen.cursorHidden = false;
  m.screen.cursorStart = 13;
  m.screen.cursorEnd = 14;
}
