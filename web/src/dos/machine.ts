// The virtual PC: screen, keyboard, speaker, clock, the CRT unit, a small disk.

import { Clock } from "./clock";
import { Crt } from "./crt";
import { Disk } from "./disk";
import { Keyboard } from "./keyboard";
import { Speaker } from "./speaker";
import { TextScreen } from "./textscreen";

/** Thrown by halt(); ends the running program. */
export class Halt extends Error {
  constructor(public code = 0) {
    super("halt");
  }
}

export type Program = (m: Machine) => Promise<void>;

export class Machine {
  readonly clock = new Clock();
  readonly keyboard = new Keyboard();
  readonly speaker = new Speaker(this.clock);
  readonly screen: TextScreen;
  readonly crt: Crt;
  readonly disk = new Disk();
  /** ParamStr(0..n) of the running program. */
  params: string[] = [];
  private lastIoError = 0;

  constructor(canvas: HTMLCanvasElement) {
    this.screen = new TextScreen(canvas);
    this.crt = new Crt(this);
    this.keyboard.onActivity = () => this.speaker.unlock();
    const frame = () => {
      this.screen.render(Math.floor(performance.now() / (1000 / 70)));
      requestAnimationFrame(frame);
    };
    requestAnimationFrame(frame);
  }

  /** Run a program like DOS would: same screen, fresh CRT state, sound off at the end. */
  async run(program: Program, name: string, args: string[]): Promise<number> {
    this.params = [name, ...args];
    this.crt.attachToScreen();
    this.crt.checkBreak = true;
    let code = 0;
    try {
      await program(this);
    } catch (e) {
      if (!(e instanceof Halt)) throw e;
      code = e.code;
    } finally {
      this.speaker.noSound();
    }
    return code;
  }

  paramStr(i: number): string {
    return this.params[i] ?? "";
  }

  paramCount(): number {
    return this.params.length - 1;
  }

  halt(code = 0): never {
    throw new Halt(code);
  }

  /** Byte at 0000:0417, the BIOS keyboard flags. Other addresses are not emulated. */
  get kbFlags(): number {
    return this.keyboard.flags;
  }
  set kbFlags(v: number) {
    this.keyboard.setFlags(v);
  }

  setIoError(code: number): void {
    if (!this.lastIoError) this.lastIoError = code;
  }

  ioResult(): number {
    const r = this.lastIoError;
    this.lastIoError = 0;
    return r;
  }
}
