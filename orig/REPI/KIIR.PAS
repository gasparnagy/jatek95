uses crt,repiunit;
var i:byte;
procedure kiirxy(x,y:byte;s:string);
  begin
    gotoxy(x,y);
    write(s);
  end;
procedure energkiir(e,hossz:byte);
  const teljes:string='ЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫ';
  var o:real;
      h:byte;
      s:string[80];
  begin
    o:=100/(hossz*2);
    h:=round(e/o);
    s:=copy(teljes,1,h div 2);
    case h mod 2 of
      0:;
      1:s:=s+'Э';
    end;
    s:=s+'                                      ';
    gotoxy(1,24);write(s);
    readkey;
  end;
procedure PKiIr(p:longint);
  var s:string[6];
      b:byte;
  begin
    system.str(p:6,s);
    for b:=1 to 6 do if s[b]=' ' then s[b]:='0';

  end;
procedure ElKiIr(e:byte);
  var s1,s2:string;
      b:byte;
  begin
    s1:='ТУг';
    s2:='';
    for b:=1 to e do s2:=s2+'€ ';
    SetCol(cTurkiz);
    if hova
    then
      begin
        for i:=51 to 50+length(s1) do
          if (i>0)and(i<81) then begin
                                   kep[24,i].ch:=s1[i-50];
                                   kep[24,i].at:=Prg.getpal;
                                 end;
      end
    else kiirxy(51,24,s1);
    if e=1
    then SetCol(cTurkiz+cVillog)
    else SetCol(cTurkiz);
    if hova
    then
      begin
        for i:=55 to 54+length(s2) do
          if (i>0)and(i<81) then begin
                                   kep[24,i].ch:=s2[i-54];
                                   kep[24,i].at:=Prg.getpal;
                                 end;
      end
    else kiirxy(55,24,s2);
  end;
begin
  for i:=0 to 100 do energkiir(i,10);
  readln;
end.


