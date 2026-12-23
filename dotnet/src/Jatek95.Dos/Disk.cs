namespace Jatek95.Dos;

/// <summary>
/// A tiny "C:\JATEK" drive in the host's storage, so high-score files survive.
/// Files that came with a game (levels, fonts) are read from the program itself, until
/// the game writes its own version.
/// </summary>
/// <remarks>The keys are the same as in the earlier TypeScript version, so high scores saved there are kept.</remarks>
public sealed class Disk(IHost host)
{
    const string Prefix = "jatek95:C:\\JATEK\\";

    static string Key(string name) => Prefix + name.ToUpperInvariant();

    /// <summary>Finds a file that came with a game, by its upper-case name.</summary>
    public Func<string, byte[]?>? GameFiles { get; set; }

    public bool Exists(string name) => Load(name) is not null;

    public byte[]? Load(string name)
    {
        var v = host.StorageGet(Key(name));
        return v is null ? GameFiles?.Invoke(name.ToUpperInvariant()) : Convert.FromBase64String(v);
    }

    public void Save(string name, ReadOnlySpan<byte> data) =>
        host.StorageSet(Key(name), Convert.ToBase64String(data));

    /// <summary>Names of the files on the disk.</summary>
    public IReadOnlyList<string> List() =>
        host.StorageKeys().Where(k => k.StartsWith(Prefix, StringComparison.Ordinal))
            .Select(k => k[Prefix.Length..]).Order(StringComparer.Ordinal).ToList();
}
