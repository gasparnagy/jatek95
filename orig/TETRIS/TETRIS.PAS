uses crt,graph,mgraph,{mpc,image,}keyint,Dos,demo;
type mattip=array[1..4] of string[4];
     formtip=array[1..7,1..4] of mattip;
const BAL=True;
      JOBB=False;
      MaxTime:shortint=10;
      PontErtek:array[1..7] of byte=(18,18,20,20,15,17,19);
      hely:array[1..7,1..2] of byte=((0,1),(2,1),(1,2),(1,2),(0,1),(0,0),(1,2));

var tabla:array[1..10,1..16] of char;
    alak:array[1..7,1..4] of pointer;
    form:formtip;
    OldTimerInt:pointer;
    Time,FordTime,TolTime:Longint;
    OLine:word;
    Score:LongInt;
    Level:Byte;
    ptabla:pointer;
    gameower:pointer;
    ui:byte;
    orgb,rgb:rgbtip;
type matrix=object
              mat:mattip;
              x,y,dx,dy:shortint;
              ox,oy:integer;
              num,ford,sx,sy:byte;
              alatt:pointer;
              function init(mnum:byte):boolean;
              function esik:boolean;
              function eltol(irany:boolean):boolean;
              function forgat(irany:boolean):boolean;
              function befer(mx,my:shortint):boolean;
              function hossz:byte;
              procedure berak;
              procedure kirajz(ki:boolean);
            end;
procedure matcsere(var mat1,mat2:mattip);
  var mat3:mattip;
  begin
    mat3:=mat1;
    mat1:=mat2;
    mat2:=mat3;
  end;
procedure ColorInt;interrupt;
  begin
    inc(time);
{    if time>=3 then}
    begin
      time:=0;
      getrgbpal(254,orgb[1],orgb[2],orgb[3]);
{      sound(orgb[2]);}
      for ui:=253 downto 240 do
      begin
        getrgbpal(ui,rgb[1],rgb[2],rgb[3]);
        setrgbpal(ui+1,rgb[1],rgb[2],rgb[3]);
      end;
      Setrgbpal(240,orgb[1],orgb[2],orgb[3]);
    end;
  end;
procedure pause;
  var ment:pointer;
  begin
    getmyimage(120,80,200,120,ment);
    setfillstyle(1,99);
    setcolor(109);
    bar(120,80,200,120);
    rectangle(120,80,200,120);
    rectangle(123,83,197,117);
    setcolor(141);
    settextjustify(centertext,centertext);
    outtextxy(160,100,'PAUSED');
    SetTextJustify(RightText,TopText);
    repeat
    until not (Key[29] and key[69]) and not key[pkey];
    pressedkey;
    repeat
    until pressedkey;
    putmyimage(120,80,ment,true);
    freeimage(ment);
    repeat
    until not (Key[29] and key[69]) and not key[pkey];
  end;
procedure hang(f,h:word);
  var w,i:word;
  begin
    for i:=1 to h div 3 do begin
                             sound(f);
                             crt.delay(2);
                             nosound;
                             crt.delay(1);
                           end;
  end;
procedure villam;FORWARD;
procedure dallam;
  begin
    VILLAM;EXIT;
    SetRGBPal(0,26+3*5,0,0);
    crt.delay(20);
    SetRGBPal(0,0,0,0);
    hang(523,212);
    SetRGBPal(0,0,26+3*5,0);
    crt.delay(5);
    SetRGBPal(0,0,0,0);
    hang(523,212);
    SetRGBPal(0,26+3*5,26,0);
    hang(396*3,156);
    SetRGBPal(0,0,0,0);
    crt.delay(8);
    SetRGBPal(0,0,0,60);
    crt.delay(50);
    SetRGBPal(0,0,0,0);
  end;
Procedure Hibahang;
  Var i:Word;
  Begin
    For I:=1 To 20 Do
    Begin
      sound(440-I*20);
      Delay(3);
    End;
    Nosound;
  End;
procedure villam;
  var r,b,i:byte;
  begin
    r:=0;b:=0;
    case random(3) of
      0:begin
          r:=26;
          b:=45;
        end;
      1:r:=26;
      2:b:=25;
    end;
    for i:=1 to 3 do
    begin
      SetRGBPal(0,r+i*5,0,b+i*5);
{      delay(30);}hibahang;
      SetRGBPal(0,0,0,0);
      delay(30);
    end;
  end;
procedure felfoly;
  var x,y:integer;
      i:integer;
      pot:pointer;
      scr:^screen256tip;
{  procedure putimage(x1,y1:integer;mp:pointer;mode:boolean);
  var count,sx,sy:word;
      mx,my:integer;
  begin
    sx:=memw[seg(mp^):ofs(mp^)];
    sy:=memw[seg(mp^):ofs(mp^)+2];
    count:=3;
    for my:=y1 to y1+sy-1 do
      for mx:=x1 to x1+sx-1 do
        begin
          inc(count);
          if (mode or (mem[seg(mp^):ofs(mp^)+count]<>0)) and
             (mx>=0) and (mx<320) and (my>=0) and (my<200)
          then scr^[my,mx]:=mem[seg(mp^):ofs(mp^)+count];
        end;
  end;}
  begin
    for y:=190 downto 10 do
    begin
      sound(1500-y*4);
      for x:=189 to 300 do if kep[y,x]=0 then kep[y,x]:=226;
      delay(1);
    end;
    nosound;
    crt.delay(300);
    new(scr);
    setintvec($1C,@ColorInt);
    getmyimage(120,0,200,120,pot);
    scr^:=kep;
    SetOutputScreen(scr);
    for i:=-20 to 40 do
    begin
      putmyimage(120,0,pot,true);
      putmyimage(122,i*2,gameower,false);
      Kep:=Scr^;
    end;
    SetOutputScreen(Ptr($A000,0));
    freeimage(pot);
    freeimage(gameower);
    crt.delay(800);
    setintvec($1C,OldTimerInt);
    dispose(scr);
    nosound;
  end;
function str(l:Longint;h:byte):string;
  var s:string;
  begin
    system.str(l:h,s);
    str:=s;
  end;
procedure top10;
  type dattype=record
                 name:string[6];
                 score:longint;
               end;
       top10type=array[1..10] of dattype;
  var f:file of top10type;
      top:top10type;
      dat:dattype;
      i,phely:byte;
      ch:char;
  function getpont(dat:longint):longint;
    begin
      dat:=not dat;
      dat:=dat+1995;
      getpont:=dat;
    end;
  function getdat(pont:longint):longint;
    begin
      pont:=pont-1995;
      pont:=not pont;
      getDat:=pont;
    end;
  function getss(s:string):string;
    var a:byte;
    begin
      for a:=1 to length(s) do
      s[a]:=char(not ord(s[a]));
      getss:=s;
    end;
  begin
    assign(f,'tetris.hi');
    {$I-}
      reset(f);
      if ioresult<>0 then begin
                            rewrite(f);
                            for i:=1 to 10 do
                            begin
                              top[i].name:='';
                              top[i].score:=getdat(0);
                            end;
                            write(f,top);
                            seek(f,0);
                          end;
      read(f,top);
      close(f);
    {$I+}
    for i:=1 to 10 do begin
                        top[i].name:=getss(top[i].name);
                        top[i].score:=getpont(top[i].score);
                      end;
    phely:=0;
    for i:=1 to 10 do
      if top[i].score<=score then begin
                                    phely:=i;
                                    break;
                                  end;
    if (phely<>0) and (phely<>10) then
      for i:=10 downto phely+1 do top[i]:=top[i-1];
    top[phely].name:='';
    top[phely].score:=score;
    putmyimage(104,18,ptabla,true);
    for i:=1 to 10 do
    begin
      if i=phely then setcolor(141)
                 else setcolor(109);
      SetTextJustify(LeftText,BottomText);
      OutTextXY(135,52+(i-1)*13,top[i].name);
      SetTextJustify(RightText,BottomText);
      OutTextXY(217,52+(i-1)*13,str(top[i].score,0));
    end;
    setfillstyle(1,99);
    setcolor(141);
    SetTextJustify(LeftText,BottomText);
    if phely<>0 then
    repeat
      setcolor(99);
      line(135,53+(phely-1)*13,135+34,53+(phely-1)*13);
      setcolor(141);
      if length(top[phely].name)<6
      then OutTextXY(135,52+(phely-1)*13,top[phely].name+'_')
      else OutTextXY(135,52+(phely-1)*13,top[phely].name);
      ch:=upcase(readkey);
      if ch=#0
      then ch:=readkey
      else case ch of
             #32..#255:top[phely].name:=top[phely].name+upcase(ch);
             #8:begin
                  delete(top[phely].name,length(top[phely].name),1);
                  bar(135,52+(phely-2)*13+3,135+34,52+(phely-1)*13);
                end;
           end;
    until ch=#13
    else readkey;
    setcolor(99);
    line(135,53+(phely-1)*13,135+34,53+(phely-1)*13);
    for i:=1 to 10 do begin
                        top[i].name:=getss(top[i].name);
                        top[i].score:=getdat(top[i].score);
                      end;
    reset(f);
    write(f,top);
    close(f);
  end;
procedure setlevel(mlevel:byte);
  begin
    MaxTime:=11-mlevel;
    if MaxTime<1 then MaxTime:=1;
    Level:=11-MaxTime;
    SetColor(Yellow);
    SetFillStyle(1,9*16+9);
    Bar(34,178,79,188);
    OutTextXY(79,177,Str(11-MaxTime,0));
  end;
procedure setline(MLine:Word);
  begin
    OLine:=MLine;
    SetColor(Yellow);
    SetFillStyle(1,9*16+9);
    Bar(34,153,79,163);
    OutTextXY(79,152,Str(OLine,0));
  end;
procedure setscore(MScore:LongInt);
  begin
    if (Score<(11-MaxTime)*2000) and (MScore>=(11-MaxTime)*2000)
    then setlevel(11-MaxTime+1);
    Score:=MScore;
    SetColor(Yellow);
    SetFillStyle(1,9*16+9);
    Bar(34,128,79,138);
    OutTextXY(79,127,Str(Score,0));
  end;
function matrix.init(mnum:byte):boolean;
  var i:byte;
  begin
    num:=mnum;
    ford:=1;
    mat:=form[num,ford];
    x:=4;
    for i:=1 to 4 do
      if (mat[1,i]='X') or (mat[2,i]='X') or (mat[3,i]='X') or (mat[4,i]='X')
      then begin
             dx:=i;
             break;
           end;
    for i:=1 to 4 do
      if (mat[i,1]='X') or (mat[i,2]='X') or (mat[i,3]='X') or (mat[i,4]='X')
      then begin
             dy:=i;
             break;
           end;
    y:=2-dy;
    sx:=getsx(alak[num,ford]);
    sy:=getsy(alak[num,ford]);
    init:=befer(x,y);
    alatt:=nil;
    kirajz(true);
  end;

function matrix.esik:boolean;
  var pot:pointer;
      my:byte;
      teltsor:boolean;
      i,j,tor:byte;
  begin
    if not befer(x,y+1)
    then begin
           esik:=false;
           berak;
           my:=16;
           tor:=0;
           repeat
             teltsor:=true;
             for i:=1 to 10 do if tabla[i,my]<>'X' then teltsor:=false;
             if teltsor then begin
                               for i:=my-1 downto 1 do
                                 for j:=1 to 10 do tabla[j,i+1]:=tabla[j,i];
                               for i:=1 to 10 do tabla[i,1]:=' ';
                               if my>1 then getmyimage(190,14,299,12+(my-1)*11,pot);
                               setcolor(0);
                               for i:=1 to 11 do
                               begin
                                 if my>1 then putmyimage(190,14+i,pot,true);
                                 line(190,13+i,299,13+i);
                               end;
                               if my>1 then freeimage(pot);
                               inc(tor);
                               SetLine(OLine+1);
                               SetScore(Score+100+(tor-1)*30);
                               if tor>=hossz
                               then begin
                                      teltsor:=true;
                                      for i:=1 to 10 do
                                        if tabla[i,16]='X'
                                        then teltsor:=false;
                                      if teltsor
                                      then begin
                                             Dallam;
                                             SetScore(Score+750);
                                           end
                                      else begin
                                             Villam;
                                             SetScore(Score+250);
                                           end;
                                    end
                               else hibahang;
                             end
                        else dec(my);
           until my=0;
           if alatt<>nil then freeimage(alatt);
           if tor=0 then begin
                           SetScore(Score+round((PontErtek[Num]+round(Y*0.4))*((Level+3)*0.25)));
                         end;
           exit;
         end;
    esik:=true;
    inc(y);
    kirajz(false);
    kirajz(true);
  end;

function matrix.eltol(irany:boolean):boolean;
  var mdx:shortint;
  begin
    if irany=bal then mdx:=-1
                 else mdx:=1;
    if not befer(x+mdx,y)
    then begin
           eltol:=false;
           exit;
         end;
    eltol:=true;
    x:=x+mdx;
    kirajz(false);
    kirajz(true);
  end;

function matrix.forgat(irany:boolean):boolean;
  var umat:mattip;
      uford,i:byte;
  begin
    if irany=bal then if ford=1 then uford:=4
                                else uford:=ford-1
                 else if ford=4 then uford:=1
                                else uford:=ford+1;
    umat:=form[num,uford];
    matcsere(umat,mat);
    if not befer(x,y) then begin
                             forgat:=false;
                             matcsere(umat,mat);
                             exit;
                           end;
    forgat:=true;
    ford:=uford;
    for i:=1 to 4 do
      if (mat[1,i]='X') or (mat[2,i]='X') or (mat[3,i]='X') or (mat[4,i]='X')
      then begin
             dx:=i;
             break;
           end;
    for i:=1 to 4 do
      if (mat[i,1]='X') or (mat[i,2]='X') or (mat[i,3]='X') or (mat[i,4]='X')
      then begin
             dy:=i;
             break;
           end;
    sx:=getsx(alak[num,ford]);
    sy:=getsy(alak[num,ford]);
    kirajz(false);
    kirajz(true);
  end;
function matrix.befer(mx,my:shortint):boolean;
  var i,j:byte;
      bef:boolean;
  begin
    bef:=true;
    for i:=1 to 4 do
      for j:=1 to 4 do if mat[i,j]='X'
                       then begin
                              if not(mx+j-1 in [1..10]) then bef:=false;
                              if not(my+i-1 in [1..16]) then bef:=false;
                              if bef and (tabla[mx+j-1,my+i-1]='X')
                              then bef:=false;
                            end;
    befer:=bef;
  end;
function matrix.hossz:byte;
  var h,i:byte;
  begin
    h:=0;
    for i:=1 to 4 do
      if (mat[i,1]='X') or (mat[i,2]='X') or (mat[i,3]='X') or (mat[i,4]='X')
      then inc(h);
    Hossz:=h;
  end;
procedure matrix.berak;
  var i,j:byte;
  begin
    for i:=1 to 4 do
      for j:=1 to 4 do if mat[i,j]='X' then tabla[x+j-1,y+i-1]:='X';
  end;
procedure matrix.kirajz(ki:boolean);
  var mx,my:integer;
  begin
    if ki then begin
                 if alatt<>nil then freeimage(alatt);
                 mx:=190+(x-1)*11{+(dx-1)*11};
                 my:=14+(y-1)*11{+(dy-1)*11};
                 ox:=mx;
                 oy:=my;
                 getmyimage(mx,my,mx+sx-1,my+sy-1,alatt);
                 putmyimage(mx,my,alak[num,ford],false);
               end
          else begin
                 putmyimage(ox,oy,alatt,true);
                 freeimage(alatt);
               end;
  end;

procedure TimerInt;interrupt;
  begin
    inc(time);
    if FordTime>0 then dec(FordTime);
    if TolTime>0 then dec(TolTime);
  end;


procedure betolt;
  var sx,sy:word;
      i,j:byte;
      f:file;
  begin
    assign(f,MDir+'elemek.dat');
    reset(f,1);
    for i:=1 to 7 do
      for j:=1 to 4 do
        begin
          blockread(f,sx,2);
          blockread(f,sy,2);
          seek(f,filepos(f)-4);
          getmem(alak[i,j],sx*sy+4);
          blockread(f,alak[i,j]^,sx*sy+4);
        end;
    blockread(f,sx,2);
    blockread(f,sy,2);
    seek(f,filepos(f)-4);
    getmem(ptabla,sx*sy+4);
    blockread(f,ptabla^,sx*sy+4);
    blockread(f,sx,2);
    blockread(f,sy,2);
    seek(f,filepos(f)-4);
    getmem(gameower,sx*sy+4);
    blockread(f,gameower^,sx*sy+4);
    close(f);
    assign(f,MDir+'mat.dat');
    reset(f,1);
    blockread(f,form,sizeof(form));
    close(f);
    for i:=1 to 10 do
      for j:=1 to 16 do tabla[i,j]:=' ';
    GetIntVec($1C,OldTimerInt);
    SetIntVec($1C,@TimerInt);
    InitKey;
  end;
procedure done;
  begin
    SetIntVec($1C,OldTimerInt);
    EndKey;
  end;
procedure delay(w:word);
  var ww:word;
  begin
    for ww:=1 to w do
      if Time<MaxTime then crt.delay(1)
                      else exit;
  end;

var mmatrix:matrix;
    ch:char;
    mi,mj:byte;
    next:byte;
    es:boolean;
begin
{  bgi:='c:\tp7\bgi';
  initgr(svga256,0);}
  DemoPlay;
  ClearDevice;
  SetTextStyle(Smallfont,HorizDir,4);
  SetTextJustify(RightText,TopText);
  mpcview(MDir+'alap.mpc');{}

{  rectangle(0,0,11,17);}
  setlevel(1);
  setline(0);
  setscore(0);
  betolt;
  randomize;
  next:=random(7)+1;
  repeat
    if not mmatrix.init(next)
    then begin
           for ui:=1 to 6 do
           begin
             mmatrix.init(next);
             next:=random(7)+1;
             setfillstyle(1,9*16+9);
             bar(93,136,136,180);
             putmyimage(93+hely[next,1]*5,136+hely[next,2]*5,alak[next,1],false);
             crt.delay(200+MaxTime-ui*5);
           end;
           felfoly;

           done;
           top10;
           closegraph;
           halt;
         end;
    next:=random(7)+1;
    setfillstyle(1,9*16+9);
    bar(93,136,136,180);
    putmyimage(93+hely[next,1]*5,136+hely[next,2]*5,alak[next,1],false);
    es:=false;
    fordtime:=0;
    TolTime:=0;
    repeat
      time:=0;
      repeat
        if Key[77] and (TolTime=0) then begin
                          mmatrix.eltol(jobb);
                          FordTime:=3;
                          crt.delay(80);
                          delay(70);
                        end;
        if Key[75] and (TolTime=0) then begin
                          mmatrix.eltol(bal);
                          FordTime:=3;
                          crt.delay(80);
                          delay(70);
                        end;
        if Key[72] and (FordTime=0) then begin
                                           mmatrix.forgat(bal);
                                           FordTime:=4;
                                           crt.delay(100);
                                           delay(100);
                                         end;
        if Key[80] then begin
                          if mmatrix.esik=false
                          then repeat
                                 es:=true;
                               until Time>=MaxTime
                          else delay(MaxTime);
                        end;
        if Key[SPACE] then begin
                             repeat
                             until mmatrix.esik=false;
                             es:=true;
                             repeat until not key[SPACE];
                           end;
        If Key[PgUp] then begin
                            SetLevel(Level+1);
                            repeat
                            until not Key[PgUp];
                          end;
        if (Key[29] and key[69]) or Key[PKEY] then pause;
        if Key[1] then begin
                         done;
                         closegraph;
                         halt;
                       end;
      until Time>=MaxTime;
{    for mi:=1 to 16 do
    begin
      for mj:=1 to 10 do if tabla[mj,mi]='X' then putpixel(mj,mi,white)
                                             else putpixel(mj,mi,0);
    end;
    for mi:=1 to 4 do
    for mj:=1 to 4 do if mmatrix.mat[mi,mj]='X'
                      then putpixel(mmatrix.x+mj-1,mmatrix.y+mi-1,lightred);
    bar(0,100,100,110);
    outtextxy(0,100,str(memavail));}

    until es or (mmatrix.esik=false);
    crt.delay(250);
  until Key[1];
  done;
  closegraph;
end.

11 14
21 13

11 41
21 42