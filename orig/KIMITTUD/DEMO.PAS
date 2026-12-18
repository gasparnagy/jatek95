uses graph,mgraph,crt;
var f:file;
    P:Pointer;
    x,oy,x1,x2,y1,y2,i:integer;
    ki:boolean;
    ch:char;
    fnev:string;
    kep:array[1..6] of pointer;
begin
  assign(f,'kukac2.dat');
  reset(f,1);
  for i:=1 to 6 do readimagefromfile(f,kep[i]);
  close(f);
  BGI:='C:\BP\BGI';
  InitGr(SVGA256,0);
  x:=10;
  for i:=0 to 319 do
  if i mod 3=0 then putpixel(i,101,200)
               else putpixel(i,101,100);
  repeat
    for i:=1 to 6 do
    begin
      putmyimage(x,100-i,kep[i],true);
      delay(60);
      inc(x);
    end;
    dec(x);
    for i:=5 downto 2 do
    begin
      putmyimage(x,100-i,kep[i],true);
      delay(60);
    end;
  until keypressed;
end.
