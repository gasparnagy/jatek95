namespace Jatek95.Dos;

/// <summary>Files built into this library.</summary>
static class Resources
{
    public static byte[] Load(string name, int size)
    {
        using var s = typeof(Resources).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"resource {name} missing");
        var data = new byte[size];
        s.ReadExactly(data);
        return data;
    }

    public static IEnumerable<string> Lines(string name)
    {
        using var s = typeof(Resources).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"resource {name} missing");
        using var r = new StreamReader(s);
        while (r.ReadLine() is string line) yield return line;
    }
}
