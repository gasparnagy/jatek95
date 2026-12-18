var f:file of shortint;
    t:text;
    i:shortint;
    s,s2:string;
    h:integer;
begin
  assign(t,'menet.txt');
  assign(f,'menet.dat');
  reset(t);
  rewrite(f);
  while not eof(t) do
  begin
    readln(t,s);
    s2:=copy(s,1,pos(',',s)-1);
    val(s2,i,h);
    write(f,i);
    delete(s,1,pos(',',s));
    val(s,i,h);
    write(f,i);
  end;
  close(f);
  close(t);
end.