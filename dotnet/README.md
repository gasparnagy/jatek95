# JATEK95 on .NET

The original games ported to C#, running in the browser on .NET WebAssembly
(no Blazor UI, just the `Microsoft.NET.Sdk.WebAssembly` browser app). They look,
sound and behave like the DOS originals: same screen, timing and sound, with
on-screen keys on phones and tablets.

Play: <https://gasparnagy.github.io/jatek95/>

```
dotnet test tests/Jatek95.Specs                     # Reqnroll scenarios
dotnet publish src/Jatek95.Browser -c Release -o out
cd out/wwwroot && python3 -m http.server            # http://localhost:8000
```

Needs the .NET 10 SDK; no workloads. Add `?run=csucsnez` (or `?run=bomba%2030`)
to the URL to start another program, and `?lang=en` or `?lang=hu` to pick the
language; type `HELP` at the `C:\JATEK>` prompt.

## Projects

| Project | What it is |
|---|---|
| `src/Jatek95.Dos` | The virtual 1995 PC, a plain class library with no browser code: VGA text mode (`TextScreen`, renders into an RGBA buffer), Turbo Pascal `Crt`, BIOS `Keyboard` with typematic repeat, PC `Speaker` (PIT divisor), virtual `Clock`, `TypedFile` with `IOResult`, TP's `Random`, the Hungarian CWI-2 code page. Everything outside the PC goes through `IHost`. |
| `src/Jatek95.Games` | The games, ported line by line from the Pascal source: `Bomba`, `Csucsnez`, the reconstructed `crtkieg` unit, and the small `C:\JATEK>` shell. A program is a class: Pascal globals are fields, procedures are methods with their original names. |
| `src/Jatek95.Browser` | The WebAssembly app: `BrowserHost` implements `IHost` with `[JSImport]`, `Interop` exports keys, touch buttons and animation frames to JavaScript. `wwwroot/` is the thin JS shim: canvas, Web Audio, key events, on-screen keys, localStorage. |
| `tests/Jatek95.Specs` | Reqnroll + xUnit scenarios that play the game. `VirtualPc` is an `IHost` with simulated time: the program runs on its own thread and stops when it needs a key or when the time a step allowed is used up, so a scenario like "1 second passes" runs in microseconds and the same every time. |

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
- The page has a `Hungarian (original) | English` switcher above the screen. It
  reloads the page with `?lang=`, so the game restarts in the other language. The
  choice is remembered; without one, the browser's language decides (Hungarian
  for `hu`, English otherwise).
- Texts of the page itself (footer, on-screen key labels) are translated in
  `main.js` and `Shell.cs`.
- Scenarios run in Hungarian by default; `Given the programs speak English`
  switches the virtual PC to English.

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

## Font

`src/Jatek95.Dos/vgacwi2.f16` is an 8×16 VGA font in CWI-2 (code page 437 with the Hungarian
letters Í Á ő Ó ű Ú Ű Ő in place of some accented letters), put together from the
`default8x16` (IBM VGA glyphs) and `Uni2-VGA16` console fonts of the Debian/Ubuntu
`console-data` and `console-setup` packages.
