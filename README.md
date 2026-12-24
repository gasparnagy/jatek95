# JATEK95

My games from 1992–1995, written in Turbo Pascal starting when I was 14, and an attempt to make them playable again.

The original Pascal files are in [`orig/`](orig/). I have rewritten the games in [.NET](dotnet/), so you can play them in a browser. To play them and read their stories, visit https://gasparnagy.github.io/jatek95/.

## How it all started

<!-- story:intro -->
I spent the first year of secondary school at home, as a private student, because of surgery. I had very limited mobility, so the school made a very generous offer: they lent me one of their computers (a rare resource at that time!) to use at home. There was no Internet and the PC was rather limited, so the only thing I could do on it was programming. So I started to code, and in the end that became my profession. Once I had learned the basics, I started to make games to amuse myself and my younger brother, Bence.

I have found the source files of those games, and now, more than 30 years later, I have made them playable again with the help of AI. Enjoy!

I would like to thank my school, Lovassy László Gimnázium, for making this possible, and the friends and schoolmates who helped. And thanks to my brother, who gave me useful suggestions and played with me a lot.
<!-- /story -->

## The games

| Game | Folder | Years | What it is | Technology | Lines of Pascal |
|---|---|---|---|---|---|
| Bomba (Bomb) | `orig/JATEK` | 1992 (file date 1994) | Bomb the houses before your plane crashes into them | Turbo Pascal, text mode | 488 |
| Labirintus (Labyrinth) | `orig/JATEK` | 1994 | Top-down maze against the clock | Turbo Pascal 7, BGI graphics (Hercules 720×348) | 550 |
| Térbeli labirintus (3D maze) | `orig/JATEK` | 1994–1995 | First-person wireframe 3D maze | Turbo Pascal 7, BGI graphics (Hercules 720×348) | 510 (`TERLAB10`), 311 (`LAB` rewrite) |
| Repi (Plane) | `orig/REPI` | 1994–1995 | Side-scrolling plane shooter in five versions: [REPIv1, REPIv1H, REPIv1DUO, REPIv1LAN and REPIv2](#the-versions-of-repi), with a level editor | Turbo Pascal 7, text mode (later with a redefined VGA font as sprites), BGI menu, Turbo Vision editor, EMS, PC speaker | 1,974 (REPIv1), 1,972 (REPIv1H), 612 (REPIv1DUO), 663 (REPIv1LAN), 568 (old editor), 2,271 (REPIv2), 2,041 (new editor) |
| Tetris | `orig/TETRIS` | 1995 | Tetris | Turbo Pascal 7, VGA 320×200×256 (SVGA256 BGI), PC speaker | 904 |
| Kimittud (Who Knows What) | `orig/KIMITTUD` | 1995–1996 | Worm game for 1–2 players with lots of bonuses | Turbo Pascal 7, VGA 320×200×256, Sound Blaster, MOD music | 2,537 (final version), 9,265 (all files incl. earlier `GAME*.PAS` iterations) |
| Torpedó (Battleship) | `orig/JATEK/TORP` | 1995 | Battleship against the computer (unfinished in 1995, finished in 2026) | Turbo Pascal for Windows, Windows 3.1, ObjectWindows | 400 |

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
Every child is fascinated by labyrinths. But there is a problem: the ones that are hard enough to be challenging are even harder to make. Computers can help. This game generates a new labyrinth in moments, at three difficulty levels. It is even guaranteed that it can be solved! The trick is simple: every new wall leaves a small gap before each wall it meets.

Unfortunately, a complicated labyrinth is not necessarily fun, even if you try to spice it up with a timer, a distance meter and funny messages. So this remained a concept. But make sure you try the demo mode (press "D") and watch the computer find the way with its left hand on the wall.

Would 3D make this better?
<!-- /story -->

### Térbeli labirintus (3D maze)

<!-- story:terlab -->
I was never a hero of first-person shooter (FPS) games, but I was curious how they were made. This game was an experiment to find out. With some minimalistic perspective maths (in this version, just precalculated numbers), the labyrinth becomes real. Almost.

A few months later I started a second version with a real perspective formula and solid walls, but it never became a game. Much later, at university, I learned about ray tracing and other cool stuff, but I never came back to add them to this game.

I don't think anyone has ever played this game to the end. You can be the first! (If you get lost, F3 shows the map.)
<!-- /story -->

### Repi (Plane)

<!-- story:repi -->
After the experience I gathered with Bomba, I started to work on a real, complex game. I kept the main character, the plane with its pilot (`\☻>`). The programming concept was the same, but on steroids: a moving board, a plane that flies in four directions and shoots continuously, cannons, crushers, collectable items, extra lives, hidden passages and much more. All of it was classic procedural code, with everything kept in variables and arrays.

There were some improvements as well. You had to shoot and steer at the same time, but the normal way of reading keys didn't allow that. So I picked the SHIFT key for shooting, because it could be queried independently. The game still ran in text mode, but it got a graphical menu with an intro animation. The graphics library was too slow for the game itself...

I also made a level editor, a two-player mode on one machine, and even a LAN mode that used a shared folder on the school's Novell network. (These are not ported.)

The result? A game that is still playable after 30+ years. Try the "hard" level to find the extra gravity zones and the upside-down world. Real fun!
<!-- /story -->

### Repi 2 (Plane 2)

<!-- story:repi2 -->
Repi 2 started as a technical experiment: could I give Repi better graphics without compromising the performance? The graphics library I knew was too slow, but I found out that you can redefine the text-mode characters as arbitrary bitmaps. The result looks like a graphical game, but runs at the speed of a text-mode one. I was really proud of this, because I had never seen any other program do the same trick.

I learned about object-oriented programming around the same time and realized that it suits games well, so I rewrote the whole game with objects. That allowed me to add new features: objects can have their own energy level, so you have to keep shooting to destroy them. There are also new enemies that move on their own: bats flapping their wings and, you will not believe it, enemy planes!

Finally, I learned how to use a real 100 Hz clock, which made the game speed more independent of the hardware.

While the concept worked fine, I never spent the time to design proper levels. There is only a test level, with plenty of quotes from my favorite band. So for the overall game experience, the first Repi still wins. But can you find out how to win Repi 2 without touching the keyboard?
<!-- /story -->

### Tetris

<!-- story:tetris -->
I'm sure Tetris is one of the most well-known computer games. I never had a Nintendo, but always longing to get one. A few times when I had a chance to play, I played Super Mario or Tetris. Creating this game was to make that wish come true. And I wanted to make it the best.

At that time, I got a computer with VGA graphics that opened up new possibilities: 256 colors (with 320x200 resolution)! To manage that, I had to develop my own graphics "sprite" librarty (that handled transparency as well) that I later improved for performance. I even created an own compressed image format optimized for graphics. It sounds amazing, but before Internet, the information flow was by friends sharing code snippets to each other. If someone "got" a BMP or GIF decoding method, we integrated it to our apps. If not, you had to make your own.

This was the time when I also learned about keyboard interrupts, the method that could be use to track the pressing state of any key or even multiple keys together.

This game features a special into animation where tetris pieces assemble to form the logo of the game. I have spent weeks on that and created helper progs to generate it. I was so proud of it (maybe even more than of the game itself). My brother, Bence, helped me to make all these games, so this one refers to ourselfs as "G and B Soft".

Does anyone still play Tetris? This one is still pretty good.
<!-- /story -->

### Kimittud (Who Knows What)

<!-- story:kimittud -->
Kimittud was my last finished game. I wanted something simple and funny that I could play with my brother.

It builds on what I had learned with Tetris, but with a big improvement: real sound. The built-in Pascal routine could only play a single tone on the speaker. Real sound, like a WAV file, is a long sequence of numbers that has to be sent out at exactly the right speed. So a timer interrupts the game 11,025 times a second, just to send the next number to the sound card. (If you had one. If not, the PC speaker did its best.)

This also made it possible to play MOD music, where the notes are played with pre-recorded instruments. Here you get a country song with banjo, steel guitar and tambourine, for as long as you can stand it. I got the MOD player from a schoolmate and adapted it to my needs.

We played this game a lot and filled it with jokes and Hungarian cultural references, like the "black soup" that gives you uncontrollable speed. The music setting "Inkább csend" ("Rather silence") became a catchphrase in our family.

The maze is a simple text file. To recreate the "dojo mode" we once played, remove the inner walls from `orig/KIMITTUD/TABLA.DAT` and rebuild the game. Then nothing stands between you and the other worms!
<!-- /story -->

### Torpedó (Battleship)

<!-- story:torpedo -->
This was an unfinished game, an attempt to use the new capabilities of Windows 3.1. My brother and I played the Battleship board game a lot, so I thought I would make a version of it for computers.

I started with the graphics design, the placement of the ships and a shooting strategy for the computer, but I never got further. The program did not even show my graphics: all you could see was two tables of numbers, and with every click the computer shot at its own ships. To be honest, I had completely forgotten about it until I found the original source files.

Now, with the help of AI, I have completed it. It still uses my original graphics and algorithms, but you can finally place your own ships, shoot back, and win or lose.

The computer is a tough opponent, but it doesn't cheat. Press F3 to see the numbers it is thinking with: that was the whole game in 1995. Remember the Windows 3.1 times and enjoy!
<!-- /story -->

## Playing in the browser

The games are being ported to C# in [`dotnet/`](dotnet/), on top of a small emulated DOS PC (VGA text and graphics modes, Turbo Pascal `Crt` and `Graph` units, BIOS keyboard, PC speaker, Sound Blaster), so that they look and behave like the originals. They run in the browser on .NET WebAssembly. The games can be played in the original Hungarian or in English (Tetris was in English from the start). Bomba, the first Repi (REPIv1), its rewrite (REPIv2), the two mazes (`LABIRINT` and `TERLAB10`), Tetris and Kimittud are done: <https://gasparnagy.github.io/jatek95/>. Torpedó was never finished in 1995; the site has a finished version, with the original computer player and drawings and [the missing parts added in 2026](dotnet/README.md#notes-on-torpedó). The stories on the site come from this README (see [Stories on the website](dotnet/README.md#stories-on-the-website)). See [dotnet/README.md](dotnet/README.md).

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
