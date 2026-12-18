# JATEK95

My games from 1992–1996, written in Turbo Pascal when I was 13–18, and an attempt to make them playable again.

The original files are in [`orig/`](orig/). The `.RAR` archives next to the folders are the original archives, kept for their file dates; their content is the same as the folders.

## The games

| Game | Folder | Years | What it is | Technology |
|---|---|---|---|---|
| Labirintus | `orig/JATEK` | 1994 | Top-down maze against the clock | Turbo Pascal 7, BGI graphics (Hercules 720×348) |
| Bomba | `orig/JATEK` | 1992 (file date 1994) | Bomb the houses before your plane crashes into them | Turbo Pascal, text mode |
| Térbeli labirintus (3D maze) | `orig/JATEK` | 1994–1995 | First-person wireframe 3D maze | Turbo Pascal 7, BGI VGA 640×350 |
| Repi | `orig/REPI` | 1994–1995 | Side-scrolling plane shooter, with a 2-player version, a Hercules build and a level editor | Turbo Pascal 7, text mode (later with a redefined VGA font as sprites), BGI menu, Turbo Vision editor, EMS, PC speaker |
| Tetris | `orig/TETRIS` | 1995 | Tetris | Turbo Pascal 7, VGA 320×200×256 (SVGA256 BGI), PC speaker |
| Kimittud | `orig/KIMITTUD` | 1995–1996 | Worm game for 1–2 players with lots of bonuses | Turbo Pascal 7, VGA 320×200×256, Sound Blaster, MOD music |
| Torpedó | `orig/JATEK/TORP` | 1995 | Battleship against the computer (unfinished) | Turbo Pascal for Windows, Windows 3.1, ObjectWindows |

`orig/JATEK/AMOBA.PAS` (Go-Moku) is Borland's sample program from 1985, not my own game.

## Playing in the browser

The games are being rewritten in TypeScript in [`web/`](web/), on top of a small emulated DOS PC (VGA text mode, Turbo Pascal `Crt` unit, BIOS keyboard, PC speaker), so that they look and behave like the originals. Bomba is done; see [web/README.md](web/README.md).

## Screenshots

Recorded in DOSBox a few years ago.

| Repi, first version (1994) | Repi, rewrite with custom font (1994–95) |
|---|---|
| ![Repi first version](docs/screenshots/repi1.gif) | ![Repi rewrite](docs/screenshots/repi2.gif) |
| **Tetris** | **Kimittud** |
| ![Tetris](docs/screenshots/tetris.gif) | ![Kimittud](docs/screenshots/kimittud.gif) |

## Documentation

- [Technical analysis](docs/technical-analysis.md): every game and version, the tools, and how they were built.
- [Missing files](docs/missing-files.md): the shared units and other files that are not in the repository, and what that blocks.
