uses crt;
type mtip=array[1..7,1..4,1..4] of string[4];
var f:file of mtip;
    dat:mtip;
    t:text;
    i,j,k:byte;
begin
  assign(t,'mat.txt');
  rewrite(t);
  assign(f,'mat.dat');
  reSET(f);
  read(f,dat);
  close(f);
  for i:=1 to 7 do
    begin
      for j:=1 to 4 do
      begin
        for k:=1 to 4 do writeln(t,dat[i,j,k],'#');
        writeln(t);
      end;
      writeln(t,'================================');
    end;
  close(t);
end.