program repi2;
uses crt,crtkieg,zene,rep2unit,dos;
const fal:set of char=['#','[',']',')','(','\','/'];
      ddt:set of byte=[0,2,4,6,8,10];
type kepkar=record
              k:char;
              att:byte;
            end;
     sor=array[1..80] of kepkar;
     keptip=array[1..25] of sor;
     Szam=record
            fel:word;
            koz,al:longint;
          end;
     oszloptip=string[23];
     pozi=record
            x,y:integer;
          end;
     bombatip=array[1..4,1..90]of pozi;
     lovalltip=array[1..8]of pozi;
     indi=set of byte;
var all:array[2..4]of lovalltip;
    bomsz,allsz:array [1..4] of byte;
    oszt:array[2..5]of indi;
    sorok:array[1..23]of szam;
    f:file of oszloptip;
    d:file of char;
    x,y:ARRay[1..2]of integer;
    don:pozi;
    oszlop:oszloptip;
    kep:keptip;
    bomb:bombatip;
    null2,forditott,mozd,le,dongi,igaz,fo:boolean;
    elet,gy:byte;
    ford,vford:shortint;
    ch:char;
    oszto,dony,i,j,u,eros:integer;
    energia:word;
    visz,viszr,pont,n:longint;
    fname:string[12];
    szamst:str3;
procedure alj;
  begin
    readkey;
    cursoron;
    close(f);
    textbackground(0);
    textcolor(lightgray);
    clrscr;
    halt;
  end;
procedure allit;
  var a,b:integer;
  begin
    for a:=1 to 25 do
      for b:=1 to 80 do case kep[a,b].k of
                          '#':kep[a,b].att:=$0F;
                          #3 :kep[a,b].att:=$8C;
                          '0':begin
                                kep[a,b].k:='#';
                                kep[a,b].att:=$0F;
                              end;
                          else kep[a,b].att:=$07;
                        end;
  end;
procedure kiirxy(mx,my:integer;s:string);
  var b:byte;
  begin
    if forditott then begin
                        my:=24-my;
                        for b:=1 to length(s) do case s[b] of
                                                   '/':s[b]:='\';
                                                   '\':s[b]:='/';
                                                 end;
                      end;
    gotoxy(mx,my);
    write(s);
  end;
procedure kiir;
  var kepernyo:keptip absolute $B000:0;
      a,b:integer;
      pot:sor;
      potkep:keptip;
  begin
    for a:=24 to 25 do kep[a]:=kepernyo[a];
    if forditott
    then begin
           for a:=24 to 25 do potkep[a]:=kepernyo[a];
           for a:=1 to 11 do begin
                               pot:=kep[a];
                               potkep[a]:=kep[24-a];
                               potkep[24-a]:=pot;
                             end;
           potkep[12]:=kep[12];
           kepernyo:=potkep;
         end
    else kepernyo:=kep;
  end;
procedure sortol(sorsz:byte);
  begin
    with sorok[sorsz] do
    begin
      fel:=fel shl 1;
      fel:=fel or ((koz and $80000000)shr 31);
      koz:=koz shl 1;
      koz:=koz or ((al and $80000000)shr 31);
      al:=al shl 1;
    end;
  end;
procedure elveszt;
  var osz:oszloptip;
      l:byte;
  begin
    textcolor(10);
    gotoxy(1,24);write('Pont: ',pont:4,' Energia: ',energia:3,' êLET : ',elet);
    textcolor(lightgray);
    hang(1500);delay(500);nosound;
    delay(5);
    hang(1500);delay(500);nosound;
    dec(elet);
    if elet<=0 then alj;
    if energia=0 then energia:=100;
    seek(f,viszr-4+1);
    for  i:=1 to 80 do
     begin
      read(f,osz);
      for j:=1 to 23 do kep[j,i].k:=osz[j];
    end;
    n:=viszr+77;
    for l:=1 to 2 do begin
                       x[l]:=3;y[l]:=21;
                     end;
    forditott:=false;fo:=false;
    clrscr;
    allit;
    kiir;
    for l:=1 to 2 do BEGIN
                       if l=1 then textcolor(10)
                              else textcolor(2);
                       kiirxy(x[l],y[l],'\>');
                     end;
    while keypressed do readkey;
    dongi:=false;
    for i:=2 to 4 do allsz[i]:=0;
    if pont<40  then pont:=0
                else dec(pont,40);
    readkey;
  end;
function megnez(kar:char):boolean;
  begin
    megnez:=true;
    case kar of
      #14:begin
            inc(pont,10);
            katt;
          end;
      #1 :if energia<75 then begin
                               inc(energia,9);
                               katt;
                             end
                        else begin
                               inc(pont,50);
                               katt;
                             end;
      #2 :if energia<99 then begin
                                 inc(energia,3);
                                 katt;
                               end
                        else energia:=100;
      #3 :begin
            inc(elet);
            katt;
          end;
      else megnez:=false;
    end;
  end;
procedure torol(mx,my:integer);
  begin
    kep[my,mx].k:=' ';
  end;
procedure alatta;
  var a:integer;
      l:byte;
  begin
    for l:=1 to 2 do
    for a:=0 to 2 do if megnez(kep[y[l],x[l]+a].k)  then torol(x[l]+a,y[l]);
  end;
procedure bomb2nez;
  var a,b,c:byte;
      ideig:bombatip;
      ki:boolean;
      l:byte;
  begin
    for c:=2 to 4 do
    begin
      b:=0;
      for  a:=1 to bomsz[c] do
      begin
        if not mozd then dec(bomb[c,a].x);
        if (kep[bomb[c,a].y,bomb[c,a].x].k<>'#')and(bomb[c,a].x>1)
        then begin
               ki:=false;
               for l:=1 to 2 do
               if (bomb[c,a].y=y[l])and(bomb[c,a].x in [x[l]..x[l]+2])
               then begin
                      elveszt;
                      ki:=true;
                    end;
               inc(b);
               ideig[c,b]:=bomb[c,a];
               gotoxy(bomb[c,a].x,bomb[c,a].y);
               if c=4 then kiirxy(bomb[c,a].x,bomb[c,a].y,'')
                      else kiirxy(bomb[c,a].x,bomb[c,a].y,#18);
               case c of
                 2:dec(ideig[c,b].y);
                 3:inc(ideig[c,b].y);
                 4:dec(ideig[c,b].x);
               end;
               if ki then dec(b)
               else begin
                      if not(ideig[c,b].y  in[1..23]) then dec(b);
                      if ideig[c,b].x<1 then dec(b);
                    end;
             end;
      end;
      bomb[c]:=ideig[c];
      bomsz[c]:=b;
    end;
  end;
function vanb(a,b:integer):boolean;
  var c,d,e:integer;
  begin
    vanb:=false;
    for c:=2 to 4 do
    for d:=1 to bomsz[c] do
    if (bomb[c,d].x=a)and(bomb[c,d].y=b) then begin
                                                vanb:=true;
                                                for e:=d+1 to bomsz[c] do
                                                bomb[c,e-1]:=bomb[c,e];
                                                dec(bomsz[c]);
                                                inc(pont,5);
                                                katt;
                                                exit;
                                              end;
  end;
procedure bombanez;
  const rossz:set of char=['#','/','\',')','('];
  var a,b:byte;
      ideig:bombatip;
  begin
    b:=0;
    for a:=1 to bomsz[1] do with bomb[1,a] do begin
                           if megnez(kep[y,x].k)
                           then torol(x,y)
                           else if (x<80)and(not((kep[y,x].k in rossz)or
                                   (kep[y,x-1].k in rossz)))and(y>0)
                                then case kep[y,x].k of
                                       '[',']':begin
                                                 torol(x,y);
                                                 inc(pont,3);
                                                 katt;
                                               end;
                                       else if not vanb(x,y) then
                                            begin
                                              inc(b);
                                              ideig[1,b]:=bomb[1,a];
                                              kiirxy(x,y,'Ï');
                                              inc(ideig[1,b].x);
                                          end;
                                     end;
                         end;
    bomb[1]:=ideig[1];
    bomsz[1]:=b;
  end;
procedure kiolvas(kar:char);
  var null:array[1..4] of boolean;
      l:byte;
  begin
    for l:=1 to 2 do
    begin
    case x[l] of
      1..16:begin
              null[1]:=(sorok[y[l]].fel and ($8000 shr (x[l]-1)))<>0;
              null[3]:=(sorok[y[l]-1].fel and ($8000 shr (x[l]-1)))<>0;
              null[4]:=(sorok[y[l]+1].fel and ($8000 shr (x[l]-1)))<>0;
            end;
      17..48:begin
              null[1]:=(sorok[y[l]].koz and ($80000000 shr (x[l]-17)))<>0;
              null[3]:=(sorok[y[l]-1].koz and ($80000000 shr (x[l]-17)))<>0;
              null[4]:=(sorok[y[l]+1].koz and ($80000000 shr (x[l]-17)))<>0;
            end;
      49..80:begin
              null[1]:=(sorok[y[l]].al and ($80000000 shr (x[l]-49)))<>0;
              null[3]:=(sorok[y[l]-1].al and ($80000000 shr (x[l]-49)))<>0;
              null[4]:=(sorok[y[l]+1].al and ($80000000 shr (x[l]-49)))<>0;
            end;
    end;
    case x[l]+3 of
      1..16 :null[2]:=(sorok[y[l]].fel and ($8000 shr (x[l]+3-1)))<>0;
      17..48:null[2]:=(sorok[y[l]].koz and ($80000000 shr (x[l]+3-17)))<>0;
      49..80:null[2]:=(sorok[y[l]].al and ($80000000 shr (x[l]+3-49)))<>0;
      else null[2]:=false;
    end;
    if l=1 then
    case kar of
      #75:if (x[1]>1)and(not(kep[y[1],x[1]].k in fal)or null[1]) then begin
                                            dec(x[1]);
                                            textcolor(10);
                                            kiirxy(x[1],y[1],'\>');
                                            kiolvas(#1);
                                          end;
      #77:if (x[1]<78)and(not(kep[y[1],x[1]+3].k in fal)or null[2]) then inc(x[1]);
      #72:if (y[1]>1)and(not(kep[y[1]-1,x[1]].k in fal)or null[3]) then dec(y[1]);
      #80:if (y[1]<23)and(not(kep[y[1]+1,x[1]].k in fal)or null[4]) then inc(y[1]);
      #1:if (x[1]>1)and(not(kep[y[1],x[1]].k in fal)or null[1]) then dec(x[1]);
    end
    else
    case kar of
      'A':if (x[2]>1)and(not(kep[y[2],x[2]].k in fal)or null[1]) then begin
                                            dec(x[2]);
                                            textcolor(2);
                                            kiirxy(x[2],y[2],'\>');
                                            kiolvas(#2);
                                          end;
      'D':if (x[2]<78)and(not(kep[y[2],x[2]+3].k in fal)or null[2]) then inc(x[2]);
      'W':if (y[2]>1)and(not(kep[y[2]-1,x[2]].k in fal)or null[3]) then dec(y[2]);
      'S':if (y[2]<23)and(not(kep[y[2]+1,x[2]].k in fal)or null[4]) then inc(y[2]);
      #2:if (x[2]>1)and(not(kep[y[2],x[2]].k in fal)or null[1]) then dec(x[2]);
    end;
    if x[l]=78 then gy:=0
            else gy:=12;
    end;
    IF KEYpressed then kiolvas(upcase(readkey));
  end;
procedure donvizsgal;
  var a:integer;
  begin
    if dongi then
    begin
      if not mozd then dec(don.x);
      if don.x<1 then begin
                        dongi:=false;
                        exit;
                      end;
      if don.x in[4..77]then for a:=don.x-3 to don.x+3 do kep[dony,a].k:=' ';
      if oszto in ddt
      then begin
        if le then inc(dony)
              else dec(dony);
        if (kep[dony-1,don.x-1].k='#')or(kep[dony+1,don.x-1].k='#') then le:=not le;
      end;
      if don.x in[4..77]
      then begin
             for a:=don.y to dony-1 do kep[a,don.x].k:='∫';
             for a:=don.x-3 to don.x+3 do kep[dony,a].k:='Õ';
             if forditott then kep[dony,don.x].k:='À'
                          else kep[dony,don.x].k:=' ';
           end;
    end;
  end;
procedure dongol;
  var l:byte;
  begin
    for l:=1 to 2 do
    if (y[l]=dony)and(x[l] in [don.x-5..don.x+3])
    then begin
      ddt:=[0..11];
      if kep[dony+1,don.x-1].k='#'
      then begin
             ddt:=[0,2,4,6,8,10];
             elveszt;
           end
      else begin
             inc(y[l]);
           end;
    end;
  end;
procedure lehuz;
  begin
    if kep[23,x[1]].k=#15
    then begin
           if mozd then kiolvas(#80);
           if (y[1]>12)and(random(10)=0) then kiolvas(#80);
           if (y[1]>17)and(random(2)=0) then kiolvas(#80);
         end;
    if kep[23,x[2]].k=#15
    then begin
           if mozd then kiolvas('S');
           if (y[2]>12)and(random(10)=0) then kiolvas('S');
           if (y[2]>17)and(random(2)=0) then kiolvas('S');
         end;
  end;
procedure objvizsgal;
  var a,b,c:byte;
      ideig:lovalltip;
  begin
    if mozd then
    for c:=2 to 4 do
    begin
      b:=0;
      if (bomsz[c]<40) then for a:=1 to allsz[c] do
                              begin
                                dec(all[c,a].x);
                                if all[c,a].x>=1
                                   then begin
                                          if oszto in oszt[c] then
                                          begin
                                            inc(bomsz[c]);
                                            bomb[c,bomsz[c]].y:=all[c,a].y;
                                            bomb[c,bomsz[c]].x:=all[c,a].x;
                                            case c of
                                              2:bomb[c,bomsz[c]].y:=all[c,a].y-1;
                                              3:bomb[c,bomsz[c]].y:=all[c,a].y+1;
                                              4:bomb[c,bomsz[c]].x:=all[c,a].x-21;
                                            end;
                                          end;
                                          inc(b);
                                          ideig[b]:=all[c,a];
                                        end;
                             end;
      all[c]:=ideig;
      allsz[c]:=b;
    end;
  end;
begin
  {$I-}
    assign(f,'palya1.kep');
    reset(f);
    if ioresult<>0 then halt;
  {$i+}
  read(f,oszlop);
  clrscr;
  cursoroff;
  randomize;
  x[1]:=6;y[1]:=22;
  x[2]:=6;y[2]:=21;
  for i:=1 to 4 do bomsz[i]:=0;
  i:=random(12);
  j:=random(12);
  for  i:=2 to 4 do oszt[i]:=[j];
  oszt[4]:=oszt[4]+[i];
  pont:=0;
  mozd:=true;
  forditott:=false;
  elet:=10;dongi:=false;
  energia:=100;
  oszto:=0;
  visz:=5;viszr:=5;
  for  i:=1  to 23 do with sorok[i] do begin
                                         fel:=$0000;
                                         koz:=$00000000;
                                         al:=$00000000;
                                       end;
  for  i:=1 to 80 do
  begin
    read(f,oszlop);
    for j:=1 to 23 do kep[j,i].k:=oszlop[j];
  end;
  n:=81;
  for i:=1 to 23 do
  for j:=1 to 80 do kep[i,j].att:=$07;
  allit;kiir;
  for u:=1 to 2 do begin
                     if u=1 then textcolor(10)
                            else textcolor(2);
                     kiirxy(x[u],y[u],'\>');
                   end;
  readkey;
  while (not eof(f))and(ch<>#27) do begin
                        if mozd then  begin
                                        read(f,oszlop);
                                        inc(n);
                                        for i:=1 to 23 do begin
                                                            for j:=2 to 80
                                                            do kep[i,j-1]:=kep[i,j];
                                                            kep[i,80].k:=oszlop[i];
                                                            sortol(i);
                                                            case oszlop[i] of
                                                              '#':kep[i,80].att:=$0F;
                                                              #3 :kep[i,80].att:=$8C;
                                                              '0':begin
                                                                    kep[i,80].k:='#';
                                                                    kep[i,80].att:=$0F;
                                                                    sorok[i].al:=sorok[i].al or$1;
                                                                  end;
                                                              else kep[i,80].att:=$07;
                                                            end;
                                                          end;
                                      end;
                        mozd:=not mozd;
                        donvizsgal;
                        kiir;
                        lehuz;
                        for u:=1 to 2 do begin
                        case kep[y[u],x[u]+2].k of
                          '#' :begin
                                 case x[u]+2 of
                                   1..16 :null2:=(sorok[y[u]].fel and($8000 shr (x[u]+2-1)))<>0;
                                   17..48:null2:=(sorok[y[u]].koz and($80000000 shr (x[u]+2-17)))<>0;
                                   49..80:null2:=(sorok[y[u]].al and($80000000 shr (x[u]+2-49)))<>0;
                                   else null2:=false;
                                 end;
                                 if not null2 then begin
                                                     dec(x[u]);
                                                     dec(energia);
                                                   end;
                                 if energia=0  then elveszt;
                               end;
                          '/','\','(',')':begin
                                    dec(x[u]);
                                    if energia<=5 then begin
                                                         energia:=0;
                                                         elveszt;
                                                       end
                                                  else dec(energia,5);
                                  end;
                          '[',']':dec(x[u]);
                        end;
                        if  x[u]<1 then elveszt;
                        end;
                        if dongi  then dongol;
                        textcolor(10);
                        for u:=1 to 2 do begin
                     if u=1 then textcolor(10)
                            else textcolor(2);
                     kiirxy(x[u],y[u],'\>');
                   end;
                        bombanez;
                        bomb2nez;
                        textcolor(lightgray);
                        textcolor(10);
                        gotoxy(1,24);write('Pont: ',pont:4,' Energia: ',energia:3,' êLET : ',elet,'  ');
                        textcolor(lightgray);
                        alatta;
                        delay(gy);
                        if keypressed then begin
                                             ch:=upcase(readkey);
                                             if ch=#0 then ch:=readkey;
                                             kiolvas(ch);
                                           end;
                        igaz:=((mem[0:$417] and $2)<>0)and mozd and(bomsz[1]<80);
                        if igaz then begin
                                       inc(bomsz[1]);
                                       bomb[1,bomsz[1]].y:=y[2];
                                       bomb[1,bomsz[1]].x:=x[2]+2;
                                     end;
                        igaz:=((mem[0:$417] and $1)<>0)and mozd and(bomsz[1]<80);
                        if igaz then begin
                                       inc(bomsz[1]);
                                       bomb[1,bomsz[1]].y:=y[1];
                                       bomb[1,bomsz[1]].x:=x[1]+2;
                                     end;
                        if not mozd then
                                  for i:=1 to 23 do
                                  case oszlop[i] of
                                    #23:begin
                                          inc(allsz[2]);
                                          all[2,allsz[2]].y:=i;
                                          all[2,allsz[2]].x:=81;
                                        end;
                                    #18:begin
                                          inc(allsz[3]);
                                          all[3,allsz[3]].y:=i;
                                          all[3,allsz[3]].x:=81;
                                        end;
                                    '':begin
                                          inc(allsz[4]);
                                          all[4,allsz[4]].y:=i;
                                          all[4,allsz[4]].x:=101;
                                        end;
                                    'Õ':begin
                                          kep[i,80].k:=' ';
                                          if not dongi then begin
                                                              dongi:=true;
                                                              don.x:=83;
                                                              don.y:=i;
                                                              dony:=i;
                                                              le:=true;
                                                              ddt:=[0,2,4,6,8,10];
                                                            end;
                                        end;
                                    ' ':kep[i,80].k:=' ';
                                    'Ø':visz:=n;
                                    '®':begin
                                          ford:=81;
                                          fo:=true;
                                        end;
                                    '?':vford:=81;
                                  end;
                        if not mozd then begin
                                           dec(ford);
                                           if ford<0 then ford:=0;
                                           dec(vford);
                                           if vford<0 then vford:=0;
                                         end;
{                        if (x>=ford)and fo then begin
                                                 forditott:=true;
                                                 fo:=false;
                                               end;
                        if (x>=vford)and(vford<>0) then begin
                                             forditott:=false;
                                             fo:=false;
                                           end;
}
                        objvizsgal;
                        if visz<n-85 then viszr:=visz;
                        if mozd then inc(oszto);
                        if oszto>=12 then oszto:=0;
                      end;
  alj;
end.

   REPI : \>