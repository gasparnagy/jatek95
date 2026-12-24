using Jatek95.Dos;

namespace Jatek95.Games.Units;

/// <summary>
/// KEYINT ("keyboard interrupt"): Gaspar's own unit, which is lost. This is what the machine code
/// in TETRIS.EXE does.
/// </summary>
/// <remarks>
/// BIOS and ReadKey only give one key at a time. This unit takes over the keyboard interrupt (INT 9)
/// and notes for every key if it is down, so a game can see several keys at the same time.
/// </remarks>
public sealed class KeyInt(Machine m)
{
    public const int PKey = 25, Space = 57, PgUp = 73;

    /// <summary><c>key[scan code]</c>: is the key down?</summary>
    public bool[] Key { get; } = new bool[0x55];

    bool pressed;

    /// <summary>Take over the keyboard.</summary>
    public void InitKey()
    {
        Array.Clear(Key);
        pressed = false;
        m.Keyboard.Interrupt = Interrupt;
    }

    /// <summary>Give the keyboard back to the BIOS.</summary>
    public void EndKey() => m.Keyboard.Interrupt = null;

    void Interrupt(byte scan)
    {
        if (scan < 0x55)
        {
            pressed = true;
            Key[scan] = true;
        }
        else if ((scan & 0x7f) <= 0x54)
        {
            Key[scan & 0x7f] = false;
        }
    }

    /// <summary>Was a key pressed since the last call?</summary>
    public bool PressedKey()
    {
        bool p = pressed;
        pressed = false;
        return p;
    }
}
