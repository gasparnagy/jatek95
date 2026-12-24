using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>KIIRO.PAS ("writer", orig/KIMITTUD, 1996): writes with the letters of BETU.DAT.</summary>
public sealed class Kiiro(MGraph mg, Dos.Graph g, IReadOnlyList<MyImage> betuP)
{
    const string Chars =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz" +
        "ÁÉ~~Ö~~Ü~áéíóöőúüű0123456789:. -=[];\"?\\,/*";

    /// <summary>The picture of a character. One that is not there is the last one, '*'.</summary>
    MyImage GetP(char ch) => betuP[Chars.IndexOf(ch) is >= 0 and var a ? a : Chars.Length - 1];

    /// <summary>
    /// The letters are holes (colour <paramref name="col"/>) in black pictures, and the colour behind them stays, so
    /// one colour register can make a whole line brighter or darker.
    /// </summary>
    public void MOutTextXY(int x, int y, string s, int col)
    {
        if (s == "") return;
        mg.BackColor = col;
        g.SetFillStyle(1, 0);
        for (int a = 0; a < s.Length; a++)
        {
            var p = GetP(s[a]);
            mg.PutMyImage(x, y, p, false);
            g.Bar(x, y + p.Sy, x + p.Sx - 1, y + 11);
            if (a < s.Length - 1) g.Bar(x + p.Sx, y, x + p.Sx + 1, y + 11);
            x += p.Sx + 2;
        }
    }

    public int GetTextLen(string s) => s == "" ? 0 : s.Sum(c => GetP(c).Sx + 2) - 2;
}
