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
}
