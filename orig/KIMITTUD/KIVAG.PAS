uses crt,graph,mgraph,mpc;
type keptip=array[0..199,0..319] of byte;
var kep:keptip absolute $A000:0;
    p:pointer;
    i:byte;
    f:file;
    mx1,mx2,my1,my2:integer;
    mch:char;
procedure getimage(x1,y1,x2,y2:integer;var mp:pointer);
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
                            mem[seg(mp^):ofs(mp^)+count]:=kep[my,mx];
                          end;
  end;
procedure putimage(x1,y1:integer;mp:pointer);
  var count,sx,sy:word;
      mx,my:integer;
  begin
    sx:=memw[seg(mp^):ofs(mp^)];
    sy:=memw[seg(mp^):ofs(mp^)+2];
    count:=3;
    for my:=y1 to y1+sy-1 do
      for mx:=x1 to x1+sx-1 do begin
                                 inc(count);
                                 if mem[seg(mp^):ofs(mp^)+count]<>0 then
                                 kep[my,mx]:=mem[seg(mp^):ofs(mp^)+count];
                               end;
  end;
procedure freeimage(var mp:pointer);
  var sx,sy:word;
  begin
    sx:=memw[seg(mp^):ofs(mp^)];
    sy:=memw[seg(mp^):ofs(mp^)+2];
    freemem(mp,sx*sy+4);
  end;
function sizeimage(mp:pointer):word;
  var sx,sy:word;
  begin
    sx:=memw[seg(mp^):ofs(mp^)];
    sy:=memw[seg(mp^):ofs(mp^)+2];
    sizeimage:=sx*sy+4;
  end;
procedure getpont(var mx,my:integer);
  var ch:char;
      m:byte;
      ox,oy:integer;
  begin
    repeat
      m:=getpixel(mx,my);
      ox:=mx;
      oy:=my;
      putpixel(mx,my,white);
      ch:=readkey;
      if ch=#0 then ch:=readkey;
      case ch of
        #77:inc(mx);
        #75:dec(mx);
        #72:dec(my);
        #80:inc(my);
        'd':inc(mx,5);
        'a':dec(mx,5);
        'w':dec(my,5);
        's':inc(my,5);
      end;
      putpixel(ox,oy,m);
    until ch=#13;
  end;
begin
  bgi:='c:\tp7\bgi';
  initgr(svga256,0);
  mx1:=1;my1:=1;
  repeat
  pcxview('demo02.pcx');

  getpont(mx1,my1);
  mx2:=mx1;my2:=my1;
  getpont(mx2,my2);
  getimage(mx1,my1,mx2,my2,p);
  rectangle(mx1,my1,mx2,my2);
  repeat
    mch:=upcase(readkey);
  until mch in['Y','N'];
  if mch='Y'
  then begin
         assign(f,'mit.dat');
         reset(f,1);
         seek(f,filesize(f));
         blockwrite(f,p^,sizeimage(p));
         close(f);
       end;
  freeimage(p);


{
  for i:=1 to 50 do putimage(random(160),random(150),p);
  freeimage(p);}
  until readkey=#27;
end.