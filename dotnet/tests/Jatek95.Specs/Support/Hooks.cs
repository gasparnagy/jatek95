using Jatek95.Games.Units;
using Reqnroll;

namespace Jatek95.Specs.Support;

[Binding]
public sealed class Hooks
{
    [BeforeTestRun]
    public static void BeforeTestRun() => CrtKieg.HangObeysScrollLock = false;
}
