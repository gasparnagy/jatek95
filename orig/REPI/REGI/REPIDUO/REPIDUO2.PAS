program repi;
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
            x,y:byte;
          end;
     bombatip=array[1..5,1..100]of pozi;
     lovalltip=array[1..8]of pozi;
     indi=set of byte;
var all:array[3..5]of lovalltip;
    bomsz,allsz:array [1..5] of byte;
    oszt:array[3..5]of indi;
    sorok:array[1..23]of szam;
    x,y:array[1..2]of integer;
    elet:array[1..2]of byte;
    pont:array[1..2]of longint;
    energia:array[1..2]of word;
    f:file of oszloptip;
    d,d2:file of char;
    don:pozi;
    oszlop:oszloptip;
    kep:keptip;
    bomb:bombatip;
    play2,null2,forditott,mozd,le,dongi,igaz,fo:boolean;
    gy:byte;
    ford,vford:shortint;
    ch:char;
    l,oszto,dony,i,j,eros:integer;
    visz,viszr,n:longint;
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
    vege;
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
procedure rekiir;
  begin
    textcolor(white);
    kiirxy(x[1],y[1],'\>');
    textcolor(lightgray);
    kiirxy(x[2],y[2],'\>');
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
procedure talyekoztat;
  begin
    textcolor(white);
    gotoxy(1,24);write('Pont: ',pont[1]:4,' Energia: ',energia[1]:3,' êLET : ',elet[1]);
    textcolor(lightgray);
    gotoxy(1,25);write('Pont: ',pont[2]:4,' Energia: ',energia[2]:3,' êLET : ',elet[2]);
  end;
procedure elveszt(u:byte);
  var osz:oszloptip;
  begin
    talyekoztat;
    hang(1500);delay(500);nosound;
    delay(5);
    hang(1500);delay(500);nosound;
    dec(elet[u]);
    if elet[u]<=0 then begin
                         if u=1 then alj
                                else alj{play2:=false;}
                       end;
    if energia[u]<10 then energia[u]:=100;
    seek(f,viszr-4+1);
    for  i:=1 to 80 do
     begin
      read(f,osz);
      for j:=1 to 23 do kep[j,i].k:=osz[j];
    end;
    n:=viszr+77;
    x[1]:=3;y[1]:=21;
    x[2]:=3;y[2]:=21;
    forditott:=false;fo:=false;
    clrscr;
    allit;
    kiir;
    rekiir;
    while keypressed do readkey;
    dongi:=false;
    for i:=2 to 4 do allsz[i]:=0;
    if pont[u]<40  then pont[u]:=0
                else dec(pont[u],40);
  end;
function megnez(kar:char;u:byte):boolean;
  begin
    megnez:=true;
    case kar of
      #14:begin
            inc(pont[u],10);
            katt;
          end;
      #1 :if energia[u]<75 then begin
                               inc(energia[u],9);
                               katt;
                             end
                        else begin
                               inc(pont[u],50);
                               katt;
                             end;
      #2 :if energia[u]<98 then begin
                                 inc(energia[u],3);
                                 katt;
                               end
                        else energia[u]:=100;
      #3 :begin
            inc(elet[u]);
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
  begin
    for a:=0 to 2 do if megnez(kep[y[1],x[1]+a].k,1) then torol(x[1]+a,y[1]);
    for a:=0 to 2 do if megnez(kep[y[2],x[2]+a].k,2) then torol(x[2]+a,y[2]);
  end;
procedure bomb2nez;
  var a,b,c,u:byte;
      ideig:bombatip;
      ki:boolean;
  begin
    for u:=1 to 2 do
    for c:=3 to 5 do
    begin
      b:=0;
      for  a:=1 to bomsz[c] do
      begin
        if not mozd then dec(bomb[c,a].x);
        if (kep[bomb[c,a].y,bomb[c,a].x].k<>'#')and(bomb[c,a].x>1)
        then begin
               ki:=false;
               if (bomb[c,a].y=y[u])and(bomb[c,a].x in [x[u]..x[u]+2])
               then begin
                      elveszt(u);
                      ki:=true;
                    end;
               inc(b);
               ideig[c,b]:=bomb[c,a];
               gotoxy(bomb[c,a].x,bomb[c,a].y);
               if c=4 then kiirxy(bomb[c,a].x,bomb[c,a].y,'')
                      else kiirxy(bomb[c,a].x,bomb[c,a].y,#18);
               case c of
                 5:dec(ideig[c,b].y);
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
function vanb(a,b,u:integer):boolean;
  var c,d,e:integer;
  begin
    vanb:=false;
    for c:=3 to 5 do
    for d:=1 to bomsz[c] do
    if (bomb[c,d].x=a)and(bomb[c,d].y=b) then begin
                                                vanb:=true;
                                                for e:=d+1 to bomsz[c] do
                                                bomb[c,e-1]:=bomb[c,e];
                                                dec(bomsz[c]);
                                                inc(pont[u],5);
                                                katt;
                                                exit;
                                              end;
  end;
procedure bombanez(u:byte);
  const rossz:set of char=['#','/','\',')','('];
  var a,b:byte;
      ideig:bombatip;
  begin
    b:=0;
    for a:=1 to bomsz[u] do with bomb[u,a] do begin
                           if megnez(kep[y,x].k,u)
                           then torol(x,y)
                           else if (x<80)and(not((kep[y,x].k in rossz)or
                                   (kep[y,x-1].k in rossz)))and(y>0)
                                then case kep[y,x].k of
                                       '[',']':begin
                                                 torol(x,y);
                                                 inc(pont[u],3);
                                                 katt;
                                               end;
                                       else if not vanb(x,y,u) then
                                            begin
                                              inc(b);
                                              ideig[u,b]:=bomb[u,a];
                                              kiirxy(x,y,'Ï');
                                              inc(ideig[u,b].x);
                                          end;
                                     end;
                         end;
    bomb[u]:=ideig[u];
    bomsz[u]:=b;
  end;
procedure kiolvas(kar:char;u:byte);
  var null:array[1..4] of boolean;
  begin
    case x[u] of
      1..16:begin
              null[1]:=(sorok[y[u]].fel and ($8000 shr (x[u]-1)))<>0;
              null[3]:=(sorok[y[u]-1].fel and ($8000 shr (x[u]-1)))<>0;
              null[4]:=(sorok[y[u]+1].fel and ($8000 shr (x[u]-1)))<>0;
            end;
      17..48:begin
              null[1]:=(sorok[y[u]].koz and ($80000000 shr (x[u]-17)))<>0;
              null[3]:=(sorok[y[u]-1].koz and ($80000000 shr (x[u]-17)))<>0;
              null[4]:=(sorok[y[u]+1].koz and ($80000000 shr (x[u]-17)))<>0;
            end;
      49..80:begin
              null[1]:=(sorok[y[u]].al and ($80000000 shr (x[u]-49)))<>0;
              null[3]:=(sorok[y[u]-1].al and ($80000000 shr (x[u]-49)))<>0;
              null[4]:=(sorok[y[u]+1].al and ($80000000 shr (x[u]-49)))<>0;
            end;
    end;
    case x[u]+3 of
      1..16 :null[2]:=(sorok[y[u]].fel and ($8000 shr (x[u]+3-1)))<>0;
      17..48:null[2]:=(sorok[y[u]].koz and ($80000000 shr (x[u]+3-17)))<>0;
      49..80:null[2]:=(sorok[y[u]].al and ($80000000 shr (x[u]+3-49)))<>0;
      else null[2]:=false;
    end;
    case kar of
      #75:if (x[u]>1)and(not(kep[y[u],x[u]].k in fal)or null[1]) then begin
                                            dec(x[u]);
                                            rekiir;
                                            kiolvas(#1,u);
                                          end;
      #77:if (x[u]<78)and(not(kep[y[u],x[u]+3].k in fal)or null[2]) then inc(x[u]);
      #72:if (y[u]>1)and(not(kep[y[u]-1,x[u]].k in fal)or null[3]) then dec(y[u]);
      #80:if (y[u]<23)and(not(kep[y[u]+1,x[u]].k in fal)or null[4]) then inc(y[u]);
      #1:if (x[u]>1)and(not(kep[y[u],x[u]].k in fal)or null[1]) then dec(x[u]);
    end;
    if x[u]=78 then gy:=0
               else gy:=0;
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
  var u:byte;
  begin
    for u:=1 to 2 do
    begin
      if (y[u]=dony)and(x[u] in [don.x-5..don.x+3])
      then begin
             ddt:=[0..11];
             if kep[dony+1,don.x-1].k='#' then begin
                                                 ddt:=[0,2,4,6,8,10];
                                                 elveszt(u);
                                               end
                                          else begin
                                                 inc(y[u]);
                                               end;
           end;
    end;
  end;
procedure lehuz;
  var u:byte;
  begin
    for u:=1 to 2 do
    begin
      if kep[23,x[u]].k=#15
      then begin
             if mozd then kiolvas(#80,u);
             if (y[u]>12)and(random(10)=0) then kiolvas(#80,u);
             if (y[u]>17)and(random(2)=0) then kiolvas(#80,u);
           end;
    end;
  end;
procedure objvizsgal;
  var a,b,c:byte;
      ideig:lovalltip;
  begin
    if mozd then
    for c:=3 to 5 do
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
                                              5:bomb[c,bomsz[c]].y:=all[c,a].y-1;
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
  clrscr;
  initfile;
  if paramcount>0 then fname:=paramstr(1)
                  else fname:='palya1.kep';
  {$I-}
    assign(f,FSearch(fname,GetEnv('PATH')));
    reset(f);
    if ioresult<>0 then vege;
  {$i+}
  play2:=true;
  read(f,oszlop);
  clrscr;
  cursoroff;
  x[1]:=6;y[1]:=22;
  x[2]:=6;y[2]:=22;
  for i:=1 to 5 do bomsz[i]:=0;
  for i:=3 to 5 do oszt[i]:=[8];
  oszt[4]:=oszt[4]+[5];
  pont[1]:=0;pont[2]:=0;
  mozd:=true;
  forditott:=false;
  elet[1]:=3;elet[2]:=3;
  dongi:=false;
  energia[1]:=100;energia[2]:=100;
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
  rekiir;
  readkey;
  while not eof(f) do
  begin
    if mozd then begin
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
    for l:=1 to 2 do
    begin
      case kep[y[l],x[l]+2].k of
        '#' :begin
               case x[l]+2 of
                 1..16 :null2:=(sorok[y[l]].fel and($8000 shr (x[l]+2-1)))<>0;
                 17..48:null2:=(sorok[y[l]].koz and($80000000 shr (x[l]+2-17)))<>0;
                 49..80:null2:=(sorok[y[l]].al and($80000000 shr (x[l]+2-49)))<>0;
                 else null2:=false;
               end;
               if not null2 then begin
                                   dec(x[l]);
                                   dec(energia[l]);
                                 end;
               if energia[l]=0  then elveszt(l);
             end;
        '/','\','(',')':begin
                          dec(x[l]);
                          if energia[l]<=5 then begin
                                                  energia[l]:=0;
                                                  elveszt(l);
                                                end
                                           else dec(energia[l],5);
                        end;
        '[',']':dec(x[l]);
      end;
      if  x[l]<1 then elveszt(l);
    end;
    if dongi then dongol;
    rekiir;
    bombanez(1);bombanez(2);
    bomb2nez;
    talyekoztat;
    alatta;
    delay(gy);
    if keypressed then begin
                         ch:=readkey;
                         if ch=#0 then ch:=readkey;
                         kiolvas(ch,1);
                       end
                  else ch:='N';
    igaz:=((mem[0:$417] and $2)<>0)and mozd and(bomsz[1]<60);
    setchar(ch,igaz);
    if igaz then begin
                   inc(bomsz[1]);
                   bomb[1,bomsz[1]].y:=y[1];
                   bomb[1,bomsz[1]].x:=x[1]+2;
                 end;
    if play2 then begin
                    ch:=getchar;
                    kiolvas(ch,2);
                    if getlov then begin
                                     inc(bomsz[2]);
                                     bomb[2,bomsz[2]].y:=y[2];
                                     bomb[2,bomsz[2]].x:=x[2]+2;
                                   end;
                  end;
    if not mozd
    then begin
           for i:=1 to 23 do
           case oszlop[i] of
             #23:begin
                   inc(allsz[5]);
                   all[5,allsz[5]].y:=i;
                   all[5,allsz[5]].x:=81;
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
           dec(ford);
           if ford<0 then ford:=0;
           dec(vford);
           if vford<0 then vford:=0;
         end;
    if ((x[1]>=ford)or(x[2]>=ford))and fo
    then begin
           forditott:=true;
           fo:=false;
         end;
    if ((x[1]>=vford)or(x[2]>=vford))and(vford<>0)
    then begin
           forditott:=false;
           fo:=false;
         end;
    objvizsgal;
    if visz<n-85 then viszr:=visz;
    if mozd then inc(oszto);
    if oszto>=12 then oszto:=0;
  end;
  alj;
end.
