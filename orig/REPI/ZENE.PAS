unit zene;
interface
  uses crt,crtkieg;
  procedure hibahang;
  procedure katt;
  procedure infozene;
  procedure dallam;
  procedure lep;
  procedure jatkezd;
implementation
  const                               g0= 99; a0=110; h0=125;
      c1=131; d1=148; e1=166; f1=176; g1=198; a1=220; h1=249;
      c2=262; d2=296; e2=333; f2=352; g2=396; a2=440; h2=498;
      c3=523; d3=593; e3=665; f3=705; g3=791;

                                fisz0= 93; gisz0=105; aisz0=118;
      cisz1=140; disz1=157; fisz1=187; gisz1=210; aisz1=235;
      cisz2=280; disz2=314; fisz2=373; gisz2=419; aisz2=470;
      cisz3=560; disz3=628; fisz3=747; gisz3=838;

  procedure hang(fr:integer);
    begin
      sound(fr);
    end;
  Procedure Hibahang ;
    Var I : Word ;
    Begin
      For I := 1 To 20 Do
        Begin
          hang(440-I*20) ;
          Delay(10) ;
        End ;
      Nosound ;
    End ;
  procedure katt;
    begin
      hang(1000);delay(2);nosound;
    end;
  procedure infozene;
    begin
      hang(440); Delay(250); NoSound;
      hang(440); Delay(250); NoSound;
      hang(600); Delay(250); NoSound;
      hang(440); Delay(500); NoSound;
      hang(480); Delay(250); NoSound;
      hang(560); Delay(250); NoSound;
      hang(600); Delay(250); NoSound;
      hang(600); Delay(250); NoSound;
    end;
  procedure dallam;
    begin
      if mem[$0:$417]=(mem[$0:$417] or $10) then
      begin
        hang(396);delay(156);nosound;
        hang(352);delay(156);nosound;
        hang(396);delay(156);nosound;
        hang(440);delay(156);nosound;
        hang(396);delay(156);nosound;
        hang(440);delay(156);nosound;
        hang(523);delay(740);nosound;
      end;
    end;
  procedure lep;
    var i:integer;
    begin
      for i:=3 downto 1 do begin
                         hang(200+i*30);
                         delay(8);
                         nosound;
                         delay(3);
                       end;
    end;
  procedure jatkezd;
    begin
      hang(c3);delay(146);nosound;delay(30);
      hang(e3);delay(206);nosound;delay(30);
      hang(c3);delay(146);nosound;delay(30);
      hang(e3);delay(206);nosound;delay(30);
      hang(c3);delay(146);nosound;delay(30);
      hang(e3);delay(700);nosound;delay(30);
      hang(e3);delay(166);nosound;
      hang(e3);delay(166);nosound;
      hang(f3);delay(166);nosound;
      hang(e3);delay(166);nosound;
      hang(d3);delay(256);nosound;
      hang(e3);delay(166);nosound;
      hang(f3);delay(556);nosound;delay(100);
      hang(h2);delay(146);nosound;delay(30);
      hang(d3);delay(206);nosound;delay(30);
      hang(h2);delay(146);nosound;delay(30);
      hang(d3);delay(206);nosound;delay(30);
      hang(h2);delay(146);nosound;delay(30);
      hang(d3);delay(700);nosound;delay(30);
      hang(d3);delay(166);nosound;
      hang(d3);delay(166);nosound;
      hang(e3);delay(166);nosound;
      hang(d3);delay(166);nosound;
      hang(c3);delay(256);nosound;
      hang(d3);delay(166);nosound;
      hang(e3);delay(556);nosound;
    end;
end.