{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
uses crt,graph,mgraph,dos,filer,mmusic,mtime;
type ptip=array[1..2] of shortint;
     TTomb=Array[0..65520] of byte;
     PTomb=^TTomb;
     tombtip=array[1..304] of ptip;
     TKukac=object
              t:array[1..7] of ptip;
              count:word;
              szin:byte;
              procedure Init(MCount:word;MSzin:byte);
              procedure mozg;
            end;
const hely:array[1..6,1..2]of integer=((82,73),(165,73),(82,97),
                                       (165,97),(128,122),(181,122));
      Speak:Array[0..255] of Byte=
        (64,64,64,64,64,64,64,64,64,64,63,63,63,63,63,63,63,63,63,63,63,63,62,62,62,
         62,62,62,62,62,62,62,61,61,61,61,61,61,61,61,61,60,60,60,60,60,60,60,60,60,
         60,59,59,59,59,59,59,59,59,59,59,58,58,58,58,58,58,58,58,58,58,57,57,57,57,
         57,57,57,57,57,57,56,56,56,56,56,56,56,56,55,55,55,55,55,54,54,54,54,53,53,
         53,53,52,52,52,51,51,50,50,49,49,48,48,47,46,45,44,43,42,41,40,39,38,37,36,
         35,34,33,32,31,30,29,28,27,26,25,24,23,22,21,20,19,18,17,17,16,16,15,15,14,
         14,13,13,13,12,12,12,12,11,11,11,11,10,10,10,10,10, 9, 9, 9, 9, 9, 9, 9, 9,
          9, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 7, 7, 7, 7, 7, 7, 7, 6, 6, 6, 6, 6,
          6, 6, 6, 6, 6, 6, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 4, 4, 4, 4, 4, 4, 4, 4, 4,
          4, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1,
          1, 1, 1, 1, 1, 1);
var k:array[1..4,1..2] of pointer;
    KiMitTud,GandB,hatter,Old:pointer;
    kukac:array[1..38] of TKukac;
    sound:boolean;
    Count:Word;
    Music:MusicType;
    mi,mj,time,p:byte;
    player2:boolean;
    ch:char;
    dd:^Tombtip;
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
Procedure InitSpeaker;
  begin
    Port[$43]:=176;
    Port[$61]:=Port[$61] or 3;
  end;
Procedure SoundOut(B:Byte);Assembler;
  Asm
     cmp  Data.Sound,0
     je   @VEGE

     cmp  Data.Sound,2
     je   @SB

     mov   bl,B
     xor   bh,bh
     mov   al,[Speak+bx].BYTE
     mov   cl,2
     mul   cl
     mov   cl,al
     mov   ch,ah
     mov   dx,42h
     out   dx,al
     mov   al,ah
     out   dx,al
     jmp   @VEGE

  @SB:
     mov dx,22Ch
  @1:in al,dx
     rol al,1
     jb @1
     mov al,10h
     out dx,al
     mov dx,22Ch
  @2:in al,dx
     rol al,1
     jb @2
     mov al,B
     out dx,al
  @VEGE:
  end;
Procedure Ora2;interrupt;
  begin
    if (Music.MusicLen=0)or(Count=Music.MusicLen-2) then exit;
    SoundOut(PTomb(Music.MusicP)^[Count]);
    inc(Count);
  end;
procedure Ora;interrupt;
  begin
    inc(time);
    if time>4 then
    begin
      for time:=1 to 38 do kukac[time].mozg;
      time:=0;
    end;
  end;
procedure TKukac.Init(MCount:word;MSzin:byte);
  var x,y:byte;
      i:word;
  begin
    Count:=MCount;
    Szin:=MSzin;
    x:=1;y:=1;
    for i:=1 to count do
    begin
      x:=x+dd^[i,1];
      y:=y+dd^[i,2];
    end;
    for i:=1 to 7 do
    begin
      t[i,1]:=x;
      t[i,2]:=y;
    end;
    putmyimage(4+(t[1,1]-1)*10,5+(t[1,2]-1)*10,k[szin,1],true);
  end;
procedure TKukac.Mozg;
  var i:byte;
  begin
    for i:=7 downto 2 do
    begin
      if (i=7) and not((t[7,1]=t[6,1])and(t[7,2]=t[6,2]))
      then putmyimage(4+(t[i,1]-1)*10,5+(t[i,2]-1)*10,Hatter,true);
      t[i]:=t[i-1];
      if i=2 then putmyimage(4+(t[i,1]-1)*10,5+(t[i,2]-1)*10,k[szin,2],true);
    end;
    inc(count);
    t[1,1]:=t[1,1]+dd^[count,1];
    t[1,2]:=t[1,2]+dd^[count,2];
    if count=304 then count:=0;
    putmyimage(4+(t[1,1]-1)*10,5+(t[1,2]-1)*10,k[szin,1],true);
  end;
procedure mdemo;
  var i,j:integer;
      f:file;

  begin
    Sound:=True;
    Case Data.Sound of
      0:Sound:=False;
      1:InitSpeaker;
      2:SBInit;
    end;
    Assign(f,'KIMITTUD.SFX');
    If sound
    then begin
           Reset(f,1);
           seekToMusic(F,5);
           ReadMusicFromFile(F,Music,nil);
           Close(f);
         end
    else Music.MusicLen:=0;
    Count:=0;


    setrgbpal(252,63,60,7);
    setrgbpal(253,38,38,63);
    setrgbpal(254,84,7,62);
    delay(50);
    setcolor(0);
    for i:=0 to 48 do
    begin
      line(113,i-1,120,i-1);
      putmyimage(90,i,GandB,true);
      delay(13);
    end;
    delay(250);
    putmyimage(76,92,kimittud,true);
    SetTimerHz(11025);
    getintvec($1c,old);
    SetIntVec($1c,@Ora2);
    delay(10);
    For i:=0 to 36 do
    begin
      if (i>0)and(i<33) then PutMyImage((i-1)*10,150,K[1,1],True);
      for j:=i-1 downto i-3 do
        if (j>0)and(j<33) then PutMyImage((j-1)*10,150,K[1,2],True);
      if (i-4>0)and(i-4<33) then PutMyImage((i-4-1)*10,150,Hatter,True);
      delay(10);
    end;
    delay(1000);
    SetDefaultTimer;
    SetTimeFromCMOS;
    SetIntVec($1c,old);
  {  putmyimage(139,90,GandB,False);
                  for i:=0 to 100 do
                  begin
                    setrgbpal(252,(63*i)div 100,(60*i)div 100,(7*i)div 100);
                    setrgbpal(253,(38*i)div 100,(38*i)div 100,(63*i)div 100);
                    setrgbpal(254,(8*i)div 100,(7*i)div 100,(62*i)div 100);
                    delay(20);
                  end;
                  delay(50);
                  for i:=100 downto 0 do
                  begin
                    setrgbpal(252,(63*i)div 100,(60*i)div 100,(7*i)div 100);
                    setrgbpal(253,(38*i)div 100,(38*i)div 100,(63*i)div 100);
                    setrgbpal(254,(8*i)div 100,(7*i)div 100,(62*i)div 100);
                    delay(20);
                  end;
                end;}
  end;
procedure init;
  var f:file;
      g:file of tombtip;
      sc:^screen256tip;
      x,y:byte;
      i,j:integer;
  begin
    bgi:='';
    initgr(svga256,0);

    assign(f,'menu.dat');
    reset(f,1);
    for i:=1 to 4 do
    begin
      readimagefromfile(f,k[i,1]);
      readimagefromfile(f,k[i,2]);
    end;
    readimagefromfile(f,GandB);
    readimagefromfile(f,KiMitTud);
    close(f);
    getmyimage(0,0,9,9,Hatter);
    new(dd);
    assign(g,'menet.dat');
    reset(g);
    read(g,dd^);
    close(g);

    if p=0 then mdemo;
    if P=0 then P:=1;
    PCXView('demo.kpc');
{    p:=1;
    player2:=false;}
    setcolor(78);
    if player2
    then begin
           line(177,83,191,83);line(197,83,235,83);
         end
    else begin
           line(95,83,109,83);line(115,83,153,83);
         end;
    putmyimage(hely[p,1],hely[p,2],k[1,1],true);
    if p=5 then putmyimage(hely[6,1],hely[6,2],K[1,1],true);
    randomize;
    for i:=1 to 38 do kukac[i].Init((i-1)*8,random(4)+1);
    getintvec($1c,old);
    setintvec($1c,@ora);
  end;
procedure param;
  var h:integer;
  begin
    if paramstr(1)<>'úõğëæáÜ×ÒÍÈ' then halt(8);
    Player2:=(Data.Players=2);
    P:=Data.MenuExitCode;
  end;
begin
  param;
  init;
  repeat
    ch:=readkey;
    putmyimage(hely[p,1],hely[p,2],hatter,true);
    if p=5 then putmyimage(hely[6,1],hely[6,2],hatter,true);
    if ch=#0
    then begin
           ch:=readkey;
           case ch of
             #80:case p of
                   1:p:=3;
                   2:p:=4;
                   3..4:p:=5;
                 end;
             #72:case p of
                   3:p:=1;
                   4:p:=2;
                   5:p:=3;
                 end;
             #77:case p of
                   1:p:=2;
                   3:p:=4;
                 end;
             #75:case p of
                   2:p:=1;
                   4:p:=3;
                 end;
           end;
         end
    else case ch of
           #9:if p<5 then inc(p)
                     else p:=1;
           ' ',#13:
               if p in [1,2]
               then begin
                      ch:=#1;
                      player2:=(P=2);
                      if p=1 then setcolor(78)
                             else setcolor(0);
                      line(95,83,109,83);line(115,83,153,83);
                      if p=2 then setcolor(78)
                             else setcolor(0);
                      line(177,83,191,83);line(197,83,235,83);
                    end;
           #27:begin
                 p:=0;
                 ch:=#13;
                 continue;
               end;
         end;
    putmyimage(hely[p,1],hely[p,2],k[1,1],true);
    if p=5 then putmyimage(hely[6,1],hely[6,2],k[1,1],true);
  until ch=#13;
  setintvec($1c,old);
  for mi:=1 to 4 do
  for mj:=1 to 2 do freeimage(k[mi,mj]);
  freeimage(hatter);
  freeimage(GandB);
  freeimage(KiMitTud);
  Data.Players:=Ord(Player2)+1;
  Data.MenuExitCode:=P;
  Done;
{  if player2 then inc(p,20)
             else inc(p,10);
  halt(p);}
end.