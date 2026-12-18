{$A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R-,S+,T-,V+,X+}
{$M 4000,0,65536}
uses graph,mgraph,dos,crt,eger;
var f:file;
    P:Pointer;
    ox,oy,x1,x2,y1,y2:integer;
    ki:boolean;
    ch:char;
    s,fnev:string;
begin
  if paramcount<>1 then exit;

  BGI:='C:\BP\BGI';
  fnev:='';
  repeat
    InitGr(SVGA256,0);
    SetWriteMode(XorPut);
    Exec('C:\util\egyeb\vpic.exe',ParamStr(1)+' /r /a');
    egerinit;
    egerbe;
    ki:=false;
    repeat until balgomb;
    X1:=EgerX div 2+1;Y1:=EgerY+1;
    repeat until not balgomb;
    repeat
      ox:=egerx div 2+1;
      oy:=egery+1;
      egerki;
      rectangle(x1,y1,ox,oy);
      egerbe;
      ki:=not ki;
      repeat until (egerx div 2+1<>ox)or(egery+1<>oy)or balgomb;
      egerki;
      rectangle(x1,y1,ox,oy);
      egerbe;
    until balgomb;
    X2:=EgerX div 2+1;Y2:=EgerY+1;
    rectangle(x1,y1,x2,y2);
    repeat until not balgomb;
    repeat
      ch:=upcase(readkey);
    until ch in [#13,'I','N'];
    rectangle(x1,y1,x2,y2);
    GetMyImage(x1,y1,x2,y2,P);
    egerki;
    closegraph;
    if ch='N' then continue;
    Write('A file neve: ');readln(s);
    if s<>'' then FNev:=S;
    if fnev='' then continue;
    {$I-}
    Assign(f,fnev);
    reset(f,1);
    if ioresult=0 then begin
                         Write('Hozz ¡rjam? ');
                         repeat
                           ch:=upcase(readkey);
                         until ch in [#13,'I','N'];
                         writeln(ch);
                         if ch='N' then continue;
                         seek(f,filesize(f));
                       end
                  else rewrite(f,1);
    WriteImageToFile(F,P);
    close(f);
    {$I+}
    FreeImage(P);
  until readkey=#27;

end.
