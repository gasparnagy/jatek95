Uses WinTypes,WinProcs,OWindows,Strings;
const OsztalyNev = 'TORPEDO Window';
type TMyApp=object(TApplication)
       procedure InitMainWindow;virtual;
     end;
     PMyWindow=^TMyWindow;
     TMyWindow=object(TWindow)
       constructor Init(AParent:PWindowsObject;ATitle:PChar);
       destructor Done;virtual;
       function GetClassName:PChar;virtual;
       procedure Paint(PaintDC:HDC;var PaintInfo:TPaintStruct);virtual;
       function CanClose:Boolean;virtual;
       procedure WMLButtonUp(var Msg: TMessage); virtual wm_First+wm_LButtonUp;
     end;

Type TablaType=array[1..10,1..10] of integer;
     PontType=array[1..20,1..2] of Byte;
Const H:array[1..5] of byte=(2,3,3,4,5);
var Pl1,Pl2,T,TT,MT:TablaType;
    PSz,Metod:Byte;
    Pont:PontType;
    Sullyedt:array[1..5] of Boolean;
    Loves,Talalat,ElSully:array[1..2] of byte;
    fx,fy:byte;
Procedure Elhelyez;
  var i,mx,my,dx:byte;
      X,Y,X2,Y2:integer;
  Function JoHely(X1,Y1,X2,Y2:Integer):boolean;
    var mx,my:integer;
    begin
      JoHely:=False;
      if (X1<1) or (Y1<1) or (X2>10) or (Y2>10) then exit;
      For mx:=X1 to X2 do
        For my:=Y1 to Y2 do
        if Pl2[mx,my]<>0 then exit;
      JoHely:=True;
    end;
  begin
    for i:=5 downto 1 do
    begin
      repeat
        dx:=Random(2);
        X:=Random(10)+1;
        Y:=Random(10)+1;
        X2:=X;Y2:=Y;
        if Dx=1 then X:=Random(11-H[i])+1
                else Y:=Random(11-H[i])+1;
        if Dx=1 then X2:=X+H[i]-1
                else Y2:=Y+H[i]-1;
      until JoHely(X,Y,X2,Y2);
      for mx:=X to X2 do
        for my:=Y to Y2 do
          Pl2[mx,my]:=i;
    end;
{    Pl2[4,7]:=1;Pl2[5,7]:=1;
    For i:=3 to 5 do Pl2[i,6]:=2;
    For i:=3 to 5 do Pl2[i,5]:=3;
    For i:=3 to 6 do Pl2[i,4]:=4;
    For i:=2 to 6 do Pl2[i,3]:=5;}
  end;
Procedure UjGame;
  var i:byte;
  begin
    Loves[1]:=0;Loves[2]:=0;
    Talalat[1]:=0;Talalat[2]:=0;
    ElSully[1]:=0;ElSully[2]:=0;
    FillChar(Pl1,SizeOf(Pl1),#0);
    FillChar(Pl2,SizeOf(Pl2),#0);
    Elhelyez;
    FillChar(T,Sizeof(T),#0);

    fx:=0;fy:=0;
    For i:=1 to 5 do Sullyedt[i]:=false;
  end;
Function Jo(X1,Y1,X2,Y2:Integer):boolean;
  var mx,my,db:integer;
  begin
    if X1>X2 then begin
                      db:=X1;
                      X1:=X2;
                      X1:=db;
                    end;
      if Y1>Y2 then begin
                      db:=Y1;
                      Y1:=Y2;
                      Y1:=db;
                    end;
    Jo:=False;
    if (X1<1) or (Y1<1) or (X2>10) or (Y2>10) then exit;
    For mx:=X1 to X2 do
      For my:=Y1 to Y2 do
      if (Pl2[mx,my]=10) or (Pl2[mx,my]>20) then exit;
    db:=0;
    For mx:=X1 to X2 do
      For my:=Y1 to Y2 do
      if (Pl2[mx,my]<10) then inc(db);
    if db=0 then exit;
    Jo:=True;
  end;
Function TMax(TTT:TablaType):integer;
  var mx,my,mmax:integer;
  begin
    MMax:=0;
    For mx:=1 to 10 do
      For my:=1 to 10 do
      if TTT[mx,my]>MMax then MMax:=TTT[mx,my];
    TMax:=MMax;
  end;
Function Terkep(X,Y:byte):byte;
  var j,k,ii:integer;
  begin
    For j:=1 to 5 do
    if not Sullyedt[j]
    then begin
           For k:=X-h[j]+1 to X do
           If Jo(k,Y,k+h[j]-1,Y)
           then for ii:=k to k+h[j]-1 do inc(TT[ii,Y]);
           For k:=Y-h[j]+1 to Y do
           If Jo(X,k,X,k+h[j]-1)
           then for ii:=k to k+h[j]-1 do inc(TT[X,ii]);
         end;
    Terkep:=TMax(TT);
  end;
Procedure FelTerkepez;
  Var i,j,k,ii,X,Y,Modell:Integer;
      VanNemOsztott:Boolean;
      e:integer;
  Label Vissza;
  Function Osztott(X1,Y1,X2,Y2:Integer):boolean;
    var Van:Boolean;
        mx,my,mi:integer;
    begin
      if X1>X2 then begin
                      mi:=X1;
                      X1:=X2;
                      X1:=mi;
                    end;
      if Y1>Y2 then begin
                      mi:=Y1;
                      Y1:=Y2;
                      Y1:=mi;
                    end;
      Osztott:=True;
      If Modell=1
      then begin
             For mi:=1 to Psz do
               if not (((Pont[mi,1]>=X1)and(Pont[mi,1]<=X2))and((Pont[mi,2]>=Y1)and(Pont[mi,2]<=Y2))) and
                 (((X1=X2) and (Pont[mi,1]=X1))or((Y1=Y2) and (Pont[mi,2]=Y1)))
                 then exit;
             e:=2;
             For mi:=1 to Psz do
               if ((Pont[mi,1]>=X1)and(Pont[mi,1]<=X2))and((Pont[mi,2]>=Y1)and(Pont[mi,2]<=Y2))
               then inc(e,5);
             dec(e,5);
           end
      else begin
             For mi:=1 to Psz do
               if not (((Pont[mi,1]>=X1)and(Pont[mi,1]<=X2))and((Pont[mi,2]>=Y1)and(Pont[mi,2]<=Y2)))
               then exit;
           end;
      Osztott:=False;
    end;
  begin
    Modell:=0;
    Vissza:
    VanNemOsztott:=False;
    FillChar(T,Sizeof(T),#0);
    For i:=1 to PSz do
    begin
      X:=Pont[i,1];Y:=Pont[i,2];
      For j:=1 to 5 do
      if not Sullyedt[j]
      then begin
             For k:=X-h[j]+1 to X do
             If Jo(k,Y,k+h[j]-1,Y)
             then begin
                    if Osztott(k,Y,k+h[j]-1,Y)
                    then e:=1
                    else begin
                           if Modell=0 then e:=8;
                           VanNemOsztott:=True;
                         end;
                    for ii:=k to k+h[j]-1 do inc(T[ii,Y],e);
                  end;
             For k:=Y-h[j]+1 to Y do
             If Jo(X,k,X,k+h[j]-1)
             then begin
                    if Osztott(X,k,X,k+h[j]-1)
                    then e:=1
                    else begin
                           if Modell=0 then e:=8;
                           VanNemOsztott:=True;
                         end;
                    for ii:=k to k+h[j]-1 do inc(T[X,ii],e)
                  end;
           end;
    end;
    if (Modell=0) and (VanNemOsztott=FALSE) then begin
                                                   Modell:=1;
                                                   goto vissza;
                                                 end;
    For i:=1 to PSz do T[Pont[i,1],Pont[i,2]]:=-1;
  end;

Procedure Tippel(var X,Y:Byte);
  var JP:array[1..50,1..2] of byte;
      JPSz:byte;
      Max,mx,my:integer;
  begin
    Max:=TMax(T);
    JPSz:=0;
    For mx:=1 to 10 do
      For my:=1 to 10 do
      if T[mx,my]=Max
      then begin
             Inc(JPSz);
             JP[JPSz,1]:=mx;
             JP[JPSz,2]:=my;
           end;
    JPSz:=Random(JPSz)+1;
    X:=JP[JPSz,1];
    Y:=JP[JPSz,2];
  end;
Procedure JoLoves(var X,Y:Byte);
  var xx,yy:array[1..30] of byte;
      i,j:byte;
      Max:Integer;
  begin
    for i:=1 to 30 do repeat
                       xx[i]:=Random(10)+1;
                       yy[i]:=Random(10)+1;
                     until (Pl2[xx[i],yy[i]]<10)and(Terkep(xx[i],yy[i])>0);
    Max:=0;
    for i:=1 to 30 do
      If MT[xx[i],yy[i]]>Max then Max:=MT[xx[i],yy[i]];
    j:=0;
    For i:=1 to 30 do
    if MT[xx[i],yy[i]]=Max then Begin
                                  inc(j);
                                  xx[j]:=xx[i];
                                  yy[j]:=yy[i];
                                end;
    i:=Random(J)+1;
    X:=xx[i];
    Y:=yy[i];
  end;
Procedure GepLo(var X,Y:byte);
  Function Sullyed:boolean;
    var mi,mx,my,db:integer;
        Pot:PontType;
    begin
      Sullyed:=True;
      for mi:=1 to 5 do
      if not Sullyedt[mi]
      then begin
             db:=0;
             for mx:=1 to 10 do
               for my:=1 to 10 do
               if Pl2[mx,my]=mi+10 then inc(db);
             if Db=H[mi]
             then begin
                    for mx:=1 to 10 do
                      for my:=1 to 10 do
                      if Pl2[mx,my]=mi+10 then inc(Pl2[mx,my],10);
                    db:=0;
                    For mx:=1 to PSz do
                    if Pl2[Pont[mx,1],Pont[mx,2]]<20
                    then begin
                           inc(db);
                           Pot[db]:=Pont[mx];
                         end;
                    PSz:=db;
                    Pont:=Pot;
                    Sullyedt[mi]:=True;
                    exit;
                  end;
           end;
      Sullyed:=False;
    end;
  var i,j:byte;
  begin
    Inc(Loves[1]);
    Fillchar(TT,Sizeof(MT),#0);
    For i:=1 to 10 do
      for j:=1 to 10 do
      begin
        Fillchar(TT,Sizeof(TT),#0);
        Terkep(i,j);
        MT[i,j]:={tERKEP(I,J);}TT[i,j];
      end;
    if TMax(MT)=0 then exit;
    case Metod of
      0:Begin
          Repeat
            X:=Random(10)+1;
            Y:=Random(10)+1;
            If Loves[1]>10 then JoLoves(X,Y);
            if Loves[1]=1 then begin
                              x:=5;y:=5;
                            end;
          until (Pl2[X,Y]<10)and(Terkep(X,Y)>0);
          Inc(Pl2[X,Y],10);
          If Pl2[X,Y]<>10
          then Begin
                 Metod:=1;
                 Pont[1,1]:=X;Pont[1,2]:=Y;
                 PSz:=1;
               end;
        end;
      1:begin
          Felterkepez;
          Tippel(X,Y);
          Inc(Pl2[X,Y],10);
          If Pl2[X,Y]>10 then begin
                                inc(PSz);
                                Pont[PSz,1]:=X;
                                Pont[PSz,2]:=Y;
                              end;
          If Sullyed then MessageBeep(mb_Iconquestion);
          If Psz=0 then Metod:=0;
        end;
    end;
  end;

constructor TMyWindow.Init(AParent:PWindowsObject; ATitle:PChar);
  var i:byte;
  begin
    inherited init(AParent,ATitle);
    Attr.Style:= ws_OverlappedWindow - ws_ThickFrame-ws_maximizebox;
    Attr.W:=318;
    Attr.H:=446;
    UjGame;
  end;

destructor TMyWindow.Done;
  begin
    inherited Done;
  end;

function TMyWindow.GetClassName:PChar;
  begin
    GetClassName:=Osztalynev;
  end;

procedure TMyWindow.Paint(PaintDC:HDC; var PaintInfo:TPaintStruct);
  var s:string;
      ss:array[0..10] of char;
      mx,my:byte;
      OldBrush:HBrush;
      OldPen:HPen;
  begin
    OldBrush:=SelectObject(PaintDC,GetStockObject(LTGRAY_BRUSH));
    OldPen:=SelectObject(PaintDC,GetStockObject(NULL_PEN));
    Rectangle(PaintDC,0,0,Attr.W,Attr.H);
    SelectObject(PaintDC,OldBrush);
    SelectObject(PaintDC,OldPen);
    for mx:=1 to 10 do
      for my:=1 to 10 do
      begin
        Str(Pl2[mx,my],s);
        StrPCopy(ss,s);
        TextOut(PaintDC,mx*25,My*15,ss,strlen(ss));
      end;
    for mx:=1 to 10 do
      for my:=1 to 10 do
      begin
        Str(T[mx,my],s);
        StrPCopy(ss,s);
        TextOut(PaintDC,mx*25,My*15+170,ss,strlen(ss));
      end;
    if fx=0 then exit;
    TextOut(PaintDC,fx*25,fy*15,'X',1);
  end;

function TMyWindow.CanClose:Boolean;
  begin
    CanClose:=inherited Canclose;
  end;
procedure TMyWindow.WMLButtonUp(var Msg: TMessage);
  begin

    GepLo(fx,fy);

    InvalidateRect(hWindow,nil, TRUE);
    MessageBeep(0);
  end;

procedure TMyApp.InitMainWindow;
  begin
    MainWindow := new(PMyWindow,Init(nil,'TORPEDÓ'));
  end;

var MyApp:TMyApp;
begin
  randomize;
  MyApp.Init('TORPEDÓ');
  MyApp.Run;
  MyApp.Done;
end.

