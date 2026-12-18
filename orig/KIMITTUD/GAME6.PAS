{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
{$M 16384,0,655360}
{ $DEFINE VEGLEGES}
{$DEFINE COUNTRY}
uses Dos,Crt,Graph,MGraph,MTime,KeyInt,MCrt,MMusic,Filer
     {$IFDEF COUNTRY},CountLej{$ENDIF};

Type TimeType=Array[1..4] of Word;
     TTomb=Array[0..65521] of byte;
     PTomb=^TTomb;
     ProcType=Procedure(Kukac,X,Y:byte);
     AjandekType=record
                   Szam:Byte;
                   Szoveg:Pointer;
                   Kiiras:Byte;
                   Lepes:Word;
                   LepesSz:real;
                   Szivas:Word;
                   DHossz:ShortInt;
                   DElet:ShortInt;
                   DPont:Integer;
                   Kep:Pointer;
                   VanEgyebProc:Boolean;
                   EgyebProc:ProcType;
                   Music:MusicType;
                 end;
     TAlsoCsik=Array[0..12,0..319] of byte;
     PAlsoCsik=^TAlsoCsik;
     TKisKukac=object
                 Kx,Ky:integer;
                 KI:byte;
                 KTimer:Word;
                 KMode:byte;
                 KMax:integer;
                 Procedure Init(ax,ay:integer);
                 Procedure Kirak;
                 Procedure Mozg;
                 Procedure Leptet;
               end;
     MPointer=record
                case byte of
                  0:(P:Pointer);
                  1:(OFSW,SEGW:Word);
              end;
{$I AJANDEK.INC}
Var Old:Pointer;
    MusicP:Array[1..4] of MPointer;
    MusicCount:Array[1..4] of Word;
    BonusNo:Byte;
    PlusMusic:Array[0..3] of MusicType;
    Screen:Screen256Tip absolute $A000:0;
    KukacTimer:TimeType;
    SzivasTimer:TimeType;
    SzivasMax:TimeType;
    LepesTime:TimeType;
    MaxAjandek:Word;
    KElet,KOElet:Array[1..4] of ShortInt;
    KPont,KOPont:Array[1..4] of Longint;
    Szivas:Array[1..4] of Boolean;
    Timer,AjandekTimer,KiirasTimer:Word;
    Kiiras:Byte;
    MusicTimer:byte;
    Paused,Kezdes,Kezdes2,PotBool:Boolean;
    Kiirt:Pointer;
    Tabla:Array[1..MaxX,1..MaxY] of Byte;
    KisKep:Array[1..11] of Pointer;
    KKep:Array[1..4,1..4] of Pointer;
    KPos:array[1..4,1..250,1..2] of Byte;
    KHossz:Array[1..4] of byte;
    Hatter:Pointer;
    Valtott:Boolean;
    AlsoCsik:PAlsoCsik;
    Player2:Boolean;
{    crtmode:boolean;}
    db,MP,MI:byte;
    KisKukac:Array[1..KisKukacNo] of TKisKukac;
    MK:Array[1..4] of Byte;
Procedure TKisKukac.Init(ax,ay:integer);
  begin
    Kx:=ax;
    Ky:=ay;
    Ki:=1+Random(7);
    KTimer:=0;
    KMode:=0;
    KMax:=20+Random(60);
  end;
Procedure TKisKukac.Leptet;
  begin
    if KTimer<65000 then inc(KTimer);
  end;
Procedure TKisKukac.Kirak;
  begin
{    if CRTMode then exit;}
    putmyimage(KX,KY-KI,KisKep[KI+2],false);
  end;
Procedure TKisKukac.Mozg;
  begin
    if {CRTMode or }(KTimer<KMax) then exit;
    if not Valtott
    then begin
           Valtott:=True;
           SetOutPutScreen(AlsoCsik);
           FillChar(AlsoCsik^,SizeOf(AlsoCsik^),#0);
         end;
    if KMode=0
    then begin
           if KI=7 then begin
                          KI:=6;
                          KMode:=1;
                        end
                   else begin
                          inc(KI);
                          if KX<295 then inc(KX)
                                    else KX:=0;
                        end;
         end
    else begin
           if KI=2 then begin
                          KI:=1;
                          KMode:=0;
                        end
                   else dec(KI);
         end;
    KTimer:=0;
    KMax:=KMax+Random(13)-6;
    If KMax<5 then KMax:=5;
  end;
Procedure SetMusic(Music:MusicType;ma:byte);
  var a:byte;
      Min:word;
  begin
    case ma of
      0:begin
          For a:=1 to 4 do if MusicCount[a]=0 then break;
          if MusicCount[a]<>0 then begin
                                     Min:=65535;
                                     for a:=1 to 4 do
                                       if MusicCount[a]<Min
                                       then begin
                                              Min:=MusicCount[a];
                                              ma:=a;
                                            end;
                                     a:=ma;
                                   end;
        end;
      1..4:a:=ma;
    end;
    MusicP[a].P:=Music.MusicP;
    MusicCount[a]:=Music.MusicLen;
  end;
Function SBInit:Boolean;
         Var B:Byte;
             B2:Word;
         begin
              Port[$226]:=1;
              for b:=1 to 250 do;
              Port[$226]:=0;
              Repeat
              Until (Port[$22E] and $80)=$80;
              B2:=0;
              Repeat
                    Inc(B2);
                    B:=Port[$22A];
              Until (B=$AA) or (B2>100);
              SBInit:=True;
              If B2>100 then SBInit:=False
                 else Port[$22C]:=$D1;
         end;
Procedure KisKukacLeptet;
  var a:byte;
  begin
    for a:=1 to KisKukacNo do KisKukac[a].Leptet;
    if (BonusNo>0) and (timer mod 25=0) then SetRGBPal(Brown,Random(64),Random(64),Random(64));
  end;
Procedure Ora;Interrupt;Assembler;{}
{  var a:word;
  begin{}
    Asm
       xor   cx,cx
       xor   dl,dl
       {$IFDEF COUNTRY}
       cmp   Data.Music,0
       je    @8
       cmp   Stopped,1
       je    @8
       call  GetNextSound
       xor   ah,ah
       mov   cx,ax
       mov   dl,1
    @8:
       {$ENDIF}
       cmp   Data.Sound,2
       jl    @4
       cmp   [MusicCount].WORD,0
       je    @1
       les   bx,[MusicP].POINTER
       mov   al,es:[bx]
       xor   ah,ah
       add   cx,ax
       inc   dl
       dec   [MusicCount].WORD
       inc   [MusicP].WORD
    @1:cmp   [MusicCount+2].WORD,0
       je    @2
       les   bx,[MusicP+4].POINTER
       mov   al,es:[bx]
       xor   ah,ah
       add   cx,ax
       inc   dl
       dec   [MusicCount+2].WORD
       inc   [MusicP+4].WORD
    @2:cmp   [MusicCount+4].WORD,0
       je    @3
       les   bx,[MusicP+8].POINTER
       mov   al,es:[bx]
       xor   ah,ah
       add   cx,ax
       inc   dl
       dec   [MusicCount+4].WORD
       inc   [MusicP+8].WORD
    @3:cmp   [MusicCount+6].WORD,0
       je    @4
       les   bx,[MusicP+12].POINTER
       mov   al,es:[bx]
       xor   ah,ah
       add   cx,ax
       inc   dl
       dec   [MusicCount+6].WORD
       inc   [MusicP+12].WORD
    @4:cmp   dl,0
       je    @7
       mov   ax,cx
       div   dl
       mov   cl,al       { most van CL-be a kiirando }

       mov   dx,22Ch
    @5:in    al,dx
       rol   al,1
       jb    @5
       mov   al,10h
       out   dx,al
    @6:in    al,dx
       rol   al,1
       jb    @6
       mov   al,cl
       out   dx,al
    @7:inc   MusicTimer
       cmp   MusicTimer,18
       jnl    @9
       jmp   @VEGE
    @9:mov   MusicTimer,0
       inc   Timer
       cmp   Kiiras,0
       je    @10
       inc   KiirasTimer
    @10:
       call  KisKukacLeptet
       cmp   [KukacTimer].WORD,0FFFFh
       je    @11
       inc   [KukacTimer].WORD
    @11:
       cmp   [KukacTimer+2].WORD,0FFFFh
       je    @12
       inc   [KukacTimer+2].WORD
    @12:
       cmp   [KukacTimer+4].WORD,0FFFFh
       je    @13
       inc   [KukacTimer+4].WORD
    @13:
       cmp   [KukacTimer+6].WORD,0FFFFh
       je    @14
       inc   [KukacTimer+6].WORD
    @14:
       cmp   Paused,0
       je    @15
       jmp   @VEGE
    @15:
       inc  AjandekTimer
       inc  [SzivasTimer].WORD
       inc  [SzivasTimer+2].WORD
       inc  [SzivasTimer+4].WORD
       inc  [SzivasTimer+6].WORD
    @VEGE:
    end;
{    if MusicTimer<18 then exit;
    MusicTimer:=0;
    Inc(Timer);
    if Kiiras>0 then inc(KiirasTimer);
    for a:=1 to KisKukacNo do KisKukac[a].Leptet;

    For a:=1 to 4 do
      If KukacTimer[a]<65535 then Inc(KukacTimer[a]);
    if Paused then exit;
    inc(AjandekTimer);
    For a:=1 to 4 do Inc(SzivasTimer[a]);}
{  end;{}
Procedure Kiir;
  begin
    if {CrtMode or }(Kiiras=0) then exit;
    if Kiiras mod 2=0 then setrgbpal(248,19,0,0)
                      else setrgbpal(248,63,10,10);
    putmyimage(160-GetSx(Kiirt) div 2,0,Kiirt,false);
  end;
Procedure KellKiiras;
  begin
    if {CrtMode or }(Kiiras=0) or (KiirasTimer<400) then exit;
    if not Valtott
    then begin
           Valtott:=True;
           SetOutPutScreen(AlsoCsik);
           FillChar(AlsoCsik^,SizeOf(AlsoCsik^),#0);
         end;
    dec(kiiras);
    if Kiiras=0 then setrgbpal(248,63,10,10);
    KiirasTimer:=0;
  end;
Function Get8Char(I:Longint):String;
  var s:string[8];
  begin
    Str(I,S);
    While Length(S)<8 do S:='0'+S;
    Get8Char:=s;
  end;
Procedure InfoLine(M:Byte);
  var i:byte;
  begin
{    if crtmode then exit;}
    SetColor(69);
    SetFillStyle(1,0);
    If (M=1)or(KOPont[3]<>KPont[3])
    then begin
           SetTextJustify(LeftText,TopText);
           Bar(60,170,130,180);
           OutTextXY(60,172,Get8Char(KPont[3]));
           KOPont[3]:=KPont[3];
         end;
    If (M=1)or(KOElet[3]<>KElet[3])
    then begin
           if M=1 then KOElet[3]:=0;
           if KElet[3]>KOElet[3] then
             For i:=KOElet[3]+1 to KElet[3] do
               PutMyImage((i-1)*10+60,179,Ajandek[10].Kep,True);
           if KElet[3]<KOElet[3] then
             For i:=KElet[3]+1 to KOElet[3] do
               PutMyImage((i-1)*10+60,179,Hatter,true);
           KOElet[3]:=KElet[3];
         end;
    if not player2 then exit;
    If (M=1)or(KOPont[4]<>KPont[4])
    then begin
           SetTextJustify(RightText,TopText);
           Bar(190,170,260,180);
           OutTextXY(258,172,Get8Char(KPont[4]));
           KOPont[4]:=KPont[4];
         end;
    If (M=1)or(KOElet[4]<>KElet[4])
    then begin
           if M=1 then KOElet[4]:=0;
           if KElet[4]>KOElet[4] then
             For i:=KOElet[4]+1 to KElet[4] do
               PutMyImage(248-(i-1)*10,179,Ajandek[10].Kep,true);
           if KElet[4]<KOElet[4] then
             For i:=KElet[4]+1 to KOElet[4] do
               PutMyImage(248-(i-1)*10,179,Hatter,true);
           KOElet[4]:=KElet[4];
         end;
  end;
Procedure PutKukac(K:Byte);
  Var I:Byte;
  begin
{    if crtmode then exit;}
    PutMyImage((KPos[K,1,1]-1)*10,(KPos[K,1,2]-1)*10,KKep[K,1],True);
    For I:=2 to KHossz[K] do
      PutMyImage((KPos[K,I,1]-1)*10,(KPos[K,I,2]-1)*10,KKep[K,2],True);
  end;
Procedure MoveKukac(K,Ox,Oy:byte);
  begin
{    if crtmode then exit;}
    PutMyImage((Ox-1)*10,(Oy-1)*10,Hatter,True);
    PutMyImage((KPos[K,1,1]-1)*10,(KPos[K,1,2]-1)*10,KKep[K,1],False);
    if KHossz[K]>1 then PutMyImage((KPos[K,2,1]-1)*10,(KPos[K,2,2]-1)*10,KKep[K,2],True);
  end;
Procedure RukvercKukac(K:Byte);
  begin
{    if crtmode then exit;}
    PutMyImage((KPos[K,1,1]-1)*10,(KPos[K,1,2]-1)*10,KKep[K,1],True);
    PutMyImage((KPos[K,KHossz[K],1]-1)*10,(KPos[K,KHossz[K],2]-1)*10,KKep[K,2],True);
  end;
Procedure Kinyul(K,X,Y,P:byte);
  begin
{    if crtmode then exit;}
    if P=1 then PutMyImage((X-1)*10+1,(Y-1)*10+1,KKep[K,3],True)
           else PutMyImage((X-1)*10+1,(Y-1)*10+1,KKep[K,4],True);
  end;
Function UresAlap(No:Byte):Boolean;
  Begin
    UresAlap:=(Tabla[AlapPos[No,1,1],AlapPos[No,1,2]]=0)and
              (Tabla[AlapPos[No,2,1],AlapPos[No,2,2]]=0)and
              (Tabla[AlapPos[No,3,1],AlapPos[No,3,2]]=0);
  end;
Function JoIrany(K,Ir:Byte):Boolean;
  begin
    If Ir=0 then begin
                   JoIrany:=True;
                   exit;
                 end;
    JoIrany:=not (Tabla[KPos[K,1,1]+Dx[Ir],KPos[K,1,2]+Dy[Ir]] in [100,K]);
    If (K in [1,2]) and (Tabla[KPos[K,1,1]+Dx[Ir],KPos[K,1,2]+Dy[Ir]] in [1,2])
    then JoIrany:=False;
  end;
Procedure KukacMegy(K,Ir:Byte);
  Var Ox,Oy,Fx,Fy,R,I,J:Byte;
  label vissza;
  Begin
    If Ir=5 then exit;
    If Ir=0 then begin
                   For I:=1 to KHossz[K] div 2 do
                   begin
                     Fx:=KPos[K,I,1];Fy:=KPos[K,I,2];
                     KPos[K,I,1]:=KPos[K,KHossz[K]-I+1,1];
                     KPos[K,I,2]:=KPos[K,KHossz[K]-I+1,2];
                     KPos[K,KHossz[K]-I+1,1]:=Fx;
                     KPos[K,KHossz[K]-I+1,2]:=Fy;
                   end;
                   RukvercKukac(K);
                   exit;
                 end;
    Fx:=KPos[K,1,1]+Dx[Ir];
    Fy:=KPos[K,1,2]+Dy[Ir];
    R:=Tabla[Fx,Fy];
    Tabla[Fx,Fy]:=K;
    Tabla[KPos[K,KHossz[K],1],KPos[K,KHossz[K],2]]:=0;
    Ox:=KPos[K,KHossz[K],1];
    Oy:=KPos[K,KHossz[K],2];
    For I:=KHossz[K]-1 downto 1 do KPos[K,I+1]:=KPos[K,I];
    KPos[K,1,1]:=Fx;
    KPos[K,1,2]:=Fy;
    MoveKukac(K,Ox,Oy);
    vissza:
    if R<>0
    then begin
           Case R of
             1..4:Begin
                    If ((KPos[R,1,1]=Fx)and(KPos[R,1,2]=Fy))
                    then Begin
                           KPont[K]:=KPont[K]+500;
                           Kiirt:=KisKep[10];
                           Kiiras:=1;
                           KiirasTimer:=0;
                           If (Random(30)=0)and(K>2)
                           then begin
                                  Inc(KElet[K]);
                                  Kiirt:=Ajandek[10].Szoveg;
                                  Kiiras:=3;
                                  KiirasTimer:=0;
                                  SetMusic(Ajandek[10].Music,0);
                                  SetMusic(Ajandek[10].Music,0);
                                end;
                           K:=R;
                           R:=100;
                           Goto Vissza;
                         end;
                    For I:=2 to KHossz[R] do
                      if (KPos[R,I,1]=Fx)and(KPos[R,I,2]=Fy) then break;
                    For J:=I+1 to KHossz[R] do Tabla[KPos[R,J,1],KPos[R,J,2]]:=6;
                    For J:=I+1 to KHossz[R] do Kinyul(R,KPos[R,J,1],KPos[R,J,2],2);
                    KHossz[R]:=I-1;
                    R:=6;
                    Goto Vissza;
                  end;
             5..15:Begin
                     if R=15 then Dec(BonusNo);
                     if (Ajandek[R].Music.MusicLen<>0)
                     then SetMusic(Ajandek[R].Music,0);
                     if Data.Sound=1 then begin
                                            Sound(1000);
                                            delay(15);
                                            nosound;
                                          end;
                     If Ajandek[R].Szoveg<>nil
                     then begin
                            Kiirt:=Ajandek[R].Szoveg;
                            Kiiras:=Ajandek[R].Kiiras;
                            if (K<2) and (R in [10,15]) then Kiiras:=0;
                            KiirasTimer:=0;
                          end;
                    KPont[K]:=KPont[K]+Ajandek[R].DPont;
                    If Ajandek[R].Lepes<>65535 then LepesTime[K]:=Ajandek[R].Lepes;
                    If Ajandek[R].LepesSz<>-1
                    then LepesTime[K]:=Round(LepesTime[K]*Ajandek[R].LepesSz);
                    If Ajandek[R].Szivas<>65535
                    then begin
                           Szivas[K]:=True;
                           SzivasMax[K]:=Ajandek[R].Szivas;
                           SzivasTimer[K]:=0;
                         end;
                    If Ajandek[R].DHossz>0
                    then begin
                           For i:=KHossz[K]+1 to KHossz[K]+Ajandek[R].DHossz do
                           begin
                             KPos[K,i,1]:=KPos[K,i-1,1];
                             KPos[K,i,2]:=KPos[K,i-1,2];
                           end;
                         end;
                    If Ajandek[R].DHossz<0
                    then begin
                           If KHossz[K]+Ajandek[R].DHossz<=1 then begin
                                                                    Tabla[Fx,Fy]:=6;
                                                                    Kinyul(K,Fx,Fy,1);
                                                                    R:=100;
                                                                    Goto Vissza;
                                                                  end;
                           For i:=KHossz[K] downto KHossz[K]+Ajandek[R].DHossz+1 do
                           Tabla[KPos[K,i,1],KPos[K,i,2]]:=6;
                           For i:=KHossz[K] downto KHossz[K]+Ajandek[R].DHossz+1 do
                           Kinyul(K,KPos[K,i,1],KPos[K,i,2],i);
                         end;
                    KHossz[K]:=KHossz[K]+Ajandek[R].DHossz;
                    If Ajandek[R].DElet>0 then KElet[K]:=KElet[K]+Ajandek[R].DElet;
                    If Ajandek[R].DElet<0
                    then begin
                           KElet[K]:=KElet[K]+Ajandek[R].DElet+1;
                           Tabla[Fx,Fy]:=6;
                           Kinyul(K,Fx,Fy,1);
                           R:=100;
                           Goto Vissza;
                         end;
                    If @Ajandek[R].EgyebProc<>nil
                    then begin
                           {gotoxy(1,24);write(k,'  ',fx,':',fy);}
                           Ajandek[R].EgyebProc(K,Fx,Fy);
                         end;
                  end;
             100:begin
                   SetMusic(PlusMusic[3],0);
                   if Data.Sound=1 then begin
                                            Sound(2000);
                                            delay(50);
                                            nosound;
                                          end;
                   if (K>2) and (KElet[K]<=0) and (not OrokElet)then Vege;
                   if KElet[K]>0 then Dec(KElet[K]);
                   J:=0;
                   Repeat
                     i:=Random(4)+1;
                     inc(j);
                   until ((not (Tabla[AlapPos[I,1,1],AlapPos[I,1,2]] in [1..4]))and
                          (not (Tabla[AlapPos[I,2,1],AlapPos[I,2,2]] in [1..4]))and
                          (not (Tabla[AlapPos[I,3,1],AlapPos[I,3,2]] in [1..4])))or
                          (j>50);
                   for j:=2 to KHossz[K] do Tabla[KPos[K,J,1],KPos[K,J,2]]:=6;
                   for j:=2 to KHossz[K] do Kinyul(K,KPos[K,J,1],KPos[K,J,2],2);
                   KHossz[K]:=3;
                   For J:=1 to 3 do begin
                                      KPos[K,J,1]:=Alappos[I,J,1];
                                      KPos[K,J,2]:=Alappos[I,J,2];
                                      Tabla[KPos[K,J,1],KPos[K,J,2]]:=K;
                                    end;
                   LepesTime[K]:=NormalLepes[K];
                   Szivas[K]:=False;
                   PutKukac(K);
                 end;
           end;
           InfoLine(0);
         end;
  end;
Procedure AjandekKirak(I:Integer);
  var x,y:byte;
      l:longint;
  begin
    l:=0;
    repeat
      x:=Random(MaxX)+1;
      y:=Random(MaxY)+1;
      inc(l);
      If l>=10000 then exit;
    until Tabla[x,y]=0;
    Tabla[x,y]:=Ajandek[I].Szam;
    If I=15 then inc(BonusNo);
{    if crtmode then exit;}
    PutMyImage((X-1)*10,(Y-1)*10,Ajandek[I].Kep,True);
  end;
Procedure Spree(Kukac,X,Y:byte);
  var i:integer;
  begin
    for i:=1 to 15 do AjandekKirak(12);
  end;
Procedure Kod(Kukac,X,Y:byte);
  begin
    if Kukac>2 then SzivasMax[Kukac]:=500;
  end;
Function GetGepKukacIrany(K:Byte):Byte;
  var Max,T:Longint;
      M,I,J:Byte;
  begin
    Max:=2000;
    GetGepKukacIrany:=0;
    For M:=3 to Ord(Player2)+3 do
      For I:=1 to KHossz[M] do
        For J:=1 to 4 do
          Begin
            If not JoIrany(K,J) then Continue;
            T:=Sqr((KPos[K,1,1]+Dx[J])-(KPos[M,I,1]))+
               Sqr((KPos[K,1,2]+Dy[J])-(KPos[M,I,2]));
            If T<=Max then begin
                             GetGepKukacIrany:=J;
                             Max:=T;
                           end;
          end;
    KukacTimer[K]:=0;
  end;
Function GetPlayerIrany(K:Byte):Byte;
  var I:Byte;
  begin
    If Key[Keys[K,5]] then begin
                             Paused:=TRUE;
                             repeat until not Key[Keys[K,5]];
                             Paused:=FALSE;
                             GetPlayerIrany:=0;
                             KukacTimer[K]:=0;
                             exit;
                           end;
    For I:=1 to 4 Do
      If Key[Keys[K,I]] and JoIrany(K,I) then begin
                                                GetPlayerIrany:=I;
                                                KukacTimer[K]:=0;
                                                exit;
                                              end;
    GetPlayerIrany:=5;
  end;

Procedure KeyProc;
  begin
    {$IFDEF COUNTRY}
    If Key[MKey] and(Data.Music>0)
    then begin
           PotBool:=Paused;
           Paused:=True;
           Mute;
           Repeat Until not Key[MKey];
           Paused:=PotBool;
         end;
    If Key[GPlus] and(Data.Music>0)
    then begin
           PotBool:=Paused;
           Paused:=True;
           IncVolume;
           Repeat Until not Key[GPlus];
           Paused:=PotBool;
         end;
    If Key[GMinus] and(Data.Music>0)
    then begin
           PotBool:=Paused;
           Paused:=True;
           DecVolume;
           Repeat Until not Key[GMinus];
           Paused:=PotBool;
         end;
    If Key[PGUP] and(Data.Music>0)
    then begin
           PotBool:=Paused;
           Paused:=True;
           IncQuality;
           Repeat Until not Key[PGUP];
           Paused:=PotBool;
         end;
    If Key[PGDN] and(Data.Music>0)
    then begin
           PotBool:=Paused;
           Paused:=True;
           DecQuality;
           Repeat Until not Key[PGDN];
           Paused:=PotBool;
         end;
    {$ENDIF}
    If Key[PKey]
    then if Paused
         then begin
                Repeat until Not Key[PKey];
                If Kezdes then Kezdes:=False
                          else Paused:=FALSE;
              end
         else begin
                Paused:=TRUE;
                Repeat until Not Key[PKey];
              end;
  end;

Procedure InitPictures;
  var s:string;
      i,j,size:Word;
      T:Text;
      F:file;
      sx,sy:word;
      p:pointer;
  begin
    bgi:='';
    initgr(SVGA256,0);
    for i:=0 to 255 do SetRGBPal(i,0,0,0);

    { A t bla adatainak beolvas sa }
    FillChar(Tabla,sizeof(tabla),#0);
    Assign(T,'TABLA.DAT');
    Reset(T);
    For i:=1 to MaxY do
    Begin
      Readln(T,S);
      For J:=1 to MaxX do
        If S[J*2]='#' Then Tabla[J,I]:=100;
    end;
    Close(T);

    { Az aj nd‚kok k‚peinek beolvas sa }
    Assign(F,'PIC.DAT');
    Reset(F,1);

    {*****  A t bla fel‚p¡t‚se  *****}
    ReadImageFromFile(F,P);
    ReadImageFromFile(F,Hatter);
    for i:=1 to maxx do
      for j:=1 to maxy do
        if tabla[i,j]=100 then putmyimage((i-1)*10,(j-1)*10,p,true);
    FreeImage(P);

    ReadImageFromFile(F,KisKep[1]);
    ReadImageFromFile(F,KisKep[2]);

    for i:=1 to 4 do
      for j:=1 to 4 do if ReadImageFromFile(F,KKep[i,j])<>0 then write(#7);

    for i:=5 to 15 do ReadImageFromFile(F,Ajandek[i].Kep);

    {*****  Kis Kukacok rajta!  *****}
    For i:=3 to 9 do ReadImageFromFile(F,KisKep[i]);

    For I:=1 to KisKukacNo do KisKukac[I].Mozg;
    KellKiiras;
    SetOutPutScreen(AlsoCsik);
    FillChar(AlsoCsik^,SizeOf(AlsoCsik^),#0);
    For I:=1 to KisKukacNo do KisKukac[I].Kirak;
    Kiir;
    Valtott:=False;
    Move(AlsoCsik^,Ptr($A000,320*188)^,SizeOf(AlsoCsik^));
    SetOutPutScreen(@Screen);

    {*****   A Sz”vegek   ****}
    ReadImageFromFile(F,Ajandek[5].Szoveg);
    ReadImageFromFile(F,Ajandek[14].Szoveg);
    ReadImageFromFile(F,Ajandek[13].Szoveg);
    ReadImageFromFile(F,Ajandek[11].Szoveg);
    ReadImageFromFile(F,Ajandek[10].Szoveg);
    ReadImageFromFile(F,KisKep[10]);
    ReadImageFromFile(F,Ajandek[15].Szoveg);
    ReadImageFromFile(F,KisKep[11]);
    close(F);


    {*****  Az inform ci¢s r‚sz fel‚p¡t‚se  *****}
{    SetRGBPal(254, 7, 8,61);SetRGBPal(253,38,38,62);
    SetRGBPal(252,62,59, 7);SetRGBPal(251, 0,50,50);
    SetRGBPal(250, 0,55, 0);SetRGBPal(249, 0,40, 0);}
    setcolor(58);
    putmyimage(0,172,kiskep[1],false);
    settextjustify(lefttext,toptext);
    outtextxy(20,172,'pont:');
    outtextxy(20,181,'‚let:');
    if Player2 then
    begin
      putmyimage(304,172,kiskep[2],false);
      settextjustify(righttext,toptext);
      outtextxy(300,172,':pont');
      outtextxy(300,181,':‚let');
    end;
    setrgbpal(248,63,10,10);
    InfoLine(1);

{    if crtmode then begin
                      closegraph;
                      cursoroff;
                    end;}

    PutKukac(1);
    PutKukac(2);
    PutKukac(3);
    If Player2 then PutKukac(4);
    LoadPalette('Kimittud.pal');
  end;
procedure param;
  begin
    if paramcount<>1 then halt(8);
    if paramstr(1)<>'úõðëæáÜ×ÒÍÈ' then halt(8);
    Move(Data.Keys1,Keys[3],SizeOf(TKeys));
    Move(Data.Keys2,Keys[4],SizeOf(TKeys));
    Player2:=(Data.Players=2);
  end;
Procedure InitMusic;
  var F:File;
  begin
    Assign(f,'KIMITTUD.SFX');
    if Data.Sound>1 then
    begin
      reset(F,1);
      ReadMusicFromFile(F,PlusMusic[1],nil);     {  KEZD(Count)  }
      ReadMusicFromFile(F,PlusMusic[2],nil);     {  VEGE(Baby)   }
      ReadMusicFromFile(F,Ajandek[6].Music,nil); {  BARMI(Cluck) }
      ReadMusicFromFile(F,Ajandek[15].Music,nil);{  MEGINTIZEZER(m_8_22) }
      ReadMusicFromFile(F,Ajandek[14].Music,nil);{  FEKLEV(MeepMeep)     }
      ReadMusicFromFile(F,Ajandek[7].Music,nil); {  JOPONT(Hi)   }
      ReadMusicFromFile(F,Ajandek[8].Music,nil); {  FAGYI(Open)  }
      ReadMusicFromFile(F,Ajandek[10].Music,nil);{  EXTRALIFE(Sfx4)      }
      ReadMusicFromFile(F,PlusMusic[3],nil);     {  KINYUL(Aaaa) }
      ReadMusicFromFile(F,Ajandek[5].Music,nil); {  SAAAJT       }
      Move(Ajandek[7].Music,Ajandek[13].Music,SizeOf(MusicType));
      Move(Ajandek[8].Music,Ajandek[12].Music,SizeOf(MusicType));
      Move(Ajandek[8].Music,Ajandek[9].Music,SizeOf(MusicType));

      close(F);
    end;
    if Data.Sound>1 then SetMusic(PlusMusic[1],1)
                    else begin
                           Kezdes:=False;
                           Paused:=False;
                         end;
  end;
Procedure Start;
  var I,J:Byte;
  begin
    sbinit;
    FillChar(KukacTimer,SizeOf(KukacTimer),#0);
    FillChar(SzivasTimer,SizeOf(SzivasTimer),#0);
    FillChar(Szivas,SizeOf(Szivas),#0);
    FillChar(KHossz,SizeOf(KHossz),#3);
    FillChar(KPont,SizeOf(KPont),#0);
    FillChar(KElet,SizeOf(KElet),#3);

    Randomize;
    Timer:=0;
    MusicTimer:=1;

    Data.ExitCode:=0;
    Paused:=TRUE;
    Kezdes2:=TRUE;
    Kezdes:=True;
    KiirasTimer:=0;
    Kiiras:=0;
    BonusNo:=0;
    Player2:=false;
    Valtott:=False;
{$IFDEF VEGLEGES}
    Param;
{$ENDIF}
    LepesTime:=NormalLepes;
    MaxAjandek:=7000;
    AjandekTimer:=0;
    New(AlsoCsik);
    for i:=1 to KisKukacNo do KisKukac[I].Init(i*30,7);

{    crtmode:=false;}
{    crtmode:=true;{}

    FillChar(PlusMusic[0],SizeOf(PlusMusic[0]),#0);
    SetMusic(PlusMusic[0],1);
    SetMusic(PlusMusic[0],2);
    SetMusic(PlusMusic[0],3);
    SetMusic(PlusMusic[0],4);

    For I:=1 to 4 do
      For J:=1 to 3 do begin
                         KPos[I,J,1]:=AlapPos[I,J,1];
                         KPos[I,J,2]:=AlapPos[I,J,2];
                       end;
    InitPictures;
    For I:=1 to 3+Ord(Player2) do
      For J:=1 to 3 do Tabla[KPos[I,J,1],KPos[I,J,2]]:=I;

    {$IFDEF COUNTRY}
    If Data.Music>0 then begin
                           InitModFile;
                           SetQuality(Data.MusicQ);
                           Kezdes2:=True;
                         end
                    else Kezdes2:=False;
    {$ENDIF}
    getintvec($1c,Old);
    setintvec($1c,@ora);
    SetTimerHz(11025);
    initmusic;
    initkey;
  end;

Procedure Vege;
  var a,b:byte;
  begin
    putmyimage(160-GetSx(KisKep[11]) div 2,188,KisKep[11],false);
    EndKey;
    {$IFDEF COUNTRY}
    Stopped:=1;
    If Data.Music>0 then DoneModFile;
    Data.MusicQ:=MusicQuality;
    {$ENDIF}
    SetMusic(PlusMusic[2],1);
    For a:=5 to 15 do
    begin
      FreeImage(Ajandek[a].Kep);
      if Ajandek[a].Szoveg<>nil then FreeImage(Ajandek[a].Szoveg);
      If (Ajandek[a].Music.MusicLen<>0)and
         not(a in [9,13,12]) then FreeMusic(Ajandek[a].Music);
    end;
    For a:=1 to 11 do FreeImage(KisKep[a]);
    For a:=1 to 4 do
      For b:=1 to 4 do FreeImage(KKep[a,b]);
    FreeImage(Hatter);
    DisPose(AlsoCsik);
    repeat until (MusicCount[1]<=PlusMusic[2].MusicLen-7000)or(Data.Sound<2);
    SetMusic(PlusMusic[0],2);
    SetMusic(PlusMusic[0],3);
    SetMusic(PlusMusic[0],4);
    While KeyPressed do readkey;
    repeat until keypressed or (MusicCount[1]=0)or(Data.Sound<2);
    SetMusic(PlusMusic[0],1);
    If Data.Sound>1 then for a:=1 to 3 do FreeMusic(PlusMusic[a]);
    While KeyPressed do readkey;
    SetDefaultTimer;
    SetTimeFromCMOS;
    setintvec($1c,old);
{    if crtmode then cursoron;}
    Data.Pont1:=KPont[3];
    Data.Pont2:=KPont[4];
    Filer.Done;
    if paramstr(2)='2'
    then begin
           if KPont[3]>KPont[4]
           then Halt(1)
           else if KPont[3]=KPont[4] then Halt(3)
                                     else Halt(2);
         end
    else Halt(0);
  end;
begin
  Start;
  Repeat
    For MI:=1 to KisKukacNo do KisKukac[MI].Mozg;
    KellKiiras;
    if Valtott
    then begin
           For MI:=1 to KisKukacNo do KisKukac[MI].Kirak;
           Kiir;
           Valtott:=False;
           Move(AlsoCsik^,Ptr($A000,320*188)^,SizeOf(AlsoCsik^));
           SetOutPutScreen(@Screen);
         end;
    if AjandekTimer>=MaxAjandek
    then begin
           MaxAjandek:=Random(11000)+100;
           AjandekTimer:=0;
           MI:=Random(11)+5;
           if (MI=15)and(Random(3)<>0) then MI:=Random(11)+5;
           AjandekKirak(MI);
         end;
    For MI:=1 to 4 do
      if Szivas[MI] and (SzivasTimer[MI]>=SzivasMax[MI]) then begin
                                               LepesTime[MI]:=NormalLepes[MI];
                                               Szivas[MI]:=False;
                                             end;
    db:=0;
    If KukacTimer[1]>=LepesTime[1] then Begin
                                          Inc(db);
                                          MK[db]:=1;
                                        end;
    If KukacTimer[2]>=LepesTime[2] then Begin
                                          Inc(db);
                                          MK[db]:=2;
                                        end;
    If KukacTimer[3]>=LepesTime[3] then Begin
                                          Inc(db);
                                          MK[db]:=3;
                                        end;
    If Player2 and (KukacTimer[4]>=LepesTime[4]) then Begin
                                                        Inc(db);
                                                        MK[db]:=4;
                                                      end;
    While (db>0) and (Paused=FALSE) do
    begin
      MP:=Random(db)+1;
      if MK[MP]<3 then KukacMegy(MK[MP],GetGepKukacIrany(MK[MP]))
                  else KukacMegy(MK[MP],GetPlayerIrany(MK[MP]));
      For MI:=MP+1 To db do MK[MI-1]:=MK[MI];
      Dec(db);
    end;
{    if not crtmode and key[ckey]
    then begin
           crtmode:=true;
           closegraph;
           cursoroff;
         end;}
{    if crtmode then
    begin
      for mp:=1 to maxy do
      begin
        gotoxy(1,mp);
        for mi:=1 to maxx do
        begin
          textcolor(lightgray);
          if tabla[mi,mp]<100 then if tabla[mi,mp]=0 then
                                        write('úú')
                                   else write(tabla[mi,mp]:2)
                              else begin
                                     textcolor(white);
                                     write(tabla[mi,mp]-20:2);
                                   end;
        end;
      end;
    end;}
    if (Kezdes and (MusicCount[1]<=PlusMusic[1].MusicLen-6000))
    then begin
           Paused:=False;
           Kezdes:=False;
         end;
    {$IFDEF COUNTRY}
    If Kezdes2 and (Timer>=1100) then begin
                                         if Data.Music>0 then Play;
                                         Kezdes2:=False;
                                       end;
    {$ENDIF}
    KeyProc;
  Until Key[1];
  Data.ExitCode:=1;
  Vege;
end.