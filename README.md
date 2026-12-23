# JATEK95

My games from 1992–1995, written in Turbo Pascal starting when I was 14, and an attempt to make them playable again.

The original files are in [`orig/`](orig/). The `.RAR` archives next to the folders are the original archives, kept for their file dates; their content is the same as the folders.

## How it all started

<!-- story:intro -->
Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.

Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.

Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet.
<!-- /story -->

## The games

| Game | Folder | Years | What it is | Technology | Lines of Pascal |
|---|---|---|---|---|---|
| Bomba (Bomb) | `orig/JATEK` | 1992 (file date 1994) | Bomb the houses before your plane crashes into them | Turbo Pascal, text mode | 488 |
| Labirintus (Labyrinth) | `orig/JATEK` | 1994 | Top-down maze against the clock | Turbo Pascal 7, BGI graphics (Hercules 720×348) | 550 |
| Térbeli labirintus (3D maze) | `orig/JATEK` | 1994–1995 | First-person wireframe 3D maze | Turbo Pascal 7, BGI VGA 640×350 | 510 (`TERLAB10`), 311 (`LAB` rewrite) |
| Repi (Plane) | `orig/REPI` | 1994–1995 | Side-scrolling plane shooter in five versions: [REPIv1, REPIv1H, REPIv1DUO, REPIv1LAN and REPIv2](#the-versions-of-repi), with a level editor | Turbo Pascal 7, text mode (later with a redefined VGA font as sprites), BGI menu, Turbo Vision editor, EMS, PC speaker | 1,974 (REPIv1), 1,972 (REPIv1H), 612 (REPIv1DUO), 663 (REPIv1LAN), 568 (old editor), 2,271 (REPIv2), 2,041 (new editor) |
| Tetris | `orig/TETRIS` | 1995 | Tetris | Turbo Pascal 7, VGA 320×200×256 (SVGA256 BGI), PC speaker | 904 |
| Kimittud (Who Knows What) | `orig/KIMITTUD` | 1995 | Worm game for 1–2 players with lots of bonuses | Turbo Pascal 7, VGA 320×200×256, Sound Blaster, MOD music | 2,537 (final version), 9,265 (all files incl. earlier `GAME*.PAS` iterations) |
| Torpedó (Battleship) | `orig/JATEK/TORP` | 1995 | Battleship against the computer (unfinished) | Turbo Pascal for Windows, Windows 3.1, ObjectWindows | 400 |

Line counts include the game's own units and helper programs, but not the missing shared units (see [missing files](docs/missing-files.md)).

### The versions of Repi

| Name | Folder | What it is |
|---|---|---|
| REPIv1 | `orig/REPI/REGI` | The original version (1994). Playable in the browser. |
| REPIv1H | `orig/REPI/REGI/HERC` | REPIv1 modified for the monochrome Hercules card |
| REPIv1DUO | `orig/REPI/REGI/REPIDUO` (`REPI2`) | Two players on one machine, with shared lives, energy and points. Will not be ported. |
| REPIv1LAN | `orig/REPI/REGI/REPIDUO` (`REPIDUO2`) | Two players on two machines, through files in a shared network folder; I played it on the school's Novell network. Will not be ported. |
| REPIv2 | `orig/REPI` | The rewrite with objects and its own character set (1994–1995). Playable in the browser. |

`orig/JATEK/AMOBA.PAS` (Go-Moku) is Borland's sample program from 1985, not my own game.

## The stories of the games

The website shows each game's story before the game starts.

### Bomba (Bomb)

<!-- story:bomba -->
Bomba was my first really playable game. At school, our programs always stopped and waited for input and continued when you pressed ENTER. A game can't work like that: things happen at the same time, and you can press a key at any moment. The whole game is one big loop with a 50 ms tick: wait, then move the plane and the bomb, check for hits, and update the score and lives. In every tick I check whether a key was pressed, without waiting, and read it only then. So it feels like you can act any time, but really only once every 50 ms.

Sound was the other challenge. Turbo Pascal could only switch the PC speaker on at a frequency and off again. I kept a sheet of note frequencies copied from my physics formula booklet (no Internet!) and spent days tuning the effects. Sound is switched with Scroll Lock, read from memory at `mem[$0:$417]`, so the keyboard LED shows whether it's on. Nobody knew what Scroll Lock was for anyway.

I played it with my brother, so of course there is a high-score table, with a separate viewer program (CSUCSNEZ). The game is hard and, honestly, a bit boring, so I moved on soon. That may explain the bugs still in the code. Can you find them?
<!-- /story -->

### Labirintus (Labyrinth)

<!-- story:labirintus -->
Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.

Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet.
<!-- /story -->

### Térbeli labirintus (3D maze)

<!-- story:terlab -->
Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.

Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.
<!-- /story -->

### Repi (Plane)

<!-- story:repi -->
After the experience I gathered with game Bomba, I started to work on a real, complex game. I kept the main character, the plane (`\>`), but put a pilot into it (`\☻>`) who is the central figure of this arcade game. The programming concept was the same, but put on steroids: a moving board, continuesly shooting and 4-way flying plane, cannons, crushers, collectable items, extra lives, hidden passages and many more. And all done with classic, procedural programming, keeping all these in variables and arrays.
But there were some improvements as well: the shooting keys had to work simultainiosly with the moving keys, but the key read infrastructure did not allow that. As a solution, I picked the SHIFT key for shooting, because that could be queried independently. Also the game - that is still a console game - got a graphical menu, with intro animation. The graphics library was too slow for gaming...
For the game, I also implemented a board editor, a single-machine multi player mode, and even a LAN multi player mode that used the shared folder feature of the school's Novell Network. (These are not ported.)
The result? A game that is even playable after 30+ years. Try the "hard" mode to find the extra gravity zones and the upside-down world. Real fun!
<!-- /story -->

### Repi 2 (Plane 2)

<!-- story:repi2 -->
Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.

Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.
<!-- /story -->

### Tetris

<!-- story:tetris -->
Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.

Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.
<!-- /story -->

### Kimittud (Who Knows What)

<!-- story:kimittud -->
Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.

Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet.
<!-- /story -->

### Torpedó (Battleship)

<!-- story:torpedo -->
Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.

Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.
<!-- /story -->

## Playing in the browser

The games are being ported to C# in [`dotnet/`](dotnet/), on top of a small emulated DOS PC (VGA text and graphics modes, Turbo Pascal `Crt` and `Graph` units, BIOS keyboard, PC speaker), so that they look and behave like the originals. They run in the browser on .NET WebAssembly. Every game can be played in the original Hungarian or in English. Bomba, the first Repi (REPIv1) and its rewrite (REPIv2) are done: <https://gasparnagy.github.io/jatek95/>. The stories on the site come from this README (see [Stories on the website](dotnet/README.md#stories-on-the-website)). See [dotnet/README.md](dotnet/README.md).

## Screenshots

Recorded in DOSBox a few years ago.

| REPIv1 (1994) | REPIv2, with its own font (1994–95) |
|---|---|
| ![Repi first version](docs/screenshots/repi1.gif) | ![Repi rewrite](docs/screenshots/repi2.gif) |
| **Tetris** | **Kimittud** |
| ![Tetris](docs/screenshots/tetris.gif) | ![Kimittud](docs/screenshots/kimittud.gif) |

## Documentation

- [Technical analysis](docs/technical-analysis.md): every game and version, the tools, and how they were built.
- [Missing files](docs/missing-files.md): the shared units and other files that are not in the repository, and what that blocks.
