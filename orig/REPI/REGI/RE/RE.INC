procedure re;
type oszlop=string[23];
var x,y:word;
    f:file of oszlop;
    n,m:longint;
    scr:array[1..80]of oszlop;
    kep:array[1..23] of string[80];
    ures:oszlop;
    eros,i,j:integer;
    ch:char;
    insertk,ment:boolean;
    adat:oszlop;
label kezdet;
procedure kiir;
  var a,l:integer;
  begin
    cursoroff;
    for a:=1 to 23 do begin
                        gotoxy(1,a);
                        write(kep[a]);
                      end;
    gotoxy(1,25);
    if ment then write(' ')
            else write(#15);
    write('    x: ',x:2,' y: ',y:2);clreol;
    gotoxy(1,24);clreol;
    l:=1;
    if n=1 then gotoxy(1,24)
           else begin
                  a:=80-((n-2)mod 80);
                  l:=((n-2)div 80)+2;
                  if (a=80)and((l div 10)>0) then dec(a);
                  if (a=79)and((l div 100)>0) then dec(a);
                  if (a=78)and((l div 1000)>0) then dec(a);
                  gotoxy(a,24);
                end;
    write(l);
    cursoron;
  end;
procedure help;
  begin
    window(1,1,60,16);clrscr;cursoroff;
    writeln;
    writeln('  Ctrl-',#27,'    : K‚p cs£sztat sa balra    ');
    writeln('  Ctrl-',#26,'    : K‚p cs£sztat sa jobbra');
    writeln('  Home      : Sor elej‚re        ');
    writeln('  End       : Sor v‚g‚re      ');
    writeln('  PgDown    : K‚p tetej‚re ');
    writeln('  PgUp      : K‚p alj ra');
    writeln('  Shift-Tab : Oszlop t”rl‚se');
    writeln('  Sys Rq    : /Ctrl-PrintScreen/ Ment‚s           ');
    writeln('  Alt-V     : El”z” elmentett k‚p visszahoz sa');
    writeln('  Alt-T     : A k‚p file t”rl‚se');
    writeln('  Alt-C     : K‚perny” t”rl‚se /Alt-V-vel visszahozhat¢/');
    writeln('  Alt-U     : Ugr s a beadott k‚perny”lapra');
    writeln('  F1        : Seg¡ts‚g');
    writeln('  Esc       : V‚ge');
    readkey;
    while keypressed do readkey;
    cursoron;
    clrscr;
    window(1,1,80,25);
    kiir;
  end;
procedure atir;
  var a,b:byte;
  begin
    for a:=1 to 23 do
    for b:=1 to 80 do kep[a][b]:=scr[b][a];
    for a:=1 to 23 do kep[a][0]:=#80;
  end;
procedure save;
  var a,b:integer;
  begin
    reset(f);
    seek(f,n);
    for a:=1 to 23 do
    for b:=1 to 80 do scr[b][a]:=kep[a][b];
    for a:=1 to 80 do write(f,scr[a]);
    close(f);
    ment:=true;
  end;
procedure jobb;
  var a:byte;
  begin
    if not ment then save;
    reset(f);
    if filesize(f)>n+80 then begin
                               seek(f,n+80);
                               read(f,adat);
                             end
                        else begin
                               adat:=ures;
                               seek(f,filesize(f));
                               write(f,adat);
                             end;
    close(f);
    for a:=2 to 80 do scr[a-1]:=scr[a];
    scr[80]:=adat;
    atir;
    inc(n);
    while keypressed do readkey;
  end;
procedure bal;
  var a:byte;
  begin
    if  n>1  then begin
                    if not ment then save;
                    reset(f);
                    seek(f,n-1);
                    read(f,adat);
                    close(f);
                    for a:=79 downto 1 do scr[a+1]:=scr[a];
                    scr[1]:=adat;
                    atir;
                    dec(n);
                  end;
    while keypressed do readkey;
  end;
procedure pgbal;
  var a:integer;
  begin
    for a:=1 to 79 do bal;
  end;
procedure pgjobb;
  var a:integer;
  begin
    for a:=1 to 79 do jobb;
  end;
procedure gotopg;
  var a,max,pg:longint;
  begin
    save;
    reset(f);
    max:=(filesize(f)+1) div 80;
    gotoxy(1,24);Write('Melyik oldalra ugorjak ? /1..',max,'/ ');
    repeat
      gotoxy(35,24);clreol;
      readln(pg);
    until pg in[1..max];
    gotoxy(1,24);clreol;
    seek(f,(pg-1)*80+1);
    for a:=1 to 80 do read(f,scr[a]);
    atir;
    n:=(pg-1)*80+1;
    kiir;
  end;
procedure del;
  begin
    if insertk then begin
                      delete(kep[y],x,1);
                      kep[y]:=kep[y]+' ';
                      kep[y][0]:=#80;
                    end
               else kep[y][x]:=' ';
    ment:=false;
  end;
procedure vege;
  begin
    if not ment then begin
                       gotoxy(1,24);write('A k‚p m‚g nincs elmentve ! Elmentsem ? (I/N) ');
                       repeat
                         ch:=upcase(readkey);
                       until ch in ['I','N',#27];
                       gotoxy(1,24);write('                                                ');
                       if ch=#27 then begin
                                        ch:=#1;
                                        exit;
                                      end;
                       if ch='I' then save;
                       ment:=true;
                       vege;
                     end
                else begin
                       clrscr;
                       gotoxy(35,13);
                       write(' BYE-BYE !');
                       gotoxy(1,1);
                       delay(1000);
                       cursoroff;
                       exit;
                     end;
  end;
function torles:boolean;
  var pot:string;
  begin
    torles:=false;
    gotoxy(1,24);
    write('Ki akarod T™R™LNI a file-t ?!! (I/N) ');
    repeat
      ch:=upcase(readkey);
    until ch in['I','N',#27];
    gotoxy(1,24);
    write('                                     ');
    if ch in ['N',#27] then exit;
    gotoxy(1,24);
    write('Biztosan ? (I/N) ');
    repeat
      ch:=upcase(readkey);
    until ch in['I','N',#27];
    gotoxy(1,24);
    write('                 ');
    if ch='I' then begin
                     rename(f,copy(filename,1,pos('.',filename)-1));
                     torles:=true;
                   end;
  end;
begin
  Kezdet:
  clrscr;
  clrscr;
  x:=1;y:=1;
  gotoxy(x,y);
  ures:='                         ';
  assign(f,filename);
  {$i-}
    reset(f);
    if ioresult<>0 then begin
                          rewrite(f);
                          adat:='àäÞÄÂ====================================================';
                          write(f,adat);
                          for i:=1 to 80 do write(f,ures);
                          seek(f,0);
                        end;
  {$i+}
  read(f,adat);
  for i:=1 to 80 do read(f,scr[i]);
  close(f);
  n:=1;
  atir;
  insertk:=true;
  ment:=true;
  repeat
    kiir;
    gotoxy(x,y);
    ch:=readkey;
    if ch=#0 then
    begin
      ch:=readkey;
      case ch of
        #72 :if y>1 then dec(y);
        #80 :if y<23 then inc(y);
        #75 :if x>1 then dec(x);
        #77 :if x<80 then inc(x);
        #115:bal;
        #116:jobb;
        #79 :x:=80;
        #71 :x:=1;
        #73 :y:=1;
        #81 :y:=23;
        #82 :insertk:=not insertk;
        #83:del;
        #15:begin
              y:=23;
              repeat
                del;
                dec(y);
              until y<=0;
              y:=1;
            end;
        #114:save;
        #47 :if  not ment then
               begin
                 gotoxy(1,24);write('Biztosan vissza akarod hozni az el”z” ment‚st ? (I/N) ');
                 repeat
                   ch:=upcase(readkey);
                 until ch in ['I','N',#27];
                 if ch='I' then begin
                                  atir;
                                  ment:=true;
                                end;
                 gotoxy(1,24);write('                                                     ');
               end
             else begin
                    gotoxy(1,24);write('Sajnos m r elmentetted... ');
                    delay(1000);
                    gotoxy(1,24);write('                          ');
                  end;
        #20 :if torles then goto kezdet;
        #46 :begin
               save;
               for i:=1 to 23 do
               for j:=1 to 80 do kep[i,j]:=' ';
               for i:=1 to 23 do kep[i][0]:=#80;
               ment:=false;
             end;
        #59 :help;
        #132:pgbal;
        #118:pgjobb;
        #22 :gotopg;
      end;
    end
    else case ch of
          #8 :if x>1 then begin
                            delete(kep[y],x-1,1);
                            kep[y]:=kep[y]+' ';
                            dec(x);
                            ment:=false;
                          end;
          #13:begin
                if y<23 then inc(y);
                x:=1;
              end;
          #9 :if insertk then begin
                               insert('      ',kep[y],x);
                               inc(x,6);
                               if x>80 then x:=80;
                               ment:=false;
                             end
                        else begin
                               j:=x;
                               inc(x,6);
                               if x>80 then x:=80;
                               for i:=j to x do kep[y][i]:=' ';
                               ment:=false;
                             end;
          #27:begin
                vege;
                exit;
              end;
          else begin
                 case ch of
                   '3':ch:='#';
                   '#':ch:='3';
                 end;
                 if insertk then insert(ch,kep[y],x)
                            else kep[y][x]:=ch;
                 inc(x);
                 if x=81 then begin
                                x:=1;
                                if y<23 then inc(y);
                              end;
                 ment:=false;
               end;
         end;
  until n=0;
  cursoroff;
end;



