using System.Buffers.Binary;
using Jatek95.Dos;
using Jatek95.Games.Units;

namespace Jatek95.Games.Kimittud;

/// <summary>
/// FILER.PAS (orig/KIMITTUD, 1996): the settings and results in KIMITTUD.INI, through which the four programs
/// of the game talk to each other.
/// </summary>
public sealed class Filer
{
    public const string FileName = "KIMITTUD.INI";

    /// <summary>Values of <see cref="Sound"/>.</summary>
    public const int Csend = 0, Speaker = 1, SoundBlaster = 2;

    // The record in the file: TopTen: array[1..10] of record Name: string[5]; Pont: longint end (nothing uses
    // it), Music, Sound, MusicQ, MusicVol: byte, Keys1, Keys2: array[1..5] of byte, Players: byte,
    // Pont1, Pont2: longint, ExitCode, MenuExitCode: byte.
    const int Size = 125;

    readonly Machine m;
    readonly byte[] data = new byte[Size];

    /// <summary>LoadINIFile: read the file, or make a new one. (The start-up code of the unit does it.)</summary>
    public Filer(Machine m)
    {
        this.m = m;
        if (m.Disk.Load(FileName) is { Length: Size } file)
        {
            file.CopyTo(data, 0);
            return;
        }
        Keys1 = [77, 72, 75, 80, KeyInt.Space];
        Keys2 = [KeyInt.DKey, KeyInt.WKey, KeyInt.AKey, KeyInt.ZKey, KeyInt.Ctrl];
        Music = 1;
        MusicVol = 9;
        // The original starts with the PC speaker, because it cannot know about a sound card. This PC has one.
        Sound = SoundBlaster;
        MusicQ = CountLej.GoodQ;
        Players = 1;
        ExitCode = 2;
        Done();
    }

    /// <summary>Done: write the file.</summary>
    public void Done() => m.Disk.Save(FileName, data);

    public int Music { get => data[100]; set => data[100] = (byte)value; }
    public int Sound { get => data[101]; set => data[101] = (byte)value; }
    public int MusicQ { get => data[102]; set => data[102] = (byte)value; }
    public int MusicVol { get => data[103]; set => data[103] = (byte)value; }

    /// <summary>Scan codes: right, up, left, down, turn back.</summary>
    public byte[] Keys1 { get => data[104..109]; set => value.CopyTo(data, 104); }
    public byte[] Keys2 { get => data[109..114]; set => value.CopyTo(data, 109); }

    public int Players { get => data[114]; set => data[114] = (byte)value; }
    public int Pont1 { set => BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(115), value); }
    public int Pont2 { set => BinaryPrimitives.WriteInt32LittleEndian(data.AsSpan(119), value); }
    public int ExitCode { set => data[123] = (byte)value; }

    /// <summary>What was chosen in the menu: 0 quit, 3 settings, 4 info, 5 start.</summary>
    public int MenuExitCode { get => data[124]; set => data[124] = (byte)value; }

    // --- names -----------------------------------------------------------------

    public static readonly Text[] MusicNames =
        [new("Inkább csend", "Silence, please"), new("Jó kis kantrimuzik", "Good old country music")];

    public static readonly Text[] SoundNames =
    [
        new("Kussolnak a kukacok", "The worms shut up"), new("Szpíker zörög", "The speaker rattles"),
        new("SB vagy efféle", "SB or something"),
    ];

    /// <summary>[1..5]</summary>
    public static readonly Text[] QualityNames =
    [
        new("", ""), new("Még szól...", "It still plays..."), new("Rossz", "Bad"), new("Elmegy", "Will do"),
        new("Jó", "Good"), new("A legjobb", "The best"),
    ];

    /// <summary>[1..84], by scan code</summary>
    public static readonly string[] KeyNames =
    [
        "",
        "ESC", "1", "2", "3", "4", "5", "6", "7", "8", "9",
        "0", "-", "=", "BKSPACE", "TAB", "Q", "W", "E", "R", "T",
        "Y", "U", "I", "O", "P", "[", "]", "ENTER", "CTRL", "A",
        "S", "D", "F", "G", "H", "J", "K", "L", ";", "\"",
        "?", "SHLeft", "\\", "Z", "X", "C", "V", "B", "N", "M",
        ",", ".", "/", "?", "*", "ALT", "SPACE", "CAPS", "F1", "F2",
        "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "NUMLOCK", "SCROLL",
        "HOME", "UP", "PGUP", "GMINUS", "LEFT", "NUM5", "RIGHT", "GPLUS", "END", "DOWN",
        "PGDN", "INS", "DEL", "SYS",
    ];
}
