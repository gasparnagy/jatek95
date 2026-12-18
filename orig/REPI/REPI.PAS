{ $DEFINE KEYINT}
uses repiunit,crt,ems,zene
{$IFDEF KEYINT}
     ,keyint
{$ENDIF};
type Tprogram=object
                screen,uresscr:screentip;
                hatter:hattertip;
                palette:byte;
                vege,Mozg,UgrasLesz:boolean;
                f:FileTip;
                KeretTomb:^TombTip;
                Kezelo:word;
                EMSPos,EMSVeg,FPos:longint;
                o:real;
                constructor init;
                destructor done;
                procedure csusztat;
                procedure run;
                procedure mukodtet;
                procedure torol;
                procedure megsemmisit;
                procedure kinyir;
                procedure repimukodtet;
                procedure MiVanAlatta(Tegla:Teglatip;var Alatta:Bytehalmaz);
                procedure SetHatter(x,y:shortint;mi:adresstip);
                procedure Gethatter(x,y:shortint;var mi:adresstip);
                procedure KiIrXY(x,y:shortint;s:string);
                procedure EKiIr(e:byte;hova:boolean);
                procedure PKiIr(p:longint;hova:boolean);
                procedure ElKiIr(e:byte;hova:boolean);
                procedure uzenetkuld(kinek,kitol:adresstip;command:byte);
                procedure uzenetkezel(var uzenet:uzenettip);
                procedure kulsouzenet;
                procedure setcol(col:byte);
                procedure setbk(col:byte);
                function getpal:byte;
                procedure Uj(Mx,My,Milyet:byte;Irany:Boolean;var Adr:AdressTip);
                procedure Felismer(Mx:byte;var Data:OszlopTip);
                Procedure EMSTolt(Position:longint);
                Procedure Ugras(Position:longint);
                procedure MSeek(Position:Longint);
                Procedure EMSBeolvas(Var Oszlop:OszlopTip);
                Procedure Beolvas(Var Oszlop:OszlopTip);
              end;

     mozgo=object
               x,y:shortint;       { Az objektum x Çs y koordin†t†ja }
               dx,dy:shortint;     { Az ojektum mozg†sa x Çs y ir†nyban }
               adr:adresstip;
               el:boolean;
               Energ:shortint;
               visible:boolean;
               constructor init(mx,my:shortint;mnum:byte);
               destructor done;
               procedure csokk;    { Az eltol†st biztos°t¢ met¢dus }
               procedure Kapcsol(mit:adresstip);virtual;
               procedure show;     { Kirakja az objektumot a h†ttÇrre }
               procedure hide;     { Leveszi az objektumot a h†ttÇrrìl }
               procedure draw;virtual;
                                   { Kirajzolja az objektumot a screen-re }
               procedure mozg;     { A mozg†st biztos°t¢ met¢dus }
               procedure uzenetNez(uzenet:uzenettip);
                                   { Kezeli a beÇrkezì parancsokat }
               function getEl:boolean;
               Procedure HaljMeg;
             end;

     TLovo=object(mozgo)
             irany:boolean;
             BTime:Shortint;
             procedure UjGolyo(Milyen:byte;mx,my:shortint;mirany:boolean);
           end;

     TRepulo=object(TLovo)
               alak:string[3];
               procedure kapcsol(mit:adresstip);virtual;
               procedure draw;virtual;
             end;

     TRepi=object(TRepulo)
             elet:byte;
             Energia:byte;
             Pont:longint;
             constructor init(mx,my:shortint;mnum:byte);
             procedure EletVeszt;
             procedure SetE(NewE:ShortInt);
             Procedure SetP(NewP:Longint);
             procedure UzenetNez(uzenet:uzenettip);
             procedure ReDraw;
             function VanBomb(mx,my:integer):boolean;
             procedure mozg(mdx,mdy:shortint);
             procedure Lo;
           end;

     TTamado=object(TRepulo)
               count:byte;
               constructor init(mx,my:shortint;mnum:byte);
               function VanBomb(mx,my:integer):boolean;
               procedure mozg;
             end;

     TLoallas=object(TLovo)
                alak:char;
                kilo:boolean;
                procedure draw;virtual;
              end;

     TBalJobbAll=object(TLoallas)
                   constructor init(mx,my:shortint;mnum:byte;mirany:boolean);
                   procedure mozg;
                 end;

     TFelLeAll=object(TLoallas)
                 constructor init(mx,my:shortint;mnum:byte;mirany:boolean);
                 procedure mozg;
               end;

     TBomba=object(mozgo)
              BombaChar:char;
              irany:boolean;
              AminAtment:byte;
              procedure draw;virtual;
              procedure Kapcsol(mit:adresstip);virtual;
              procedure mozg;
            end;

     TBalJobb=object(TBomba)
                procedure mozg;
                constructor init(mx,my:shortint;mnum:byte;mirany:boolean);
              end;

     TFelLe=object(TBomba)
              constructor init(mx,my:shortint;mnum:byte;mirany:boolean);
              procedure mozg;
            end;

     TTamadoBomb=object(TBomba)
                   constructor init(mx,my:shortint;mnum:byte;mirany:boolean);
                   procedure mozg;
                 end;

     TRepiBomb=object(TBomba)
                 Elso:boolean;
                 constructor init(mx,my:shortint;mnum:byte);
                 procedure draw;virtual;
                 procedure Kapcsol(mit:adresstip);virtual;
                 procedure mozg;
               end;

     TDongi=object(TBomba)
              maxY:byte;
              Ypos:byte;
              constructor init(mx,my:shortint;mnum:byte);
              procedure Kapcsol(mit:adresstip);virtual;
              procedure draw;virtual;
              procedure mozg;
            end;

     TDenever=object(mozgo)
                irany:byte;
                constructor init(mx,my:shortint;mnum:byte);
                procedure Kapcsol(mit:adresstip);virtual;
                procedure draw;virtual;
                procedure mozg;
              end;

     TLeggomb=object(mozgo)
                constructor init(mx,my:shortint;mnum:byte);
                procedure Kapcsol(mit:adresstip);virtual;
                procedure draw;virtual;
                procedure mozg;
              end;



var prg       :Tprogram;
    Repi      :TRepi;
    Tamado    :array[1..maxTamado] of ^TTamado;
    Denever   :array[1..maxDenever] of ^TDenever;
    BalJobb   :array[1..maxBalJobb] of ^TBalJobb;
    FelLe     :array[1..maxFelLe] of ^TFelLe;
    TamadoBomb:array[1..maxTamadoBomb] of ^TTamadoBomb;
    RepiBomb  :array[1..maxRepiBomb] of ^TRepiBomb;
    Dongi     :array[1..maxDongi] of ^TDongi;
    BalJobbAll:array[1..maxBalJobbAll] of ^TBalJobbAll;
    FelLeAll  :array[1..maxFelLeAll] of ^TFelLeAll;
    LegGomb   :array[1..maxLegGomb] of ^TLegGomb;

function ShiftDown:boolean;
  begin
    {$IFDEF KEYINT}
    ShiftDown:=key[ctrl]{ or key[shRight]};
    {$ELSE}
    ShiftDown:=repiunit.ShiftDown;
    {$ENDIF}
  end;

{  TProgram   }

constructor TProgram.init;
  var x,y:shortint;
{}      fal:adresstip;
  begin
    {$IFDEF KEYINT}
    initkey;
    {$ENDIF}
{}  Assign(f,'teszt.kep');
    Reset(f);
    VanEMS:=EMSJelen;
    VanEMS:=FALsE;
    if VanEMS and (EMSSzabad<=0)then VanEMS:=false;
    if VanEMS
    then begin
           MaxLap:=EMSSzabad;
           if MaxLap*maxOszlopInLap>FileSize(f)+1 then Maxlap:=(FileSize(f)+1)div maxOszlopInLap+1;
           EMSFoglal(Kezelo,MaxLap);
           if EMSOK<>0 then VanEMS:=False
                       else KeretTomb:=Ptr(EMSKeretCim,0);
         end;
    Palette:=kep[1,1].at;
    Screen:=kep;
    UresScr:=kep;
    for x:=-5 to 85 do
      for y:=1 to 25 do hatter[y,x]:=semmi;
    o:=100/(20*2);
    Ugras(0);
    vege:=false;
    repi.init(5,20,1);
    mozg:=true;
  end;
destructor TProgram.done;
  var i:integer;
  begin
    for i:=1 to maxTamado do if (Tamado[i]<>nil) then dispose(Tamado[i],done);
    for i:=1 to maxDenever do if (Denever[i]<>nil) then dispose(Denever[i],done);
    for i:=1 to maxBalJobb do if (BalJobb[i]<>nil) then dispose(BalJobb[i],done);
    for i:=1 to maxFelLe do if (FelLe[i]<>nil) then dispose(FelLe[i],done);
    for i:=1 to maxTamadoBomb do if (TamadoBomb[i]<>nil) then dispose(TamadoBomb[i],done);
    for i:=1 to maxRepiBomb do if (RepiBomb[i]<>nil) then dispose(RepiBomb[i],done);
    for i:=1 to maxDongi do if (Dongi[i]<>nil) then dispose(Dongi[i],done);
    for i:=1 to maxBalJobbAll do if (BalJobbAll[i]<>nil) then Dispose(BalJobbAll[i],done);
    for i:=1 to maxFelLeAll do if (FelLeAll[i]<>nil) then Dispose(FelLeAll[i],done);
    for i:=1 to maxLegGomb do if (LegGomb[i]<>nil) then Dispose(LegGomb[i],done);
    if VanEMS then EMSFelszabadit(Kezelo);
    oraall;
    cursoron;
    close(f);
    {$IFDEF KEYINT}
    ENDKEY;
    {$ENDIF}
    visszair;
    textcolor(lightgray);
    textbackground(0);
    clrscr;
    writeln('Bye Bye !');
  end;
procedure TProgram.csusztat;
  var i,j:word;
      Data:OszlopTip;
  begin
    for i:=1 to maxTamado do if (Tamado[i]<>nil) then Tamado[i]^.Csokk;
    for i:=1 to maxDenever do if (Denever[i]<>nil) then Denever[i]^.Csokk;
    for i:=1 to maxBalJobb do if (BalJobb[i]<>nil) then BalJobb[i]^.Csokk;
    for i:=1 to maxFelLe do if (FelLe[i]<>nil) then FelLe[i]^.Csokk;
    for i:=1 to maxTamadoBomb do if (TamadoBomb[i]<>nil) then TamadoBomb[i]^.Csokk;
    for i:=1 to maxRepiBomb do if (RepiBomb[i]<>nil) then RepiBomb[i]^.Csokk;
    for i:=1 to maxDongi do if (Dongi[i]<>nil) then Dongi[i]^.Csokk;
    for i:=1 to maxBalJobbAll do if (BalJobbAll[i]<>nil) then BalJobbAll[i]^.Csokk;
    for i:=1 to maxFelLeAll do if (FelLeAll[i]<>nil) then FelLeAll[i]^.Csokk;
    for i:=1 to maxLegGomb do if (LegGomb[i]<>nil) then LegGomb[i]^.Csokk;
    Repi.Csokk;
    Beolvas(Data);
    for i:=1 to 79 do
      for j:=1 to 21 do Hatter[j,i]:=Hatter[j,i+1];
    for i:=1 to 79 do
      for j:=1 to 21 do UresScr[j,i]:=UresScr[j,i+1];
    Felismer(80,Data);
    for i:=1 to 21 do UresScr[i,80].ch:=Data[i];
  end;
procedure TProgram.run;
{}  var x,y,i:integer;
  begin
    repeat
      mozg:=not mozg;
      torol;
      Screen:=UresScr;
      for i:=1 to maxRepiBomb do if (RepiBomb[i]<>nil) then RepiBomb[i]^.Mozg;
      for i:=1 to maxTamadoBomb do if (TamadoBomb[i]<>nil) then TamadoBomb[i]^.Mozg;
      for i:=1 to maxBalJobb do if (BalJobb[i]<>nil) then BalJobb[i]^.Mozg;
      for i:=1 to maxFelLe do if (FelLe[i]<>nil) then FelLe[i]^.Mozg;
      for i:=1 to maxTamado do if (Tamado[i]<>nil) then Tamado[i]^.Mozg;
      for i:=1 to maxDenever do if (Denever[i]<>nil) then Denever[i]^.Mozg;
      for i:=1 to maxDongi do if (Dongi[i]<>nil) then Dongi[i]^.Mozg;
      for i:=1 to maxBalJobbAll do if (BalJobbAll[i]<>nil) then BalJobbAll[i]^.Mozg;
      for i:=1 to maxFelLeAll do if (FelLeAll[i]<>nil) then FelLeAll[i]^.Mozg;
      for i:=1 to maxLegGomb do if (LegGomb[i]<>nil) then LegGomb[i]^.Mozg;
      Repi.Draw;
      mukodtet;
      if mem[0:$417] and $10<>0 then
      for y:=1 to 21 do
      for x:=1 to 80 do begin
                          SetCol(hatter[y,x].tip div 10+Yellow);
                          if Hatter[y,x].tip=0
                          then kiirxy(x,y,' ')
                          else kiirxy(x,y,str(hatter[y,x].tip mod 10));
                        end;
      EKiIr(Repi.Energia,false);
      PKiIr(Repi.Pont,false);
      ElKiIr(Repi.Elet,false);
      kep:=screen;
      if mozg then csusztat;
      repimukodtet;
      if UgrasLesz then begin
                          if prg.Fpos>150 then prg.ugras(prg.Fpos-150)
                                          else prg.ugras(0);
                          write(#7);
                        end;
      kinyir;
    until vege;
  end;
procedure TProgram.mukodtet;
  begin
  end;
procedure TProgram.torol;
  begin
  end;
procedure TProgram.MegSemmisit;
  var i:byte;
  begin
    for i:=1 to maxTamado do if (Tamado[i]<>nil)
    then begin
           dispose(Tamado[i],done);
           Tamado[i]:=nil;
         end;
    for i:=1 to maxDenever do if (Denever[i]<>nil)
    then begin
           dispose(Denever[i],done);
           Denever[i]:=nil;
         end;
    for i:=1 to maxBalJobb do if (BalJobb[i]<>nil)
    then begin
           dispose(BalJobb[i],done);
           BalJobb[i]:=nil;
         end;
    for i:=1 to maxFelLe do if (FelLe[i]<>nil)
    then begin
           dispose(FelLe[i],done);
           FelLe[i]:=nil;
         end;
    for i:=1 to maxTamadoBomb do if (TamadoBomb[i]<>nil)
    then begin
           dispose(TamadoBomb[i],done);
           TamadoBomb[i]:=nil;
         end;
    for i:=1 to maxRepiBomb do if (RepiBomb[i]<>nil)
    then begin
           dispose(RepiBomb[i],done);
           RepiBomb[i]:=nil;
         end;
    for i:=1 to maxDongi do if (Dongi[i]<>nil)
    then begin
           dispose(Dongi[i],done);
           Dongi[i]:=nil;
         end;
    for i:=1 to maxBalJobbAll do if (BalJobbAll[i]<>nil)
    then begin
           Dispose(BalJobbAll[i],done);
           BalJobbAll[i]:=nil;
         end;
    for i:=1 to maxFelLeAll do if (FelLeAll[i]<>nil)
    then begin
           Dispose(FelLeAll[i],done);
           FelLeAll[i]:=nil;
         end;
    for i:=1 to maxLegGomb do if (LegGomb[i]<>nil)
    then begin
           Dispose(LegGomb[i],done);
           LegGomb[i]:=nil;
         end;
  end;
procedure TProgram.kinyir;
  var i:byte;
  begin
    for i:=1 to maxTamado do if (Tamado[i]<>nil)and(Tamado[i]^.GetEl=false)
    then begin
           dispose(Tamado[i],done);
           Tamado[i]:=nil;
         end;
    for i:=1 to maxDenever do if (Denever[i]<>nil)and(Denever[i]^.GetEl=false)
    then begin
           dispose(Denever[i],done);
           Denever[i]:=nil;
         end;
    for i:=1 to maxBalJobb do if (BalJobb[i]<>nil)and(BalJobb[i]^.GetEl=false)
    then begin
           dispose(BalJobb[i],done);
           BalJobb[i]:=nil;
         end;
    for i:=1 to maxFelLe do if (FelLe[i]<>nil)and(FelLe[i]^.GetEl=false)
    then begin
           dispose(FelLe[i],done);
           FelLe[i]:=nil;
         end;
    for i:=1 to maxTamadoBomb do if (TamadoBomb[i]<>nil)and(TamadoBomb[i]^.GetEl=false)
    then begin
           dispose(TamadoBomb[i],done);
           TamadoBomb[i]:=nil;
         end;
    for i:=1 to maxRepiBomb do if (RepiBomb[i]<>nil)and(RepiBomb[i]^.GetEl=false)
    then begin
           dispose(RepiBomb[i],done);
           RepiBomb[i]:=nil;
         end;
    for i:=1 to maxDongi do if (Dongi[i]<>nil)and(Dongi[i]^.GetEl=false)
    then begin
           dispose(Dongi[i],done);
           Dongi[i]:=nil;
         end;
    for i:=1 to maxBalJobbAll do if (BalJobbAll[i]<>nil)and(BalJobbAll[i]^.GetEl=false)
    then begin
           Dispose(BalJobbAll[i],done);
           BalJobbAll[i]:=nil;
         end;
    for i:=1 to maxFelLeAll do if (FelLeAll[i]<>nil)and(FelLeAll[i]^.GetEl=false)
    then begin
           Dispose(FelLeAll[i],done);
           FelLeAll[i]:=nil;
         end;
    for i:=1 to maxLegGomb do if (LegGomb[i]<>nil)and(LegGomb[i]^.GetEl=false)
    then begin
           Dispose(LegGomb[i],done);
           LegGomb[i]:=nil;
         end;
  end;
procedure TProgram.repimukodtet;
  var i:byte;
  begin
    stopperind;
    if Mozg then Repi.Mozg(0,0);
{    if Mozg then }
    i:=100;
    repeat
      if ShiftDown then Repi.Lo;
      if time<>i then
      begin
        kulsouzenet;
        i:=time;
      end;
    until time>=maxtime;
  end;
procedure TProgram.MiVanAlatta(Tegla:Teglatip;var Alatta:Bytehalmaz);
  var x,y:byte;
  begin
    Alatta:=[];
    with tegla do
    begin
      for x:=x1 to x2 do
        for y:=y1 to y2 do Alatta:=Alatta+[Hatter[y,x].tip];
    end;
  end;
procedure TProgram.SetHatter(x,y:shortint;mi:adresstip);
  begin
    if (x in [1..85]) and (y in [1..25]) then
    hatter[y,x]:=mi;
  end;
procedure TProgram.Gethatter(x,y:shortint;var mi:adresstip);
  begin
    mi:=hatter[y,x];
  end;
procedure TProgram.kiirxy(x,y:shortint;s:string);
  var i:integer;
  begin
    for i:=x to length(s)+x-1 do
      if (i>0)and(i<81) then begin
                               screen[y,i].ch:=s[i-x+1];
                               screen[y,i].at:=getpal;
{                               gotoxy(i,y);write(s[i-x+1]);}
                             end;
  end;
procedure TProgram.EKiIr(e:byte;hova:boolean);
  const teljes:string='€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€€';
  var h,i:byte;
      s:string[20];
  begin
    h:=round(e/o);
    s:=copy(teljes,1,h div 2);
    case h mod 2 of
      0:;
      1:s:=s+'›';
    end;
    s:=s+'                                      ';
    setcol(cVPiros);
    SetBk(cpiros);
    if hova
    then
      begin
        for i:=1 to 0+length(s) do
          if (i>0)and(i<81) then begin
                                   kep[24,i].ch:=s[i];
                                   kep[24,i].at:=Prg.getpal;
                                 end;
      end
    else kiirxy(1,24,s);
    SetBk(cKek);
  end;
procedure TProgram.PKiIr(p:longint;hova:boolean);
  var s:string[6];
      b,i:byte;
  begin
    system.str(p:6,s);
    for b:=1 to 6 do if s[b]=' ' then s[b]:='0';
    SetCol(cSarga);
    SetBk(cFekete);
    if hova
    then
      begin
        for i:=31 to 30+length(s) do
          if (i>0)and(i<81) then begin
                                   kep[24,i].ch:=s[i-30];
                                   kep[24,i].at:=Prg.getpal;
                                 end;
      end
    else kiirxy(31,24,s);
    SetBk(cKek);
  end;
procedure TProgram.ElKiIr(e:byte;hova:boolean);
  var s1,s2:string;
      b,i:byte;
  begin
    s1:='“”„';
    s2:='';
    for b:=1 to e do s2:=s2+'à ';
    SetBk(cFekete);
    SetCol(cTurkiz);
    if hova
    then
      begin
        for i:=51 to 50+length(s1) do
          if (i>0)and(i<81) then begin
                                   kep[24,i].ch:=s1[i-50];
                                   kep[24,i].at:=Prg.getpal;
                                 end;
      end
    else kiirxy(51,24,s1);
    if e=1
    then SetCol(cVTurkiz+cVillog)
    else SetCol(cVTurkiz);
    if hova
    then
      begin
        for i:=55 to 54+length(s2) do
          if (i>0)and(i<81) then begin
                                   kep[24,i].ch:=s2[i-54];
                                   kep[24,i].at:=Prg.getpal;
                                 end;
      end
    else kiirxy(55,24,s2);
    SetBk(cKek);
  end;
procedure TProgram.uzenetkuld(kinek,kitol:adresstip;command:byte);
  var uzenet:uzenettip;
  begin
    Uzenet.Command:=Command;
    Uzenet.Kitol:=Kitol;
    case kinek.tip of
      mgLeggomb   :if Leggomb[Kinek.Num]<>nil then Leggomb[Kinek.Num]^.UzenetNez(Uzenet);
      mgDenever   :if Denever[Kinek.Num]<>nil then Denever[Kinek.Num]^.UzenetNez(Uzenet);
      mgBalJobb   :if BalJobb[Kinek.Num]<>nil then BalJobb[Kinek.Num]^.UzenetNez(Uzenet);
      mgFelLe     :if FelLe[Kinek.Num]<>nil then FelLe[Kinek.Num]^.UzenetNez(Uzenet);
      mgDongi     :if Dongi[Kinek.Num]<>nil then Dongi[Kinek.Num]^.UzenetNez(Uzenet);
      mgRepiBomb  :if RepiBomb[Kinek.Num]<>nil then RepiBomb[Kinek.Num]^.UzenetNez(Uzenet);
      mgTamadoBomb:if TamadoBomb[Kinek.Num]<>nil then TamadoBomb[Kinek.Num]^.UzenetNez(Uzenet);
      mgRepi      :Repi.UzenetNez(Uzenet);
      mgTamado    :if Tamado[Kinek.Num]<>nil then Tamado[Kinek.Num]^.UzenetNez(Uzenet);
      mgBalJobbAll:if BalJobbAll[Kinek.Num]<>nil then BalJobbAll[Kinek.Num]^.UzenetNez(Uzenet);
      mgFelLeAll  :if FelLeAll[Kinek.Num]<>nil then FelLeAll[Kinek.Num]^.UzenetNez(Uzenet);
      mgLegGomb   :if LegGomb[Kinek.Num]<>nil then LegGomb[Kinek.Num]^.UzenetNez(Uzenet);
    end;
  end;
procedure TProgram.uzenetkezel(var uzenet:uzenettip);
  begin
    with uzenet do
    begin
      if Uzenet.Kitol.Tip=mgDongi
      then begin
             if Hatter[y,x].tip in [mgLeggomb,mgDenever,mgBalJobb,mgTamado,
                                    mgFelLe,mgRepiBomb,mgRepi,mgTamadoBomb]
             then UzenetKuld(Hatter[y,x],kitol,command);
             Uzenet.Command:=cmSemmi;
           end;
      case Hatter[y,x].tip of
        mg0Fal:if Uzenet.Kitol.Tip=mgRepi
                  then begin
                         Uzenet.Command:=cmSemmi;
                       end
                  else begin
                         Uzenet.Kitol:=Hatter[Y,X];
                         Uzenet.Command:=cmTargy;
                       end;
        mgECsokk,
        mgElet,
        mg10Pont,
        mg50Pont,
        mgEnergia:if Uzenet.Kitol.Tip in [mgRepi,mgRepiBomb]
                  then begin
                         Uzenet.Kitol:=Hatter[Y,X];
                         Uzenet.Command:=cmAjandek;
                       end
                  else Uzenet.Command:=cmSemmi;
        mgFal:begin
                Uzenet.Kitol:=Hatter[Y,X];
                Uzenet.Command:=cmTargy;
              end;
        mgKiloheto:begin
                     if Uzenet.Command=cmLoves
                     then begin
                            Hatter[y,x]:=Semmi;
                            UresScr[y,x]:=UresPos;
                            Uzenet.Command:=cmKilove;
                            katt;
                          end
                     else Uzenet.Command:=cmTargy;
                     Uzenet.Kitol:=Hatter[Y,X];
                   end;
        mgLeggomb,
        mgDenever,
        mgBalJobb,
        mgFelLe,
        mgDongi,
        mgTamado,
        mgBalJobbAll,
        mgFelLeAll:begin
                     UzenetKuld(Hatter[y,x],kitol,command);
                     Uzenet.Kitol:=Hatter[Y,X];
                     Uzenet.Command:=cmMozgo;
                   end;
        mgRepi:begin
                 if (kitol.tip=mgRepiBomb) then exit;
                 UzenetKuld(Hatter[y,x],kitol,command);
                 Uzenet.Kitol:=Hatter[Y,X];
                 Uzenet.Command:=cmMozgo;
               end;
        mgRepiBomb,
        mgTamadoBomb:begin
                       if Hatter[y,x].tip=kitol.tip then exit;
                       UzenetKuld(Hatter[y,x],kitol,command);
                       Uzenet.Kitol:=Hatter[Y,X];
                       Uzenet.Command:=cmMozgo;
                     end;
        else Uzenet.Command:=cmSemmi;
      end;
    end;
  end;
procedure Tprogram.kulsouzenet;
  var ch:char;
  begin
{$IFNDEF KEYINT}
    if keypressed
    then begin
           ch:=readkey;
           if ch=#0
           then begin
                  ch:=readkey;
                  case ch of
                    #72:Repi.Mozg(0,-1);    {fel}
                    #80:Repi.Mozg(0,1);     {le}
                    #77:Repi.Mozg(1,0);     {jobb}
                    #75:Repi.Mozg(-1,0);    {bal}
                  end;
                end
           else case ch of
                  #27:vege:=true;
                end;
         end;
{$ELSE}
     if not pressedkey then exit;
     If KEY[72] then Repi.Mozg(0,-1);    {fel}
     If KEY[80] then Repi.Mozg(0,1);     {le}
     If KEY[77] then Repi.Mozg(1,0);     {jobb}
     If KEY[75] then Repi.Mozg(-1,0);    {bal}
     if key[1] then vege:=true;
{$ENDIF}
  end;
procedure TProgram.setcol(col:byte);
  begin
    palette:=palette or $8F;
    col:=col or $70;
    palette:=palette and col;
  end;
procedure TProgram.setbk(col:byte);
  begin
    col:=col*16;
    palette:=palette or $70;
    col:=col or $8F;
    palette:=palette and col;
  end;
function TProgram.getpal:byte;
  begin
    getpal:=palette;
  end;
procedure TProgram.Uj(Mx,My,Milyet:byte;Irany:Boolean;var Adr:AdressTip);
  var i:integer;
  begin
    Adr.Tip:=Milyet;
    case Milyet of
      mgDenever   :for i:=1 to MaxDenever do
                     if Denever[i]=nil then begin
                                              New(Denever[i],init(Mx,My,i));
                                              Adr.Num:=i;
                                              exit;
                                            end;
      mgBalJobb   :for i:=1 to MaxBalJobb do
                     if BalJobb[i]=nil then begin
                                              New(BalJobb[i],init(Mx,My,i,Irany));
                                              Adr.Num:=i;
                                              exit;
                                            end;
      mgFelLe     :for i:=1 to MaxFelLe do
                     if FelLe[i]=nil then begin
                                            New(FelLe[i],init(Mx,My,i,Irany));
                                            Adr.Num:=i;
                                            exit;
                                          end;
      mgDongi     :for i:=1 to MaxDongi do
                     if Dongi[i]=nil then begin
                                            New(Dongi[i],init(Mx,My,i));
                                            Adr.Num:=i;
                                            exit;
                                          end;
      mgRepiBomb  :for i:=1 to MaxRepiBomb do
                     if RepiBomb[i]=nil then begin
                                               New(RepiBomb[i],init(Mx,My,i));
                                               Adr.Num:=i;
                                               exit;
                                             end;
      mgTamadoBomb:for i:=1 to MaxTamadoBomb do
                     if TamadoBomb[i]=nil then begin
                                                 New(TamadoBomb[i],init(Mx,My,i,Irany));
                                                 Adr.Num:=i;
                                                 exit;
                                               end;
      mgTamado    :for i:=1 to MaxTamado do
                     if Tamado[i]=nil then begin
                                             New(Tamado[i],init(Mx,My,i));
                                             Adr.Num:=i;
                                             exit;
                                           end;
      mgBalJobbAll:for i:=1 to MaxBalJobbAll do
                     if BalJobbAll[i]=nil then begin
                                                 New(BalJobbAll[i],init(Mx,My,i,Irany));
                                                 Adr.Num:=i;
                                                 exit;
                                               end;
      mgFelLeAll  :for i:=1 to MaxFelLeAll do
                     if FelLeAll[i]=nil then begin
                                               New(FelLeAll[i],init(Mx,My,i,Irany));
                                               Adr.Num:=i;
                                               exit;
                                             end;
      mgLegGomb   :for i:=1 to maxLegGomb do
                     if LegGomb[i]=nil then begin
                                              New(LegGomb[i],init(Mx,My,i));
                                              Adr.Num:=i;
                                              exit;
                                            end;
    end;
  end;
Procedure TProgram.EMSTolt(Position:longint);
  var i,j:word;
      Data:OszlopTip;
  begin
    if Not VanEMS then exit;
    Seek(f,Position);
    EMSPos:=Position;
    EMSVeg:=Position+maxOszlopInLap*maxLap-1;
    for i:=0 to MaxLap-1 do
    begin
      EMSKeret(Kezelo,I,0);
      for j:=1 to maxOszlopInLap do
      begin
        {$I-}
        Read(f,data);
        if IOResult<>0 then Data:=UresOszlop;
        {$I+}
        KeretTomb^[j]:=data;
      end;
    end;
  end;
procedure TProgram.Felismer(Mx:byte;var Data:OszlopTip);
  var i:byte;
  begin
    for i:=1 to 21 do
    begin
      hatter[i,Mx]:=Semmi;
      case data[i] of
        '¡','≈':Hatter[i,Mx].Tip:=mgFal;
        '¸':Hatter[i,Mx].Tip:=mgKiloheto;
        '¯':Hatter[i,Mx].Tip:=mgEnergia;
        '˚':Hatter[i,Mx].Tip:=mgElet;
        '˙':Hatter[i,Mx].Tip:=mg10Pont;
        '˘':Hatter[i,Mx].Tip:=mg50Pont;
        '˝':Hatter[i,Mx].Tip:=mgECsokk;
      end;
    end;
    for i:=1 to 21 do
    begin
      case data[i] of
        '˜':Uj(Mx,i,mgBalJobbAll,Bal,Hatter[i,Mx]);
        'ˆ':Uj(Mx,i,mgBalJobbAll,Jobb,Hatter[i,Mx]);
        'ı':Uj(Mx,i,mgFelLeAll,Fel,Hatter[i,Mx]);
        'Ù':Uj(Mx,i,mgFelLeAll,Le,Hatter[i,Mx]);
        'Ô':Uj(Mx,i,mgDenever,True,Hatter[i,Mx]);
        'Ó':Uj(Mx,i,mgDongi,True,Hatter[i,Mx]);
        'µ':Uj(Mx,i,mgLegGomb,True,Hatter[i,Mx]);
        '‘':Uj(Mx,i,mgTamado,True,Hatter[i,Mx]);
{        '':Uj(Mx,i,mg);
        '':Uj(Mx,i,mg);
        '':Uj(Mx,i,mg);}
        else continue;
      end;
      data[i]:=' ';
    end;
    for i:=1 to 21 do data[i]:=MChr[data[i]];
  end;
Procedure TProgram.Ugras(Position:longint);
  var i,j:byte;
      Data:OszlopTip;
  begin
    UgrasLesz:=false;
    FPos:=Position;
    MegSemmisit;
    if VanEMS then EMSTolt(Position);
    MSeek(Position);
    for i:=1 to 80 do
    begin
      beolvas(Data);
      Felismer(i,Data);
{}      for j:=1 to 21 do UresScr[j,i].ch:=Data[j];
    end;
  end;
procedure TProgram.MSeek(Position:Longint);
  begin
    Seek(f,Position);
    FPos:=Position;
  end;
Procedure TProgram.EMSBeolvas(Var Oszlop:OszlopTip);
  var lap:byte;
  begin
    lap:=FPos div maxOszlopInLap;
    EMSKeret(Kezelo,Lap,0);
    Oszlop:=KeretTomb^[(FPos mod maxOszlopInLap)+1];
  end;
Procedure TProgram.Beolvas(Var Oszlop:OszlopTip);
  begin
    {$I-}
    if VanEMS and (FPos>=EMSPos) and (FPos<=EMSVeg)
    then EMSBeolvas(Oszlop)
    else read(F,Oszlop);
    if ioresult<>0 then begin
                          move(ptr(random(1000), random(1000))^,Oszlop, sizeof(oszlop));
{                          vege:=true;}
                        end;
    inc(FPos);
    {$I+}
  end;

{   Mozgo    }

constructor mozgo.init(mx,my:shortint;mnum:byte);
  begin
    Energ:=1;
    x:=mx;
    y:=my;
    adr.num:=mnum;
    el:=true;
  end;
destructor mozgo.done;
  begin
    if visible then hide;
  end;
procedure mozgo.csokk;
  begin
    if x>1 then dec(x)
           else el:=false;
  end;
procedure mozgo.Kapcsol(mit:adresstip);
  begin
    Prg.sethatter(x,y,mit);
  end;
procedure mozgo.Show;
begin
  kapcsol(adr);
  visible:=true;
end;
procedure mozgo.hide;
begin
  kapcsol(Semmi);
  visible:=false;
end;
procedure mozgo.draw;
  begin
  end;
procedure mozgo.mozg;
  begin
    hide;
    x:=x+dx;
    y:=y+dy;
    show;
    draw;
  end;
procedure mozgo.UzenetNez(uzenet:uzenettip);
  begin
    dec(energ);
{ ide mÇg kell valami }
  end;
function Mozgo.GetEl:boolean;
  begin
    if Energ<=0 then el:=false;
    GetEl:=el;
  end;
Procedure Mozgo.HaljMeg;
  begin
    el:=false;
  end;

{     TLovo         }

procedure TLovo.UjGolyo(Milyen:byte;mx,my:shortint;mirany:boolean);
  var i:byte;
  begin
    case milyen of
      mgBalJobb:for i:=1 to maxBalJobb do
                  if BalJobb[i]=nil
                  then begin
                         new(Baljobb[i],init(mx,my,i,mirany));
                         break;
                       end;
      mgFelLe:for i:=1 to maxFelLe do
                if FelLe[i]=nil
                then begin
                       new(FelLe[i],init(mx,my,i,mirany));
                       break;
                     end;
      mgTamadoBomb:for i:=1 to maxTamadoBomb do
                     if TamadoBomb[i]=nil
                     then begin
                            new(TamadoBomb[i],init(mx,my,i,mirany));
                            break;
                          end;
      mgRepiBomb:for i:=1 to maxRepiBomb do
                     if RepiBomb[i]=nil
                     then begin
                            new(RepiBomb[i],init(mx,my,i));
                            break;
                          end;
    end;
  end;

{     TRepulo        }

procedure TRepulo.kapcsol(mit:adresstip);
  var i:byte;
  begin
    for i:=0 to 2 do Prg.sethatter(x+i,y,mit);
  end;
procedure TRepulo.draw;
  begin
    Prg.SetCol(LightGreen);
    prg.KiIrXY(x,y,alak);
  end;

{     TTamado        }

constructor TTamado.init(mx,my:shortint;mnum:byte);
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgTamado;
    count:=1;
    dx:=5;
    irany:=bal;
    Energ:=10;
    alak:=MStr('‘’‚');
    BTime:=0;
    show;
    draw;
  end;
function TTamado.VanBomb(mx,my:integer):boolean;
  var Bomb:boolean;
      i:integer;
  begin
    Bomb:=false;
    for i:=1 to maxTamadoBomb do
      if (TamadoBomb[i]<>nil) and ((TamadoBomb[i]^.x=mx) and (TamadoBomb[i]^.x=mx))
      then begin
             Bomb:=True;
             Break;
           end;
    VanBomb:=Bomb;
  end;
procedure TTamado.Mozg;
{  const ralak:array[false..true] of string[3]=('‘’‚','“”„');}
  var alatt:bytehalmaz;
      lap:teglatip;
      ralak:array[false..true] of string[3];
  begin
    ralak[false]:=MStr('‘’‚');
    ralak[true]:=MStr('“”„');
    hide;
    if irany=bal
    then begin
           dec(x);dec(dx);
           lap.init(x,y,x+2,y+1);
           prg.mivanalatta(lap,alatt);
           if alatt*sFal<>[] then begin
                                    inc(x);
                                    inc(dx);
                                  end;
         end
    else begin
           inc(x);inc(dx);
           lap.init(x,y,x+2,y+1);
           prg.mivanalatta(lap,alatt);
           if alatt*sFal<>[] then begin
                                    dec(x);
                                    dec(dx);
                                  end;
         end;
    if (dx>=20) or (dx<=-20) or (alatt*sFal<>[]) or (x<=1)
    then begin
           if (x<=5) then begin
                            x:=2;
                          end;
           inc(count);
           if count=5 then begin
                             el:=false;
                             exit;
                           end;
           irany:=not irany;
           alak:=ralak[irany];
           inc(y);
           lap.init(x,y,x+2,y+1);
           prg.mivanalatta(lap,alatt);
           if alatt*sFal<>[]
           then begin
                  dec(y,2);
                  lap.init(x,y,x+2,y+1);
                  prg.mivanalatta(lap,alatt);
                  if alatt*sFal<>[] then inc(y);
                end;
         end;
    if BTime=0 then {ujgolyo(mgtamadobomb,x,y,irany);}
    begin
      if irany=bal
      then begin
           {  if not VanBomb(x,y) then }ujgolyo(mgtamadobomb,x,y,irany);
           end
      else {if not VanBomb(x+2,y) then }ujgolyo(mgtamadobomb,x+2,y,irany);
    end;
    if BTime=0 then BTime:=2
               else Dec(Btime);
    show;
    draw;
  end;

{     TRepi        }

constructor TRepi.init(mx,my:shortint;mnum:byte);
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgRepi;
    adr.num:=0;
    energia:=100;
    elet:=10;
    alak:=MStr('“”„');
    draw;
  end;
procedure TRepi.ReDraw;
  var i:integer;
  begin
    for i:=x to x+2 do
      if (i>0)and(i<81) then begin
                               kep[y,i].ch:=alak[i-x+1];
                               kep[y,i].at:=Prg.getpal;
                             end;
  end;
function TRepi.VanBomb(mx,my:integer):boolean;
  var Bomb:boolean;
      i:integer;
  begin
    Bomb:=false;
    for i:=1 to maxRepiBomb do
      if (RepiBomb[i]<>nil) and ((RepiBomb[i]^.x=mx) and (RepiBomb[i]^.x=mx))
      then begin
             Bomb:=True;
             Break;
           end;
    VanBomb:=Bomb;
  end;
procedure TRepi.Mozg(mdx,mdy:shortint);
  const nulnul:boolean=false;
  var i,px,py:integer;
      lap:TeglaTip;
      Alatta:ByteHalmaz;
  begin
    if (mdx=0) and (mdy=0) then begin
                                  mdx:=1;
                                  nulnul:=true;
                                end;
    hide;
    px:=x+mdx;
    py:=y+mdy;
    lap.init(px,py,px+2,py);
    Prg.MivanAlatta(Lap,Alatta);
    if Alatta*(sFal+[mgDongi,mgFelLeAll,mgBalJobbAll])<>[]
    then begin
           px:=x;
           py:=y;
         end;
    if Alatta*[mgECsokk,mgFelLeAll,mgBalJobbAll]<>[]
    then SetE(Energia-2);
    if Alatta*[mgDenever,mgLeggomb]<>[]
    then SetE(Energia-6);
    if Alatta*[mgTamado]<>[]
    then EletVeszt;
    if Alatta*[mgElet]<>[]
    then {SetE(Energia-6);}inc(elet);
    if Alatta*[mg10Pont]<>[]
    then SetP(Pont+10);
    if Alatta*[mg50Pont]<>[]
    then begin
           SetE(Energia+3);
           SetP(Pont+50);
         end;
    if Alatta*[mgEnergia]<>[]
    then SetE(Energia+6);
    for i:=px to px+2 do if Prg.Hatter[py,i].tip<>0 then Prg.UresScr[py,i].ch:=' ';
    if px in [1..80] then x:=px;
    if py in [1..21] then y:=py;
    show;
    if not nulnul then Redraw;
  end;
procedure TRepi.Lo;
  begin
    if {(Prg.FPos mod 2=0) and }not VanBomb(x+3,y)
    then ujgolyo(mgRepiBomb,x+3,y,Jobb);
  end;
procedure Trepi.EletVeszt;
  begin
    dec(elet);
    if elet=0
    then Prg.Vege:=True
    else Prg.UgrasLesz:=True;
    SetE(100);
  end;
Procedure TRepi.SetE(NewE:ShortInt);
  begin
    if NewE<=0
    then EletVeszt
    else begin
           if NewE<=100 then Energia:=NewE
                        else Energia:=100;
           Prg.EKiir(Energia,true);
         end;
  end;
Procedure TRepi.SetP(NewP:Longint);
  begin
    if NewP>=0
    then begin
           if NewP<=999999 then Pont:=NewP
                           else Pont:=999999;
           Prg.PKiir(Pont,true);
         end;
  end;
procedure TRepi.UzenetNez(uzenet:uzenettip);
  var my:byte;
  begin
    with uzenet do
    begin
      case Command of
        cmLoves:EletVeszt;
        cmDongol:begin
                   my:=Repi.y;
                   Mozg(0,1);
                   if (my=Repi.y) then EletVeszt;
                 end;
        cmMozgo:begin
                  EletVeszt;
                end;
      end;
    end;
  end;

{     TLoAllas       }

procedure TLoAllas.draw;
  begin
    Prg.SetCol(Yellow);
    prg.KiIrXY(x,y,alak);
  end;

{     TBalJobbAll     }

constructor TBalJobbAll.init(mx,my:shortint;mnum:byte;mirany:boolean);
  begin
    mozgo.init(mx,my,mnum);
    adr.tip:=mgBalJobbAll;
    irany:=mirany;
    if irany=bal then begin
                        alak:=MChr['˜'];
                        dx:=-1;
                      end
                 else begin
                        alak:=MChr['ˆ'];
                        dx:=1;
                        Energ:=10;
                      end;
    BTime:=0;
    show;
    draw;
  end;
procedure TBalJobbAll.mozg;
  begin
    if BTime=0 then
    TLovo.UjGolyo(mgBalJobb,x+dx,y,irany);
    if BTime=0 then BTime:=7
               else Dec(Btime);
    draw;
  end;

{     TFelLeAll     }

constructor TFelLeAll.init(mx,my:shortint;mnum:byte;mirany:boolean);
  begin
    mozgo.init(mx,my,mnum);
    adr.tip:=mgFelLeAll;
    irany:=mirany;
    kilo:=false;
    if irany=fel then begin
                        alak:=MChr['ı'];
                        dy:=-1;
                      end
                 else begin
                        alak:=MChr['Ù'];
                        dy:=1;
                      end;
    Energ:=10;
    BTime:=0;
    show;
    draw;
  end;
procedure TFelLeAll.mozg;
  begin
    if BTime=0 then
    UjGolyo(mgfelle,x,y+dy,irany);
    if BTime=0 then BTime:=10
               else Dec(Btime);
    draw;
  end;

{     TBomba         }

procedure Tbomba.draw;
  begin
    Prg.SetCol(white);
{}    if (x<1) or (x>80) or (y<1) or (y>25) then el:=false
{}    else
    Prg.kiirxy(x,y,BombaChar);
  end;
procedure TBomba.Kapcsol(mit:adresstip);
  var MAdr:Adresstip;
  begin
    if (mit.tip=Semmi.tip) and (mit.num=Semmi.num)
    then Mit.Tip:=AminAtment
    else begin
           Prg.gethatter(x,y,Madr);
           if not(MAdr.Tip in [mgBalJobb,mgFelLe,mgDongi,mgRepiBomb,mgTamadoBomb])
           then AminAtment:=MAdr.Tip
           else AminAtment:=0;
         end;
    Prg.sethatter(x,y,mit);
  end;
procedure TBomba.mozg;
  var Uzenet:UzenetTip;
      mx,mdx:shortint;
  label meghalt;
  begin
    hide;
    y:=y+dy;
    mx:=x;
    if abs(dx)>1
    then begin
           mdx:=dx div abs(dx);
           while x<>mx+dx do
           begin
             x:=x+mdx;
             with Uzenet do begin
                              Kitol:=Adr;
                              Command:=cmLoves;
                            end;
             Uzenet.X:=X;
             Uzenet.Y:=Y;
             Prg.Uzenetkezel(Uzenet);
             if Uzenet.Command in [cmTargy,cmKilove,cmMozgo] then goto meghalt;
           end;
         end
    else x:=x+dx;
    with Uzenet do begin
                     Kitol:=Adr;
                     Command:=cmLoves;
                   end;
    Uzenet.X:=X;
    Uzenet.Y:=Y;
    Prg.Uzenetkezel(Uzenet);
    Meghalt:
    if Uzenet.Command in [cmTargy,cmKilove,cmMozgo] then el:=false;
    if Uzenet.Command=cmTargy then exit;
    if el then show;
    draw;
  end;

{     TBalJobb      }

constructor TBalJobb.init(mx,my:shortint;mnum:byte;mirany:boolean);
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgBalJobb;
    irany:=mirany;
    dy:=0;
    if irany=jobb then begin
                         dx:=2;
                         BombaChar:=MChr['Í'];
                       end
                  else begin
                         dx:=-1;
                         BombaChar:=MChr['Î'];
                       end;
    show;
    draw;
  end;
procedure TBalJobb.mozg;
  begin
    TBomba.Mozg;
    if ((irany=jobb) and (x>=80)) or ((irany=bal) and (x<=1)) then el:=false;
  end;

{     TFelLe        }

constructor TFelLe.init(mx,my:shortint;mnum:byte;mirany:boolean);
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgFelLe;
    irany:=mirany;
    dx:=0;
    if irany=le then begin
                       dy:=1;
                       BombaChar:=MChr['Ë'];
                     end
                else begin
                       dy:=-1;
                       BombaChar:=MChr['È'];
                     end;
    show;
    draw;
  end;
procedure TFelLe.mozg;
  begin
    TBomba.Mozg;
    if ((irany=le) and (Y>=21)) or ((irany=fel) and (Y<=1)) then el:=false;
  end;

{     TTamadoBomb      }

constructor TTamadoBomb.init(mx,my:shortint;mnum:byte;mirany:boolean);
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgTamadoBomb;
    irany:=mirany;
    dy:=0;
    if irany=jobb then begin
                         dx:=2;
                         BombaChar:=MChr['Á'];
                       end
                  else begin
                         dx:=-2;
                         BombaChar:=MChr['Ê'];
                       end;
    show;
    draw;
  end;
procedure TTamadoBomb.mozg;
  begin
    TBomba.Mozg;
    if ((irany=jobb) and (x>=80)) or ((irany=bal) and (x<=1))
    then begin
           el:=false;
         end;
  end;

{     TRepiBomb      }

constructor TRepiBomb.init(mx,my:shortint;mnum:byte);
  var Uzenet:UzenetTip;
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgRepiBomb;
    BombaChar:=MChr['Á'];
    elso:=true;
    dy:=0;
    dx:=2;
    with Uzenet do begin
                     Kitol:=Adr;
                     Command:=cmLoves;
                   end;
    Uzenet.X:=X;
    Uzenet.Y:=Y;
    Prg.Uzenetkezel(Uzenet);
    if Uzenet.Command in [cmTargy,cmKilove,cmMozgo] then el:=false;
    if Uzenet.Command=cmTargy then exit;
    show;
    draw;
  end;
procedure TRepiBomb.Kapcsol(mit:adresstip);
  var MAdr:Adresstip;
  begin
    if (mit.tip=Semmi.tip) and (mit.num=Semmi.num)
    then begin
           if not(aminatment in sAji) then Mit.Tip:=AminAtment
                                      else Prg.UresScr[y,x].ch:=' ';
         end
    else begin
           Prg.gethatter(x,y,Madr);
           AminAtment:=MAdr.Tip;
         end;
    Prg.sethatter(x,y,mit);
  end;
procedure TRepiBomb.draw;
  begin
    prg.setcol(cFeher);
    Prg.kiirxy(x,y,BombaChar);
  end;
procedure TRepiBomb.mozg;
  begin
    if Not Elso Then TBomba.Mozg
                Else begin
                       dx:=0;
                       TBomba.Mozg;
                       dx:=2;
                       Elso:=False;
                     end;
    if (x>=80) then el:=false;
    if aminatment<>0 then begin
                      {      write(#7);}
                          end;
    if aminatment=mgElet
    then {SetE(Energia-6);}inc(repi.elet);
    if aminatment=mg10Pont
    then repi.SetP(repi.Pont+10);
    if aminatment=mg50Pont
    then begin
           repi.SetE(repi.Energia+3);
           repi.SetP(repi.Pont+50);
         end;
    if aminatment=mgEnergia
    then repi.SetE(repi.Energia+6);
  end;

{     TDongi        }

constructor TDongi.Init(mx,my:shortint;mnum:byte);
  var i:byte;
      alatt:bytehalmaz;
      lap:teglatip;
  begin
    Mozgo.Init(mx,my,mnum);
    adr.tip:=mgDongi;
    irany:=le;
    YPos:=y+1;
    for i:=y+2 to 22 do begin
                          lap.init(x-2,i,x+2,i);
                          prg.mivanalatta(lap,alatt);
                          maxY:=i;
                          if (alatt*sFal)<>[] then break;
                        end;
    dec(maxY);
    energ:=15;
    show;
    draw;
  end;
procedure TDongi.Kapcsol;
  var i:integer;
  begin
    for i:=y to YPos-1 do Prg.sethatter(x,i,mit);
    for i:=x-2 to x+2 do Prg.sethatter(i,YPos,mit);
  end;
procedure TDongi.draw;
  var i:integer;
  begin
    case energ of
      10..15:Prg.SetCol(White);
      5..9:Prg.SetCol(LightGray);
      else Prg.SetCol(DarkGray);
    end;
    prg.KiIrXY(x,y,MChr['Ó']);
    for i:=y+1 to YPos-1 do Prg.KiIrXY(x,i,MChr['Ì']);
    Prg.KiIrXY(x-2,YPos,MStr('Œœ–—Ï'));
  end;
procedure TDongi.mozg;
  var i:integer;
      uzenet,uz:uzenettip;
  begin
    hide;
    if irany=le
    then begin
           inc(YPos);
           if YPos>=maxY then irany:=fel;
         end
    else begin
           dec(YPos);
           if YPos<=Y+1 then irany:=le;
         end;
    if (irany=le) or ((YPos>=maxY) and (irany=fel))
    then begin
           uz.command:=cmDongol;
           uz.kitol:=adr;
           uz.y:=Ypos;
           for i:=x-2 to x+2 do
           begin
             uz.x:=i;
             uzenet:=uz;
             Prg.UzenetKezel(uzenet);
           end;
         end;
    show;
    draw;
  end;

{     TDenever      }

constructor TDenever.Init(mx,my:shortint;mnum:byte);
  begin
    Mozgo.init(mx,my,mnum);
    adr.tip:=mgDenever;
    irany:=Random(4);
    energ:=10;
    show;
    draw;
  end;
procedure TDenever.Kapcsol(mit:adresstip);
  begin
    Prg.sethatter(x,y,mit);
    Prg.sethatter(x+2,y,mit);
    if irany in [0,1] then Prg.sethatter(x+1,y+1,mit)
                      else Prg.sethatter(x+1,y,mit);
  end;
procedure TDenever.Draw;
begin
  Case energ of
    6..10:prg.setcol(Yellow);
    3..5:prg.setcol(LightRed);
    else prg.setcol(Red);
  end;
  if irany in [0,1]
  then begin
         Prg.kiirxy(x,y,MChr['']);
         Prg.kiirxy(x+2,y,MChr['Ò']);
         Prg.kiirxy(x+1,y+1,MChr['Ô']);
       end
  else begin
         Prg.kiirxy(x,y,MChr['Ú']);
         Prg.kiirxy(x+2,y,MChr['Û']);
         Prg.kiirxy(x+1,y,MChr['Ô']);
       end;
end;
procedure TDenever.Mozg;
  var mx,my:shortint;
      alatt:bytehalmaz;
      lap:teglatip;
      db:byte;
  begin
    db:=0;
    repeat
      inc(db);
      if random(10)=0
      then begin
             mx:=x-1+random(3);
             my:=y-2+random(4);
           end
      else begin
             mx:=x;
             my:=y;
           end;
      lap.init(mx,my,mx+2,my+1);
      Prg.mivanalatta(lap,alatt);
      alatt:=alatt+[mgDenever];
    until ((mX<=80) and (mX>=1) and (mY<=21) and (mY>=1) and (alatt=[0,mgDenever]))
          or (db>=10);
    hide;
    if db>=10
    then begin
{           el:=false;}
            dec(energ);
         end
    else begin
           X:=mX;
           Y:=mY;
           if irany=3 then irany:=0
                      else inc(irany);
         end;
    show;
    draw;
  end;

{     TLÇggîmb      }

constructor TLeggomb.init(mx,my:shortint;mnum:byte);
  begin
    Mozgo.init(mx,my,mnum);
    adr.tip:=mgLeggomb;
    dx:=Mx;
    dy:=My;
    Energ:=15;
    show;
    draw;
  end;
procedure TLeggomb.Kapcsol(mit:adresstip);
  var i:byte;
  begin
    for i:=x to x+5 do Prg.sethatter(i,y-1,mit);
    for i:=x to x+5 do Prg.sethatter(i,y,mit);
    for i:=x to x+5 do Prg.sethatter(i,y+1,mit);
    for i:=x+1 to x+4 do Prg.sethatter(i,y+2,mit);
    for i:=x+2 to x+3 do Prg.sethatter(i,y+3,mit);
  end;
procedure TLeggomb.draw;
  begin
    Prg.SetCol(Yellow);
    Prg.KiIrXY(X,y-1  ,MStr('æΩπ∏∑∂'));
    Prg.KiIrXY(X,y    ,MStr('µáØØÆ™'));
    Prg.KiIrXY(X,y+1  ,MStr('©¶•üûò'));
    Prg.KiIrXY(X+1,y+2 ,MStr('ïéåã'));
    Prg.KiIrXY(X+2,y+3  ,MStr('äâ'));
  end;
procedure TLeggomb.mozg;
  var Ossz,alatt:bytehalmaz;
      lap:teglatip;
  begin
{    lap.init(x,y-1,x+5,y+1);
    Prg.mivanalatta(lap,Ossz);
    lap.init(x+1,y+2,x+4,y+2);
    Prg.mivanalatta(lap,alatt);
    Ossz:=Ossz+Alatt;
    lap.init(x+2,y+3,x+3,y+3);
    Prg.mivanalatta(lap,alatt);
    Ossz:=Ossz+Alatt;
    Ossz:=Ossz+[mgLeggomb];}
    hide;
{    if Ossz<>[0,mgLegGomb]
    then begin
           el:=false;
           exit;
         end;}
    show;
    draw;
  end;

{     FìProgram     }

begin
  prg.init;
  prg.run;
  prg.done;
end.

fal:

            ¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡≈
            ¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈
            ¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈¡¡¡≈

leggomb:                   repi:
           æΩπ∏∑∂                  “”„
           µáØØÆ™
           ©¶•üûò                  ‘’‚
            ïéåã
             äâ

           /ﬂﬂﬂﬂ\
           ›    ﬁ
           \____/
            \  /
             ≤≤

