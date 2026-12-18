type tob=object
           a,b,c:byte;
           Function proc1(bb:byte):word;
           Function proc2(bb:byte):word;
         end;
Function tob.proc1(bb:byte):word;
  begin
    proc1:=11;
  end;
Function tob.proc2(bb:byte):word;
  begin
    proc2:=22;
  end;
var ob:array[1..2] of tob;
    p:pointer;
    l:longint;
    w:word;
    i:integer;
function f(W:word):word;
  begin
    f:=111;
  end;
procedure proc;assembler;
  asm
{    mov   al,W.BYTE
    push  ax
    call  F}
    mov  ax,[l].WORD
    mov  bx,[l+2].WORD
    add  [L].WORD,1
    add  [L].WORD,2
    add  [L].WORD,2
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
    add  [L].WORD,1
{    inc  [l]}
    mov  cx,I
    add  cx,10
    mov  i,cx
  end;
begin
  Writeln;
  W:=3;
  i:=-6;
  l:=$1111FFFC;
{  Writeln(OB[1].Proc1(2));
  P:=Addr(OB[1]);
  Writeln(Seg(OB[1].Proc1)),':',Ofs(OB[1].a));}
  proc;
end.