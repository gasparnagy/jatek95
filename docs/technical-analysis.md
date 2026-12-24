# Technical analysis of the original files

This is an inventory of what is in [`orig/`](../orig/): which games and versions exist, how they were built, and what state they are in. Dates come from the original RAR archives.

## Overview

- **8 game titles in about 14 versions**, plus several home-made tools. Seven titles are original; `AMOBA.PAS` is Borland's GO-MOKU sample.
- **Language:** Turbo Pascal 7.0 for DOS (`TPCREPI.BAT` calls `c:\tp7\bin\tpc` with units from `c:\work\pas\units`). One program uses Turbo Pascal for Windows.
- **Low-level techniques:** inline assembler, interrupt handlers (timer `INT 1Ch`, keyboard), reprogramming the PIT timer (port `40h`), direct video memory access (`B800h`, `B000h`, `A000h`), BIOS font loading (`INT 10h`), EMS memory (`INT 67h`), Sound Blaster ports (`22xh`).
- **Text encoding:** Hungarian strings are in CWI-2, the Hungarian DOS code page of the time: code page 437 with Í Á ő Ó ű Ú Ű Ő at bytes 8D 8F 93 95 96 97 98 A7 ("repülő" has ő as byte 93; code page 852 has it at 8B). Convert with `iconv -f CWI -t UTF-8` to read them. Characters drawn by byte value (like Bomba's bombs `#157`) show as in code page 437: `¥`, not `Ł`.

How the technology changes over time:

| Period | UI | Sound |
|---|---|---|
| Early 1994 | CRT text mode, BGI (EGA/VGA 640×350, Hercules 720×348) | PC speaker |
| Late 1994 | Text mode with redefined VGA font as sprites, Turbo Vision editors | PC speaker |
| 1995 | VGA 320×200×256 (mode 13h through the SVGA256 BGI driver), PCX images | PC speaker, Sound Blaster digital audio, MOD music |
| Dec 1995 | Windows 3.1 (OWL) | – |

## Games

### Labirintus (`orig/JATEK/LABIRINT.PAS`, Mar 1994)

Top-down maze that you walk through against the clock, with a demo mode, an F1 help screen and a best-times list, kept in `CSUCS.LAB`.

- BGI graphics with driver autodetect, but the coordinates (0..719, 0..347) fit a **Hercules** card.
- Own timer interrupt for the clock.
- Units: `dos, crt, graph, matunit, crtkieg`. `matunit` and `crtkieg` are missing.
- Source only, no EXE.

### Bomba (`orig/JATEK/BOMBA.PAS`, `CSUCSNEZ.PAS`, 1992; file date Apr 1994)

A plane flies lower and lower over a city; you drop bombs to flatten the houses before you hit them. 3 planes, a new one every 200 points, 40 points per cleared level.

- The scrolling copyright line in the game says "Copyright (c) Nagy Gáspár, 1992", so it is older than its file date and the oldest game here.
- CRT text mode, houses drawn with block characters.
- High scores in `CSUCSTAR.TOK`; `CSUCSNEZ.PAS` is a separate high-score viewer.
- Units: `crt, dos, crtkieg`. `crtkieg` is missing.
- Source only, no EXE.

### Térbeli labirintus, 3D maze (`orig/JATEK/TERLAB10.PAS`, Aug 1994; `LAB.PAS`, Jan 1995)

First-person wireframe 3D maze (34×34), turning with the arrow keys, F3 shows the map and your position, with a timer.

- `TERLAB10`: BGI graphics with page flipping. The source asks for VGA mode 1 (640×350), but the layout (0..719, 0..347) and the colours are for a **Hercules** card; on a VGA the clock would clear the whole picture every second, because its `setviewport` is off the screen. Has its own timer interrupt, `zene` unit for the sounds. BGI path hard-coded to `c:\tp7\bgi`.
- `LAB.PAS`: later rewrite with a 3D vector object doing a perspective projection and a random maze generator. Uses `mgraph` (`initgr`), which is missing.
- Source only, no EXE.

### Amőba (`orig/JATEK/AMOBA.PAS`, `AMOBA.HLP`)

Borland's GO-MOKU sample program (© 1985 Borland, Turbo Pascal 2.0 era), unchanged apart from the file name. Not an original game.

### Repi (`orig/REPI`, Apr 1994 – Apr 1995)

Side-scrolling shoot'em up with a plane ("repülő"): enemy planes, bats, balloons, "döngölő", gun turrets, bonuses for lives, energy and points. This is the largest project and has several generations.

The names REPIv1, REPIv1H, REPIv1DUO, REPIv1LAN and REPIv2 were given in 2026 to tell the versions apart; the original files do not use them.

| Version | Folder | Date | Notes |
|---|---|---|---|
| **REPIv1**, the original version | `REPI/REGI` | Apr–Aug 1994 | The game itself (`REPI.PAS`) runs in 80×25 text mode, writing straight to `B800h`, levels drawn with ASCII characters. `MENU.PAS` is a BGI graphics menu with stroked `.CHR` fonts, `DEMO.PAS` plays back a recorded demo (`DEMOPLAY.DAT`), `CSUCS.PAS` shows high scores, `REPIBAT.PAS` is a launcher, `KULCSSZO`/`KULCSVAL` handle keys. Four levels `PALYA1..4.KEP`. EXEs included. |
| **REPIv1H**, for Hercules cards | `REPI/REGI/HERC` | 1994 | Same sources, but video memory at `B000h` and colour 1 for monochrome Hercules cards. The intro has a credits screen (Nagy Bence helped with the levels), which is commented out in REPIv1. The `.IND` files are DOS executables (renamed EXEs). |
| **REPIv1DUO**, 2 players on one machine | `REPI/REGI/REPIDUO` | May 1994 | `REPI2.PAS`: one player flies with the arrows, the other with W, A, S, D, and each has a Shift key to shoot. They share the lives, points and energy. EXE included. Will not be ported. |
| **REPIv1LAN**, 2 players on two machines | `REPI/REGI/REPIDUO` | May 1994 | `REPIDUO2.PAS` with `REP2UNIT.PAS`: the machines exchange key presses through `INI1.$$$` and `INI2.$$$` in a shared network folder (played on the school's Novell network). Each player has their own lives, points and energy. EXE included. Will not be ported. |
| Old level editor | `REPI/REGI/RE` | Jul–Aug 1994 | `RE.PAS`, EXE included. |
| **REPIv2**, object-oriented rewrite | `REPI` | Sep 1994 – Apr 1995 | `REPI.PAS` (1700 lines) with objects for every actor (`TRepi`, `TTamado`, `TBomba`, turrets, …) and message passing between them. Still text mode, but loads its own VGA font (`REPI.CHR`, via `INT 10h, AX=1110h`) so the characters become graphic tiles and sprites. Reprograms the PIT to 100 Hz, can keep level data in EMS (`EMS.PAS`), PC speaker music (`ZENE.PAS`). `REPI.EXE` is dated 31 Dec 1994; `REPI.PAS` was changed later (Apr 1995), so the EXE does not match the latest source. |
| New level editor | `REPI/RE` | May–Oct 1994 | `RE.PAS`, a **Turbo Vision** application with Hungarian menus to load and save `.KEP` levels and insert enemies, turrets and bricks. `REPI/RE.EXE` included. |

Tools in `REPI`: `CHARTERV.EXE` (character/font designer, no source), `MAGYARIT` (Hungarian characters), `KONVERT`, `ASCII`, `KIIR`, and `RE/KEPNEZ` (level viewer). `TVDDT.EXE` is probably the Turbo Vision dialog design tool (third party).

### Tetris (`orig/TETRIS`, Feb–May 1995, EXE rebuilt Apr 1997)

Tetris with an animated intro, levels, line count, score and a top 10 list, with the "G and B Soft" logo.

- VGA 320×200×256. The SVGA256 BGI driver and the `LITT` font are linked into the EXE (`SVGA256.OBJ`, `LITT.OBJ`).
- Own `.MPC` picture format (`ALAP.MPC`), sprite sheet `TETRIS.GIF`, palette `TETRIS.PAL`, pieces in `ELEMEK.DAT`/`MAT.DAT`.
- `DEMO.PAS` is a unit with the intro animation; `KIVAG.PAS` cuts sprites from a screen; `MAKE.PAS` dumps the piece shapes to `MAT.TXT`.
- Keyboard interrupt handler (`keyint`), PC speaker sound.
- Units: `crt, graph, mgraph, keyint, dos, demo` (+ `mpc` in tools). `mgraph`, `keyint`, `mpc` are missing.
- `TETRIS.EXE` included.

### Kimittud (`orig/KIMITTUD`, 1995; file dates May 1995 – Oct 1996)

The file dates run into 1996, but those later dates are most likely from later file handling, not real development.

Worm ("kukac") game for 1–2 players, up to 4 worms, with many bonuses: cheese slows, apple grows, heart gives a life, fire, ice, spray, egg shortens, bonus 10000 points. The game code went through `GAME.PAS` … `GAME7.PAS`.

- VGA 320×200×256, screens stored as PCX (`.KPC`), palette `KIMITTUD.PAL`.
- **Sound Blaster** digital sound effects (`.WAV`, `KIMITTUD.SFX`) and an own **MOD player** (`COUNTLEJ.PAS` and variants) playing `COUNTRY.MOD`, with selectable quality 15–25 kHz. PC speaker fallback (`SPEAKER.PAS`).
- Built as separate programs to save memory: `KIMITTUD.EXE` is a small launcher that runs `MENU.PRG`, `GAME.PRG`, `BEALL.PRG` (settings) and `INFO.PRG` (help). They share state (top 10, keys, sound settings, scores, exit code) through `KIMITTUD.INI`, handled by `FILER.PAS`.
- Credits: programmed by Nagy Gáspár, beta tester Nagy Bence.
- Units: `msystem, mgraph, mcrt, mtime, keyint, mmusic, eger` are missing.
- `KIMITTUD.EXE` and all `.PRG` files included.

### Torpedó (`orig/JATEK/TORP`, Dec 1995)

Battleship against the computer on a 10×10 grid with 5 ships, played with the mouse.

- **Windows 3.1** program: Turbo Pascal for Windows with ObjectWindows (`WinTypes, WinProcs, OWindows, Strings`).
- `TORP.PCX` is an 800×600 design with two grids, a radar and ship sprites, but the code still draws plain text with `TextOut`, so the game looks unfinished.
- It is unfinished: the program places five ships at random and shoots at them, one shot a click. The player has no ships and cannot shoot, and nobody wins. The [.NET version](../dotnet/README.md#notes-on-torpedó) adds these.
- Uses only standard TPW units. Source only, no EXE.

## What can run today

| Game | EXE present | Rebuildable from the repo |
|---|---|---|
| Labirintus | No | No (`crtkieg`, `matunit`) |
| Bomba | No | No (`crtkieg`) |
| 3D maze `TERLAB10` | No | Maybe (`zene` exists in `REPI`, but it needs `crtkieg`) |
| 3D maze `LAB` | No | No (`mgraph`) |
| Repi (all versions) | Yes | No (`crtkieg`, new version also `keyint` if enabled) |
| Tetris | Yes | No (`mgraph`, `keyint`, `mpc`) |
| Kimittud | Yes | No (several units) |
| Torpedó | No | Probably yes, with Turbo Pascal for Windows |

The EXEs are the fastest path to playing: Repi, Tetris and Kimittud can be tried in DOSBox. See [missing-files.md](missing-files.md) for what blocks rebuilding.
