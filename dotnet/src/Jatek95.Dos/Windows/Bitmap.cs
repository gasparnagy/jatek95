namespace Jatek95.Dos.Windows;

/// <summary>A picture with one byte a pixel, in the 16 colours of Windows.</summary>
public sealed class Bitmap(int width, int height)
{
    public int Width { get; } = width;
    public int Height { get; } = height;
    public byte[] Pixels { get; } = new byte[width * height];

    /// <summary>The colours of the PCX file it came from (ABGR), or null.</summary>
    public uint[]? Palette { get; private init; }

    /// <summary>Read a 16-colour PCX file: run-length encoded, 4 bit planes in every line.</summary>
    public static Bitmap FromPcx(ReadOnlySpan<byte> file)
    {
        const int planes = 4;
        if (file[0] != 10 || file[3] != 1 || file[65] != planes) throw new InvalidDataException("not a 16-colour PCX file");
        int Word(ReadOnlySpan<byte> f, int at) => f[at] | f[at + 1] << 8;
        int bytesPerLine = Word(file, 66);
        var palette = new uint[16];
        for (int i = 0; i < 16; i++)
        {
            var c = file[(16 + i * 3)..];
            palette[i] = 0xff000000 | (uint)(c[2] << 16 | c[1] << 8 | c[0]);
        }
        var bitmap = new Bitmap(Word(file, 8) - Word(file, 4) + 1, Word(file, 10) - Word(file, 6) + 1) { Palette = palette };

        var line = new byte[bytesPerLine * planes];
        int pos = 128, run = 0;
        byte value = 0;
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int i = 0; i < line.Length; i++)
            {
                if (run == 0)
                {
                    value = file[pos++];
                    run = 1;
                    if ((value & 0xc0) == 0xc0)
                    {
                        run = value & 0x3f;
                        value = file[pos++];
                    }
                }
                line[i] = value;
                run--;
            }
            for (int x = 0; x < bitmap.Width; x++)
            {
                int color = 0;
                for (int p = 0; p < planes; p++) color |= (line[p * bytesPerLine + (x >> 3)] >> (7 - (x & 7)) & 1) << p;
                bitmap.Pixels[y * bitmap.Width + x] = (byte)color;
            }
        }
        return bitmap;
    }
}
