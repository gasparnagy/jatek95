# JATEK95

My games from 1992–1995, written in Turbo Pascal starting when I was 14, and an attempt to make them playable again.

The original files are in [`orig/`](orig/). The `.RAR` archives next to the folders are the original archives, kept for their file dates; their content is the same as the folders.

## The games

| Game | Folder | Years | What it is | Technology | Lines of Pascal |
|---|---|---|---|---|---|
| Bomba (Bomb) | `orig/JATEK` | 1992 (file date 1994) | Bomb the houses before your plane crashes into them | Turbo Pascal, text mode | 488 |
| Labirintus (Labyrinth) | `orig/JATEK` | 1994 | Top-down maze against the clock | Turbo Pascal 7, BGI graphics (Hercules 720×348) | 550 |
| Térbeli labirintus (3D maze) | `orig/JATEK` | 1994–1995 | First-person wireframe 3D maze | Turbo Pascal 7, BGI VGA 640×350 | 510 (`TERLAB10`), 311 (`LAB` rewrite) |
| Repi (Plane) | `orig/REPI` | 1994–1995 | Side-scrolling plane shooter, with a 2-player version, a Hercules build and a level editor | Turbo Pascal 7, text mode (later with a redefined VGA font as sprites), BGI menu, Turbo Vision editor, EMS, PC speaker | 1,974 (first version), 1,972 (Hercules), 1,275 (2-player), 568 (old editor), 2,271 (rewrite), 2,041 (new editor) |
| Tetris | `orig/TETRIS` | 1995 | Tetris | Turbo Pascal 7, VGA 320×200×256 (SVGA256 BGI), PC speaker | 904 |
| Kimittud (Who Knows What) | `orig/KIMITTUD` | 1995 | Worm game for 1–2 players with lots of bonuses | Turbo Pascal 7, VGA 320×200×256, Sound Blaster, MOD music | 2,537 (final version), 9,265 (all files incl. earlier `GAME*.PAS` iterations) |
| Torpedó (Battleship) | `orig/JATEK/TORP` | 1995 | Battleship against the computer (unfinished) | Turbo Pascal for Windows, Windows 3.1, ObjectWindows | 400 |

Line counts include the game's own units and helper programs, but not the missing shared units (see [missing files](docs/missing-files.md)).

`orig/JATEK/AMOBA.PAS` (Go-Moku) is Borland's sample program from 1985, not my own game.

## Playing in the browser

The games are being ported to C# in [`dotnet/`](dotnet/), on top of a small emulated DOS PC (VGA text mode, Turbo Pascal `Crt` unit, BIOS keyboard, PC speaker), so that they look and behave like the originals. They run in the browser on .NET WebAssembly, and Reqnroll scenarios drive the games in tests. Every game can be played in the original Hungarian or in English. Bomba is done: <https://gasparnagy.github.io/jatek95/>. See [dotnet/README.md](dotnet/README.md).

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
