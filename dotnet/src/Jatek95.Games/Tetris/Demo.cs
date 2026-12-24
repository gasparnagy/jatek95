using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Tetris;

/// <summary>DEMO.PAS: the pieces of the TETRIS logo fly together (orig/TETRIS/DEMO.PAS, 1995).</summary>
public sealed class Demo(Machine m, Graph g, MGraph mg) : PascalProgram(m)
{
    /// <summary>
    /// The time of one frame of the flight. The original does not wait: it was as fast as the PC could
    /// draw. This is an estimate for a 486, from the number of machine instructions.
    /// </summary>
    const int KepIdo = 28;

    // How a piece moves in a frame, for each direction.
    static readonly (int X, int Y)[] irxy =
    [
        (0, -5), (4, -4), (5, 0), (4, 4), (0, 5), (-4, 4), (-5, 0), (-4, -4),
        (2, -4), (-2, 4), (2, 4), (-6, 0),
    ];

    // Where a piece arrives, how many frames before the end, and its direction.
    static readonly (int X, int Y, int V, int Irany)[] data =
    [
        (109, 64, 0, 8), (131, 75, 4, 12), (142, 64, 0, 1), (164, 75, 5, 9),
        (186, 64, 3, 2), (197, 64, 0, 3), (120, 97, 0, 6), (131, 108, 3, 10),
        (153, 97, 7, 5), (164, 108, 3, 11), (186, 97, 0, 4), (142, 130, 0, 5),
        (034, 167, 0, 6), (048, 175, 0, 5), (062, 167, 0, 4), (076, 173, 0, 3),
    ];

    /// <summary>A "thing": a piece of the logo.</summary>
    sealed class Bigyo(MyImage p, int ex, int ey, int v, int irany)
    {
        int x, y;

        public MyImage P => p;

        public void Mozg(byte[] scr, int count)
        {
            // Until its turn comes, it waits where it arrives.
            int n = Math.Max(0, count - v);
            (x, y) = (ex + n * irxy[irany - 1].X, ey + n * irxy[irany - 1].Y);
            Kirak(scr);
        }

        void Kirak(byte[] scr)
        {
            for (int sy = 0; sy < p.Sy; sy++)
                for (int sx = 0; sx < p.Sx; sx++)
                {
                    int mx = x + sx, my = y + sy;
                    byte pixel = p.Pixels[sy * p.Sx + sx];
                    if (pixel != 0 && mx is >= 0 and < 320 && my is >= 0 and < 200) scr[my * 320 + mx] = pixel;
                }
        }
    }

    public async Task DemoPlay()
    {
        var bigyok = new Bigyo[17]; // [1..16]
        g.InitGraph(Graph.SVGA256, 0);
        mg.LoadPalette("tetris.pal");
        // In the file: the 12 pieces of the logo, its frame, the small text, and the 4 parts of "G and B Soft".
        var kepek = MyImage.ReadAll(mg.Betolt("demo.dat")).ToList();
        var egyeb = kepek[12..14];
        kepek.RemoveRange(12, 2);
        for (int i = 1; i <= 16; i++)
        {
            var (x, y, v, irany) = data[i - 1];
            bigyok[i] = new Bigyo(kepek[i - 1], x + 200 * (i / 13), y, v, irany);
        }

        var scr = new byte[320 * 200];
        for (int i = 30; i >= 0; i--)
        {
            Array.Clear(scr);
            for (int j = 1; j <= 16; j++) bigyok[j].Mozg(scr, i);
            scr.CopyTo(mg.Kep, 0);
            mg.KepValtozott();
            await Delay(KepIdo);
        }
        await Delay(300);
        mg.PutMyImage(107, 62, egyeb[1], false);
        await Delay(150);
        mg.PutMyImage(108, 55, egyeb[0], false);
        await Delay(200);
        for (int i = 1; i <= 8; i++)
        {
            mg.PutMyImage(235 + i, 167, bigyok[13].P, true);
            mg.PutMyImage(262 - i, 167, bigyok[15].P, true);
            await Delay(10);
        }
        await Delay(600);
        var pal = mg.GetAllPalette();
        for (int i = 50; i >= 0; i--)
        {
            mg.OsztPalette(pal, i * 2);
            await Delay(10);
        }
    }
}
