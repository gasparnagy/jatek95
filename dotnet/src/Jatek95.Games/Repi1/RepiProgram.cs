using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Repi1;

/// <summary>
/// Base of the REPIv1 programs: the unit REPUNIT.PAS (orig/REPI/REGI/REPUNIT.PAS) and
/// the Graph and ZENE routines under their Pascal names.
/// </summary>
/// <remarks>
/// REPI is several EXEs that REPIBAT starts one after the other. They tell each other the
/// player's name, the points and the level through a small INI1.$$$ file, and a password as
/// the first parameter makes sure that they are not started on their own.
/// </remarks>
public abstract class RepiProgram(Machine m) : PascalProgram(m)
{
    /// <summary>The password ("kulcs", key) that the programs expect as a parameter.</summary>
    protected const string Kulcs = "G¥&ëE░6ï";

    protected const int White = 15, LightGray = Crt.LightGray, Black = 0;

    /// <summary>The plane.</summary>
    protected const string Repulo = "\\\u0002>";

    protected Graph Graph { get; } = new(m);

    protected char ch;

    protected Task Katt() => Zene.Katt(M);
    protected Task Lep() => Zene.Lep(M);
    protected Task Hibahang() => Zene.Hibahang(M);

    // --- REPUNIT: the INI file --------------------------------------------------------

    // 0..3 points, 4..13 name, 14..23 level file. The original writes INI1.$$$ (or 2, 3...)
    // to the disk and deletes it at the end; here it stays in memory, because a page can be
    // closed at any time and would leave it behind, like the INI1.$$$ in orig/REPI/REGI.
    static readonly Dictionary<string, byte[]> IniFiles = [];

    byte[] pfile = [];

    protected static string InitFile()
    {
        int a = 0;
        string s2;
        do
        {
            a++;
            s2 = Pascal.Str(a);
        } while (IniFiles.ContainsKey(s2));
        IniFiles[s2] = new byte[200];
        return s2;
    }

    protected void AssignFile(string szam)
    {
        if (!IniFiles.TryGetValue(szam, out var file)) Halt(); // runtime error 2
        pfile = file!;
    }

    protected int GetPont() => BitConverter.ToInt32(pfile, 0);

    protected void SetPont(int ert) => BitConverter.TryWriteBytes(pfile, ert);

    string GetStr(int at) => string.Concat(pfile.Skip(at).Take(10).Select(b => Chr(b)));

    void SetStr(int at, string s)
    {
        s = Short(s.PadRight(10), 10);
        for (int a = 0; a < 10; a++) pfile[at + a] = Cwi2.ToByte(s[a]);
    }

    protected string GetNev() => GetStr(4).TrimEnd(' ');

    protected void SetNev(string s) => SetStr(4, s);

    protected string GetFnev() => GetStr(14);

    protected void SetFnev(string s) => SetStr(14, s);

    protected bool VegeVan(string szam)
    {
        if (Short(GetFnev(), 4) != "vege") return false;
        IniFiles.Remove(szam); // erase(pfile)
        return true;
    }

    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    protected void InditasHiba()
    {
        WriteLn();
        WriteLn(L("A programot a REPIBAT.EXE file-lal kell indítani !", "This program has to be started with REPIBAT.EXE !"));
        WriteLn();
        Halt();
    }

    // --- REPUNIT: "Do you really want to quit?" ---------------------------------------

    /// <remarks>
    /// The original saves the screen before the question and puts it back after a "No", but
    /// at $B800:0 (in HERC at $B000:0), which works on a Hercules card only: in the VGA modes
    /// the picture is at $A000:0. So the box stays on the screen, as it did on a VGA then.
    /// </remarks>
    protected async Task Vege()
    {
        var g = Graph;
        g.SetTextStyle(2, Graph.HorizDir, 5);
        g.SetTextJustify(0, 1);
        g.SetViewPort(g.GetMaxX / 2 - 128, g.GetMaxY / 2 - 20,
                      g.GetMaxX / 2 + 128, g.GetMaxY / 2 + 20, false);
        g.ClearViewPort();
        g.Rectangle(0, 0, 256, 40);
        g.OutTextXY(0, 12, T("   Biztosan ki akarsz lépni ?", "   Do you really want to quit ?"));
        if (!English)
        {
            g.PutPixel(216, 18, 0);
            g.PutPixel(216, 19, 1);
        }
        g.OutTextXY(0, 25, T("          Igen    Nem        ", "           Yes     No        "));
        g.OutTextXY(71, 25, "»    «");
        await Hibahang();
        bool igen = true;
        do
        {
            ch = char.ToUpperInvariant(await ReadKey());
            if (English && ch == 'Y') ch = 'I';
            if (ch is '\x4d' or '\x4b' or '\t') igen = !igen;
            if (igen) g.SetColor(White);
            else g.SetColor(0);
            g.OutTextXY(71, 25, "»    «");
            if (igen) g.SetColor(0);
            else g.SetColor(White);
            g.OutTextXY(129, 25, "»    «");
        } while (!(ch is 'I' or 'N' or '\x1b' or '\r'));
        if (ch == 'I') igen = true;
        if (ch is 'N' or '\x1b') igen = false;
        if (igen)
        {
            g.ClearDevice();
            g.CloseGraph();
            TextColor(LightGray);
            TextBackground(Black);
            ClrScr();
            GotoXY(35, 13); Write("BYE - BYE !");
            GotoXY(1, 1);
            await Delay(200);
            SetFnev("vege");
            Halt();
        }
        g.SetViewPort(0, 0, g.GetMaxX, g.GetMaxY, true);
        g.SetColor(White);
    }
}
