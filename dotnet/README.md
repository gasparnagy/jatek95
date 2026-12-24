# JATEK95 on .NET

The original games ported to C#, running in the browser on .NET WebAssembly
(no Blazor UI, just the `Microsoft.NET.Sdk.WebAssembly` browser app). They look,
sound and behave like the DOS originals: same screen, timing and sound, with
on-screen keys on phones and tablets.

Play: <https://gasparnagy.github.io/jatek95/>

```
dotnet test tests/Jatek95.Specs                     # Reqnroll project (no scenarios yet)
dotnet publish src/Jatek95.Browser -c Release -o out
dotnet run --project tools/Jatek95.Site -- ../README.md out/wwwroot   # the stories
cd out/wwwroot && python3 -m http.server            # http://localhost:8000
```

Needs the .NET 10 SDK; no workloads. Add `?run=csucsnez` (or `?run=bomba%2030`)
to the game page's URL to start another program, and `?lang=en` or `?lang=hu` to pick the
language; type `HELP` at the `C:\JATEK>` prompt.

## Projects

| Project | What it is |
|---|---|
| `src/Jatek95.Dos` | The virtual 1995 PC, a plain class library with no browser code: VGA text mode (`TextScreen`, renders into an RGBA buffer), Turbo Pascal `Crt`, 16- and 256-colour VGA and monochrome Hercules graphics (`GraphScreen`) with Borland's `Graph` unit and its stroked `.CHR` fonts, BIOS `Keyboard` with typematic repeat, `Mouse`, PC `Speaker` (PIT divisor), digital sound on a Sound Blaster or on the speaker (`Dac`), virtual `Clock` with a timer that can be reprogrammed, `TypedFile` with `IOResult`, TP's `Random`, the Hungarian CWI-2 code page. `Windows/` has what a Windows 3.1 program needs: a `TWindow` in the style of ObjectWindows with title bar, menu, buttons and message boxes, a device context, bitmaps (PCX) and fonts. Everything outside the PC goes through `IHost`. |
| `src/Jatek95.Games` | The games, ported line by line from the Pascal source: `Bomba`, `Csucsnez`, REPIv1 (`Repi1/`), REPIv2 (`Repi2/`), the 2D and the 3D maze (`Labirintus/`), `Tetris`, `Kimittud`, `Torpedo` (its 1995 part line by line, the rest new), the reconstructed units (`crtkieg`, `mgraph`, `keyint`, `mtime`, `mmusic`), and the small `C:\JATEK>` shell. A program is a class: Pascal globals are fields, procedures are methods with their original names. |
| `src/Jatek95.Browser` | The WebAssembly app: `BrowserHost` implements `IHost` with `[JSImport]`, `Interop` exports keys, the mouse, touch buttons and animation frames to JavaScript. `wwwroot/` is the thin JS shim: canvas, Web Audio (`pcm.js` plays the digital sound), key events, on-screen keys, localStorage. |
| `tests/Jatek95.Specs` | Reqnroll + xUnit project for scenarios that play the games. It has no feature files or step definitions at the moment, only the `VirtualPc` they can build on. `VirtualPc` is an `IHost` with simulated time: the program runs on its own thread and stops when it needs a key or when the time a step allowed is used up, so a scenario like "1 second passes" runs in microseconds and the same every time. |

## Languages: the original Hungarian and English

Every port keeps the original Hungarian texts and adds an English translation, so
that players who don't speak Hungarian can play too. This applies to all games:

- In the C# code a text is `L("original", "English")`, next to each other, so the
  port still reads like the Pascal source. `L` pads a shorter translation to the
  length of the original, so it overwrites the same part of the screen; keep
  translations about as long as the original, and check the layout.
- Names stay Hungarian (`BOMBA`, `C:\JATEK`), but wherever a game is named for
  people (page title, README table) the English name follows in brackets:
  "Bomba (Bomb)".
- Graphics text is `T("original", "English")`, without the padding, because it is placed
  by its real width. The few writings inside Repi's levels are translated in `Repi1/Palyak.cs` and `Repi2/Szovegek.cs`.
  Many texts of Kimittud are parts of its pictures: `Kimittud/angol.txt` has the English ones as drawings, put together from the original letters.
- The page has a `Hungarian (original) | English` switcher above the screen. It
  reloads the page with `?lang=`, so the game restarts in the other language. The
  choice is remembered; without one, the browser's language decides (Hungarian
  for `hu`, English otherwise).
- Texts of the page itself (footer, on-screen key labels) are translated in
  `main.js` and `Shell.cs`.

The exception is Tetris: all its texts are in English in the original too, so there is nothing to translate, and its page has no switcher.

## Stories on the website

The site opens on the story of the project (`index.html`), and each game's page
(`bomba.html`) opens on the game's story, with a Play button that starts the game.
.NET loads while the story is read. `?play` skips the story; the language switcher
uses it, so changing the language goes straight back to the game. The stories are in
English only and do not change with the game's language.

The stories are written in the repository's [README](../README.md), so that GitHub
shows them too. Each one sits between two invisible tags:

```
<!-- story:bomba -->
Markdown text…
<!-- /story -->
```

A page asks for a story with the opening tag alone, `<!-- story:bomba -->`, where the
story should go. `tools/Jatek95.Site` turns the stories into HTML (with Markdig) and
puts them in place of those tags in the published pages; the build fails if a page
asks for a story the README does not have. Headings stay outside the tags, so they
can be edited freely; image links in a story must work from the site as well.

The same tool replaces `?v=dev` after a file name in the pages and scripts
(`main.js?v=dev`) with a hash of the file. GitHub Pages lets browsers keep files
for 10 minutes, and without the hash a new page could run with an old `main.js`.
Add `?v=dev` to every new local script or stylesheet reference.

```
dotnet publish src/Jatek95.Browser -c Release -o out
dotnet run --project tools/Jatek95.Site -- ../README.md out/wwwroot
```

A new game gets a story in the README, a copy of `bomba.html` with its own title,
`data-run`, story tag and help text (`pageTexts` in `main.js`), and a link on `index.html`.

## How the blocking DOS style works

Pascal programs block in `Delay`, `ReadKey` and `ReadLn`. Here they are
`async` methods and those calls are awaited, so the code still reads like the
original. `Delay(ms)` advances a virtual clock exactly and then sleeps until real
time catches up, which keeps timing and sound in step. In the browser the awaits
go back to the JavaScript event loop; in the tests they complete at once.

## Ported so far

| Program | Original | Notes |
|---|---|---|
| `BOMBA` | `orig/JATEK/BOMBA.PAS` (1992) | Complete, including the high-score file `CSUCSTAR.TOK` |
| `CSUCSNEZ` | `orig/JATEK/CSUCSNEZ.PAS` | High-score viewer |
| `REPIBAT` | `orig/REPI/REGI` (1994) | REPIv1, complete: intro, menu, game with the 4 levels, recorded demo, high scores (`CSUCS.REP`) |
| `REPIV2` | `orig/REPI` (1994–1995) | REPIv2, complete: one level (`TESZT.KEP`), no menu and no high scores, like the original |
| `LABIRINT` | `orig/JATEK/LABIRINT.PAS` (1994) | Labirintus (Labyrinth), complete, including the demo and the best times (`CSUCS.LAB`) |
| `TERLAB10` | `orig/JATEK/TERLAB10.PAS` (1994) | Térbeli labirintus (3D maze), complete. `LAB.PAS`, an unfinished rewrite, is not ported |
| `TETRIS` | `orig/TETRIS` (1995) | Tetris, complete, with the intro and the top 10 (`TETRIS.HI`) |
| `KIMITTUD` | `orig/KIMITTUD` (1995–1996) | Kimittud (Who Knows What), complete: intro, menu, game for one or two players, settings (`KIMITTUD.INI`), info, sound effects and music |
| `TORPEDO` | `orig/JATEK/TORP` (1995) | Torpedó (Battleship). The original is unfinished; this is a finished version, not a port |

### Notes on REPIv1

- `REPIBAT` starts the parts (`DEMO`, `MENU`, `REPI`, `CSUCS`) one after the other, like the
  original. The levels, the demo, the fonts and the first high-score list are the original files,
  built in from `orig/REPI/REGI`.
- It was compared with the original EXEs in DOSBox: the graphics screens are the same pixel by
  pixel, and the recorded demo (`DEMOPLAY.DAT`) goes through the same positions and points, until the
  first place where the game uses `Random` (the `☼` floor in the last third of the level).
- Speed: `REPI.PAS` waits 48 ms a step (24 at the right edge), doubled in December 1997 for a
  faster PC. Until the first key press it does not wait at all, so there the port uses 28 ms, the
  time a step took on the 1994 PC. That, and the key repeat of 20 a second, are
  reckoned from the key presses recorded in the demo.
- Kept as they were on a VGA card, because the programs were made with a Hercules in mind: the "Do you want to quit"
  box stays on the screen after a "No", the title of the high-score list is painted over, and
  the copyright line of the intro is cut off.

### Notes on REPIv2

- The program was `REPI` too; here it is `REPIV2`, to tell it from the first one. The level (`TESZT.KEP`) and
  the character set (`REPI.CHR`) are the original files. `PALYA1..4.KEP` next to them are older boards, which
  this version cannot use.
- It was compared with `REPI.EXE` running in an emulator, with the same key presses for both: the characters and
  colours on the screen are the same in every step, with the two exceptions below. The screens were
  compared for about 9,000 steps from different parts of the level, up to the end.
- `REPI.EXE` (December 1994) is older than `REPI.PAS` (April 1995), and the port follows the source: shots
  collect the presents (life, energy, points) that they fly over. In the EXE they only spoil them.
  For the comparison this part was switched back to how it is in the EXE.
- One thing follows the EXE: at the end of the level the game quits. In the last source that line is a comment,
  and the level goes on with bytes from random places of the PC's memory, without an end.
- `Mozgo.init` does not set `visible`, so in the original a shot fired straight into a wall sometimes made a hole
  in it that could not be seen, depending on what was in the memory before. Here it never does.
- Speed: a step waits for 7 ticks of a 100 Hz timer, so it is 70 ms on any PC that was fast enough to draw in one tick.
  The picture moves one column in every second step.
- With Scroll Lock on, the game shows numbers in place of the picture: what its background table holds
  (1 wall, 4 brick, …). Gaspar's debugging aid from 1994, still there.
- The beep after a lost life holds up the game for half a second, as the BIOS of an AT did.

### Notes on the 3D maze

- There is no EXE of it, only the source. For the comparison the source itself was compiled with Free Pascal,
  and its drawing calls were passed on to Borland's own code (the `Graph` unit inside `REGI/HERC/CSUCS.EXE` and `HERC.BGI`)
  in an emulator. Three mazes were walked from START to VÉGE with the same key presses in both: all 353 screens are the same pixel by pixel.
- The source asks for a VGA card, but it is made for a Hercules: the clock is at 615..719, which is off a VGA screen. There
  its `setviewport` fails, and the `clearviewport` after it clears the whole picture every second. So the port
  runs on a Hercules card.
- At the START the original looks for walls at x = -1, where it reads whatever is in the memory before the maze. The walls
  that Gaspar meant for this place are at x = 255 (-1 in a byte), and the port finds them there.
- The floor is a dotted flood fill, and it stays on the floor only because Borland's fill does not get through gaps that are too
  narrow for a dot. `FloodFiller` works the same way.
- The game draws without any `Delay`, so on a PC of 1994 a step with a held key took as long as the drawing. Here only the
  keyboard's repeat rate limits it.

### Notes on Labirintus

- It was compared with its source in the same way as the 3D maze: mazes of all three levels, moving with and without Shift,
  the F1 help, a new game, a whole walk to the goal, and the demo's way to the goal.
- The source looks for the graphics card by itself, but the picture is drawn for the 720×348 of a Hercules card.
- The speed of the player is the keyboard's repeat rate, 10.9 steps a second, and three times that with Shift. That is why the game
  does not believe a time under 30 seconds.
- The demo does not wait at all in the original. Here a step takes 3 ms, an estimate from the number of machine
  instructions that a step needed to draw.
- On the hard level the bar of the distance stops in a long demo: its step counter is a 16-bit integer that turns negative after 32,767
  steps, and then `m mod 10 = 5` is never true. This is in the original too.

### Notes on Tetris

- The source needs three of Gaspar's own units that are lost: `mgraph`, `mpc` and `keyint`. They are inside
  `TETRIS.EXE`, and the port (`Units/MGraph.cs`, `Units/KeyInt.cs`) follows their machine code.
- It was compared with `TETRIS.EXE` running in an emulator, with the same key presses at the same moments for both. In 8 games,
  from the intro to the end or to Esc, about 10,000 screens and their palettes were the same pixel by pixel, and so were the
  saved top 10 lists. The games went up to level 10 and 111 lines, with pauses, level changes and names typed in.
- One bug is not kept. After a piece has landed, the original still listens to the keys until the next step of the timer. A move at
  that moment uses a picture that is already freed: garbage on the screen, and the game ends with runtime error 204. Another
  Space there gives the points again. Here a landed piece does not move.
- `keyint` takes over the keyboard interrupt (INT 9), so the game knows about every key if it is down. `Keyboard.Interrupt` does the same here,
  with the PC's scan codes.
- Speed: a step down is 10 ticks of the 18.2 Hz timer on level 1 and 1 tick on level 10. Some parts have no `Delay` in the original and
  were as fast as the PC could draw: the logo flying in, a full row disappearing and "Game over" coming down. Their speed here is an estimate for a 486.
- The top 10 starts with the one in `orig/TETRIS`, Gaspar's own scores. The file is encoded (`not` and + 1995), so that nobody can write a better score in it.
- "Tune" (`dallam`), for clearing the whole board, starts with `VILLAM; EXIT;`, so its melody is never played.
- The EXE finds its files only in `c:\work\pas\egyeb\jatek\tetris`.

### Notes on Kimittud

- `KIMITTUD.EXE` is a small program that starts the parts one after the other: `MENU.PRG`, `GAME.PRG`, `BEALL.PRG` (settings)
  and `INFO.PRG`. They are `.EXE` files that only run with a secret parameter, and they talk to each other through `KIMITTUD.INI`.
  The port has the same parts. The game follows `GAME7.PAS`, the last of seven versions, which is the one in `GAME.PRG`.
- The parts were compared with the `.PRG` files running in an emulator, with the same key presses at the same moments for both. In
  11 games with all the presents, one and two players, and in the menu and the settings, about 65,000 pictures with their palettes were the same
  pixel by pixel. So was the sound: every sample that the game sent to the Sound Blaster, effects and music mixed.
- Sound: the timer is reprogrammed to 11,048 interrupts a second. Each one mixes a sample from the four voices of a MOD player
  (Gaspar's own, `COUNTLEJ.PAS`) and four sound effects, and sends it straight to the Sound Blaster, or to the PC speaker as the
  width of a pulse. Every 18th interrupt steps the clocks of the game too, so the music and the game have the same time, and the
  speed does not depend on the PC.
- The original starts with the PC speaker until something else is chosen in the settings. This PC has a Sound Blaster, so here that is
  the first setting. The speaker is still there ("Szpíker zörög", the speaker rattles).
- "Music quality" (Page Up and Page Down in the game) changes the rate that the player reckons with, but not the timer, so in fact it is the
  pitch: a better quality plays the same music lower.
- A worm can be at most 250 parts long here. The original has no check, and a longer worm would go on in the memory of the next one.
- The text on the screen after quitting has an address and a phone number after Gaspar's name in the original. They are left out.
- Left as they were: the spelling of the Hungarian texts ("Ballra", "modhatni"), the letters H, P, I and Q that work like arrow keys in the
  settings, and the top 10 in `KIMITTUD.INI` that no part of the game uses.

### Notes on Torpedó

This is the only game here that is not a faithful port, because there was no game to port. `TORP.PAS` places five ships at random, and with
every click the computer shoots at them once. The window shows two tables of numbers: the board, and the points that the computer gives to the squares.

| From 1995 | New in 2026 |
|---|---|
| The computer's shooting and its random placing of ships (`Torpedo/Jatek.cs`, line by line from `TORP.PAS`) | The player's shots, the turns, the end of the game |
| The picture of the window, the radar, the five ships whole and on fire, the hit and the miss: all from `TORP.PCX`, which the program never used | Placing the ships by dragging; the radar's hand turns |
| The rules that follow from the source: 10×10 squares, ships of 5, 4, 3, 3 and 2, ships may touch, one shot a turn | The names of the ships, all the texts, the menu, the message boxes |
| The numbers behind the last shot (F3 shows them on the player's board) | The sounds. The original called `MessageBeep` at every shot and another one when a ship sank |

- The computer's part was compared with `TORP.PAS`, compiled with Free Pascal without its window, with the same random numbers for both: in 1,500 games
  all 67,847 shots were the same, and so were the tables of points.
- The computer needs 45 shots on average to sink everything. It does not cheat: it only uses the results of its shots.
- Its habits are kept too: the first shot is always E5, and the next nine are random as long as they do not hit. After that it takes 30 random squares, and shoots
  at the one where the remaining ships can lie in the most ways.
- The picture in `TORP.PCX` is 318×446, exactly the `Attr.W` and `Attr.H` of the window in the source. There the title bar has to fit in it too; here
  the picture is the inside of the window, and the title bar and the menu are above it.
- The upper board is the enemy's because the radar is next to it. That is a guess; the original does not say.
- The shot goes when the button is released, as in the original (`WMLButtonUp`). On a phone this lets a finger look for the square first.
- The fonts are Helvetica from X.Org (`src/Jatek95.Dos/Windows/*.bdf`, free to use and distribute with the notice inside), because those of Windows belong to Microsoft.

## Font

`src/Jatek95.Dos/vgacwi2.f16` is an 8×16 VGA font in CWI-2 (code page 437 with the Hungarian
letters Í Á ő Ó ű Ú Ű Ő in place of some accented letters), put together from the
`default8x16` (IBM VGA glyphs) and `Uni2-VGA16` console fonts of the Debian/Ubuntu
`console-data` and `console-setup` packages.

`vgacwi2.f08` is the 8×8 font of the graphics modes: the letters come from Borland's own font in
`EGAVGA.BGI`, `0` is Borland's too (it is the letter O), the other characters are the ROM font as DOSBox has it, with the same Hungarian letters.
