// A very small COMMAND.COM: a prompt in C:\JATEK that starts the ported programs.

import type { Machine, Program } from "./dos/machine";
import type { TouchKey, TouchKeys } from "./dos/touchkeys";
import { bomba } from "./games/bomba/bomba";
import { csucsnez } from "./games/bomba/csucsnez";

interface Entry {
  run: Program;
  about: string;
  /** On-screen keys for phones while the program runs. */
  keys: TouchKey[];
  scrollLock?: string;
}

export const PROGRAMS: Record<string, Entry> = {
  BOMBA: {
    run: bomba,
    about: "bombázós játék (1994)   BOMBA [max. házmagasság]  BOMBA /?",
    keys: [
      { key: "Escape", label: "Esc" },
      { key: "p", label: "Szünet" },
      { key: "Enter", label: "Enter" },
      { key: " ", label: "Lövés", wide: true },
    ],
    scrollLock: "Hang",
  },
  CSUCSNEZ: { run: csucsnez, about: "a BOMBA csúcstartói", keys: [{ key: "Enter", label: "Tovább" }] },
};

const PROMPT = "C:\\JATEK>";

const PROMPT_KEYS: TouchKey[] = [{ key: "Enter", label: "Enter" }];

export async function shell(m: Machine, autorun: string[] = [], touch?: TouchKeys): Promise<void> {
  const crt = m.crt;
  const promptKeys = () => touch?.set(PROMPT_KEYS, { typing: true });
  promptKeys();
  crt.attachToScreen();
  m.screen.cursorHidden = false;
  for (;;) {
    crt.write(PROMPT);
    let line: string;
    const next = autorun.shift();
    if (next !== undefined) {
      await crt.delay(400);
      for (const c of next) { crt.write(c); await crt.delay(90); }
      await crt.delay(250);
      crt.writeln();
      line = next;
    } else {
      line = await crt.readln();
    }
    const words = line.trim().split(/\s+/).filter(Boolean);
    if (!words.length) continue;
    const cmd = words[0].toUpperCase().replace(/\.(EXE|COM)$/, "");
    const args = words.slice(1);
    if (PROGRAMS[cmd]) {
      // Typing is offered too: the high-score list asks for a name.
      touch?.set(PROGRAMS[cmd].keys, { typing: true, scrollLock: PROGRAMS[cmd].scrollLock });
      await m.run(PROGRAMS[cmd].run, `C:\\JATEK\\${cmd}.EXE`, args);
      crt.attachToScreen();
      m.screen.cursorHidden = false;
      promptKeys();
    } else if (cmd === "CLS") {
      crt.clrScr();
      continue;
    } else if (cmd === "DIR" || cmd === "HELP" || cmd === "?") {
      crt.writeln();
      for (const [name, p] of Object.entries(PROGRAMS)) crt.writeln(`  ${name.padEnd(9)} ${p.about}`);
      crt.writeln(`  ${"CLS".padEnd(9)} képernyőtörlés`);
    } else {
      crt.writeln("Bad command or file name");
    }
    crt.writeln();
  }
}
