using System.Buffers.Binary;

namespace Jatek95.Games.Units;

/// <summary>MusicType: a digital sound effect, 8-bit samples.</summary>
public sealed record MusicType(byte[] Samples)
{
    public static readonly MusicType Nincs = new([]);

    public int MusicLen => Samples.Length;
}

/// <summary>
/// MMUSIC: Gaspar's own unit for the .SFX files, which is lost. After MUSICMAN.PAS and the machine code in
/// GAME.PRG and MENU.PRG. A file has sounds one after the other: the length (a word), the name
/// (<c>string[12]</c>) and the samples.
/// </summary>
public static class MMusic
{
    /// <summary>All the sounds of a file.</summary>
    public static IReadOnlyList<MusicType> ReadAll(byte[] file)
    {
        var sounds = new List<MusicType>();
        for (int at = 0; at < file.Length;)
        {
            int len = BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(at));
            at += 2 + 13;
            sounds.Add(new MusicType(file[at..(at + len)]));
            at += len;
        }
        return sounds;
    }
}
