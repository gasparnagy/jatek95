namespace Jatek95.Dos.Windows;

/// <summary>The 16 colours of Windows, by their numbers in the palette.</summary>
public static class Colors
{
    public const byte Black = 0, Navy = 4, Gray = 7, LightGray = 8, Red = 9, Lime = 10, Yellow = 11, Blue = 12, White = 15;

    /// <summary>The colours as ABGR.</summary>
    public static readonly uint[] Palette =
    [
        0xff000000, 0xff000080, 0xff008000, 0xff008080, 0xff800000, 0xff800080, 0xff808000, 0xff808080,
        0xffc0c0c0, 0xff0000ff, 0xff00ff00, 0xff00ffff, 0xffff0000, 0xffff00ff, 0xffffff00, 0xffffffff,
    ];
}

/// <summary>A device context: what a window draws with. Everything outside the bitmap is cut off.</summary>
public sealed class DC(Bitmap target)
{
    /// <summary>The place of the point (0, 0) on the bitmap.</summary>
    public int OriginX { get; set; }
    public int OriginY { get; set; }

    public void SetPixel(int x, int y, byte color)
    {
        (x, y) = (x + OriginX, y + OriginY);
        if ((uint)x < (uint)target.Width && (uint)y < (uint)target.Height) target.Pixels[y * target.Width + x] = color;
    }

    public void FillRect(int x, int y, int w, int h, byte color)
    {
        (x, y) = (x + OriginX, y + OriginY);
        int x1 = Math.Max(x, 0), x2 = Math.Min(x + w, target.Width), y2 = Math.Min(y + h, target.Height);
        if (x1 >= x2) return;
        for (y = Math.Max(y, 0); y < y2; y++) target.Pixels.AsSpan(y * target.Width + x1, x2 - x1).Fill(color);
    }

    public void FrameRect(int x, int y, int w, int h, byte color)
    {
        FillRect(x, y, w, 1, color);
        FillRect(x, y + h - 1, w, 1, color);
        FillRect(x, y, 1, h, color);
        FillRect(x + w - 1, y, 1, h, color);
    }

    public void Line(int x1, int y1, int x2, int y2, byte color)
    {
        int steps = Math.Max(Math.Abs(x2 - x1), Math.Abs(y2 - y1));
        for (int i = 0; i <= steps; i++)
        {
            double f = steps == 0 ? 0 : (double)i / steps;
            SetPixel((int)Math.Round(x1 + (x2 - x1) * f), (int)Math.Round(y1 + (y2 - y1) * f), color);
        }
    }

    public void TextOut(int x, int y, string s, BitmapFont font, byte color = Colors.Black) => font.Draw(this, x, y, s, color);

    /// <summary>Text in the middle of a rectangle.</summary>
    public void DrawText(int x, int y, int w, int h, string s, BitmapFont font, byte color = Colors.Black) =>
        TextOut(x + (w - font.TextWidth(s)) / 2, y + (h - font.Height) / 2, s, font, color);

    /// <summary>Copy a part of a bitmap here.</summary>
    public void BitBlt(int x, int y, int w, int h, Bitmap source, int sx, int sy)
    {
        (x, y) = (x + OriginX, y + OriginY);
        int left = Math.Max(0, -x), right = Math.Min(w, target.Width - x);
        if (left >= right) return;
        for (int row = Math.Max(0, -y); row < Math.Min(h, target.Height - y); row++)
        {
            source.Pixels.AsSpan((sy + row) * source.Width + sx + left, right - left)
                .CopyTo(target.Pixels.AsSpan((y + row) * target.Width + x + left));
        }
    }

    /// <summary>The same, with rows and columns changed over: what is w x h in the source will be h x w here.</summary>
    public void BitBltTurned(int x, int y, int w, int h, Bitmap source, int sx, int sy)
    {
        for (int row = 0; row < h; row++)
        {
            for (int col = 0; col < w; col++) SetPixel(x + row, y + col, source.Pixels[(sy + row) * source.Width + sx + col]);
        }
    }

    /// <summary>A push button of Windows 3.1.</summary>
    public void Button(int x, int y, int w, int h, string text, bool pressed, bool isDefault, bool enabled)
    {
        // the black frame has no corners
        FillRect(x + 1, y, w - 2, h, Colors.Black);
        FillRect(x, y + 1, w, h - 2, Colors.Black);
        int b = isDefault ? 2 : 1;
        (x, y, w, h) = (x + b, y + b, w - 2 * b, h - 2 * b);
        FillRect(x, y, w, h, Colors.LightGray);
        if (pressed)
        {
            FillRect(x, y, w, 1, Colors.Gray);
            FillRect(x, y, 1, h, Colors.Gray);
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                FillRect(x + i, y + i, w - 2 * i, 1, Colors.White);
                FillRect(x + i, y + i, 1, h - 2 * i, Colors.White);
                FillRect(x + i, y + h - 1 - i, w - 2 * i, 1, Colors.Gray);
                FillRect(x + w - 1 - i, y + i, 1, h - 2 * i, Colors.Gray);
            }
        }
        int d = pressed ? 1 : 0;
        DrawText(x + d, y + d, w, h, text, BitmapFont.Bold, enabled ? Colors.Black : Colors.Gray);
    }
}
