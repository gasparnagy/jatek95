// VGA 80x25 colour text mode (mode 3), as seen on a VGA monitor:
// 720x400 pixels, 9x16 character cells, attribute bit 7 = blink.

import { FONT_8X16_CP852 } from "./font";

export const COLS = 80;
export const ROWS = 25;
const CW = 9; // VGA text mode uses 9-dot wide cells
const CH = 16;
export const WIDTH = COLS * CW; // 720
export const HEIGHT = ROWS * CH; // 400

// The 16 colours of the default VGA text palette (note the brown, not dark yellow).
const PALETTE = [
  0x000000, 0x0000aa, 0x00aa00, 0x00aaaa, 0xaa0000, 0xaa00aa, 0xaa5500, 0xaaaaaa,
  0x555555, 0x5555ff, 0x55ff55, 0x55ffff, 0xff5555, 0xff55ff, 0xffff55, 0xffffff,
];

function decodeFont(b64: string): Uint8Array {
  const bin = atob(b64);
  const out = new Uint8Array(bin.length);
  for (let i = 0; i < bin.length; i++) out[i] = bin.charCodeAt(i);
  return out;
}

export class TextScreen {
  /** char | attr << 8, row-major, like the words at B800:0000. */
  readonly cells = new Uint16Array(COLS * ROWS);
  cursorX = 0;
  cursorY = 0;
  /** Cursor scan lines, as set with INT 10h AH=01h; start > end or bit 5 hides it. */
  cursorStart = 13;
  cursorEnd = 14;
  cursorHidden = false;

  private font = decodeFont(FONT_8X16_CP852);
  private rgba: Uint32Array;
  private image: ImageData;
  private ctx: CanvasRenderingContext2D;

  constructor(canvas: HTMLCanvasElement) {
    canvas.width = WIDTH;
    canvas.height = HEIGHT;
    this.ctx = canvas.getContext("2d", { alpha: false })!;
    this.image = this.ctx.createImageData(WIDTH, HEIGHT);
    this.rgba = new Uint32Array(this.image.data.buffer);
    this.cells.fill(0x0720);
  }

  /** Replace the font (programs that redefine characters through INT 10h AX=1110h). */
  loadFont(data: Uint8Array, first = 0): void {
    this.font.set(data, first * CH);
  }

  put(x: number, y: number, ch: number, attr: number): void {
    this.cells[y * COLS + x] = (ch & 0xff) | ((attr & 0xff) << 8);
  }

  /** Draw the screen. `frame` counts 70 Hz VGA frames, which drive both blink rates. */
  render(frame: number): void {
    const px = this.rgba;
    const font = this.font;
    const blinkOn = (frame & 16) !== 0; // characters blink every 16 frames
    const cursorOn = (frame & 8) !== 0; // the cursor every 8
    const pal = PALETTE.map((c) => 0xff000000 | ((c & 0xff) << 16) | (c & 0xff00) | (c >> 16));

    for (let row = 0; row < ROWS; row++) {
      for (let col = 0; col < COLS; col++) {
        const cell = this.cells[row * COLS + col];
        const ch = cell & 0xff;
        const attr = cell >> 8;
        const fg = pal[attr & 15];
        const bg = pal[(attr >> 4) & 7];
        const hide = (attr & 0x80) !== 0 && !blinkOn;
        // Line-drawing range C0-DF repeats the 8th dot in the 9th column.
        const wide = ch >= 0xc0 && ch <= 0xdf;
        let p = row * CH * WIDTH + col * CW;
        const g = ch * CH;
        for (let line = 0; line < CH; line++) {
          const bits = hide ? 0 : font[g + line];
          px[p] = bits & 0x80 ? fg : bg;
          px[p + 1] = bits & 0x40 ? fg : bg;
          px[p + 2] = bits & 0x20 ? fg : bg;
          px[p + 3] = bits & 0x10 ? fg : bg;
          px[p + 4] = bits & 0x08 ? fg : bg;
          px[p + 5] = bits & 0x04 ? fg : bg;
          px[p + 6] = bits & 0x02 ? fg : bg;
          px[p + 7] = bits & 0x01 ? fg : bg;
          px[p + 8] = wide && bits & 0x01 ? fg : bg;
          p += WIDTH;
        }
      }
    }

    if (!this.cursorHidden && cursorOn && this.cursorStart <= this.cursorEnd) {
      const cell = this.cells[this.cursorY * COLS + this.cursorX];
      const fg = pal[(cell >> 8) & 15];
      for (let line = this.cursorStart; line <= Math.min(this.cursorEnd, CH - 1); line++) {
        const p = (this.cursorY * CH + line) * WIDTH + this.cursorX * CW;
        for (let i = 0; i < CW; i++) px[p + i] = fg;
      }
    }
    this.ctx.putImageData(this.image, 0, 0);
  }
}
