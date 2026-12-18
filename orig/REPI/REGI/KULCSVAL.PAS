uses crt,dos;
type oszlop=string[23];
var f,g:file of oszlop;
    adat1,adat2:oszlop;
    i,j:integer;
    kulcs,kulcs2:oszlop;
    fnev:pathstr;
    ch:char;
    torol:boolean;
label vissza;
begin
  clrscr;
  writeln;
  write('  K‚rem a kulcssz¢t ! ');
    repeat
    ch:=readkey;
        case ch of
          #13:;
          #8:delete(kulcs,length(kulcs),1);
          else kulcs:=kulcs+ch;
        end;
    until ch=#13;
  writeln;
  if kulcs<>'epsonfx'then halt;
  clrscr;
  writeln;
  write('  Melyik file-t ? ');readln(fnev);
  assign(g,fnev+'.uj');
  rewrite(g);
  assign(f,fnev+'.kep');
  reset(f);
  read(f,adat2);kulcs:='';
  write('  Mi a r‚gi kulcssz¢ ? ');
  repeat
    ch:=readkey;
        case ch of
          #13:;
          #8:delete(kulcs,length(kulcs),1);
          else kulcs:=kulcs+ch;
        end;
      until ch=#13;
  writeln;
  for i:=1  to length(kulcs) do kulcs[i]:=char(ord(kulcs[i])*2);
  kulcs:=kulcs+'=======================================';
  if adat2<>kulcs then halt;
  vissza:
  gotoxy(1,6);write('Mi legyen az £j kulcssz¢ ? ');kulcs:='';
  repeat
    ch:=readkey;
        case ch of
          #13:;
          #8:delete(kulcs,length(kulcs),1);
          else kulcs:=kulcs+ch;
        end;
      until ch=#13;
  writeln;
  write('Ellen“rz‚s : ');kulcs2:='';
  repeat
    ch:=readkey;
        case ch of
          #13:;
          #8:delete(kulcs2,length(kulcs2),1);
          else kulcs2:=kulcs2+ch;
        end;
      until ch=#13;
  writeln;
  if kulcs<>kulcs2 then begin
                          write(#7);
                          goto vissza;
                        end;
  for i:=1  to length(kulcs) do kulcs[i]:=char(ord(kulcs[i])*2);
  kulcs:=kulcs+'=======================================';
  write('A rejtett utakat kit”r”ljem ? (I/N) ');
  repeat
    ch:=upcase(readkey);
  until ch in ['I','N'];
  if  ch='I'  then  torol:=true
  else torol:=false;
  write(g,kulcs);
  while not eof(f) do begin
                        read(f,adat1);
                        for i:=1 to 23 do if (adat1[i]='0')and torol then adat1[i]:='#';
                        write(g,adat1);
                      end;
  close(f);
  close(g);
end.