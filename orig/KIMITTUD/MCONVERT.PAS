var f,g:file of byte;
    fi,fg:longint;
    h:integer;
    r:real;
    b:byte;
begin
  if paramcount<>3 then halt;
  assign(f,paramstr(1));
  assign(g,paramstr(2));
  val(paramstr(3),fi,h);
  if h<>0 then halt;
  r:=fi/11025;
  reset(f);
  rewrite(g);
  fi:=0;
  fg:=0;
  while not eof(f) do
  begin
    read(f,b);
    Writeln(Filesize(f)-filepos(f));
    inc(fi);
    while round(fi/r)>fg do
    begin
      write(g,b);
      inc(fg);
    end;
  end;
  close(f);
  close(g);
end.