Program Labirintus;
{$N+}
uses dos,crt,graph,matunit,crtkieg;
type mentett=record
               nev:string[8];
               ora,perc,mperc:byte;
               pont:word;
             end;
Const Oszto : Word = 17 ;
      Ora   : Word = 0 ;
      Perc  : Word = 0 ;
      MPerc : ShortInt = 0 ;
      labs='                    * * * LABIRINTUS * * *';
label eleje;
var viz:array[0..677]of boolean;
    fug:array[0..337]of boolean;
    m,x,y,xr,yr,gd,gm,i,j:integer;
    ch:char;
    EredetiOra,reg,poi : Pointer ;
    pot,pot2,s:string[5];
    szov:string;
    demo,volt:boolean;
    eros:byte;
    max,hossz:real;
    f:file of mentett;
procedure csucs;
  var s:string;
      adat:array[1..30] of mentett;
      a,me:integer;
      pont:word;
      egy:mentett;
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
                    halt;
                  end;
    end;
  procedure kiir(b:integer);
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
      for c:=b to b+9 do begin
                            gotoxy(28,8+c-b);
                            write(adat[c].nev,adat[c].ora:2,':',adat[c].perc:2,':',adat[c].mperc:2);
                          end;
      if me<>123 then begin
                        textbackground(0);textcolor(10);
                        gotoxy(28,8+me-b);write(adat[me].nev,adat[me].ora:2,':',adat[me].perc:2,':',adat[me].mperc:2);
                        gotoxy(28,8+me-b);
                      end;
    end;

  procedure feltolt;
    begin
      with egy do begin
                    nev:='        ';
                    ora:=0;
                    perc:=0;
                    mperc:=0;
                    pont:=65535;
                 end;
      for i:=1 to 30 do write(f,egy);
    end;
  begin
    cursoroff;
    ir:=true;
    assign(f,'csucs.lab');
    s:=Fsearch('csucs.lab','');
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
       for i:=1 to 30 do read(f,adat[i]);
       case eros of
         25:a:=1;
         60:a:=11;
         200:a:=21;
       end;
       pont:=mperc+perc*60+ora*3600;
       beir:=false;me:=123;
       if volt then beir:=true;
       for i:=a to a+9 do begin
                             if beir=false then
                             if adat[i].pont>=pont then begin
                                                      beir:=true;
                                                      for j:=a+9 downto i+1 do adat[j]:=adat[j-1];
                                                      adat[i].pont:=pont;
                                                      adat[i].ora:=ora;
                                                      adat[i].perc:=perc;
                                                      adat[i].mperc:=mperc;
                                                      adat[i].nev:='        ';
                                                      me:=i;
                                                      i:=a+9
                                                  end;
                           end;
       if volt then begin beir:=false;me:=123;end;
       kiir(a);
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
                    for  i:=1 to 30 do write(f,adat[i]);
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
procedure menu;
  var f:char;
  begin
    gotoxy(7,20);
    write('J†tÇkerîssÇg  ');
    eros:=1;
    repeat
      if eros=1 then begin
                       textcolor(0);textbackground(15);
                     end
                else begin
                       textcolor(10);textbackground(0);
                     end;
      gotoxy(14,22);write(' KînnyÅ ');
      if eros=2 then begin
                       textcolor(0);textbackground(15);
                     end
                else begin
                       textcolor(10);textbackground(0);
                     end;
      gotoxy(36,22);write(' Kîzepes ');
      if eros=3 then begin
                       textcolor(0);textbackground(15);
                     end
                else begin
                       textcolor(10);textbackground(0);
                     end;
      gotoxy(59,22);write(' NehÇz ');
      f:=upcase(readkey);
      if f=#0 then f:=readkey;
      case f of
        #75:if eros=1 then eros:=3
                      else dec(eros);
        #77:if eros=3 then eros:=1
                      else inc(eros);
        #79:eros:=3;
        #71:eros:=1;
      end;
      if f=#27 then begin
                      textcolor(2);
                      textbackground(0);
                      clrscr;
                      cursoron;
                      checkbreak:=true;
                      halt;
                    end;
    until (f=#13);
    case eros of
      1:eros:=25;
      2:eros:=60;
      3:eros:=200;
    end;
    textcolor(2);
  end;
procedure help;
  begin
    writeln;
    writeln('      Utas°t†sok');
    writeln;
    writeln('           Mozg†s    : Nyilak');
    writeln('           Gyors°t†s : Shift + Nyilak');
    writeln('           Uj j†tÇk  : U');
    writeln('           Demo      : D');
    writeln('           Seg°tsÇg  : F1');
    writeln('           KilÇpÇs   : Esc');
    writeln;
  end;
procedure info;
  begin
     clrscr;
    cursoroff;
    writeln;writeln;
    writeln('                          * * * LABIRINTUS * * * ');
    writeln;
    writeln;
    writeln;
    writeln;
    writeln('      Ebben a j†tÇkban egy labirintuson kell †tjutnod. Az †tjut†shoz');
    writeln('      igÇnybevett idîvel a legjobbak list†j†ra is felkerÅlhetsz.');
    help;
    menu;
    cursoron;
  end;
function jo(a,c:integer):boolean;
  var joo:boolean;
      k,v,b:integer;
  begin
    joo:=false;
    if a=0 then begin
                  k:=c-10;v:=c+10;
                  if k<0 then k:=0;
                  if v>677 then  v:=677;
                  for b:=k to v do joo:=joo or viz[b];
                end;
    if a=1 then begin
                  k:=c-5;v:=c+5;
                  if k<0  then k:=0;
                  if v>337 then v:=337;
                  for b:=k to v do joo:=joo or fug[b];
                end;
    jo:=joo;
  end;
procedure vonal(a,b:integer);
  var c,d:integer;
  begin
    d:=0;
    case a of
      0:for c:=0 to 337 do begin
                             if getpixel(b,c+5)=1 then d:=6;
                             if not(d in[1..6]) then putpixel(b,c,1);
                             if d>0 then dec(d);
                           end;
      1:for c:=0 to 677 do begin
                             if getpixel(c+7,b)=1 then d:=7;
                             if not(d in[1..7]) then putpixel(c,b,1);
                             if d>0 then dec(d);
                           end;
      2:for c:=337 downto 0 do begin
                                 if getpixel(b,c-5)=1 then d:=5;
                                 if not(d in[1..5]) then putpixel(b,c,1);
                                 if d>0 then dec(d);
                               end;
      3:for c:=677 downto 0 do begin
                                 if getpixel(c-7,b)=1 then d:=7;
                                 if not(d in[1..7]) then putpixel(c,b,1);
                                 if d>0 then dec(d);
                               end;
    end;
  end;
procedure irany;
  begin
    case ch of
      #72:if getpixel(x,y-2)<>1 then y:=y-1;
      #80:if getpixel(x,y+2)<>1 then y:=y+1;
      #75:if getpixel(x-3,y)<>1 then x:=x-1;
      #77:if getpixel(x+3,y)<>1 then x:=x+1;
    end;
  end;
Procedure Stopper ; Interrupt ;
  Begin
    Inc(Oszto) ;
    If Oszto = 18 Then
      Begin
        Oszto := 0 ;
        Inc(MPerc) ;
        If MPerc = 60 Then
          Begin
            MPerc := 0 ;
            Inc(Perc) ;
            If Perc = 60 Then
              Begin
                Perc := 0 ;
                Inc(Ora) ;
              End ;
          End ;
        str(perc:2,pot);s:=pot+':';
        str(mperc:2,pot);s:=s+pot;
        for j:=1 to 5 do if s[j]=' ' then s[j]:='0';
        setviewport(678,1,718,9,false);
        clearviewport;
        outtextxy(1,1,s);
        setviewport(0,10,677,347,false);
      End ;
  End ;

begin
  checkbreak:=false;
  eleje:
  info;
  randomize;
  gd:=detect;initgraph(gd,gm,'');

  rectangle(0,10,719,347);
  rectangle(0,0,719,347);
  rectangle(0,0,677,347);
  rectangle(677,0,719,10);
  outtextxy(679,2,'00:00');
  rectangle(0,0,45,10);
  outtextXY(4,2,'START');
  rectangle(677,337,719,347);
  outtextXY(687,339,'CEL');
  outtextxy(47,2,labs);
  settextstyle(2,0,0);
  outtextxy(501,0,'Copyright (c) Nagy G†sp†r 1994');
  settextstyle(0,0,0);
  for i:=0 to 10 do begin
                      settextjustify(1,1);
                      str((100-i*10):3,pot2);
                      outtextxy(704,16+i*30,pot2);
                      line(681,20+i*30,715,20+i*30);
                    end;
  bar(681,20,692,320);
  outtextxy(704,327,'  %');
  settextjustify(0,2);
  setviewport(0,10,677,347,false);
  for i:=0 to 677 do viz[i]:=false;
  for i:=0 to 337 do fug[i]:=false;
  viz[0]:=true;viz[677]:=true;
  fug[0]:=true;fug[337]:=true;
  for i:=1 to eros do case random(6) of
                      0,4:begin
                            m:=0;
                            repeat
                              j:=random(678);
                              inc(m);
                            until (not jo(0,j))or(m>100);
                            if m<=100 then begin
                                             vonal(0,j);
                                             viz[j]:=true;
                                           end;
                          end;
                      1:begin
                          m:=0;
                          repeat
                            j:=random(338);
                            inc(m);
                          until (not jo(1,j))or(m>100);
                          if m<=100 then begin
                                           vonal(1,j);
                                           fug[j]:=true;
                                         end;
                        end;
                      2,5:begin
                            m:=0;
                            repeat
                              j:=random(678);
                              inc(m);
                            until (not jo(0,j))or(m>100);
                            if m<=100 then begin
                                             vonal(2,j);
                                             viz[j]:=true;
                                           end;
                          end;
                      3:begin
                          m:=0;
                          repeat
                            j:=random(338);
                            inc(m);
                          until (not jo(1,j))or(m>100);
                          if m<=100 then begin
                                           vonal(3,j);
                                           fug[j]:=true;
                                         end;
                        end;
                    end;
  demo:=false;
  volt:=false;
  x:=3;y:=2;
  getmem(reg,imagesize(0,0,4,2)+4);
  getimage(x-2,y-1,x+2,y+1,reg^);
  setcolor(1);
  circle(x,y,2);
  GetIntVec($1C,EredetiOra) ;
  SetIntVec($1C,@Stopper) ;
  ch:=#77;
  max:=747.3;m:=0;
  repeat
    inc(m);
    xr:=x;yr:=y;
    if m mod 10 =5 then begin
                          hossz:=(hat(hat(677-x,2)+hat(337-y,2),0.5)/max)*100;
                          SetIntVec($1C,EredetiOra) ;
                          bar(681,round(300-hossz*3)+10,692,310);
                          setfillstyle(0,0);
                          bar(681,10,692,round(300-hossz*3)+9);
                          setfillstyle(1,1);
                          SetIntVec($1C,@Stopper) ;
                       end;
    if not demo then begin
                       ch:=UPCASE(readkey);
                       if ch=#0 then begin
                                       ch:=readkey;
                                       if mem[0:$417]=mem[0:$417] or $2 then for i:=1 to 3 do irany
                                                                        else irany;
                                     end;
                     end
                else begin
                       case ch of
                         #72:if getpixel(x-3,y)<>1 then begin
                                                          ch:=#75;
                                                          x:=x-2;y:=y-1;
                                                        end;
                         #80:if getpixel(x+3,y)<>1 then begin
                                                          ch:=#77;
                                                          x:=x+2;y:=y+1;
                                                        end;
                         #75:if getpixel(x,y+2)<>1 then begin
                                                          ch:=#80;
                                                          y:=y+1;x:=x-2;
                                                        end;
                         #77:if getpixel(x,y-2)<>1 then begin
                                                          ch:=#72;
                                                          y:=y-1;x:=x+2;
                                                        end;
                       end;
                       case ch of
                         #72:if getpixel(x,y-2)=1 then ch:=#77;
                         #80:if getpixel(x,y+2)=1 then ch:=#75;
                         #75:if getpixel(x-3,y)=1 then ch:=#72;
                         #77:if getpixel(x+3,y)=1 then ch:=#80;
                       end;
                       case ch of
                         #72:y:=y-1;
                         #80:y:=y+1;
                         #77:x:=x+1;
                         #75:x:=x-1;
                       end;
                       if keypressed then begin
                                            demo:=false;
                                            ch:=upcase(readkey);
                                            if ch=#0 then ch:=readkey;
                                          end;
                       volt:=true;
                     end;
    case ch of
      'U':begin
            freemem(reg,imagesize(0,0,4,2)+4);
            closegraph;
            Oszto:=17;Ora:=0;
            Perc:=0;MPerc:=0;
            SetIntVec($1C,EredetiOra) ;
            goto eleje;
          end;
      'D':begin
            ch:=#77;
            demo:=true;
            repeat
              x:=x+1;
            until getpixel(x+2,y)=1;
          end;
      #59:begin
            SetIntVec($1C,EredetiOra) ;
            setviewport(0,0,719,347,false);
            getmem(poi,imagesize(0,0,719,347)+4);
            getimage(0,0,719,347,poi^);
            restorecrtmode;
            clrscr;
            cursoroff;
            help;
            readkey;
            cursoron;
            setgraphmode(0);
            putimage(0,0,poi^,normalput);
            setviewport(0,10,677,347,false);
            SetIntVec($1C,@Stopper) ;
          end;
    end;
    putimage(xr-2,yr-1,reg^,normalput);
    getimage(x-2,y-1,x+2,y+1,reg^);
    setcolor(1);
    circle(x,y,2);
  until (ch=#27)or((x>673)and(y>332));
  SetIntVec($1C,EredetiOra) ;
  if ch<>#27 then begin
                    case ora of
                      0:case perc of
                          0:if mperc<30 then szov:='Ez valami csalas lehetett !'
                                        else szov:='Nagyon jol jatszol !';
                          1..2:szov:='Eleg jo !';
                          else szov:='Van meg mit gyakorolnod !';
                        end;
                      else szov:='Azt hitted az orakat nem szamolom ?!';
                    end;
                    if volt then szov:='DEMO-val konnyu...';
                    setviewport((getmaxX div 2)-(textwidth(szov)div 2)-20,(getmaxY div 2)-((textheight(szov)*3)div 2),
                                (getmaxX div 2)+(textwidth(szov)div 2)+20,(getmaxY div 2)+((textheight(szov)*3)div 2),true);
                    clearviewport;
                    setviewport(0,0,719,347,true);
                    rectangle((getmaxX div 2)-(textwidth(szov)div 2)-20,(getmaxY div 2)-((textheight(szov)*3)div 2),
                                (getmaxX div 2)+(textwidth(szov)div 2)+20,(getmaxY div 2)+((textheight(szov)*3)div 2));
                    settextjustify(1,1);
                    outtextXY(getmaxx div 2,getmaxY div 2,szov);
                    delay(1000);
                    while keypressed do readkey;
                    readkey;
                  end
             else volt:=true;
  freemem(reg,imagesize(0,0,4,2)+4);
  closegraph;
  csucs;
  checkbreak:=true;
end.

{copy(paramstr(0),1,length(paramstr(0))-13)}
