// A very small COMMAND.COM: a prompt in C:\JATEK that starts the ported programs.

import type { Machine, Program } from "./dos/machine";
import { bomba } from "./games/bomba/bomba";
import { csucsnez } from "./games/bomba/csucsnez";

interface Entry {
  run: Program;
  about: string;
}

export const PROGRAMS: Record<string, Entry> = {
  BOMBA: { run: bomba, about: "bombázós játék (1994)   BOMBA [max. házmagasság]  BOMBA /?" },
  CSUCSNEZ: { run: csucsnez, about: "a BOMBA csúcstartói" },
};

const PROMPT = "C:\\JATEK>";

export async function shell(m: Machine, autorun: string[] = []): Promise<void> {
  const crt = m.crt;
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
      await m.run(PROGRAMS[cmd].run, `C:\\JATEK\\${cmd}.EXE`, args);
      crt.attachToScreen();
      m.screen.cursorHidden = false;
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
