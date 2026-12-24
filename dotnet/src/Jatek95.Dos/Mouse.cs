namespace Jatek95.Dos;

public enum MouseAction { Move, Down, Up }

/// <summary>Something that the mouse did, at a pixel of the screen.</summary>
public readonly record struct MouseEvent(MouseAction Action, int X, int Y, bool Right);

/// <summary>The mouse, or a finger on a touch screen. Its events wait in a queue for programs that use it.</summary>
public sealed class Mouse
{
    /// <summary>Where the pointer is after it has left the screen.</summary>
    public const int Away = -1000;

    readonly Queue<MouseEvent> queue = new();
    MouseEvent? move; // only the last one of many moves counts

    /// <summary>Does the running program use the mouse?</summary>
    public bool Enabled
    {
        get;
        set
        {
            field = value;
            queue.Clear();
            move = null;
        }
    }

    public void Post(MouseEvent e)
    {
        if (!Enabled) return;
        if (e.Action == MouseAction.Move)
        {
            move = e;
            return;
        }
        if (move is MouseEvent m) queue.Enqueue(m);
        move = null;
        queue.Enqueue(e);
    }

    /// <summary>Take the next event, or null.</summary>
    public MouseEvent? Take()
    {
        if (queue.TryDequeue(out var e)) return e;
        var m = move;
        move = null;
        return m;
    }
}
