namespace Jatek95.Dos;

/// <summary>
/// The flood fill of the BGI drivers, step by step as in the machine code of HERC.BGI.
/// </summary>
/// <remarks>
/// It fills a row to the left and to the right, then looks for new places to fill in the rows
/// above and below. It knows what is filled already only from the pixels: a pixel that looks
/// like the fill pattern counts as filled. So with a dotted pattern the fill does not get
/// through gaps that are too narrow to have a dot in them, and the 3D maze relies on that: its
/// floor would run out into the walls and the ceiling otherwise.
/// </remarks>
sealed class FloodFiller(
    GraphScreen screen, int clipX1, int clipY1, int clipX2, int clipY2, Func<int, int, int> pattern, int border)
{
    readonly record struct Seed(int X, int Y, bool Up, bool EmptyRow);

    readonly Stack<Seed> seeds = new();
    int left, right; // the row that was filled last
    bool sawEmptyRow; // a row of the pattern without any dots

    public void Fill(int x, int y)
    {
        if (x < clipX1 || x > clipX2 || y < clipY1 || y > clipY2 || screen[x, y] == border) return;
        // The row before this one: a row that lies all beside it needs no look back.
        int prevY = y, prevLeft = 0, prevRight = clipX2;
        var seed = new Seed(x, y, Up: false, EmptyRow: false);
        for (;;)
        {
            y = seed.Y;
            FillRight(seed.X, y);
            FillLeft(seed.X, y);
            bool up = true, down = true;
            if (seed.EmptyRow)
            {
                (up, down) = (seed.Up, !seed.Up);
            }
            else if (!sawEmptyRow && left >= prevLeft && right <= prevRight)
            {
                if (y == prevY - 1) down = false;
                else if (y == prevY + 1) up = false;
            }
            if (up && y > clipY1) Look(y - 1, up: true);
            if (down && y < clipY2) Look(y + 1, up: false);
            (prevY, prevLeft, prevRight) = (y, left, right);
            if (!seeds.TryPop(out seed)) return;
        }
    }

    byte Pattern(int x, int y) => (byte)pattern(x, y);

    /// <summary>Are the 8 pixels of a byte of the video memory all empty?</summary>
    bool EmptyByte(int x, int y)
    {
        for (int i = 0; i < 8; i++)
            if (screen[x + i, y] != 0) return false;
        return true;
    }

    /// <summary>Are the 8 pixels of a byte just like the pattern?</summary>
    bool FilledByte(int x, int y)
    {
        for (int i = 0; i < 8; i++)
            if (screen[x + i, y] != Pattern(x + i, y)) return false;
        return true;
    }

    void FillByte(int x, int y)
    {
        for (int i = 0; i < 8; i++) screen[x + i, y] = Pattern(x + i, y);
    }

    void FillRight(int x, int y)
    {
        while (screen[x, y] != border)
        {
            screen[x, y] = Pattern(x, y);
            if (x >= clipX2) break;
            x++;
            if ((x & 7) != 0) continue;
            while (EmptyByte(x, y))
            {
                FillByte(x, y);
                if (x >= clipX2 - 7) break;
                x += 8;
            }
        }
        right = x - 1;
    }

    void FillLeft(int x, int y)
    {
        if (x != clipX1) x--;
        while (screen[x, y] != border)
        {
            screen[x, y] = Pattern(x, y);
            if (x == clipX1) break;
            x--;
            if ((x & 7) != 7) continue;
            while (EmptyByte(x - 7, y))
            {
                FillByte(x - 7, y);
                if (x < clipX1 + 8) break;
                x -= 8;
            }
        }
        left = x + 1;
    }

    /// <summary>Look for places to fill beside the last row, and remember the first pixel of each.</summary>
    void Look(int y, bool up)
    {
        bool emptyRow = true;
        for (int i = 0; i < 8; i++) emptyRow &= Pattern(i, y) == 0;
        bool found = false; // the place that x is in is remembered already
        bool flag = false;
        for (int x = left; ; x++)
        {
            if (x > left && (x & 7) == 0 && found)
                while (x < right - 8 && EmptyByte(x, y)) x += 8;
            if (screen[x, y] == border)
            {
                found = false;
            }
            else
            {
                bool toFill = true;
                if (emptyRow)
                {
                    flag = sawEmptyRow = true; // nothing can be told from the pixels
                }
                else
                {
                    while ((x & 7) == 0 && x <= right - 8 && FilledByte(x, y)) x += 8;
                    if (screen[x, y] == border) found = toFill = false;
                    else toFill = screen[x, y] != Pattern(x, y);
                }
                if (toFill && !found)
                {
                    found = true;
                    seeds.Push(new Seed(x, y, up, flag));
                }
            }
            if (x >= right) return;
        }
    }
}
