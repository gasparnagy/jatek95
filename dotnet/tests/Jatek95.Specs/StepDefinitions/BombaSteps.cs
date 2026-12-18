using System.Globalization;
using Jatek95.Dos;
using Jatek95.Games.Bomba;
using Jatek95.Specs.Support;
using Reqnroll;
using Xunit;

namespace Jatek95.Specs.StepDefinitions;

[Binding]
public sealed class BombaSteps(VirtualPc pc)
{
    TextScreen Screen => pc.Machine.Screen;

    [Given("the programs speak English")]
    public void GivenTheProgramsSpeakEnglish() => pc.Machine.Language = Language.English;

    [When("I run {string}")]
    public void WhenIRun(string commandLine) => pc.Start(commandLine);

    [Given("the game has started")]
    public void GivenTheGameHasStarted()
    {
        pc.Start("BOMBA");
        pc.Press("Enter");
    }

    [When("I press Enter")]
    public void WhenIPressEnter() => pc.Press("Enter");

    [When("I press Space")]
    public void WhenIPressSpace() => pc.Press(" ");

    [When("I type {string} and press Enter")]
    public void WhenITypeAndPressEnter(string text)
    {
        pc.Type(text);
        pc.Press("Enter");
    }

    [When(@"^(\d+(?:\.\d+)?) seconds? pass(?:es)?$")]
    public void WhenSecondsPass(string seconds) =>
        pc.RunFor(double.Parse(seconds, CultureInfo.InvariantCulture) * 1000);

    [When("I wait until the game needs a key")]
    public void WhenIWaitUntilTheGameNeedsAKey() => pc.RunUntilWaitingForKey();

    [When("I lose all my planes")]
    public void WhenILoseAllMyPlanes()
    {
        for (int round = 0; round < 10; round++)
        {
            pc.RunUntilWaitingForKey();
            if (Screen.Text().Contains("V É G E !") || Screen.Text().Contains("G A M E   O V E R !")) return;
            pc.Press("Enter");
        }
        Assert.Fail("the game did not end:\n" + Screen.Text());
    }

    [Then("the program ends")]
    public void ThenTheProgramEnds() => Assert.True(pc.Finished, "the program is still running:\n" + Screen.Text());

    [Then("the screen shows {string}")]
    public void ThenTheScreenShows(string text) =>
        Assert.True(Screen.Text().Contains(text), $"\"{text}\" is not on the screen:\n{Screen.Text()}");

    [Then("the score is {int}")]
    public void ThenTheScoreIs(int score) =>
        Assert.Equal(score.ToString(CultureInfo.InvariantCulture), Screen.RowText(2)[76..].Trim());

    [Then("I have {int} planes")]
    public void ThenIHavePlanes(int planes)
    {
        // The spare planes stand in column 77, on rows 20, 22 and 24.
        int shown = new[] { 19, 21, 23 }.Count(y => Screen.RowText(y)[76..78] == "\\>");
        Assert.Equal(planes, shown);
    }

    [Then("the speaker played {int} Hz")]
    public void ThenTheSpeakerPlayed(int hz) =>
        Assert.Contains(pc.Sounds, s => Math.Abs(s.Hz - hz) < 1);

    [Given("there is no high-score file")]
    public void GivenThereIsNoHighScoreFile() => Assert.False(pc.Machine.Disk.Exists("CSUCSTAR.TOK"));

    [Given("the high-score list is")]
    public void GivenTheHighScoreListIs(DataTable table)
    {
        var f = new TypedFile<Ad>(pc.Machine, AdCodec.Instance);
        f.Assign("csucstar.tok");
        f.Rewrite();
        var rows = table.Rows.Select(r => new Ad(r["name"].PadRight(8), int.Parse(r["points"], CultureInfo.InvariantCulture))).ToList();
        while (rows.Count < 10) rows.Add(new Ad("        ", 0));
        foreach (var ad in rows) f.Write(ad);
        f.Close();
    }

    [Then("the high-score list is")]
    public void ThenTheHighScoreListIs(DataTable table)
    {
        var f = new TypedFile<Ad>(pc.Machine, AdCodec.Instance);
        f.Assign("csucstar.tok");
        f.Reset();
        Assert.Equal(0, pc.Machine.IoResult());
        Assert.Equal(10, f.FileSize());
        foreach (var row in table.Rows)
        {
            var ad = f.Read();
            Assert.Equal(row["name"].PadRight(8), ad.Nev);
            Assert.Equal(int.Parse(row["points"], CultureInfo.InvariantCulture), ad.Pont);
        }
    }
}
