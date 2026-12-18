// BOMBA.PAS (Nagy Gáspár, April 1994), ported line by line from orig/JATEK/BOMBA.PAS.
//
// A plane flies lower and lower over a city; drop bombs to flatten the houses
// before you hit them. The structure, names and quirks of the original are kept
// on purpose (shared global loop variables, the "goto ende" jump, the speed that
// gets *slower* after level 35...), so that the game behaves the same.

import { Blink, Blue, LightGray, type PascalValue } from "../../dos/crt";
import { TypedFile } from "../../dos/files";
import type { Machine } from "../../dos/machine";
import { chr, fmt, random, randomize, short } from "../../dos/pascal";
import { cursoroff, cursoron, hang as kiegHang } from "../../units/crtkieg";
import { adCodec, type Ad } from "./csucstar";

/** Pascal Val() for an integer: returns [value, error position]. */
function val(s: string): [number, number] {
  const m = /^\s*([+-]?)(\d+|\$[0-9a-f]+)$/i.exec(s);
  if (!m) return [0, Math.max(1, s.length)];
  const n = m[2][0] === "$" ? parseInt(m[2].slice(1), 16) : parseInt(m[2], 10);
  const v = m[1] === "-" ? -n : n;
  if (v < -32768 || v > 32767) return [0, s.length];
  return [v, 0];
}

export async function bomba(m: Machine): Promise<void> {
  const crt = m.crt;
  // CRT unit, with the original spelling.
  const gotoxy = (x: number, y: number) => crt.gotoXY(x, y);
  const write = (...v: PascalValue[]) => crt.write(...v);
  const writeln = (...v: PascalValue[]) => crt.writeln(...v);
  const textcolor = (c: number) => crt.textColor(c);
  const textbackground = (c: number) => crt.textBackground(c);
  const clrscr = () => crt.clrScr();
  const clreol = () => crt.clrEol();
  const delay = (ms: number) => crt.delay(ms);
  const readkey = () => crt.readKey();
  const keypressed = () => crt.keyPressed();
  const readln = () => crt.readln();
  const nosound = () => crt.noSound();
  const hang = (f: number) => kiegHang(m, f);
  const halt = () => m.halt();

  // const bomb:byte=6; hazmax:integer=11;   (typed constants are variables)
  let bomb = 6;
  let hazmax = 11;
  // var
  const haz: number[] = new Array(26).fill(0); // [1..25]
  let palya = 0, i = 0, j = 0, tart = 0, mag = 0, bx = 0, by = 0, elet = 0, gyors = 0, pont = 0;
  let ch = "", fh = "";
  const job: number[] = new Array(10).fill(0); // [1..9]
  let bomba = false;
  const f = new TypedFile<Ad>(m, adCodec);
  let szoveg = ""; // string[79]

  function info(): void {
    writeln();
    writeln("    Ebben a játékban az egyre alacsonyabban szálló repülögépböl kell ");
    writeln("  bombákat kidobni a házakra. Ha nekikmész meghalsz, de ha sikerül ");
    writeln("  teljesen lebombázni kapsz 40 pontot, és egy nehezebb pályán foly-");
    writeln("  tathatod. Pontot a bombázással is szerezhetsz(1 találat 1 pont).");
    writeln("  Összesen 3 repülöd van és 200 pontonként ujjabbat kapsz. Végül a");
    writeln("  csúcstartók listájára is felkerülhetsz.");
    writeln();
    writeln("                               Sok sikert kíván : Nagy Gáspár ");
    writeln();
  }

  function rajz(): void {
    textbackground(7);
    textcolor(0);
    for (i = 1; i <= 25; i++)
      for (j = 1; j <= haz[i]; j++) {
        gotoxy((i - 1) * 3 + 1, 25 - j);
        write("■■■");
      }
    textbackground(0);
    textcolor(15);
  }

  function rep(s: string): void {
    if (tart === 1) {
      gotoxy(1, mag);
      if (s === "   ") write("  ");
      else write(">");
    } else {
      gotoxy(tart - 1, mag);
      write(s);
    }
  }

  async function zene(): Promise<void> {
    if (m.kbFlags === (m.kbFlags | 0x10)) {
      hang(396); await delay(156); nosound();
      hang(352); await delay(156); nosound();
      hang(396); await delay(156); nosound();
      hang(440); await delay(156); nosound();
      hang(396); await delay(156); nosound();
      hang(440); await delay(156); nosound();
      hang(523); await delay(740); nosound();
    }
  }

  async function pluszelet(): Promise<void> {
    if (elet < 3) {
      elet = elet + 1;
      gotoxy(1, 1);
      write("          Kaptál egy életet !           ");
      await zene();
      for (let k = 1; k <= elet; k++) {
        gotoxy(77, 26 - k * 2);
        write("\\>");
      }
      for (let k = 1; k <= 3 - elet; k++) {
        gotoxy(77, 18 + k * 2);
        write("   ");
      }
      gotoxy(4, 1);
      write("                                        ");
    }
  }

  async function pause(): Promise<void> {
    textcolor(15 + Blink);
    gotoxy(4, 1); write("STOP");
    let ky = await readkey();
    if (ky === "\0") ky = await readkey();
    textcolor(15);
    gotoxy(4, 1); write("    ");
  }

  async function porget(mennyit: number): Promise<void> {
    for (i = 1; i <= mennyit; i++) {
      pont++;
      if (pont % 200 === 0) await pluszelet();
      gotoxy(77, 3);
      write(pont);
      hang(170);
      await delay(20);
      nosound();
    }
  }

  function biztat(): boolean {
    j = 0;
    let result = false;
    for (i = 1; i <= 25; i++) j = haz[i] + j;
    if (j < 25) result = true;
    return result;
  }

  function vege(): boolean {
    let result = true;
    for (i = 1; i <= 25; i++) if (haz[i] > 0) result = false;
    return result;
  }

  async function csucs(): Promise<void> {
    let s: string;
    const adat: Ad[] = new Array(11);
    let me = 0;
    let egy: Ad = { nev: "", pont: 0 };
    let ir: boolean, beir: boolean;

    async function hiba(b: number): Promise<void> {
      let sz = "";
      switch (b) {
        case 1: sz = "Nem tudom létrehozni a szükséges file-t !"; break;
        case 2: sz = "Nem tudom megnyitni a szükséges file-t !"; break;
        case 3: sz = "Nem tudok olvasni a file-ból !"; break;
        case 4: sz = "Hiba a file müveletnél !"; break;
        case 5: sz = "Nem tudok írni a file-ba !"; break;
      }
      gotoxy(40 - Math.trunc(sz.length / 2), 22); write(sz, chr(7));
      await readkey();
      if (b === 5) {
        gotoxy(1, 22); clreol();
        ir = false;
      } else {
        textcolor(2); textbackground(0); cursoron(m);
        clrscr();
        crt.checkBreak = true;
        m.kbFlags = m.kbFlags & 0xef;
        halt();
      }
    }

    function kiir(): void {
      textbackground(0); textcolor(2); clrscr();
      textbackground(0); textcolor(2);
      gotoxy(26, 6); write("╔═══ Csúcstartók ═══╗");
      for (let c = 1; c <= 12; c++) {
        gotoxy(26, 6 + c);
        write("║                   ║");
      }
      gotoxy(26, 19); write("╚═══════════════════╝");
      textbackground(0); textcolor(2);
      for (let c = 1; c <= 10; c++) {
        gotoxy(28, 7 + c);
        write(" ", adat[c].nev, "   ", fmt(adat[c].pont, 4));
      }
      if (me !== 123) {
        textbackground(0); textcolor(10);
        gotoxy(28, 7 + me); write(" ", adat[me].nev, "   ", fmt(adat[me].pont, 4));
        gotoxy(29, 7 + me);
      }
    }

    function feltolt(): void {
      egy = { nev: "        ", pont: 0 };
      for (i = 1; i <= 10; i++) f.write(egy);
    }

    cursoroff(m);
    ir = true;
    f.assign("csucstar.tok");
    s = m.disk.exists("csucstar.tok") ? "CSUCSTAR.TOK" : ""; // Fsearch('csucstar.tok','')
    // {$I-}
    if (s === "") {
      f.rewrite();
      feltolt();
      if (m.ioResult() !== 0) await hiba(1);
    } else {
      f.reset();
      if (m.ioResult() !== 0) await hiba(2);
      egy = f.read();
      if (m.ioResult() !== 0) await hiba(3);
      f.seek(f.fileSize());
      f.write(egy);
      if (m.ioResult() !== 0) await hiba(5);
      f.seek(f.fileSize() - 1); f.truncate();
      if (m.ioResult() !== 0) await hiba(4);
    }
    f.seek(0);
    for (i = 1; i <= 10; i++) adat[i] = f.read();
    beir = false; me = 123;
    for (i = 1; i <= 10; i++) {
      if (beir === false)
        if (adat[i].pont <= pont) {
          beir = true;
          for (j = 10; j >= i + 1; j--) adat[j] = adat[j - 1];
          adat[i] = { pont, nev: "        " };
          me = i;
          i = 10;
        }
    }
    kiir();
    if (beir) {
      cursoron(m);
      adat[me].nev = short(await readln(), 8);
      cursoroff(m);
      adat[me].nev = short(adat[me].nev + "           ", 8);
    } else {
      gotoxy(1, 1);
      await readkey();
    }
    if (ir) {
      f.rewrite();
      for (i = 1; i <= 10; i++) f.write(adat[i]);
      f.close();
    } else {
      if (beir) {
        gotoxy(8, 22);
        write("Sajnos a file nem írható, így nem fogsz felkerülni a listára !", chr(7));
        await delay(1000);
      }
      f.close();
    }
    m.ioResult(); // {$I+}
    textcolor(2); textbackground(0); cursoron(m);
    clrscr();
  }

  // --- main program ---------------------------------------------------------

  if (m.paramStr(1) === "?" || m.paramStr(1) === "/?") {
    info();
    halt();
  } else {
    [i, j] = val(m.paramStr(1));
    if (j === 0) if (i >= 11) hazmax = i;
  }
  crt.checkBreak = false;
  m.kbFlags = m.kbFlags | 0x10;
  cursoroff(m);
  textbackground(Blue);
  clrscr();
  gotoxy(1, 3);
  info();
  writeln("    Lövés :    Space");
  writeln("    Kilépés :  Esc");
  writeln("    Hang :     Scroll Lock");
  writeln("    Szünet :   Minden egyéb gomb");
  writeln();
  writeln();
  writeln("                    Nyomj ENTER-t ha kezdhetjük !");
  await readln();
  job[1] = 6; job[2] = 4; job[3] = 25; job[4] = 157;
  szoveg = short("                                       Copyright (c) Nagy Gáspár, 1992                            ", 79);
  randomize();
  gyors = 50;
  elet = 3;
  pont = 0;
  palya = 0;
  do {
    palya++;
    tart = 1; mag = 1; bomba = false;
    textbackground(Blue); textcolor(15);
    clrscr();
    for (i = 1; i <= 25; i++) haz[i] = Math.trunc(random(hazmax - 2)) + 3;
    for (i = 1; i <= 25; i++) if (haz[i] > 23) haz[i] = 23;
    haz[1] = 0;
    rajz();
    textbackground(Blue);
    gotoxy(77, 2);
    write("pont");
    gotoxy(77, 3);
    write(pont);
    gotoxy(76, 6);
    write("pálya");
    gotoxy(76, 7);
    write(fmt(palya, 3));
    gotoxy(76, 9);
    write(" max ");
    gotoxy(77, 10);
    write(fmt(hazmax, 2));
    await delay(500);
    do {
      for (i = 1; i <= elet; i++) {
        gotoxy(77, 26 - i * 2);
        write("\\>");
      }
      for (i = 1; i <= 3 - elet; i++) {
        gotoxy(77, 18 + i * 2);
        write("   ");
      }
      await delay(gyors);
      if (bomba === false) {
        if (await keypressed()) {
          ch = await readkey();
          if (ch === "\0") ch = await readkey();
          switch (ch) {
            case " ":
              bx = tart + 1;
              by = mag;
              if (bomba === false) bomba = true;
              break;
            case "\x1b":
              textbackground(0); textcolor(LightGray); clrscr(); cursoron(m);
              crt.checkBreak = true; m.kbFlags = m.kbFlags & 0xef; halt();
              break;
            default:
              await pause();
          }
        }
      } else while (await keypressed()) ch = await readkey();
      rep("   ");
      if (tart >= 74) { mag++; tart = 1; }
      else tart = tart + 1;
      rep("\\>");
      let ende = false; // "goto ende"
      if (25 - haz[Math.trunc(tart / 3) + 1] <= mag) {
        while (await keypressed()) ch = await readkey();
        gotoxy(1, 2);
        if (biztat()) {
          writeln("             Nekimentél,                ");
          writeln("    de bíztatásul kapsz 10 pontot !     ");
          await delay(900);
          await porget(10);
        } else writeln("              Nekimentél !              ");
        elet = elet - 1;
        switch (elet) {
          case 1: writeln("    Vigyázz, ez az utolosó repülöd !    "); break;
          case 2: writeln("   Még két repülövel próbálkozhatsz !   "); break;
        }
        if (elet !== 0) await readln();
        mag = 25;
        ende = true;
      }

      if (!ende && bomba) {
        gotoxy(bx, by); write(" ");
        by++;
        gotoxy(bx, by); write(chr(bomb));
        const h = Math.trunc((bx - 1) / 3);
        if (by >= 25 - haz[h + 1]) {
          gotoxy(h * 3 + 1, by);
          write("   ");
          gotoxy(h * 3 + 1, by + 1);
          write("   ");
          if (haz[h + 1] > 0) {
            pont = pont + 1;
            if (pont % 200 === 0) await pluszelet();
            for (i = 1; i <= 3; i++) {
              hang(700);
              await delay(5);
              nosound();
              await delay(1);
            }
          }
          haz[h + 1] -= 2;
          if (haz[h + 1] < 0) haz[h + 1] = 0;
          bomba = false;
          gotoxy(77, 2);
          write("pont");
          gotoxy(77, 3);
          write(pont);
          bomb = job[Math.trunc(random(4) + 1)];
        }
      }
      // ende:
      if (tart % 3 === 0) {
        fh = szoveg[0];
        szoveg = szoveg.slice(1);
        szoveg = short(szoveg + fh, 79);
        gotoxy(1, 25); write(szoveg);
      }
    } while (!(vege() || mag === 25));
    if (vege()) {
      if (hazmax < 35) hazmax++;
      else gyors++;
      gotoxy(1, 2);
      writeln("            Ez sikerült !            ");
      writeln("        Jön a következö menet        ");
      writeln("       Jutalom : 40 plusszpont       ");
      await delay(800);
      await porget(40);
      await readln();
    }
  } while (elet !== 0);
  gotoxy(1, 1);
  writeln("                                           ");
  writeln("       Elfogyott az összes repülöd !       ");
  writeln("                 V É G E !                 ");
  writeln("                                           ");
  await readln();
  await csucs();
  crt.checkBreak = true;
  m.kbFlags = m.kbFlags & 0xef;
}
