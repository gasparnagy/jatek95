using System.Buffers.Binary;

namespace Jatek95.Games.Kimittud;

/// <summary>
/// COUNTLEJ.PAS ("country lejátszó", country player; orig/KIMITTUD, 1996): Gaspar's own player for the
/// 4-channel MOD music, COUNTRY.MOD.
/// </summary>
/// <remarks>
/// It works with only one sample at a time, in the timer interrupt. It knows the note and volume commands, but
/// not the slides and arpeggios, and it takes the loop points of the instruments for bytes, although they are
/// words. All of this is a part of how the game sounds, so it is kept.
/// </remarks>
public sealed class CountLej
{
    public const int HighQ = 5, GoodQ = 4, NormalQ = 3, LowQ = 2, LowestQ = 1;

    const int Shift = 256;
    const int NoSlide = 32767;
    const double CurSpeed = 4.6;

    // SetQuality: "how many samples a second", from the highest to the lowest. More than the timer
    // makes, so this is really the pitch of the music: a better quality plays it lower.
    static readonly int[] qualityHz = [0, 19000, 22000, 25000, 35000, 42000];

    /// <summary>1 while the music does not play.</summary>
    public bool Stopped { get; private set; } = true;
    public int ModVolumeMax { get; set; } = 10;
    public int MusicQuality { get; private set; }

    int playHz = 22000;

    /// <summary>An instrument: its sound, and the numbers in the file (in words).</summary>
    sealed record SampleType(sbyte[] Data, int Size, int Vol, int LStart, int LLength);

    /// <summary>"Channel".</summary>
    sealed class Csat(CountLej owner)
    {
        bool noLoop, played;
        int vol, vol2; // vol is vol2 between 0 and 64
        int ls, le;
        sbyte[]? p;
        int pos; // in 1/256 samples
        int step, csStart, csEnd;

        public int SampNo { get; set; }
        public int SlideTo { get; set; } = NoSlide;
        public int Vol => vol;

        public void Init()
        {
            (p, ls, le, pos, step) = (null, 0, 0, 0, 0);
            (played, noLoop) = (false, false);
            SlideTo = NoSlide;
        }

        public void Change(SampleType s, int hz)
        {
            p = s.Data;
            ls = s.LStart * Shift;
            le = (s.LLength + s.LStart) * Shift;
            pos = 0;
            played = false;
            csStart = 0;
            csEnd = s.Size * Shift * 2;
            SlideTo = NoSlide;
            step = Round((double)Shift * hz / owner.playHz);
            noLoop = false;
        }

        public void SetVol(int nVol)
        {
            vol2 = nVol;
            vol = Math.Clamp(vol2, 0, 64);
        }

        public void SetPos(int o) => pos = (o * 256 & 0xffff) << 8;

        /// <summary>The volume changes only at the next row, at once.</summary>
        public void VolSlide(int o) =>
            SlideTo = o == 0 ? NoSlide : o > 15 ? vol2 + o / 16 * 5 : vol2 - o * 5;

        public int Next()
        {
            pos += step;
            if (pos >= csEnd)
            {
                if (!played)
                {
                    played = true;
                    (csStart, csEnd) = (ls, le);
                    if (le - ls < 4) noLoop = true;
                }
                pos = csStart;
            }
            int poss = pos >> 8 & 0xffff;
            return noLoop || p is null || poss >= p.Length ? 0 : p[poss];
        }
    }

    readonly int ordN;
    readonly byte[] orders;
    readonly byte[] patterns; // 1024 bytes each: 64 rows of 4 channels of 4 bytes
    readonly SampleType[] sample = new SampleType[32]; // [1..31]; 0 is a note without an instrument
    readonly int[] hang = new int[1001]; // frequency for the period of a note
    readonly Csat[] channels;

    int wait, count;
    int rOrder, rRow; // both from 1
    int beepOut;
    int tempo;

    /// <summary>InitModFile.</summary>
    public CountLej(byte[] file)
    {
        const int OrdBegin = 950, PattBegin = 1084;
        ordN = file[OrdBegin];
        orders = file[(OrdBegin + 2)..(OrdBegin + 130)];
        int patN = orders.Take(ordN).Max() + 1;
        patterns = file[PattBegin..(PattBegin + patN * 1024)];
        int Word(int at) => BinaryPrimitives.ReadUInt16BigEndian(file.AsSpan(at));
        int Size(int b) => Word(20 + (b - 1) * 30 + 22);
        int from = file.Length - Enumerable.Range(1, 31).Sum(b => Size(b) * 2); // the sounds are at the end
        sample[0] = new SampleType([], 0, 0, 0, 0);
        for (int b = 1; b <= 31; b++)
        {
            int at = 20 + (b - 1) * 30, len = Size(b) * 2;
            var data = Array.ConvertAll(file[from..(from + len)], v => (sbyte)v);
            sample[b] = new SampleType(data, Size(b), Word(at + 24), Word(at + 26), Word(at + 28));
            from += len;
        }
        for (int q = 3; q <= 1000; q++) hang[q] = Round((3557098.32 / q - 0.91) * 4);
        channels = [.. Enumerable.Range(0, 4).Select(_ => new Csat(this))];
    }

    static int Round(double v) => (int)Math.Round(v, MidpointRounding.AwayFromZero);

    void SWait() => wait = Round(1 / CurSpeed * tempo * 1000);

    void NextRow()
    {
        count = 1;
        if (rRow > 64)
        {
            rRow = 1;
            rOrder++;
        }
        if (rOrder > ordN) Stopped = true; // the end; this row still comes, from the unused part of the order list
        int rPattern = orders[Math.Min(rOrder, orders.Length) - 1];
        int row = rPattern * 1024 + (rRow - 1) * 16;
        bool okIncRRow = true;
        for (int b = 0; b < 4; b++)
        {
            var ch = channels[b];
            if (ch.SlideTo != NoSlide)
            {
                ch.SetVol(ch.SlideTo);
                ch.SlideTo = NoSlide;
            }
            int at = row + b * 4;
            int w = (patterns[at] & 15) << 8 | patterns[at + 1];
            int s = patterns[at] & 16 | patterns[at + 2] >> 4;
            int c = patterns[at + 2] & 15, o = patterns[at + 3];
            bool newSample = s != 0;
            if (!newSample) s = ch.SampNo;
            if (w != 0)
            {
                ch.Change(sample[s], hang[w]);
                if (newSample) ch.SetVol(sample[s].Vol);
                ch.SampNo = s;
            }
            switch (c)
            {
                case 9: ch.SetPos(o); break;
                case 10: ch.VolSlide(o); break;
                case 11:
                    rOrder = o;
                    rRow = 1;
                    okIncRRow = false;
                    break;
                case 12: ch.SetVol(o); break;
                case 13:
                    rOrder++;
                    rRow = 1;
                    okIncRRow = false;
                    break;
                case 15:
                    tempo = o;
                    SWait();
                    break;
            }
        }
        if (okIncRRow) rRow++;
    }

    void Beep()
    {
        beepOut = 0;
        foreach (var ch in channels) beepOut += ch.Next() * ch.Vol;
        beepOut = beepOut * ModVolumeMax / 4096 + 128;
    }

    public void Play()
    {
        tempo = 6;
        rOrder = 1;
        rRow = 1;
        count = 1;
        SWait();
        foreach (var ch in channels) ch.Init();
        Stopped = false;
    }

    /// <summary>The next sample. When the music ends, it starts again.</summary>
    public byte GetNextSound()
    {
        if (Stopped) return 0;
        if (count > wait) NextRow();
        else Beep();
        if (beepOut > 255) beepOut = 255;
        byte sound = (byte)beepOut;
        count++;
        if (Stopped) Play();
        return sound;
    }

    public void IncVolume()
    {
        if (ModVolumeMax < 50) ModVolumeMax++;
    }

    public void DecVolume()
    {
        if (ModVolumeMax > 0) ModVolumeMax--;
    }

    public void Mute() => Stopped = !Stopped;

    public void Stop() => Stopped = true;

    public void SetQuality(int b)
    {
        if (b is >= LowestQ and <= HighQ) playHz = qualityHz[b];
        MusicQuality = b;
    }

    public void IncQuality()
    {
        if (MusicQuality < 5) SetQuality(MusicQuality + 1);
    }

    public void DecQuality()
    {
        if (MusicQuality > 1) SetQuality(MusicQuality - 1);
    }
}
