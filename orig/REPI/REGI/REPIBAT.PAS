program repibat;
{$M 10000,0,0}
uses dos,repunit;
var mely:str3;
procedure ende;
  begin
    write('');
    mem[0:$417]:=mem[0:$417] and $ef;
    halt;
  end;
begin
  mem[0:$417]:=mem[0:$417] or $10;
  mely:=initfile;
  setpont(0);
  setnev('                                                  ');
  setfnev('                                                  ');
  setnev('');
  exec(FSearch('demo.ind',getenv('PATH')),'Gù&âE∞6ã '+mely);
  if doserror<>0 then halt;
  if vegevan then ende;
  repeat
    exec(FSearch('menu.ind',getenv('PATH')),'Gù&âE∞6ã '+mely);
    if doserror<>0 then halt;
    if vegevan then ende;
    exec(FSearch('repi.ind',getenv('PATH')),getfnev+' Gù&âE∞6ã '+mely);
    if doserror<>0 then halt;
    exec(FSearch('csucs.exe',getenv('PATH')),'Gù&âE∞6ã '+mely);
    if doserror<>0 then halt;
  until 1=2;
end.