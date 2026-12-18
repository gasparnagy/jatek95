uses crt;
type otip=array[1..21]of char;
var f:file of otip;
    dat:otip;
    i,j:longint;
    kep:array[1..25]of string[70];
begin
  assign(f,paramstr(1));
  reset(f);
  clrscr;
  for i:=1 to 21 do kep[i]:='                                                                                           ';
  j:=1;
  while not eof(f) do
  begin
    read(f,dat);
    inc(j);
    for i:=1 to 21 do begin
                        delete(kep[i],1,1);
                        kep[i]:=kep[i]+dat[i];
                      end;
    if j=70 then begin
                   clrscr;
                   j:=1;
                   for i:=1 to 21 do
                   writeln(kep[i]);
                   if readkey=#27 then halt;
                 end;
  end;
  for j:=j+1 to 70 do
  for i:=1 to 21 do begin
                        delete(kep[i],1,1);
                        kep[i]:=kep[i]+' ';
                      end;
  clrscr;
                   for i:=1 to 21 do
                   writeln(kep[i]);
                   if readkey=#27 then halt;
  close(f);
end.
