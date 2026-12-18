namespace Jatek95.Dos;

/// <summary>How a Pascal record is laid out in a typed file.</summary>
public interface IRecordCodec<T>
{
    int Size { get; }
    void Encode(T value, Span<byte> output);
    T Decode(ReadOnlySpan<byte> bytes);
}

/// <summary>Pascal typed files ("file of T") with {$I-} error reporting through IOResult.</summary>
public sealed class TypedFile<T>(Machine m, IRecordCodec<T> codec)
{
    string name = "";
    byte[] data = [];
    int pos; // in records
    bool isOpen;

    public void Assign(string name) => this.name = name;

    public void Reset()
    {
        var d = m.Disk.Load(name);
        if (d is null) { m.SetIoError(2); return; } // file not found
        data = d;
        pos = 0;
        isOpen = true;
    }

    public void Rewrite()
    {
        data = [];
        pos = 0;
        isOpen = true;
        Flush();
    }

    public T Read()
    {
        int n = codec.Size;
        if (!isOpen) { m.SetIoError(103); return codec.Decode(new byte[n]); }
        if ((pos + 1) * n > data.Length) { m.SetIoError(100); return codec.Decode(new byte[n]); }
        var v = codec.Decode(data.AsSpan(pos * n, n));
        pos++;
        return v;
    }

    public void Write(T v)
    {
        if (!isOpen) { m.SetIoError(103); return; }
        int n = codec.Size;
        int end = (pos + 1) * n;
        if (end > data.Length) Array.Resize(ref data, end);
        var rec = data.AsSpan(pos * n, n);
        rec.Clear();
        codec.Encode(v, rec);
        pos++;
        Flush();
    }

    public void Seek(int n)
    {
        if (!isOpen) { m.SetIoError(103); return; }
        pos = n;
    }

    public int FileSize() => data.Length / codec.Size;

    public int FilePos() => pos;

    public bool Eof() => pos >= FileSize();

    public void Truncate()
    {
        if (!isOpen) { m.SetIoError(103); return; }
        data = data[..(pos * codec.Size)];
        Flush();
    }

    public void Close()
    {
        if (isOpen) Flush();
        isOpen = false;
    }

    void Flush() => m.Disk.Save(name, data);
}
