# Missing files

The sources rely on a personal library of units that lived in `c:\work\pas\units` (see `orig/REPI/REGI/TPCREPI.BAT`). None of them are in the repository, neither as `.PAS` source nor as compiled `.TPU`. Without them, most programs can't be recompiled as they are.

## Missing units

| Unit | Used by | What it seems to provide (from how it is called) |
|---|---|---|
| `crtkieg` ("CRT extension") | Bomba, Labirintus, all Repi versions, `ZENE.PAS` | Text-mode helpers such as `cursoron`, `cursoroff` |
| `mgraph` | 3D maze (`LAB.PAS`), Tetris, Kimittud | Graphics init `initgr(driver, mode)` with a `bgi` path variable, the `SVGA256` driver constant, `screen256tip` for direct mode-13h access, `rgbtip` palette type. The part that Tetris uses was recovered from the machine code in `TETRIS.EXE` (`dotnet/src/Jatek95.Games/Units/MGraph.cs`), and what Kimittud uses in addition from `GAME.PRG` and `MENU.PRG` |
| `keyint` | Tetris, Kimittud, new Repi (optional, `{$DEFINE KEYINT}`) | Own keyboard interrupt handler: `initkey`, `endkey`, key state. Recovered from `TETRIS.EXE` (`Units/KeyInt.cs`) |
| `mpc` | Tetris (`mpcview`), `KIVAG.PAS` | Loader/viewer for the own `.MPC` picture format. `mpcview` was recovered from `TETRIS.EXE` (`Units/MGraph.cs`) |
| `mcrt` | Kimittud | Probably extra CRT/keyboard helpers |
| `msystem` | Kimittud | System helpers; `KIMITTUD.PAS` calls `Done` from it or from `filer` |
| `mtime` | Kimittud | `SetTimerHz`, `SetDefaultTimer`: reprograms the timer to play digital sound. Recovered from `GAME.PRG` (`Units/MTime.cs`) |
| `mmusic` | Kimittud | `MusicType` and reading the sound effects of `KIMITTUD.SFX`. Recovered from `GAME.PRG` (`Units/MMusic.cs`); the MOD player is in `KIMITTUD/COUNTLEJ.PAS` |
| `eger` ("mouse") | Kimittud tools (`SZIN.PAS`, `KONV.PAS`) | Mouse: `egerinit`, `egerbe`, `balgomb` |
| `matunit` | Labirintus | Maths helpers; the game uses only `hat(x, y)`, which is x to the power of y |
| `image` | Tetris (commented out) | Not needed |

## Units that are present

`REPI/REPIUNIT`, `REPI/EMS`, `REPI/ZENE`, `REPI/RE/REUNIT`, `REPI/REGI/REPUNIT` (and the `HERC` copy), `REPI/REGI/REPIDUO/REP2UNIT`, `TETRIS/DEMO`, `KIMITTUD/FILER`, `KIMITTUD/KIIRO`, `KIMITTUD/COUNTLEJ` (+ `COUNTL2`, `COUNTL3`). Some also exist as compiled TP7 `.TPU` files.

## Other missing or incomplete pieces

- **No EXE** for Labirintus, Bomba, the 3D mazes and Torpedó, only source.
- **Repi:** `REPI.EXE` (Dec 1994) is older than the latest `REPI.PAS` (Apr 1995). `REPI.PAS` opens `teszt.kep` as its level, which looks like a work-in-progress setting; it is the only finished board of REPIv2 (`TEST1.KEP` and `LILLA.KEP` are variants of it, `PALYA1..4.KEP` are in older formats).
- **Repi:** no source for `CHARTERV.EXE` (font designer).
- **Bomba / CSUCSNEZ:** the high-score file `CSUCSTAR.TOK` is not included (the game creates it).
- **3D maze `TERLAB10`:** needs `EGAVGA.BGI` at `c:\tp7\bgi` (a copy exists in `REPI/REGI`).
- **Torpedó:** the graphics in `TORP.PCX` were never wired into the code.
- **Turbo Pascal itself** (TP 7.0 / Borland Pascal, Turbo Pascal for Windows) is not included; it would be needed to rebuild anything. Free Pascal can compile much of this code in TP mode but not the BGI, interrupt and direct hardware parts without changes.

## Archives

The `.RAR` files in `orig/` are kept for their original dates. `REPI.RAR` is in the old RAR 1.5 format: `lsar` can list it, but `unar` and `bsdtar` could not extract it.

## Possible ways forward

1. Run the existing EXEs (Repi, Tetris, Kimittud) in DOSBox, or in the browser with js-dos.
2. Look for the missing units on old floppies or backups.
3. Otherwise, rewrite the missing units from how they are called, which is mostly small helpers, so the games can be rebuilt.
