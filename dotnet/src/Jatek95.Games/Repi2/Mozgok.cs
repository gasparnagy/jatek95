using Jatek95.Dos;
using static Jatek95.Games.Repi2.RepiUnit;

namespace Jatek95.Games.Repi2;

// The objects of REPI.PAS, with their original names and inheritance. The original calls Mozg and
// UzenetNez statically (they are not virtual), so here they are hidden with "new" where a
// descendant has its own.

/// <summary>Everything that moves ("mozgó"): the base of all the objects of the game.</summary>
public abstract class Mozgo
{
    protected readonly TProgram Prg;

    public int X, Y;      // Az objektum x és y koordinátája
    protected int Dx, Dy; // Az objektum mozgása x és y irányban
    protected AdressTip Adr;
    protected bool El;
    protected int Energ;
    bool visible;

    protected Mozgo(TProgram prg, int mx, int my, byte tip, int mnum)
    {
        Prg = prg;
        Energ = 1;
        X = mx;
        Y = my;
        Adr = new(tip, (byte)mnum);
        El = true;
    }

    public void Done()
    {
        if (visible) Hide();
    }

    /// <summary>The picture moves one column to the left.</summary>
    public void Csokk()
    {
        if (X > 1) X--;
        else El = false;
    }

    /// <summary>Writes an address (its own, or nothing) to the places that the object covers.</summary>
    protected virtual void Kapcsol(AdressTip mit) => Prg.SetHatter(X, Y, mit);

    /// <summary>Kirakja az objektumot a háttérre.</summary>
    protected void Show()
    {
        Kapcsol(Adr);
        visible = true;
    }

    /// <summary>Leveszi az objektumot a háttérről.</summary>
    protected void Hide()
    {
        Kapcsol(Semmi);
        visible = false;
    }

    /// <summary>Kirajzolja az objektumot a screen-re.</summary>
    public virtual void Draw() { }

    /// <summary>Kezeli a beérkező parancsokat: any message costs one energy.</summary>
    public void UzenetNez(UzenetTip uzenet) => Energ--;

    public bool GetEl()
    {
        if (Energ <= 0) El = false;
        return El;
    }
}

/// <summary>Something that shoots.</summary>
public abstract class TLovo(TProgram prg, int mx, int my, byte tip, int mnum) : Mozgo(prg, mx, my, tip, mnum)
{
    protected bool Irany;
    protected int BTime;

    protected void UjGolyo(byte milyen, int mx, int my, bool mirany) => Prg.UjGolyo(milyen, mx, my, mirany);
}

/// <summary>An aeroplane, three characters wide.</summary>
public abstract class TRepulo(TProgram prg, int mx, int my, byte tip, int mnum) : TLovo(prg, mx, my, tip, mnum)
{
    protected const string Jobbra = "╥╙π", Balra = "╘╒Γ";

    protected string Alak = "";

    protected override void Kapcsol(AdressTip mit)
    {
        for (int i = 0; i <= 2; i++) Prg.SetHatter(X + i, Y, mit);
    }

    public override void Draw()
    {
        Prg.SetCol(Crt.LightGreen);
        Prg.KiIrXY(X, Y, Alak);
    }
}

/// <summary>The enemy ("támadó"): flies there and back, and shoots all the time.</summary>
public sealed class TTamado : TRepulo
{
    int count = 1;

    public TTamado(TProgram prg, int mx, int my, int mnum) : base(prg, mx, my, MgTamado, mnum)
    {
        Dx = 5;
        Irany = Bal;
        Energ = 10;
        Alak = Balra;
        BTime = 0;
        Show();
        Draw();
    }

    public void Mozg()
    {
        bool Falban() => Prg.MiVanAlatta(TeglaTip.Init(X, Y, X + 2, Y + 1)).Metszi(SFal);

        Hide();
        bool fal;
        if (Irany == Bal)
        {
            X--; Dx--;
            fal = Falban();
            if (fal) { X++; Dx++; }
        }
        else
        {
            X++; Dx++;
            fal = Falban();
            if (fal) { X--; Dx--; }
        }
        if (Dx >= 20 || Dx <= -20 || fal || X <= 1)
        {
            if (X <= 5) X = 2;
            count++;
            if (count == 5)
            {
                El = false;
                return;
            }
            Irany = !Irany;
            Alak = Irany ? Jobbra : Balra;
            Y++;
            if (Falban())
            {
                Y -= 2;
                if (Falban()) Y++;
            }
        }
        if (BTime == 0)
        {
            if (Irany == Bal) UjGolyo(MgTamadoBomb, X, Y, Irany);
            else UjGolyo(MgTamadoBomb, X + 2, Y, Irany);
        }
        if (BTime == 0) BTime = 2;
        else BTime--;
        Show();
        Draw();
    }
}

/// <summary>The plane of the player ("repi").</summary>
public sealed class TRepi : TRepulo
{
    static readonly ByteHalmaz Megallit = [.. SFal, MgDongi, MgFelLeAll, MgBalJobbAll];
    static readonly ByteHalmaz Karos = [MgECsokk, MgFelLeAll, MgBalJobbAll];
    static readonly ByteHalmaz Allat = [MgDenever, MgLeggomb];

    public int Elet, Energia, Pont;

    // "const nulnul:boolean=false" in Mozg: a typed constant keeps its value, so it stays true
    // after the first Mozg(0,0).
    bool nulnul;

    public TRepi(TProgram prg, int mx, int my) : base(prg, mx, my, MgRepi, 0)
    {
        Energia = 100;
        Elet = 10;
        Alak = Jobbra;
        Draw();
    }

    void ReDraw()
    {
        for (int i = X; i <= X + 2; i++) Prg.KepreIr(i, Y, Alak[i - X]);
    }

    /// <remarks>
    /// The original compares x twice ("(x=mx) and (x=mx)") and never y, so there is one shot
    /// at a time in a column, whatever its height.
    /// </remarks>
    bool VanBomb(int mx) => Prg.RepiBomb.Any(b => b is not null && b.X == mx);

    public void Mozg(int mdx, int mdy)
    {
        if (mdx == 0 && mdy == 0)
        {
            mdx = 1;
            nulnul = true;
        }
        Hide();
        int px = X + mdx;
        int py = Y + mdy;
        var alatta = Prg.MiVanAlatta(TeglaTip.Init(px, py, px + 2, py));
        if (alatta.Metszi(Megallit))
        {
            px = X;
            py = Y;
        }
        if (alatta.Metszi(Karos)) SetE(Energia - 2);
        if (alatta.Metszi(Allat)) SetE(Energia - 6);
        if (alatta.Contains(MgTamado)) EletVeszt();
        if (alatta.Contains(MgElet)) Elet = (byte)(Elet + 1);
        if (alatta.Contains(Mg10Pont)) SetP(Pont + 10);
        if (alatta.Contains(Mg50Pont))
        {
            SetE(Energia + 3);
            SetP(Pont + 50);
        }
        if (alatta.Contains(MgEnergia)) SetE(Energia + 6);
        for (int i = px; i <= px + 2; i++)
            if (Prg.Hatter.Also(py, i) != 0) Prg.UresScr.SetAlso(py, i, (byte)' ');
        if (px is >= 1 and <= 80) X = px;
        if (py is >= 1 and <= 21) Y = py;
        Show();
        if (!nulnul) ReDraw();
    }

    public void Lo()
    {
        if (!VanBomb(X + 3)) UjGolyo(MgRepiBomb, X + 3, Y, Jobb);
    }

    void EletVeszt()
    {
        Elet = (byte)(Elet - 1);
        if (Elet == 0) Prg.Vege = true;
        else Prg.UgrasLesz = true;
        SetE(100);
    }

    public void SetE(int newE)
    {
        if (newE <= 0)
        {
            EletVeszt();
            return;
        }
        Energia = Math.Min(newE, 100);
        Prg.EKiIr(Energia, true);
    }

    public void SetP(int newP)
    {
        if (newP < 0) return;
        Pont = Math.Min(newP, 999999);
        Prg.PKiIr(Pont, true);
    }

    public new void UzenetNez(UzenetTip uzenet)
    {
        switch (uzenet.Command)
        {
            case CmLoves:
                EletVeszt();
                break;
            case CmDongol:
                int my = Y;
                Mozg(0, 1);
                if (my == Y) EletVeszt();
                break;
            case CmMozgo:
                EletVeszt();
                break;
        }
    }
}

/// <summary>A gun in the wall ("lőállás").</summary>
public abstract class TLoallas(TProgram prg, int mx, int my, byte tip, int mnum) : TLovo(prg, mx, my, tip, mnum)
{
    protected char Alak;

    public override void Draw()
    {
        Prg.SetCol(Crt.Yellow);
        Prg.KiIrXY(X, Y, Alak.ToString());
    }
}

/// <summary>A gun that shoots to the left or to the right.</summary>
public sealed class TBalJobbAll : TLoallas
{
    public TBalJobbAll(TProgram prg, int mx, int my, int mnum, bool mirany) : base(prg, mx, my, MgBalJobbAll, mnum)
    {
        Irany = mirany;
        if (Irany == Bal)
        {
            Alak = '≈';
            Dx = -1;
        }
        else
        {
            Alak = '÷';
            Dx = 1;
            Energ = 10; // only this one; the left one keeps the 1 of Mozgo
        }
        Show();
        Draw();
    }

    public void Mozg()
    {
        if (BTime == 0) UjGolyo(MgBalJobb, X + Dx, Y, Irany);
        if (BTime == 0) BTime = 7;
        else BTime--;
        Draw();
    }
}

/// <summary>A gun that shoots up or down.</summary>
public sealed class TFelLeAll : TLoallas
{
    public TFelLeAll(TProgram prg, int mx, int my, int mnum, bool mirany) : base(prg, mx, my, MgFelLeAll, mnum)
    {
        Irany = mirany;
        (Alak, Dy) = Irany == Fel ? ('⌡', -1) : ('⌠', 1);
        Energ = 10;
        Show();
        Draw();
    }

    public void Mozg()
    {
        if (BTime == 0) UjGolyo(MgFelLe, X, Y + Dy, Irany);
        if (BTime == 0) BTime = 10;
        else BTime--;
        Draw();
    }
}

/// <summary>A shot.</summary>
public abstract class TBomba(TProgram prg, int mx, int my, byte tip, int mnum) : Mozgo(prg, mx, my, tip, mnum)
{
    static readonly ByteHalmaz Megall = [CmTargy, CmKilove, CmMozgo];
    static readonly ByteHalmaz Atrepul = [MgBalJobb, MgFelLe, MgDongi, MgRepiBomb, MgTamadoBomb];

    protected char BombaChar;
    protected bool Irany;
    protected byte AminAtment; // what was there before the shot: put back when it goes on

    public override void Draw()
    {
        Prg.SetCol(CFeher);
        if (X < 1 || X > 80 || Y < 1 || Y > 25) El = false;
        else Prg.KiIrXY(X, Y, BombaChar.ToString());
    }

    protected override void Kapcsol(AdressTip mit)
    {
        if (mit == Semmi)
        {
            mit = new(AminAtment, mit.Num);
        }
        else
        {
            byte tip = Prg.GetHatter(X, Y).Tip;
            AminAtment = Atrepul.Contains(tip) ? (byte)0 : tip;
        }
        Prg.SetHatter(X, Y, mit);
    }

    /// <summary>Tells the thing at the place of the shot that it is hit; the answer is its kind.</summary>
    protected byte Loves()
    {
        var uzenet = new UzenetTip { Kitol = Adr, Command = CmLoves, X = (byte)X, Y = (byte)Y };
        Prg.UzenetKezel(ref uzenet);
        if (Megall.Contains(uzenet.Command)) El = false;
        return uzenet.Command;
    }

    public void Mozg()
    {
        Hide();
        Y += Dy;
        byte command;
        if (Math.Abs(Dx) > 1)
        {
            int mx = X, mdx = Math.Sign(Dx);
            command = CmSemmi;
            while (X != mx + Dx && !Megall.Contains(command))
            {
                X += mdx;
                command = Loves();
            }
            // The place where it arrives gets the message twice.
            if (!Megall.Contains(command)) command = Loves();
        }
        else
        {
            X += Dx;
            command = Loves();
        }
        if (command == CmTargy) return;
        if (El) Show();
        Draw();
    }
}

/// <summary>A shot that flies to the left or to the right.</summary>
public sealed class TBalJobb : TBomba
{
    public TBalJobb(TProgram prg, int mx, int my, int mnum, bool mirany) : base(prg, mx, my, MgBalJobb, mnum)
    {
        Irany = mirany;
        (Dx, BombaChar) = Irany == Jobb ? (2, 'Ω') : (-1, 'δ');
        Show();
        Draw();
    }

    public new void Mozg()
    {
        base.Mozg();
        if (Irany == Jobb && X >= 80 || Irany == Bal && X <= 1) El = false;
    }
}

/// <summary>A shot that flies up or down.</summary>
public sealed class TFelLe : TBomba
{
    public TFelLe(TProgram prg, int mx, int my, int mnum, bool mirany) : base(prg, mx, my, MgFelLe, mnum)
    {
        Irany = mirany;
        (Dy, BombaChar) = Irany == Le ? (1, 'Φ') : (-1, 'Θ');
        Show();
        Draw();
    }

    public new void Mozg()
    {
        base.Mozg();
        if (Irany == Le && Y >= 21 || Irany == Fel && Y <= 1) El = false;
    }
}

/// <summary>A shot of the enemy.</summary>
public sealed class TTamadoBomb : TBomba
{
    public TTamadoBomb(TProgram prg, int mx, int my, int mnum, bool mirany) : base(prg, mx, my, MgTamadoBomb, mnum)
    {
        Irany = mirany;
        (Dx, BombaChar) = Irany == Jobb ? (2, 'τ') : (-2, 'µ');
        Show();
        Draw();
    }

    public new void Mozg()
    {
        base.Mozg();
        if (Irany == Jobb && X >= 80 || Irany == Bal && X <= 1) El = false;
    }
}

/// <summary>A shot of the player. It also collects the presents that it flies over.</summary>
public sealed class TRepiBomb : TBomba
{
    bool elso = true;

    public TRepiBomb(TProgram prg, int mx, int my, int mnum) : base(prg, mx, my, MgRepiBomb, mnum)
    {
        BombaChar = 'τ';
        Dx = 2;
        if (Loves() == CmTargy) return;
        Show();
        Draw();
    }

    protected override void Kapcsol(AdressTip mit)
    {
        if (mit == Semmi)
        {
            if (!SAji.Contains(AminAtment)) mit = new(AminAtment, mit.Num);
            else Prg.UresScr.SetAlso(Y, X, (byte)' ');
        }
        else
        {
            AminAtment = Prg.GetHatter(X, Y).Tip;
        }
        Prg.SetHatter(X, Y, mit);
    }

    public override void Draw()
    {
        Prg.SetCol(CFeher);
        Prg.KiIrXY(X, Y, BombaChar.ToString());
    }

    public new void Mozg()
    {
        if (!elso)
        {
            base.Mozg();
        }
        else
        {
            Dx = 0;
            base.Mozg();
            Dx = 2;
            elso = false;
        }
        if (X >= 80) El = false;
        var repi = Prg.Repi;
        switch (AminAtment)
        {
            case MgElet:
                repi.Elet = (byte)(repi.Elet + 1);
                break;
            case Mg10Pont:
                repi.SetP(repi.Pont + 10);
                break;
            case Mg50Pont:
                repi.SetE(repi.Energia + 3);
                repi.SetP(repi.Pont + 50);
                break;
            case MgEnergia:
                repi.SetE(repi.Energia + 6);
                break;
        }
    }
}

/// <summary>The crusher ("döngölő", "döngi"): goes down and up, and pushes down what is under it.</summary>
public sealed class TDongi : TBomba
{
    readonly int maxY;
    int yPos;

    public TDongi(TProgram prg, int mx, int my, int mnum) : base(prg, mx, my, MgDongi, mnum)
    {
        Irany = Le;
        yPos = Y + 1;
        for (int i = Y + 2; i <= 22; i++)
        {
            maxY = i;
            if (Prg.MiVanAlatta(TeglaTip.Init(X - 2, i, X + 2, i)).Metszi(SFal)) break;
        }
        maxY--;
        Energ = 15;
        Show();
        Draw();
    }

    protected override void Kapcsol(AdressTip mit)
    {
        for (int i = Y; i <= yPos - 1; i++) Prg.SetHatter(X, i, mit);
        for (int i = X - 2; i <= X + 2; i++) Prg.SetHatter(i, yPos, mit);
    }

    public override void Draw()
    {
        Prg.SetCol(Energ switch
        {
            >= 10 and <= 15 => CFeher,
            >= 5 and <= 9 => Crt.LightGray,
            _ => Crt.DarkGray,
        });
        Prg.KiIrXY(X, Y, "ε");
        for (int i = Y + 1; i <= yPos - 1; i++) Prg.KiIrXY(X, i, "φ");
        Prg.KiIrXY(X - 2, yPos, "╬╧╨╤∞");
    }

    public new void Mozg()
    {
        Hide();
        if (Irany == Le)
        {
            yPos++;
            if (yPos >= maxY) Irany = Fel;
        }
        else
        {
            yPos--;
            if (yPos <= Y + 1) Irany = Le;
        }
        if (Irany == Le || yPos >= maxY && Irany == Fel)
        {
            for (int i = X - 2; i <= X + 2; i++)
            {
                var uzenet = new UzenetTip { Command = CmDongol, Kitol = Adr, X = (byte)i, Y = (byte)yPos };
                Prg.UzenetKezel(ref uzenet);
            }
        }
        Show();
        Draw();
    }
}

/// <summary>The bat ("denevér").</summary>
public sealed class TDenever : Mozgo
{
    static readonly ByteHalmaz Szabad = [0, MgDenever];

    int irany;

    public TDenever(TProgram prg, int mx, int my, int mnum) : base(prg, mx, my, MgDenever, mnum)
    {
        irany = Prg.Random(4);
        Energ = 10;
        Show();
        Draw();
    }

    protected override void Kapcsol(AdressTip mit)
    {
        Prg.SetHatter(X, Y, mit);
        Prg.SetHatter(X + 2, Y, mit);
        if (irany is 0 or 1) Prg.SetHatter(X + 1, Y + 1, mit);
        else Prg.SetHatter(X + 1, Y, mit);
    }

    public override void Draw()
    {
        Prg.SetCol(Energ switch
        {
            >= 6 and <= 10 => Crt.Yellow,
            >= 3 and <= 5 => Crt.LightRed,
            _ => Crt.Red,
        });
        if (irany is 0 or 1)
        {
            Prg.KiIrXY(X, Y, "≡");
            Prg.KiIrXY(X + 2, Y, "±");
            Prg.KiIrXY(X + 1, Y + 1, "∩");
        }
        else
        {
            Prg.KiIrXY(X, Y, "≥");
            Prg.KiIrXY(X + 2, Y, "≤");
            Prg.KiIrXY(X + 1, Y, "∩");
        }
    }

    public void Mozg()
    {
        int mx, my, db = 0;
        ByteHalmaz alatt;
        do
        {
            db++;
            if (Prg.Random(10) == 0)
            {
                mx = X - 1 + Prg.Random(3);
                my = Y - 2 + Prg.Random(4);
            }
            else
            {
                mx = X;
                my = Y;
            }
            alatt = Prg.MiVanAlatta(TeglaTip.Init(mx, my, mx + 2, my + 1)).Plusz(MgDenever);
        } while (!(mx is <= 80 and >= 1 && my is <= 21 and >= 1 && alatt == Szabad || db >= 10));
        Hide();
        if (db >= 10)
        {
            Energ--;
        }
        else
        {
            X = mx;
            Y = my;
            irany = irany == 3 ? 0 : irany + 1;
        }
        Show();
        Draw();
    }
}

/// <summary>The balloon ("léggömb"). It only stands there.</summary>
public sealed class TLeggomb : Mozgo
{
    public TLeggomb(TProgram prg, int mx, int my, int mnum) : base(prg, mx, my, MgLeggomb, mnum)
    {
        Energ = 15;
        Show();
        Draw();
    }

    protected override void Kapcsol(AdressTip mit)
    {
        for (int i = X; i <= X + 5; i++) Prg.SetHatter(i, Y - 1, mit);
        for (int i = X; i <= X + 5; i++) Prg.SetHatter(i, Y, mit);
        for (int i = X; i <= X + 5; i++) Prg.SetHatter(i, Y + 1, mit);
        for (int i = X + 1; i <= X + 4; i++) Prg.SetHatter(i, Y + 2, mit);
        for (int i = X + 2; i <= X + 3; i++) Prg.SetHatter(i, Y + 3, mit);
    }

    public override void Draw()
    {
        Prg.SetCol(Crt.Yellow);
        Prg.KiIrXY(X, Y - 1, "╛╜╣╕╖╢");
        Prg.KiIrXY(X, Y, "╡ç»»«¬");
        Prg.KiIrXY(X, Y + 1, "⌐ªÑƒ₧Ű");
        Prg.KiIrXY(X + 1, Y + 2, "ÓÄîï");
        Prg.KiIrXY(X + 2, Y + 3, "èë");
    }

    public void Mozg()
    {
        Hide();
        Show();
        Draw();
    }
}
