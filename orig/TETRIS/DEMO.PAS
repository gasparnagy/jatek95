unit demo;
{ $DEFINE DISC}
interface
  uses mgraph;
  VAR MDir:string;
  kep:screen256tip absolute $a000:0;
  procedure SVGA256Proc;
  procedure LittProc;
  procedure DemoPlay;
Implementation
uses crt,graph,{mpc,image,}Dos;
const irxy:array[1..12,1..2] of real=((0,-5),(4,-4),(5,0),(4,4),
                                      (0,5),(-4,4),(-5,0),(-4,-4),
                                      (2,-4),(-2,4),(2,4),(-6,0));
      data:array[1..16,1..4] of byte=((109, 64,0,8),(131, 75,4,12),
                                      (142, 64,0,1),(164, 75,5,9),
                                      (186, 64,3,2),(197, 64,0,3),
                                      (120, 97,0,6),(131,108,3,10),
                                      (153, 97,7,5),(164,108,3,11),
                                      (186, 97,0,4),(142,130,0,5),
                                      (034,167,0,6),(048,175,0,5),
                                      (062,167,0,4),(076,173,0,3));
      sorrend:array[1..14] of byte=(2,4,5,6,1,3,9,12,7,11,8,10,7,11);
type bigyo=object
             p:pointer;
             alatta:pointer;
             ex,ey,x,y,ox,oy,sx,sy:integer;
             v,irany:byte;
             procedure init(mx,my:integer;mv,mirany:byte);
             procedure kirak;
             procedure mozg(count:word);
             procedure done;
           end;
var scr:^screen256tip;

procedure getmyimage(x1,y1,x2,y2:integer;var mp:pointer);
  var count,size,sx,sy:word;
      mx,my:integer;
  begin
    sx:=x2-x1+1;
    sy:=y2-y1+1;
    size:=sx*sy+4;
    getmem(mp,size);
    memw[seg(mp^):ofs(mp^)]:=sx;
    memw[seg(mp^):ofs(mp^)+2]:=sy;
    count:=3;
    for my:=y1 to y2 do
      for mx:=x1 to x2 do begin
                            inc(count);
                            mem[seg(mp^):ofs(mp^)+count]:=scr^[my,mx];
                          end;
  end;
procedure putimage(x1,y1:integer;mp:pointer;mode:boolean);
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
          if mode or (mem[seg(mp^):ofs(mp^)+count]<>0)
          then scr^[my,mx]:=mem[seg(mp^):ofs(mp^)+count];
        end;
  end;
procedure putdimage(x1,y1:integer;mp:pointer;mode:boolean);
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
  end;

procedure bigyo.init(mx,my:integer;mv,mirany:byte);
  begin
    x:=mx;ox:=x;ex:=x;
    y:=my;oy:=y;ey:=y;
    v:=mv;
    irany:=mirany;
    sx:=getsx(p);
    sy:=getsy(p);
    alatta:=nil;
  end;
procedure bigyo.kirak;
  begin
    if (x<0) or (x>319-sx) or (y<0) or (y>199-sy)
    then putdimage(x,y,p,false)
    else putimage(x,y,p,false);
  end;
procedure bigyo.mozg(count:word);
  begin
    if count>=v
    then begin
           x:=ex+round((count-v)*irxy[irany,1]);
           y:=ey+round((count-v)*irxy[irany,2]);
         end;
    kirak;
  end;
procedure bigyo.done;
  begin
    if alatta<>nil then freeimage(alatta);
    freeimage(p);
  end;

procedure SVGA256Proc;external;
{$L SVGA256.OBJ}
procedure LittProc;external;
{$L LITT.OBJ}
Function InitGr(GD,GM:integer):integer;
  begin
    case GD of
      VESA16:GD:=InstallUserDriver('VESA16',Nil);
      SVGA256:GD:=InstallUserDriver('SVGA256',Nil);
    end;
    registerbgidriver(@SVGA256Proc);
    registerbgifont(@LittProc);
    InitGraph(GD,GM,BGI);
    InitGr:=Graphresult;
  end;
Procedure DemoPlay;
  var bigyok:array[1..16] of bigyo;
      i,j:integer;
      egyeb:array[1..2] of pointer;
      Pal:^RGBPalTip;
  procedure beolv;
    var f:file;
        sx,sy:word;
        k:byte;
    begin
      assign(f,MDir+'demo.dat');
      reset(f,1);
      for k:=1 to 12 do
      begin
        blockread(f,sx,2);
        blockread(f,sy,2);
        seek(f,filepos(f)-4);
        getmem(bigyok[k].p,sx*sy+4);
        blockread(f,bigyok[k].p^,sx*sy+4);
      end;
      for k:=1 to 2 do
      begin
        blockread(f,sx,2);
        blockread(f,sy,2);
        seek(f,filepos(f)-4);
        getmem(egyeb[k],sx*sy+4);
        blockread(f,egyeb[k]^,sx*sy+4);
      end;
      for k:=13 to 16 do
      begin
        blockread(f,sx,2);
        blockread(f,sy,2);
        seek(f,filepos(f)-4);
        getmem(bigyok[k].p,sx*sy+4);
        blockread(f,bigyok[k].p^,sx*sy+4);
      end;
      close(f);
    end;
  begin
    bgi:='';
    registerbgidriver(@SVGA256Proc);
    registerbgifont(@LittProc);
    if initgr(svga256,0)<>0 then halt;
    LoadPalette(MDir+'Tetris.pal');
    beolv;
    new(scr);
    fillchar(scr^,sizeof(screen256tip),#0);
    for i:=1 to 16 do
      bigyok[i].init(data[i,1]+200*(i div 13),data[i,2],data[i,3],data[i,4]);

    for i:=30 downto 0 do begin
                            fillchar(scr^,sizeof(screen256tip),#0);
                        for j:=1 to 16 do bigyok[j].mozg(i);
                        kep:=scr^;
                      end;
    delay(300);
    putmyimage(107,62,egyeb[2],false);
    delay(150);
    putmyimage(108,55,egyeb[1],false);
    delay(200);
    for i:=1 to 8 do
    begin
      putmyimage(235+i,167,bigyok[13].p,true);
      putmyimage(262-i,167,bigyok[15].p,true);
      delay(10);
    end;
    for i:=1 to 16 do bigyok[i].done;
    delay(600);
    New(Pal);
    GetAllPalette(Pal^);
    for i:=50 downto 0 do
    begin
      OsztPalette(Pal^,i*2);
      delay(10);
    end;
    Dispose(Pal);
    dispose(scr);
  end;
begin
  {$IFDEF DISC}
    MDir:=ParamStr(0);
  {$ELSE}
    MDir:='c:\work\pas\egyeb\jatek\tetris\';
  {$ENDIF}
  while (mdir[length(mdir)]<>'\')and(mdir<>'') do delete(mdir,length(mdir),1);
end.