uses crt,dos;
type oszlop=string[23];
var f,g:file of oszlop;
    adat1,adat2:oszlop;
    i,j:integer;
    kulcs:oszlop;
    fnev:pathstr;
begin
  clrscr;
  writeln;
  write('  melyik file-t ? ');readln(fnev);
  assign(g,fnev+'.uj');
  rewrite(g);
  assign(f,fnev+'.kep');
  reset(f);
  write('Mi legyen a kulcssz¢ ? ');readln(kulcs);
  for i:=1  to length(kulcs) do kulcs[i]:=char(ord(kulcs[i])*2);
  writeln(kulcs);
  kulcs:=kulcs+'=======================================';
  write(g,kulcs);
  while not eof(f) do begin
                        read(f,adat1);
                        write(g,adat1);
                      end;
  close(f);
  close(g);
end.