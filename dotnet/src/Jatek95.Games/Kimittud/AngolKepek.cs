using Jatek95.Games.Units;
namespace Jatek95.Games.Kimittud;
static class AngolKepek
{
    public static List<MyImage> Kepek(string name, byte[] file) => [.. MyImage.ReadAll(file)];
    public static void Atir(string name, MGraph mg) { }
    public static (int X1, int X2)[] Alahuzas(bool english, int jatekos) => jatekos == 1 ? [(95, 109), (115, 153)] : [(177, 191), (197, 235)];
}
