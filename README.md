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
| Repi (Plane) | `orig/REPI` | 1994–1995 | Side-scrolling plane shooter, with a 2-player version, a Hercules build and a level editor | Turbo Pascal 7, text mode (later with a redefined VGA font as sprites), BGI menu, Turbo Vision editor, EMS, PC speaker | 1,974 (first version), 1,972 (Hercules), 1,275 (2-player), 568 (old editor), 2,271 (rewrite), 2,041 (new editor) |
| Tetris | `orig/TETRIS` | 1995 | Tetris | Turbo Pascal 7, VGA 320×200×256 (SVGA256 BGI), PC speaker | 904 |
| Kimittud (Who Knows What) | `orig/KIMITTUD` | 1995 | Worm game for 1–2 players with lots of bonuses | Turbo Pascal 7, VGA 320×200×256, Sound Blaster, MOD music | 2,537 (final version), 9,265 (all files incl. earlier `GAME*.PAS` iterations) |
| Torpedó (Battleship) | `orig/JATEK/TORP` | 1995 | Battleship against the computer (unfinished) | Turbo Pascal for Windows, Windows 3.1, ObjectWindows | 400 |

Line counts include the game's own units and helper programs, but not the missing shared units (see [missing files](docs/missing-files.md)).

`orig/JATEK/AMOBA.PAS` (Go-Moku) is Borland's sample program from 1985, not my own game.

## The stories of the games

The website shows each game's story before the game starts.

### Bomba (Bomb)

<!-- story:bomba -->
This was my first, really playable game. In the school the programs we did were always stopped when waiting for an input (e.g. asking for a number to multiply) and continued once the input was complete (the user pressed ENTER). But for most games this was not sufficient. In a game the things happen simultenausly, and this can be influenced any time by pressing a key. It took me quite some time to solve this: the simultaneuse movements of the game is done with ticks. The whole game is a big loop that waits for 50ms (the tick time in this game), and then does everyting: planes & bombs are moving, hits are calculated, scores and remining lifes are refreshed. Since the tick time is small, the whole game is smooth (at least of the expectations of early 90's). I learned that there is a call, that can tell if a key has been pressed without blocking the program. So in every tick I check this and read out the key only if that was ture. With that it feels that you can influence the game any time, but actually only once per 50ms.
The other big callenge was the sound. Every proper game had sound, so mine had to have one too. But the core Turbo Pascal libraries only provided a very simple monophonic sound by turning on the speaker to a specified frequency (in Herzs), wait some time and then turn the speaker off or set it to another frequency. I always had a piece of paper at hand, with the frequency values of the normal sounds - copied out from the formula booklet we used for the physics class (we had no Internet access!). I spent days for fine tuning the different sound effects. As I learned that you can get the on-off state of the lock keys (caps lock, num lock, scroll lock) by reading out the memory value with `mem[$0:$417]`, I used the scroll lock as a sound on/off swithc. The led's on the keyboard indicated the sound status! (And no one knew anyway what the hell the scroll lock is good for.)
I played these games with my brother, and for recording the results, all of my games have the obligarory score board. In this game, there is even a separate program (CSUCSNEZ) to check out the high scores. 
The game is actually pretty hard to play (and quite boring), so I moved on pretty soon. Probably this explains the few bugs that is still in the code. Can you find them?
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
Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum. Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo.

Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt. Neque porro quisquam est, qui dolorem ipsum quia dolor sit amet.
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

The games are being ported to C# in [`dotnet/`](dotnet/), on top of a small emulated DOS PC (VGA text mode, Turbo Pascal `Crt` unit, BIOS keyboard, PC speaker), so that they look and behave like the originals. They run in the browser on .NET WebAssembly. Every game can be played in the original Hungarian or in English. Bomba is done: <https://gasparnagy.github.io/jatek95/>. The stories on the site come from this README (see [Stories on the website](dotnet/README.md#stories-on-the-website)). See [dotnet/README.md](dotnet/README.md).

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
