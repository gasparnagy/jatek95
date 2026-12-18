unit rep2unit;
interface
  type str10=string[10];
       str3=string[3];
  const getlov:boolean=false;
  procedure vege;
  function getchar:char;
  procedure setchar(k:char;lov:boolean);
  procedure initfile;
implementation
uses crt,dos;
var ch:char;
    d,d2:file of char;
procedure vege;
  begin
    erase(d);
    halt;
  end;
function letezik(s:string):boolean;
  begin
    letezik:=(FSearch(s,'')<>'');
  end;
function getchar:char;
  var k:char;
  begin
    {$I-}
      reset(d2);
      if ioresult<>0 then k:='E'
                     else read(d2,k);
      close(d2);
      if k>#100 then begin
                       getlov:=true;
                       k:=char(ord(k)-100);
                     end
                else getlov:=false;
      getchar:=k;
    {$I+}
  end;
procedure initfile;
  begin
    {$i-}
      if letezik('ini1.$$$')
      then begin
             if letezik('ini2.$$$') then halt;
             assign(d,'ini2.$$$');
             assign(d2,'ini1.$$$');
           end
      else begin
             assign(d,'ini1.$$$');
             assign(d2,'ini2.$$$');
           end;
      rewrite(d);
      ch:='X';write(d,ch);
      close(d);
      repeat
        if keypressed then if readkey=#27 then vege;
      until getchar='X';
    {$I+}
  end;
procedure setchar(k:char;lov:boolean);
  begin
    if lov then k:=char(ord(K)+100);
    reset(d);
    write(d,k);
    close(d);
  end;
end.