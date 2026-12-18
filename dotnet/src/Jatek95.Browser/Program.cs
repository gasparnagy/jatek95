using Jatek95.Browser;
using Jatek95.Dos;
using Jatek95.Games;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("browser")]

// The page passes the ?run= parameter (default "bomba") and the language ("hu" or "en").
var run = args.Length > 0 ? args[0] : "bomba";
var language = args.Length > 1 && args[1] == "en" ? Language.English : Language.Hungarian;

var machine = new Machine(new BrowserHost()) { Language = language };
Interop.Machine = machine;

var autorun = Shell.ProgramName(run) is not null ? new[] { run } : [];
await Shell.Run(machine, autorun);
