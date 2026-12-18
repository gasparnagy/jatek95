{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
{$DEFINE VEGLEGES}
uses graph,mgraph,crt,Kiiro,filer,KeyInt;
const Szoveg:Array[1..7] of String=
        ('Hang:','Zene:','HangminìsÇg:','Billentyñzet1',
         'Billentyñzet2','','VêGE');
      KSz:Array[1..5] of String=
        ('Fel:','Le:','Ballra:','Jobbra:','Fordul†s:');
      Sz1:RGBTip=(0,16,62);
      Sz2:RGBTip=(0,47,62);
      Sz3:RGBTip=(0,30,16);
      Sz4:RGBTip=(0,62,47);
      Sz5:RGBTip=(0,5,45);
      Sz6:RGBTip=(0,15,5);
      SzX:Array[1..3] of Integer=(125,125,175);
      MM:Array[1..3,1..2] of byte=((0,2),(0,1),(1,5));
var F:File;
    P:Pointer;
    E:Array[1..3] of byte;
    I,j:Integer;
    S:Array[1..5] of String;
    pp,op:byte;
    ch:char;
    Kussol:Boolean;
label vissza,Vege;
Procedure SetKey(var K:TKeys);
  const fog:Set of Byte=[0,1,PKey,MKey,GPlus,GMinus,PGDN,PGUP,SHLEFT];
        konv:array[1..5] of byte=(2,4,3,1,5);
  var a,b:byte;
      ms:string;
      foglalt:set of byte;
  begin
    foglalt:=fog;
    for a:=100 downto 0 do
    begin
      for b:=1 to 7 do
        if (b=2) and kussol
        then SetRGBPal(b,Round(a*Sz5[1]/100),
                         Round(a*Sz5[2]/100),
                         Round(a*Sz5[3]/100))
        else SetRGBPal(b,Round(a*Sz1[1]/100),
                         Round(a*Sz1[2]/100),
                         Round(a*Sz1[3]/100));
      SetRGBPal(PP,Round(a*Sz2[1]/100),
                   Round(a*Sz2[2]/100),
                   Round(a*Sz2[3]/100));
      for b:=1 to 7 do
        if (b=2) and kussol
        then SetRGBPal(b+10,Round(a*Sz6[1]/100),
                            Round(a*Sz6[2]/100),
                            Round(a*Sz6[3]/100))
        else SetRGBPal(b+10,Round(a*Sz3[1]/100),
                            Round(a*Sz3[2]/100),
                            Round(a*Sz3[3]/100));
      delay(2);
    end;
    Delay(40);
    SetFillStyle(1,0);
    Bar(60,45,280,160);
    SetRGBPal(7,0,0,0);
    Delay(40);
    SetFillStyle(1,7);
    a:=1;
    Bar(81,45+a*14,81+GetTextLen('Ir†ny°t¢billenyñk')-1,55+a*14+1);
    MOutTextXY(81,45+a*14,'Ir†ny°t¢billenyñk',14);
    For I:=0 to 100 do
      begin
        SetRGBPal(7,
          Round(i*Sz2[1]/100),
          Round(i*Sz2[2]/100),
          Round(i*Sz2[3]/100));
        Delay(3);
      end;
    For a:=1 to 5 do SetRGBPal(a,0,0,0);
    For a:=21 to 15 do SetRGBPal(a,0,0,0);
    Delay(40);
    initkey;
    for a:=1 to 5 do
    begin
      B:=K[Konv[a]];
      ms:='['+KeyNames[b]+']';
      SetFillStyle(1,a+20);
      Bar(70+81,45+28+a*14,70+81+GetTextLen(ms)-1,55+28+a*14+1);
      MOutTextXY(70+81,45+28+a*14,ms,14);
      SetFillStyle(1,a);
      Bar(81,45+28+a*14,81+GetTextLen(KSz[a])-1,55+28+a*14+1);
      MOutTextXY(81,45+28+a*14,KSz[a],14);
      For I:=0 to 100 do
      begin
        SetRGBPal(a,
          Round(i*Sz1[1]/100),
          Round(i*Sz1[2]/100),
          Round(i*Sz1[3]/100));
        SetRGBPal(a+20,
          Round(i*Sz3[1]/100),
          Round(i*Sz3[2]/100),
          Round(i*Sz3[3]/100));
        Delay(3);
      end;
      Repeat Until not(LastKey in Foglalt);
      For I:=100 downto 0 do
      begin
        SetRGBPal(a+20,
          Round(i*Sz3[1]/100),
          Round(i*Sz3[2]/100),
          Round(i*Sz3[3]/100));
        Delay(2);
      end;
      Delay(40);
      SetFillStyle(0,0);
      Bar(70+81,45+28+a*14,70+81+GetTextLen(ms)-1,55+28+a*14+1);
      B:=LastKey;
      Foglalt:=Foglalt+[b];
      K[Konv[a]]:=b;
      ms:=KeyNames[b];
      SetFillStyle(1,a+20);
      Bar(70+81,45+28+a*14,70+81+GetTextLen(ms)-1,55+28+a*14+1);
      MOutTextXY(70+81,45+28+a*14,ms,14);
      For I:=0 to 100 do
      begin
        SetRGBPal(a+20,
          Round(i*Sz3[1]/100),
          Round(i*Sz3[2]/100),
          Round(i*Sz3[3]/100));
        Delay(4);
      end;
      Delay(40);
      repeat until not key[B];
      LastKey:=0;
    end;
    endkey;
    for a:=100 downto 0 do
    begin
      for b:=1 to 5 do SetRGBPal(b,Round(a*Sz1[1]/100),
                                   Round(a*Sz1[2]/100),
                                   Round(a*Sz1[3]/100));
      SetRGBPal(7,Round(a*Sz1[1]/100),
                  Round(a*Sz2[2]/100),
                  Round(a*Sz2[3]/100));
      for b:=1 to 5 do SetRGBPal(b+20,Round(a*Sz3[1]/100),
                                      Round(a*Sz3[2]/100),
                                      Round(a*Sz3[3]/100));
      delay(2);
    end;
    Delay(40);
    while keypressed do readkey;
  end;
begin
{$IFDEF VEGLEGES}
  if (paramcount<>1) or (paramstr(1)<>'˙ıÎÊ·‹◊“Õ»') then halt(8);
{$ENDIF}
  Kussol:=(Data.Sound=0);
  Betolt;
  E[1]:=Data.Sound;
  E[2]:=Data.Music;
  E[3]:=Data.MusicQ;
  Assign(F,'PIC.DAT');
  Reset(F,1);
  SeekToImage(F,13);
  ReadImageFromFile(F,P);
  S[1]:=SoundNames[E[1]];
  S[2]:=MusicNames[E[2]];
  S[3]:=QualityNames[E[3]];
  bgi:='';
  initgr(svga256,0);
  pcxview('BEALL.KPC');
  pp:=1;
  vissza:
  PutMyImage(66,60+(pp-1)*14,P,True);
  For I:=1 to 7 do SetRGBPal(I,0,0,0);
  For I:=11 to 13 do SetRGBPal(I,0,0,0);
  Delay(40);
  For I:=1 to 7 do Begin
                     if i=6 then continue;
                     SetFillStyle(1,I);
                     Bar(81,45+I*14,81+GetTextLen(Szoveg[i])-1,55+I*14+1);
                     MOutTextXY(81,45+I*14,Szoveg[i],14);
                     if i<4 then begin
                                   SetFillStyle(1,I+10);
                                   Bar(SzX[i],45+I*14,SzX[i]+GetTextLen(S[i])-1,55+I*14+1);
                                   MOutTextXY(SzX[i],45+I*14,S[i],14);
                                 end;
                   end;
  For I:=1 to 7 do SetRGBPal(I,Sz1[1],Sz1[2],Sz1[3]);
  SetRGBPal(pp,Sz2[1],Sz2[2],Sz2[3]);
  For I:=11 to 13 do SetRGBPal(I,Sz3[1],Sz3[2],Sz3[3]);
  if pp<4 then SetRGBPal(pp+10,Sz4[1],Sz4[2],Sz4[3]);
  if kussol then begin
                   SetRGBPal(2,Sz5[1],Sz5[2],Sz5[3]);
                   SetRGBPal(12,Sz6[1],Sz6[2],Sz6[3]);
                 end;
  Delay(40);
  SetFillStyle(1,0);
  Repeat
    if KeyPressed
    then begin
           ch:=Upcase(Readkey);
           if ch=#0 then ch:=readkey;
           op:=pp;
           case ch of
             #80:begin
                   if pp<7 then inc(pp)
                           else pp:=1;
                   if pp=6 then inc(pp);
                   if Kussol and (pp=2) then inc(pp);
                 end;
             #72:begin
                   if pp>1 then dec(pp)
                           else pp:=7;
                   if pp=6 then dec(pp);
                   if Kussol and (pp=2) then dec(pp);
                 end;
             #73:
               if PP<4 then begin
                              if E[PP]<MM[PP,2] then Inc(E[PP])
                                                else E[PP]:=MM[PP,1];
                              S[1]:=SoundNames[E[1]];
                              S[2]:=MusicNames[E[2]];
                              S[3]:=QualityNames[E[3]];
                              For I:=100 downto 0 do
                              begin
                                SetRGBPal(PP+10,
                                   Round(i*Sz4[1]/100),
                                   Round(i*Sz4[2]/100),
                                   Round(i*Sz4[3]/100));
                                Delay(5);
                              end;
                              delay(40);
                              SetFillStyle(1,0);
                              Bar(SzX[PP],45+PP*14,290,55+PP*14+1);
                              SetFillStyle(1,PP+10);
                              Bar(SzX[PP],45+PP*14,SzX[PP]+GetTextLen(S[PP])-1,55+PP*14+1);
                              MOutTextXY(SzX[PP],45+PP*14,S[PP],14);
                              For I:=0 to 100 do
                              begin
                                SetRGBPal(PP+10,
                                   Round(i*Sz4[1]/100),
                                   Round(i*Sz4[2]/100),
                                   Round(i*Sz4[3]/100));
                                Delay(5);
                              end;
                              if (pp=1)and(E[PP]=0)
                              then begin
                                     SetRGBPal(2,Sz5[1],Sz5[2],Sz5[3]);
                                     SetRGBPal(12,Sz6[1],Sz6[2],Sz6[3]);
                                     Kussol:=True;
                                   end;
                              if (pp=1) and Kussol and (E[PP]<>0)
                              then begin
                                     Kussol:=False;
                                     SetRGBPal(2,Sz1[1],Sz1[2],Sz1[3]);
                                     SetRGBPal(12,Sz3[1],Sz3[2],Sz3[3]);
                                   end;
                              Delay(40);
                            end;
             ' ',#81,#13:
               if PP<4 then begin
                              if E[PP]>MM[PP,1] then Dec(E[PP])
                                                else E[PP]:=MM[PP,2];
                              S[1]:=SoundNames[E[1]];
                              S[2]:=MusicNames[E[2]];
                              S[3]:=QualityNames[E[3]];
                              For I:=100 downto 0 do
                              begin
                                SetRGBPal(PP+10,
                                   Round(i*Sz4[1]/100),
                                   Round(i*Sz4[2]/100),
                                   Round(i*Sz4[3]/100));
                                Delay(5);
                              end;
                              delay(40);
                              SetFillStyle(1,0);
                              Bar(SzX[PP],45+PP*14,290,55+PP*14+1);
                              SetFillStyle(1,PP+10);
                              Bar(SzX[PP],45+PP*14,SzX[PP]+GetTextLen(S[PP])-1,55+PP*14+1);
                              MOutTextXY(SzX[PP],45+PP*14,S[PP],14);
                              For I:=0 to 100 do
                              begin
                                SetRGBPal(PP+10,
                                   Round(i*Sz4[1]/100),
                                   Round(i*Sz4[2]/100),
                                   Round(i*Sz4[3]/100));
                                Delay(5);
                              end;
                              if (pp=1)and(E[PP]=0)
                              then begin
                                     SetRGBPal(2,Sz5[1],Sz5[2],Sz5[3]);
                                     SetRGBPal(12,Sz6[1],Sz6[2],Sz6[3]);
                                     Kussol:=True;
                                   end;
                              if (pp=1) and Kussol and (E[PP]<>0)
                              then begin
                                     Kussol:=False;
                                     SetRGBPal(2,Sz1[1],Sz1[2],Sz1[3]);
                                     SetRGBPal(12,Sz3[1],Sz3[2],Sz3[3]);
                                   end;
                              Delay(40);
                            end
               else if ch=#13
                    then begin
                           if pp=7 then goto vege;
                           if pp=4 then SetKey(Data.Keys1)
                                   else SetKey(Data.Keys2);
                           SetFillStyle(1,0);
                           Bar(60,45,280,160);
                           goto vissza;
                         end;
           end;
           if pp<>op
           then begin
                  for i:=100 downto 0 do
                  begin
                    SetRGBPal(OP,Sz1[1]+Round(i*(Sz2[1]-Sz1[1])/100),
                                 Sz1[2]+Round(i*(Sz2[2]-Sz1[2])/100),
                                 Sz1[3]+Round(i*(Sz2[3]-Sz1[3])/100));
                    SetRGBPal(PP,Sz2[1]+Round(i*(Sz1[1]-Sz2[1])/100),
                                 Sz2[2]+Round(i*(Sz1[2]-Sz2[2])/100),
                                 Sz2[3]+Round(i*(Sz1[3]-Sz2[3])/100));
                    if OP<4 then
                    SetRGBPal(OP+10,Sz3[1]+Round(i*(Sz4[1]-Sz3[1])/100),
                                 Sz3[2]+Round(i*(Sz4[2]-Sz3[2])/100),
                                 Sz3[3]+Round(i*(Sz4[3]-Sz3[3])/100));
                    if PP<4 then
                    SetRGBPal(PP+10,Sz4[1]+Round(i*(Sz3[1]-Sz4[1])/100),
                                 Sz4[2]+Round(i*(Sz3[2]-Sz4[2])/100),
                                 Sz4[3]+Round(i*(Sz3[3]-Sz4[3])/100));
                    PutMyImage(66,60+(PP-1)*14+round(14*i*(OP-PP)/100),P,True);
                    delay(2);
                  end;
                  Delay(40);
                end;
           While KeyPressed do Readkey;
         end;
  until ch=#27;
  FreeImage(P);
  Felszabadit;
  halt;
  Vege:
  Data.Sound:=E[1];
  Data.Music:=E[2];
  Data.MusicQ:=E[3];
  FreeImage(P);
  Felszabadit;
  Done;
end.