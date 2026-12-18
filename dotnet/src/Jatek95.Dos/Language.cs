namespace Jatek95.Dos;

/// <summary>The language the programs talk in. Hungarian is the original.</summary>
public enum Language
{
    Hungarian,
    English,
}

/// <summary>A text in the original Hungarian and in English.</summary>
public readonly record struct Text(string Hu, string En)
{
    public string In(Language language) => language == Language.English ? En : Hu;
}
