uses crt,graph,mgraph,eger;
var i,ex,ey:integer;
    s:string;
begin
  bgi:='c:\tp7\bgi';
  initgr(SVGA256,0);
  for i:=0 to 79 do
  begin
    setfillstyle(1,i);
    bar(i*4,0,i*4+3,39);
  end;
  for i:=0 to 79 do
  begin
    setfillstyle(1,i+80);
    bar(i*4,40,i*4+3,79);
  end;
  for i:=0 to 79 do
  begin
    setfillstyle(1,i+80+80);
    bar(i*4,80,i*4+3,119);
  end;
  for i:=0 to 16 do
  begin
    setfillstyle(1,i+80+80+80);
    bar(i*4,120,i*4+3,159);
  end;
  egerinit;
  egerbe;
  repeat
    if balgomb then begin
                      ex:=egerx div 2;
                      ey:=egery;
                      i:=getpixel(ex,ey);
                      setfillstyle(1,i);
                      bar(220,130,319,199);
                      str(i,s);
                      setfillstyle(1,0);
                      bar(0,180,50,199);
                      setcolor(white);
                      outtextxy(0,180,s);
                    end;
  until keypressed and (readkey=#27);
end.