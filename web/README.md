# JATEK95 in the browser

The original games rewritten in TypeScript so that they run in a browser and
look, sound and behave like the DOS originals.

```
npm install
npm run dev            # http://localhost:5173
npm run build          # static site in dist/ (for GitHub Pages)
npm run build:single   # one self-contained HTML file in dist-single/
```

Add `?run=bomba%2030` to the URL to start a program with parameters; type
`HELP` at the `C:\JATEK>` prompt for the list of programs.

## How it is built

The games are not rewritten as "modern" games. Instead there is a small
virtual 1995 PC (`src/dos/`), and each game is ported on top of it line by
line, keeping the Pascal structure, names and quirks.

| Module | Stands in for |
|---|---|
| `textscreen.ts` | VGA text mode 3: 80×25, 9×16 cells (720×400 at 4:3), blink attribute, hardware cursor, code page 852 font |
| `crt.ts` | Turbo Pascal 7 `Crt` unit: `TextColor`, `GotoXY`, `Write` with wrap and scroll, `ReadKey`, `KeyPressed`, `ReadLn`, `Delay`, `Sound` |
| `keyboard.ts` | BIOS keyboard: 15-key buffer, `#0` + scan code for extended keys, typematic repeat at the BIOS rate, flags byte at `0000:0417` |
| `speaker.ts` | PC speaker: square wave with the PIT divisor `1193180 div Hz`, scheduled on the audio clock |
| `clock.ts` | Time: each `Delay(ms)` advances a virtual clock exactly, so timing does not drift and sound lines up |
| `files.ts`, `disk.ts` | Pascal typed files (`file of T`) with `{$I-}`/`IOResult`, stored in the browser's localStorage |
| `touchkeys.ts` | On phones and tablets: big buttons for the keys the running program needs (set per program in `shell.ts`), Scroll Lock, and a button that opens the phone's keyboard for typing |
| `pascal.ts` | `Random` (TP's generator), `Write(x:n)` formatting, `string[n]` truncation |

Programs are `async` functions: blocking DOS calls (`Delay`, `ReadKey`,
`ReadLn`) become `await`, so the code reads like the original.

Lost units are reconstructed in `src/units/` from how the games use them
(for example `crtkieg.ts`), with notes on what is a guess.

## Ported so far

| Program | Original | Notes |
|---|---|---|
| `BOMBA` | `orig/JATEK/BOMBA.PAS` (1994) | Complete, including the high-score file `CSUCSTAR.TOK` |
| `CSUCSNEZ` | `orig/JATEK/CSUCSNEZ.PAS` | High-score viewer |

## Font

`src/dos/font.ts` is an 8×16 VGA font in code page 852, put together from the
`default8x16` (IBM VGA glyphs) and `Uni2-VGA16` console fonts of the Debian/Ubuntu
`console-data` and `console-setup` packages.
