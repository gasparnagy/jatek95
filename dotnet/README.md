# JATEK95 on .NET (trial)

Bomba ported from TypeScript to C#, running in the browser on .NET WebAssembly
(no Blazor UI, just the `Microsoft.NET.Sdk.WebAssembly` browser app). It plays the
same as the TypeScript version in [`web/`](../web/): same screen, timing, sound,
phone keys and high-score file (both versions share it on the same site).

Play: <https://gasparnagy.github.io/jatek95/dotnet/>

```
dotnet test tests/Jatek95.Specs                     # Reqnroll scenarios
dotnet publish src/Jatek95.Browser -c Release -o out
cd out/wwwroot && python3 -m http.server            # http://localhost:8000
```

Needs the .NET 10 SDK; no workloads. Add `?run=csucsnez` (or `?run=bomba%2030`)
to the URL to start another program; type `HELP` at the `C:\JATEK>` prompt.

## Projects

| Project | What it is |
|---|---|
| `src/Jatek95.Dos` | The virtual 1995 PC, a plain class library with no browser code: VGA text mode (`TextScreen`, renders into an RGBA buffer), Turbo Pascal `Crt`, BIOS `Keyboard` with typematic repeat, PC `Speaker` (PIT divisor), virtual `Clock`, `TypedFile` with `IOResult`, TP's `Random`, code page 852. Everything outside the PC goes through `IHost`. |
| `src/Jatek95.Games` | The games, ported line by line from the Pascal source: `Bomba`, `Csucsnez`, the reconstructed `crtkieg` unit, and the small `C:\JATEK>` shell. A program is a class: Pascal globals are fields, procedures are methods with their original names. |
| `src/Jatek95.Browser` | The WebAssembly app: `BrowserHost` implements `IHost` with `[JSImport]`, `Interop` exports keys, touch buttons and animation frames to JavaScript. `wwwroot/` is the thin JS shim: canvas, Web Audio, key events, on-screen keys, localStorage. |
| `tests/Jatek95.Specs` | Reqnroll + xUnit scenarios that play the game. `VirtualPc` is an `IHost` with simulated time: the program runs on its own thread and stops when it needs a key or when the time a step allowed is used up, so a scenario like "1 second passes" runs in microseconds and the same every time. |

## How the blocking DOS style works

Pascal programs block in `Delay`, `ReadKey` and `ReadLn`. Here they are
`async` methods and those calls are awaited, so the code still reads like the
original. `Delay(ms)` advances a virtual clock exactly and then sleeps until real
time catches up, which keeps timing and sound in step. In the browser the awaits
go back to the JavaScript event loop; in the tests they complete at once.
