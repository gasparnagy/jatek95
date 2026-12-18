// The BIOS keyboard: a 15-key type-ahead buffer of (ASCII, scan code) pairs,
// typematic repeat at the BIOS default rate, and the shift/lock flags byte
// at 0040:0017 (= 0000:0417).

import { inCp852, toByte } from "./cp852";

export const KB_RSHIFT = 0x01;
export const KB_LSHIFT = 0x02;
export const KB_CTRL = 0x04;
export const KB_ALT = 0x08;
export const KB_SCROLL = 0x10;
export const KB_NUM = 0x20;
export const KB_CAPS = 0x40;
export const KB_INSERT = 0x80;

export interface Key {
  ascii: number;
  scan: number;
}

// Scan codes of keys that have no ASCII value (they read as #0 + scan code).
export const EXTENDED: Record<string, number> = {
  F1: 0x3b, F2: 0x3c, F3: 0x3d, F4: 0x3e, F5: 0x3f, F6: 0x40, F7: 0x41, F8: 0x42,
  F9: 0x43, F10: 0x44, F11: 0x85, F12: 0x86,
  Home: 0x47, ArrowUp: 0x48, PageUp: 0x49, ArrowLeft: 0x4b, ArrowRight: 0x4d,
  End: 0x4f, ArrowDown: 0x50, PageDown: 0x51, Insert: 0x52, Delete: 0x53,
};

export const SPECIAL: Record<string, Key> = {
  Enter: { ascii: 13, scan: 0x1c },
  Escape: { ascii: 27, scan: 0x01 },
  Backspace: { ascii: 8, scan: 0x0e },
  Tab: { ascii: 9, scan: 0x0f },
};

// BIOS typematic defaults: 500 ms delay, 10.9 characters per second.
const REPEAT_DELAY = 500;
const REPEAT_RATE = 1000 / 10.9;
const BUFFER_SIZE = 15;

export class Keyboard {
  private buffer: Key[] = [];
  /** The flags byte at 0000:0417. */
  flags = 0;
  private repeatTimer = 0;
  private heldCode = "";
  private waiters: (() => void)[] = [];
  /** Called when a key is pressed (used to unlock audio). */
  onActivity: () => void = () => {};
  /** Called whenever the lock flags may have changed. */
  onFlags: () => void = () => {};

  attach(target: HTMLElement | Window): void {
    target.addEventListener("keydown", (e) => this.keyDown(e as KeyboardEvent));
    target.addEventListener("keyup", (e) => this.keyUp(e as KeyboardEvent));
    window.addEventListener("blur", () => this.stopRepeat());
  }

  hasKey(): boolean {
    return this.buffer.length > 0;
  }

  /** Take the next key from the buffer, or null. */
  take(): Key | null {
    return this.buffer.shift() ?? null;
  }

  clear(): void {
    this.buffer.length = 0;
  }

  /** Resolve when a key arrives in the buffer. */
  waitKey(): Promise<void> {
    if (this.buffer.length) return Promise.resolve();
    return new Promise((r) => this.waiters.push(r));
  }

  setFlags(flags: number): void {
    this.flags = flags & 0xff;
    this.onFlags();
  }

  toggleScrollLock(): void {
    this.setFlags(this.flags ^ KB_SCROLL);
  }

  push(key: Key): void {
    if (this.buffer.length >= BUFFER_SIZE) return; // full: the BIOS drops it
    this.buffer.push(key);
    const w = this.waiters;
    this.waiters = [];
    w.forEach((r) => r());
  }

  private translate(e: KeyboardEvent): Key | null {
    if (EXTENDED[e.key] !== undefined) return { ascii: 0, scan: EXTENDED[e.key] };
    if (SPECIAL[e.key]) return SPECIAL[e.key];
    if (e.key.length === 1) {
      if (e.ctrlKey && !e.altKey && /^[a-z]$/i.test(e.key)) {
        return { ascii: e.key.toUpperCase().charCodeAt(0) - 64, scan: 0 };
      }
      if (e.ctrlKey || e.metaKey) return null;
      if (!inCp852(e.key)) return null;
      return { ascii: toByte(e.key), scan: 0 };
    }
    return null;
  }

  private updateShift(e: KeyboardEvent): void {
    let f = this.flags & ~(KB_LSHIFT | KB_RSHIFT | KB_CTRL | KB_ALT);
    if (e.shiftKey) f |= KB_LSHIFT;
    if (e.ctrlKey) f |= KB_CTRL;
    if (e.altKey) f |= KB_ALT;
    if (f !== this.flags) this.setFlags(f);
  }

  private keyDown(e: KeyboardEvent): void {
    this.onActivity();
    this.updateShift(e);
    if (e.metaKey) return; // leave browser shortcuts alone
    if (e.key === "ScrollLock") { this.toggleScrollLock(); e.preventDefault(); return; }
    if (e.key === "NumLock") { this.setFlags(this.flags ^ KB_NUM); return; }
    if (e.key === "CapsLock") { this.setFlags(this.flags ^ KB_CAPS); return; }
    const key = this.translate(e);
    if (!key) return;
    e.preventDefault();
    if (e.repeat) return; // we do our own typematic repeat at the BIOS rate
    this.press(key, e.code);
  }

  private keyUp(e: KeyboardEvent): void {
    this.updateShift(e);
    this.release(e.code);
  }

  /** A key goes down and stays down (repeating at the BIOS rate) until release(id). */
  press(key: Key, id: string): void {
    this.onActivity();
    this.stopRepeat();
    this.push(key);
    this.heldCode = id;
    const repeat = () => {
      this.push(key);
      this.repeatTimer = window.setTimeout(repeat, REPEAT_RATE);
    };
    this.repeatTimer = window.setTimeout(repeat, REPEAT_DELAY);
  }

  release(id: string): void {
    if (id === this.heldCode) this.stopRepeat();
  }

  /** Type text that came from somewhere else (the phone's own keyboard). */
  typeText(text: string): void {
    this.onActivity();
    for (const c of text) {
      if (c === "\n") this.push(SPECIAL.Enter);
      else if (inCp852(c) && c >= " ") this.push({ ascii: toByte(c), scan: 0 });
    }
  }

  private stopRepeat(): void {
    clearTimeout(this.repeatTimer);
    this.heldCode = "";
  }
}
