uses crt,dos,crtkieg;
const bomb:byte=6;
      hazmax:integer=11;
type re=string[3];
     ad=record
          nev:string[8];
          pont:integer;
        end;
var haz:array [1..25] of integer;
    palya,i,j,tart,mag,bx,by,elet,gyors,pont:integer;
    ch,fh:char;
    job:array [1..9] of byte;
    bomba:boolean;
    f:file of ad;
    OldCursor : word;
    szoveg:string[79];
label ende;
procedure info;
begin
  writeln;
  writeln('    Ebben a j†tÇkban az egyre alacsonyabban sz†ll¢ repÅlîgÇpbîl kell ');
  writeln('  bomb†kat kidobni a h†zakra. Ha nekikmÇsz meghalsz, de ha sikerÅl ');
  writeln('  teljesen lebomb†zni kapsz 40 pontot, Çs egy nehezebb p†ly†n foly-');
  writeln('  tathatod. Pontot a bomb†z†ssal is szerezhetsz(1 tal†lat 1 pont).');
  writeln('  ôsszesen 3 repÅlîd van Çs 200 pontonkÇnt ujjabbat kapsz. VÇgÅl a');
  writeln('  cs£cstart¢k list†j†ra is felkerÅlhetsz.');
  writeln;
  writeln('                               Sok sikert k°v†n : Nagy G†sp†r ');
  writeln;
end;
procedure rajz;
  begin
    textbackground(7);
    textcolor(0);
    for i:=1 to 25 do
    for j:=1 to haz[i] do
    begin
      gotoxy((i-1)*3+1,25- j);
      write('˛˛˛');
    end;
    textbackground(0);textcolor(15);
  end;
procedure rep(m:re);
  begin
    if tart=1 then begin
                     gotoxy(1,mag);
                     if m='   'then write('  ')
                               else write('>');
                   end
              else begin
                     gotoxy(tart-1,mag);
                     write(m);
                   end;
  end;
procedure bom(m:char);
  begin
    gotoxy(bx,by);write(m);
  end;
procedure zene;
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
procedure pluszelet;
  var k:integer;
  begin
    if elet<3 then begin
                     elet:=elet+1;
                     gotoxy(1,1);
                     write('          Kapt†l egy Çletet !           ');
                     zene;
                     for k:=1 to elet do begin
                                           gotoxy(77,26-k*2);
                                           write('\>');
                                         end;
                     for k:=1 to 3-elet do begin
                                             gotoxy(77,18+k*2);
                                             write('   ');
                                           end;
                     gotoxy(4,1);
                     write('                                        ');
                   end;
  end;
procedure pause;
  var ky:char;
  begin
    textcolor(15+blink);
    gotoxy(4,1);write('STOP');
    ky:=readkey;
    if ky=#0 then ky:=readkey;
    textcolor(15);
    gotoxy(4,1);write('    ');
  end;
procedure porget(mennyit:integer);
  begin
    for i:=1 to mennyit do begin
                             inc(pont);
                             if pont/200=round(pont/200) then pluszelet;
                             gotoxy(77,3);
                             write(pont);
                             hang(170);
                             delay(20);
                             nosound;
                           end;
  end;
function biztat:boolean;
  begin
    j:=0;
    biztat:=false;
    for i:=1 to 25 do j:=haz[i]+j;
    if j<25 then biztat:=true;
  end;
function vege:boolean;
  begin
    vege:=true;
    for i:=1 to 25 do if haz[i]>0 then vege:=false;
  end;
procedure csucs;
  var s:string;
      adat:array[1..10] of ad;
      a,me:integer;
      egy:ad;
      ir,beir:boolean;
  procedure hiba(b:integer);
    var sz:string;
    begin
      case b of
        1:sz:='Nem tudom lÇtrehozni a szÅksÇges file-t !';
        2:sz:='Nem tudom megnyitni a szÅksÇges file-t !';
        3:sz:='Nem tudok olvasni a file-b¢l !';
        4:sz:='Hiba a file mÅveletnÇl !';
        5:sz:='Nem tudok °rni a file-ba !';
      end;
      gotoxy(40-(length(sz) div 2),22);write(sz,#7);
      readkey;
      if b=5 then begin
                   gotoxy(1,22);clreol;
                   ir:=false;
                  end
             else begin
                    textcolor(2);textbackground(0);cursoron;
                    clrscr;
                    checkbreak:=true;
                    mem[$0:$417]:=mem[$0:$417]and $EF;
                    halt;
                  end;
    end;
  procedure kiir;
    var c:integer;
    begin
      textbackground(0);textcolor(2);clrscr;
      textbackground(0);textcolor(2);
      gotoxy(26,6);write('…ÕÕÕ Cs£cstart¢k ÕÕÕª');
      for c:=1 to 12 do begin
                          gotoxy(26,6+c);
                          write('∫                   ∫');
                        end;
      gotoxy(26,19);write('»ÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕº');
      textbackground(0);textcolor(2);
      for c:=1 to 10 do begin
                            gotoxy(28,7+c);
                            write(' ',adat[c].nev,'   ',adat[c].pont:4);
                          end;
      if me<>123 then begin
                        textbackground(0);textcolor(10);
                        gotoxy(28,7+me);write(' ',adat[me].nev,'   ',adat[me].pont:4);
                        gotoxy(29,7+me);
                      end;
    end;

  procedure feltolt;
    begin
      with egy do begin
                    nev:='        ';
                    pont:=0;
                 end;
      for i:=1 to 10 do write(f,egy);
    end;
  begin
    cursoroff;
    ir:=true;
    assign(f,'csucstar.tok');
    s:=Fsearch('csucstar.tok','');
    {$I-}
       if s='' then begin
                      rewrite(f);
                      feltolt;
                      if ioresult<>0 then hiba(1);
                    end
               else begin
                      reset(f);
                      if ioresult<>0 then hiba(2);
                      read(f,egy);
                      if ioresult<>0 then  hiba(3);
                      seek(f,filesize(f));
                      write(f,egy);
                      if ioresult<>0 then hiba(5);
                      seek(f,filesize(f)-1);truncate(f);
                      if ioresult<>0then hiba(4);
                    end;
       seek(f,0);
       for i:=1 to 10 do read(f,adat[i]);
       beir:=false;me:=123;
       for i:=1 to 10 do begin
                             if beir=false then
                             if adat[i].pont<=pont then begin
                                                      beir:=true;
                                                      for j:=10 downto i+1 do adat[j]:=adat[j-1];
                                                      adat[i].pont:=pont;
                                                      adat[i].nev:='        ';
                                                      me:=i;
                                                      i:=10;
                                                  end;
                           end;
       kiir;
       if beir then begin
                      cursoron;
                      readln(adat[me].nev);
                      cursoroff;
                      {beolvas(s,28,7+me,8,[#32..#254],[#13],ch);
                      adat[me].nev:=s;}
                      adat[me].nev:=adat[me].nev+'           ';
                    end
               else begin
                      gotoxy(1,1);
                      readkey;
                    end;
       if ir then begin
                    rewrite(f);
                    for  i:=1 to 10 do write(f,adat[i]);
                    close(f);
                  end
             else begin
                    if beir then begin
                                   gotoxy(8,22);
                                   write('Sajnos a file nem °rhat¢, °gy nem fogsz felkerÅlni a list†ra !',#7);
                                   delay(1000);
                                 end;
                    close(f);
                  end;
    {$i+}
    textcolor(2);textbackground(0);cursoron;
    clrscr;
  end;
begin
  if (paramstr(1)='?') or (paramstr(1)='/?') then begin
                                                    info;
                                                    halt;
                                                  end
                                             else begin
                                                    val(paramstr(1),i,j);
                                                    if (j=0) then if (i>=11) then hazmax:=i;
                                                  end;
  checkbreak:=false;
  mem[$0:$417]:=mem[$0:$417]or $10;
  cursoroff;
  textbackground(blue);
  clrscr;
  gotoxy(1,3);
  info;
  writeln('    LîvÇs :    Space');
  writeln('    KilÇpÇs :  Esc');
  writeln('    Hang :     Scroll Lock');
  writeln('    SzÅnet :   Minden egyÇb gomb');
  writeln;
  writeln;
  Writeln('                    Nyomj ENTER-t ha kezdhetjÅk !');
  readln;
  job[1]:=6;job[2]:=4;job[3]:=25;job[4]:=157;
  szoveg:='                                       Copyright (c) Nagy G†sp†r, 1992                            ';
  randomize;
  gyors:=50;
  elet:=3;
  pont:=0;
  palya:=0;
  repeat
    inc(palya);
    tart:=1;mag:=1;bomba:=false;
    textbackground(blue);textcolor(15);
    clrscr;
    for i:=1 to 25 do haz[i]:=trunc(random(hazmax-2))+3;
    for i:=1 to 25 do if haz[i]>23 then haz[i]:=23;
    haz[1]:=0;
    rajz;
    textbackground(blue);
    gotoxy(77,2);
    write('pont');
    gotoxy(77,3);
    write(pont);
    gotoxy(76,6);
    write('p†lya');
    gotoxy(76,7);
    write(palya:3);
    gotoxy(76,9);
    write(' max ');
    gotoxy(77,10);
    write(hazmax:2);
    delay(500);
    repeat
    for i:=1 to elet do begin
                     gotoxy(77,26-i*2);
                     write('\>');
                   end;
    for i:=1 to 3-elet do begin
                            gotoxy(77,18+i*2);
                            write('   ');
                          end;
      delay(gyors);
      if bomba=false then
      begin
      if keypressed then
      begin
        ch:=readkey;
        if ch=#0 then ch:=readkey;
        case ch of
          ' ':begin
                bx:=tart+1;
                by:=mag;
                if bomba=false then bomba:=true;
              end;
          #27:begin
                textbackground(0);textcolor(lightgray);clrscr;cursoron;
                checkbreak:=true;mem[$0:$417]:=mem[$0:$417]and $EF;halt;
              end;
          else pause;
        end;
      end;
      end
      else while keypressed do ch:=readkey;
      rep('   ');
      if tart>=74 then begin inc(mag);tart:=1;end
                  else tart:=tart+1;
      rep('\>');
      if 25-haz[trunc((tart)/3)+1]<=mag then begin
                                               while keypressed do ch:=readkey;
                                               gotoxy(1,2);
                                               if biztat then begin
                                                                writeln('             NekimentÇl,                ');
                                                                writeln('    de b°ztat†sul kapsz 10 pontot !     ');
                                                                delay(900);
                                                                porget(10);
                                                              end
                                               else writeln('              NekimentÇl !              ');
                                               elet:=elet-1;
                                               case elet of
                                                 1:writeln('    Vigy†zz, ez az utolos¢ repÅlîd !    ');
                                                 2:writeln('   MÇg kÇt repÅlîvel pr¢b†lkozhatsz !   ');
                                               end;
                                               if elet<>0 then readln;
                                               mag:=25;
                                               goto ende;
                                             end;

      if bomba then begin
                      gotoxy(bx,by);write(' ');
                      inc(by);
                      gotoxy(bx,by);write(char(bomb));
                      if by>=25-haz[trunc((bx-1)/3)+1] then begin
                                                              gotoxy(((trunc((bx-1)/3)))*3+1,by);
                                                              write('   ');
                                                              gotoxy(((trunc((bx-1)/3)))*3+1,by+1);
                                                              write('   ');
                                                              if haz[trunc((bx-1)/3)+1]>0 then
                                                              begin
                                                                pont:=pont+1;
                                                                if pont mod 200=0 then pluszelet;
                                                                for i:=1 to 3 do begin
                                                                                   hang(700);
                                                                                   delay(5);
                                                                                   nosound;
                                                                                   delay(1);
                                                                                 end;
                                                              end;
                                                              dec(haz[trunc((bx-1)/3)+1],2);
                                                              if haz[trunc((bx-1)/3)+1]<0 then haz[trunc((bx-1)/3)+1]:=0;
                                                              bomba:=false;
                                                              gotoxy(77,2);
                                                              write('pont');
                                                              gotoxy(77,3);
                                                              write(pont);
                                                              bomb:=job[trunc(random(4)+1)];
                                                            end;
                     end;
      ende:
      if tart mod 3 =0 then begin
                              fh:=szoveg[1];
                              delete(szoveg,1,1);
                              szoveg:=szoveg+fh;
                              gotoxy(1,25);write(szoveg);
                            end;
    until (vege)or(mag=25);
    if vege then begin
                   if hazmax<35 then inc(hazmax)
                                else inc(gyors);
                   gotoxy(1,2);
                   writeln('            Ez sikerÅlt !            ');
                   writeln('        Jîn a kîvetkezî menet        ');
                   writeln('       Jutalom : 40 plusszpont       ');
                   delay(800);
                   porget(40);
                   readln;
                 end;
  until elet=0;
  gotoxy(1,1);
  writeln('                                           ');
  writeln('       Elfogyott az îsszes repÅlîd !       ');
  writeln('                 V ê G E !                 ');
  writeln('                                           ');
  readln;
  csucs;
  checkbreak:=true;
  mem[$0:$417]:=mem[$0:$417]and $EF;
end.