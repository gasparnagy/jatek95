using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>What the four .PRG programs of Kimittud have in common: 256 colours, and KIMITTUD.INI.</summary>
public abstract class KimittudProgram : PascalProgram
{
    protected const int SampleHz = 11025;

    protected Graph G { get; }
    protected MGraph Mg { get; }
    protected Filer Data { get; }

    protected KimittudProgram(Machine m) : base(m)
    {
        G = new Graph(m);
        Mg = new MGraph(m);
        Data = new Filer(m);
    }

    /// <summary>The pictures of a .DAT file, with the English versions if the game runs in English.</summary>
    protected List<MyImage> Kepek(string name) => English ? AngolKepek.Kepek(name, Mg.Betolt(name)) : [.. MyImage.ReadAll(Mg.Betolt(name))];

    /// <summary>PCXView, with the texts of the picture in English if the game runs in English.</summary>
    protected void PcxView(string name)
    {
        Mg.PcxView(name);
        if (English) AngolKepek.Atir(name, Mg);
    }

    // --- sound -----------------------------------------------------------------

    // How long the speaker's output is low for a sample of 0..255, in periods of 1.19 MHz / 2: a loud
    // sample is a wide pulse. The curve is steep in the middle, so that quiet sounds can be heard too.
    static readonly byte[] speak =
    [
        64, 64, 64, 64, 64, 64, 64, 64, 64, 64, 63, 63, 63, 63, 63, 63, 63, 63, 63, 63, 63, 63, 62, 62, 62,
        62, 62, 62, 62, 62, 62, 62, 61, 61, 61, 61, 61, 61, 61, 61, 61, 60, 60, 60, 60, 60, 60, 60, 60, 60,
        60, 59, 59, 59, 59, 59, 59, 59, 59, 59, 59, 58, 58, 58, 58, 58, 58, 58, 58, 58, 58, 57, 57, 57, 57,
        57, 57, 57, 57, 57, 57, 56, 56, 56, 56, 56, 56, 56, 56, 55, 55, 55, 55, 55, 54, 54, 54, 54, 53, 53,
        53, 53, 52, 52, 52, 51, 51, 50, 50, 49, 49, 48, 48, 47, 46, 45, 44, 43, 42, 41, 40, 39, 38, 37, 36,
        35, 34, 33, 32, 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19, 18, 17, 17, 16, 16, 15, 15, 14,
        14, 13, 13, 13, 12, 12, 12, 12, 11, 11, 11, 11, 10, 10, 10, 10, 10, 9, 9, 9, 9, 9, 9, 9, 9,
        9, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 7, 7, 7, 7, 7, 7, 7, 6, 6, 6, 6, 6,
        6, 6, 6, 6, 6, 6, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 4, 4, 4, 4, 4, 4, 4, 4, 4,
        4, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1,
        1, 1, 1, 1, 1, 1,
    ];

    /// <summary>InitSpeaker or SBInit.</summary>
    protected void InitSound()
    {
        if (Data.Sound != Filer.Csend) M.Dac.Start(MTime.RealHz(SampleHz), Data.Sound == Filer.Speaker);
    }

    /// <summary>One sample to the speaker or to the Sound Blaster.</summary>
    protected void SoundOut(byte b)
    {
        if (Data.Sound == Filer.Speaker) M.Dac.Pulse(speak[b] * 2);
        else if (Data.Sound == Filer.SoundBlaster) M.Dac.Out(b);
    }
}
