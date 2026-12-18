type oszloptip=array[1..21]of char;
     str23=string[23];
var f:file of str23;
    g,h:file of oszloptip;
    dat,dat1:str23;
    dat2:oszloptip;
    i:integer;
    s:string;
label vege;
begin
  s:=paramstr(1);
  if pos('.',s)<>0 then delete(s,pos('.',s),255);
  assign(f,S+'.kep');
  assign(g,s+'.uj1');
  assign(h,s+'.uj2');
  reset(f);
  rewrite(g);
  rewrite(h);
  while not eof(f) do begin
                        {$I-}
                        read(f,dat);
                        if ioresult<>0 then goto vege;
                        {$I+}
                        dat1:=dat;
                        delete(dat1,13,2);
                        for i:=1 to 21 do dat2[i]:=dat1[i];
                        write(g,dat2);
                        dat1:=dat;
                        delete(dat1,1,1);
                        for i:=1 to 21 do dat2[i]:=dat1[i];
                        write(h,dat2);
                      end;
  vege:
  close(f);
  close(g);
  close(h);
end.