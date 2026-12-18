using Jatek95.Browser;
using Jatek95.Dos;
using Jatek95.Games;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("browser")]

// The page passes the ?run= parameter (default "bomba") as the only argument.
var run = args.Length > 0 ? args[0] : "bomba";

var machine = new Machine(new BrowserHost());
Interop.Machine = machine;

var autorun = Shell.ProgramName(run) is not null ? new[] { run } : [];
await Shell.Run(machine, autorun);
