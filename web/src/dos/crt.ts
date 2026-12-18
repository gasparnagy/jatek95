// Borland Turbo Pascal 7 CRT unit, on top of the virtual text screen.
// Behaviour follows the original: Write wraps at the window's right edge and
// scrolls at the bottom, GotoXY outside the window is ignored, ReadKey returns
// #0 and then the scan code for extended keys, ReadLn echoes and ends with CR LF.

import { chr, toByte } from "./cp852";
import type { Machine } from "./machine";
import { COLS, ROWS } from "./textscreen";

export const Black = 0, Blue = 1, Green = 2, Cyan = 3, Red = 4, Magenta = 5, Brown = 6,
  LightGray = 7, DarkGray = 8, LightBlue = 9, LightGreen = 10, LightCyan = 11,
  LightRed = 12, LightMagenta = 13, Yellow = 14, White = 15, Blink = 128;

export type PascalValue = string | number | boolean;

export class Crt {
  /** Current text attribute. TP takes it from the screen at start-up (normally 07h). */
  textAttr = LightGray;
  checkBreak = true;
  private winX1 = 0;
  private winY1 = 0;
  private winX2 = COLS - 1;
  private winY2 = ROWS - 1;
  private x = 0;
  private y = 0;
  private pendingScan: number | null = null;

  constructor(private m: Machine) {}

  // --- colours --------------------------------------------------------------

  textColor(color: number): void {
    // Colours above 15 set the blink bit, like TP: (Attr and $70) or (Color and $8F).
    if (color & 0xf0) color = (color & 0x0f) | 0x80;
    this.textAttr = (this.textAttr & 0x70) | (color & 0x8f);
  }

  textBackground(color: number): void {
    this.textAttr = (this.textAttr & 0x8f) | ((color & 7) << 4);
  }

  // --- window and cursor ----------------------------------------------------

  window(x1: number, y1: number, x2: number, y2: number): void {
    x1--; y1--; x2--; y2--;
    if (x1 < 0 || y1 < 0 || x2 >= COLS || y2 >= ROWS || x1 > x2 || y1 > y2) return;
    this.winX1 = x1; this.winY1 = y1; this.winX2 = x2; this.winY2 = y2;
    this.gotoXY(1, 1);
  }

  gotoXY(x: number, y: number): void {
    const nx = this.winX1 + x - 1;
    const ny = this.winY1 + y - 1;
    if (x < 1 || y < 1 || nx > this.winX2 || ny > this.winY2) return; // ignored, as in TP
    this.x = nx;
    this.y = ny;
    this.syncCursor();
  }

  whereX(): number { return this.x - this.winX1 + 1; }
  whereY(): number { return this.y - this.winY1 + 1; }

  /** Restore the screen state after another program ran (DOS keeps the screen). */
  attachToScreen(): void {
    const s = this.m.screen;
    this.winX1 = 0; this.winY1 = 0; this.winX2 = COLS - 1; this.winY2 = ROWS - 1;
    this.x = s.cursorX;
    this.y = s.cursorY;
    this.textAttr = (s.cells[this.y * COLS + this.x] >> 8) & 0x7f;
    this.pendingScan = null;
  }

  private syncCursor(): void {
    this.m.screen.cursorX = this.x;
    this.m.screen.cursorY = this.y;
  }

  // --- clearing -------------------------------------------------------------

  clrScr(): void {
    for (let y = this.winY1; y <= this.winY2; y++)
      for (let x = this.winX1; x <= this.winX2; x++) this.m.screen.put(x, y, 32, this.textAttr);
    this.x = this.winX1;
    this.y = this.winY1;
    this.syncCursor();
  }

  clrEol(): void {
    for (let x = this.x; x <= this.winX2; x++) this.m.screen.put(x, this.y, 32, this.textAttr);
  }

  // --- output ---------------------------------------------------------------

  write(...values: PascalValue[]): void {
    for (const v of values) {
      const s = typeof v === "string" ? v : typeof v === "boolean" ? (v ? "TRUE" : "FALSE") : String(Math.trunc(v));
      for (const c of s) this.writeByte(toByte(c));
    }
    this.syncCursor();
  }

  writeln(...values: PascalValue[]): void {
    this.write(...values, "\r\n");
  }

  private writeByte(b: number): void {
    switch (b) {
      case 7:
        this.m.speaker.tone(800, 250); // BEL
        return;
      case 8:
        if (this.x > this.winX1) this.x--;
        return;
      case 10:
        this.lineFeed();
        return;
      case 13:
        this.x = this.winX1;
        return;
    }
    this.m.screen.put(this.x, this.y, b, this.textAttr);
    if (++this.x > this.winX2) {
      this.x = this.winX1;
      this.lineFeed();
    }
  }

  private lineFeed(): void {
    if (this.y < this.winY2) {
      this.y++;
      return;
    }
    const cells = this.m.screen.cells;
    for (let y = this.winY1; y < this.winY2; y++)
      for (let x = this.winX1; x <= this.winX2; x++) cells[y * COLS + x] = cells[(y + 1) * COLS + x];
    for (let x = this.winX1; x <= this.winX2; x++) this.m.screen.put(x, this.winY2, 32, this.textAttr);
  }

  // --- input ----------------------------------------------------------------

  async keyPressed(): Promise<boolean> {
    if (this.pendingScan !== null || this.m.keyboard.hasKey()) return true;
    const clock = this.m.clock;
    if (clock.vt === this.lastPollVt) {
      // A "repeat until KeyPressed" loop: no need to spin the CPU like DOS did.
      await clock.waitFrame();
      clock.sync();
    } else {
      await clock.maybeYield();
    }
    this.lastPollVt = clock.vt;
    return this.m.keyboard.hasKey();
  }

  private lastPollVt = -1;

  async readKey(): Promise<string> {
    if (this.pendingScan !== null) {
      const s = this.pendingScan;
      this.pendingScan = null;
      return chr(s);
    }
    const kb = this.m.keyboard;
    if (!kb.hasKey()) {
      await kb.waitKey();
      this.m.clock.sync();
    }
    const k = kb.take()!;
    if (k.ascii === 0) {
      this.pendingScan = k.scan;
      return "\0";
    }
    return chr(k.ascii);
  }

  /** ReadLn into a string (or with no variable: just wait for Enter). */
  async readln(): Promise<string> {
    let s = "";
    for (;;) {
      const c = await this.readKey();
      if (c === "\0") { await this.readKey(); continue; } // extended keys are ignored
      if (c === "\r") break;
      if (c === "\b") {
        if (s.length) { s = s.slice(0, -1); this.write("\b \b"); }
        continue;
      }
      if (toByte(c) < 32) continue;
      if (s.length < 126) { s += c; this.write(c); }
    }
    this.writeln();
    return s;
  }

  // --- time and sound -------------------------------------------------------

  delay(ms: number): Promise<void> {
    return this.m.clock.delay(ms);
  }

  sound(hz: number): void {
    this.m.speaker.sound(hz);
  }

  noSound(): void {
    this.m.speaker.noSound();
  }
}
