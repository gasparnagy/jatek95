using System.Globalization;
using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>
/// "English pictures": many texts of the game are drawn in its pictures. For the English version angol.txt
/// has them in English, made from the letters of the original ones.
/// </summary>
/// <remarks>
/// In angol.txt a line says where the drawing under it belongs: the file (and the number of the picture in it),
/// x, y and the colour of the <c>#</c>s, which are on black. <c>new</c> in place of x and y is a whole new picture.
/// </remarks>
static class AngolKepek
{
    readonly record struct Folt(string File, int Kep, int X, int Y, byte Color, string[] Rows)
    {
        public bool New => X < 0;
    }

    static readonly Lazy<List<Folt>> foltok = new(Read);

    static List<Folt> Read()
    {
        using var stream = typeof(AngolKepek).Assembly.GetManifestResourceStream("Kimittud.angol.txt")
            ?? throw new FileNotFoundException("angol.txt");
        using var reader = new StreamReader(stream);
        var list = new List<Folt>();
        foreach (var part in reader.ReadToEnd().ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var lines = part.Trim('\n').Split('\n');
            var head = lines[0].Split(' ');
            var name = head[0].Split(':');
            int N(string s) => int.Parse(s, CultureInfo.InvariantCulture);
            bool isNew = head[1] == "new";
            list.Add(new Folt(name[0], name.Length > 1 ? N(name[1]) : 0, isNew ? -1 : N(head[1]), isNew ? -1 : N(head[2]),
                (byte)N(head[^1]), lines[1..]));
        }
        return list;
    }

    static void Rajzol(Folt f, byte[] pixels, int width)
    {
        for (int y = 0; y < f.Rows.Length; y++)
            for (int x = 0; x < f.Rows[y].Length; x++)
                pixels[(Math.Max(0, f.Y) + y) * width + Math.Max(0, f.X) + x] = f.Rows[y][x] == '#' ? f.Color : (byte)0;
    }

    /// <summary>The pictures of a .DAT file, in English.</summary>
    public static List<MyImage> Kepek(string name, byte[] file)
    {
        var kepek = MyImage.ReadAll(file).ToList();
        foreach (var f in foltok.Value.Where(f => f.File == name))
        {
            if (f.New) kepek[f.Kep] = new MyImage(f.Rows[0].Length, f.Rows.Length, new byte[f.Rows[0].Length * f.Rows.Length]);
            Rajzol(f, kepek[f.Kep].Pixels, kepek[f.Kep].Sx);
        }
        return kepek;
    }

    /// <summary>Write the English texts over the picture that is on the screen.</summary>
    public static void Atir(string name, MGraph mg)
    {
        foreach (var f in foltok.Value.Where(f => f.File == name)) Rajzol(f, mg.Kep, MGraph.Sorhossz);
        mg.KepValtozott();
    }
}
