uses crt,dos,crtkieg;
type  ad=record
          nev:string[8];
          pont:integer;
        end;
var i:integer;
    f:file of ad;
    csucs:array[1..10]of ad;
    ki:array[1..10]of string[18];
    pot:string[5];
procedure hiba;
begin
  writeln('      A "CSUCSTAR.TOK" file nem tal lhat¢ !');
  cursoron;
  writeln;halt;
end;
procedure info;
begin
  writeln;
  writeln('                A BOMBA j t‚k cs£cstart¢inak megn‚z‚se. ');
  writeln;
end;
procedure menu;
  var a:integer;
  begin
    textbackground(0);textcolor(2);
    textbackground(0);textcolor(2);
    gotoxy(26,6);write('ÉÍÍÍ Cs£cstart¢k ÍÍÍ»');
    for a:=1 to 12 do begin
                        gotoxy(26,6+a);
                        write('º                   º');
                      end;
    gotoxy(26,19);write('ÈÍÍÍÍÍÍÍÍÍÍÍÍÍÍÍÍÍÍÍ¼');
    textbackground(0);textcolor(2);
    for a:=1 to 10 do begin
                        gotoxy(28,7+a);
                        write(ki[a]);
                      end;
  end;

begin
  if (paramstr(1)='?') or (paramstr(1)='/?') then begin
                                                    info;
                                                    halt;
                                                  end;
  cursoroff;
  for i:=1 to 10 do begin
                      csucs[i].nev:='             ';
                      csucs[i].pont:=0;
                    end;
  assign(f,'csucstar.tok');
  {$i-}
    reset(f);
    if ioresult<>0 then hiba;
  {$i+}
  clrscr;
  info;
  while not eof(f) do read(f,csucs[filepos(f)+1]);
  for i:=1 to 10 do begin
                      str(csucs[i].pont,pot);
                      ki[i]:=csucs[i].nev+pot;
                    end;
  menu;
  repeat until keypressed;
  WHILE keypressed do readkey;
  close(f);
  cursoron;
  textbackground(0);textcolor(2);clrscr;
end.