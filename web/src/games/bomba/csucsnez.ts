// CSUCSNEZ.PAS: shows the BOMBA high-score list (orig/JATEK/CSUCSNEZ.PAS).

import type { PascalValue } from "../../dos/crt";
import { TypedFile } from "../../dos/files";
import type { Machine } from "../../dos/machine";
import { short } from "../../dos/pascal";
import { cursoroff, cursoron } from "../../units/crtkieg";
import { adCodec, type Ad } from "./csucstar";

export async function csucsnez(m: Machine): Promise<void> {
  const crt = m.crt;
  const gotoxy = (x: number, y: number) => crt.gotoXY(x, y);
  const write = (...v: PascalValue[]) => crt.write(...v);
  const writeln = (...v: PascalValue[]) => crt.writeln(...v);
  const textcolor = (c: number) => crt.textColor(c);
  const textbackground = (c: number) => crt.textBackground(c);

  let i: number;
  const f = new TypedFile<Ad>(m, adCodec);
  const csucs: Ad[] = new Array(11);
  const ki: string[] = new Array(11); // string[18]
  let pot: string; // string[5]

  function hiba(): never {
    writeln('      A "CSUCSTAR.TOK" file nem található !');
    cursoron(m);
    writeln(); return m.halt();
  }

  function info(): void {
    writeln();
    writeln("                A BOMBA játék csúcstartóinak megnézése. ");
    writeln();
  }

  function menu(): void {
    textbackground(0); textcolor(2);
    textbackground(0); textcolor(2);
    gotoxy(26, 6); write("╔═══ Csúcstartók ═══╗");
    for (let a = 1; a <= 12; a++) {
      gotoxy(26, 6 + a);
      write("║                   ║");
    }
    gotoxy(26, 19); write("╚═══════════════════╝");
    textbackground(0); textcolor(2);
    for (let a = 1; a <= 10; a++) {
      gotoxy(28, 7 + a);
      write(ki[a]);
    }
  }

  if (m.paramStr(1) === "?" || m.paramStr(1) === "/?") {
    info();
    m.halt();
  }
  cursoroff(m);
  for (i = 1; i <= 10; i++) csucs[i] = { nev: short("             ", 8), pont: 0 };
  f.assign("csucstar.tok");
  // {$i-}
  f.reset();
  if (m.ioResult() !== 0) hiba();
  // {$i+}
  crt.clrScr();
  info();
  while (!f.eof()) {
    const idx = f.filePos() + 1;
    csucs[idx] = f.read();
  }
  for (i = 1; i <= 10; i++) {
    pot = short(String(csucs[i].pont), 5);
    ki[i] = short(csucs[i].nev + pot, 18);
  }
  menu();
  while (!(await crt.keyPressed()));
  while (await crt.keyPressed()) await crt.readKey();
  f.close();
  cursoron(m);
  textbackground(0); textcolor(2); crt.clrScr();
}
