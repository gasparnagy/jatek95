uses keyint,crt,mcrt,graph,mgraph,dos,msystem,mtime;
type ptip=array[1..2] of byte;
const allas:array[1..4,1..3] of ptip=(((4,2),(3,2),(2,2)),
                                      ((4,16),(3,16),(2,16)),
                                      ((31,16),(31,15),(31,14)),
                                      ((31,2),(30,2),(29,2)));
      maxx=32;
      maxy=17;
      maxxt:array[2..5] of byte=(113,144,144,113);
      maxt:array[2..5] of byte=(113,144,144,113);
      elet:array[2..5] of byte=(3,3,3,3);
      pont:array[2..5] of longint=(0,0,0,0);
      time:longint=0;
      szvan:boolean=false;
      player2:boolean=false;
      sajat:byte=2;
      vsziv:array[2..5] of boolean=(false,false,false,false);
      sztime:array[2..5] of word=(0,0,0,0);
      szmaxtime:array[2..5] of word=(0,0,0,0);
type tablatip=array[1..maxx,1..maxy] of byte;
     TKukac=object
              no:byte;
              en,en2:pointer;
              e:array[1..20] of ptip;
              h:byte;
              time:word;
              procedure init;
              procedure kirak(var enx,eny:byte;nx,ny,mode:byte);
              procedure csusztat(nx,ny:byte);
              procedure fordul;
            end;
var tabla:tablatip;
    old,hatter:pointer;
    kiskep:array[1..14] of pointer;
    ch:char;
    et:array[2..5] of TKukac;
    b:word;
procedure kiir;forward;
procedure vege;
  var i:byte;
  begin
    endkey;
    SetDefaultTimer;
    SetTimeFromCMOS;
    setintvec($1c,old);
    freeimage(hatter);
    for i:=1 to 12 do freeimage(kiskep[i]);
    if paramstr(2)='2'
    then begin
           if pont[2]>pont[5]
           then halt(1)
           else if pont[2]=pont[5] then halt(3)
                                   else halt(2);
         end
    else halt(0);
  end;
procedure eletveszt(n:byte);
  var i,j,k:byte;
      r:boolean;
  begin
    if elet[n]=0 then begin
                        if player2 then player2:=false
                                   else vege;
                        if n=2 then sajat:=5;
                      end
                 else begin
                        dec(elet[n]);
                        for i:=1 to et[n].h do
                        begin
                          tabla[et[n].e[i,1],et[n].e[i,2]]:=0;
                          putmyimage((et[n].e[i,1]-1)*10,(et[n].e[i,2]-1)*10,
                                     hatter,true);
                        end;
                        for i:=1 to 4 do
                        begin
                          r:=true;
                          for j:=1 to 3 do
                          begin
                            if tabla[allas[i,j,1],allas[i,j,2]]<>0 then r:=false;
                            for k:=1 to et[n].h do
                              if (allas[i,j,1]=et[n].e[k,1]) and
                                 (allas[i,j,2]=et[n].e[k,2]) then r:=false;
                          end;
                          if r then break;
                        end;
                        et[n].h:=3;
                        for j:=1 to 3 do et[n].e[j]:=allas[i,j];
                        for j:=1 to 3 do tabla[allas[i,j,1],allas[i,j,2]]:=n;
                        et[n].fordul;et[n].fordul;
                        putmyimage((et[n].e[2,1]-1)*10,(et[n].e[2,2]-1)*10,
                                   et[n].en2,true);
                        for i:=2 to 5 do maxt[i]:=maxxt[i];
                      end;
    kiir;
    write(#7);
  end;
procedure ora;interrupt;
  begin
    inc(time);
    inc(et[2].time);
    inc(et[3].time);
    inc(et[4].time);
    inc(et[5].time);
    inc(sztime[2]);
    inc(sztime[3]);
    inc(sztime[4]);
    inc(sztime[5]);
    if time mod 400=0 then setrgbpal(248,19,0,0);
    if (time) mod 400=200 then setrgbpal(248,63,10,10);
  end;
procedure szoveg(n:byte);
  var s:string;
  begin
    setfillstyle(1,0);
    bar(0,190,320,199);
    setcolor(248);
    s:='';
    case n of
      0:exit;
      1:s:='SAAAAAJT!!!!!';
      9:s:='Fabulon a B”re ”re...';
      10:s:='Most pedig a fekete leves!';
    end;
    settextjustify(centertext,bottomtext);
    outtextxy(160,199,s);
    szvan:=true;
    time:=0;
  end;
procedure kiir;
  var i:byte;
  function kibov(s:string;b:byte):string;
    begin
      while length(s)<b do s:='0'+s;
      kibov:=s;
    end;
  begin
    setfillstyle(1,0);
    setcolor(69);
    bar(64,172,159,188);
    settextjustify(lefttext,toptext);
    outtextxy(64,172,kibov(getstr(pont[2]),8));
    for i:=1 to elet[2] do putmyimage(50+i*13,179,kiskep[6],true);
    if player2 or (sajat=5) then
    begin
      bar(160,172,255,188);
      settextjustify(righttext,toptext);
      outtextxy(256,172,kibov(getstr(pont[5]),8));
      for i:=1 to elet[5] do putmyimage(259-i*13,179,kiskep[6],true);
    end;
  end;
procedure Tkukac.init;
  var i:byte;
  begin
    for i:=1 to h do tabla[e[i,1],e[i,2]]:=no;
  end;
procedure kirakvalamit(m:byte);forward;
procedure TKukac.kirak(var enx,eny:byte;nx,ny,mode:byte);
  var pot2:pointer;
      i,j:word;
      dx,dy,k:shortint;
  begin
    if mode=1 then pot2:=en
              else pot2:=en2;
    i:=(enx-1)*10;j:=(eny-1)*10;
    if nx<>enx then dx:=(nx-enx) div abs(nx-enx)
               else dx:=0;
    if ny<>eny then dy:=(ny-eny) div abs(ny-eny)
               else dy:=0;
    for k:=1 to 10 do
    begin
      i:=i+dx;
      j:=j+dy;
      putmyimage((enx-1)*10,(eny-1)*10,hatter,true);
      if mode<>1 then putmyimage((nx-1)*10,(ny-1)*10,hatter,true)
                else putmyimage((nx-1)*10,(ny-1)*10,hatter,false);
      putmyimage(i,j,pot2,false);
    end;
    enx:=nx;eny:=ny;
  end;
procedure TKukac.csusztat(nx,ny:byte);
  var ox,oy,i:byte;
  begin
    case tabla[nx,ny] of
      2..5:begin
             i:=tabla[nx,ny];
             if i in [3,4]
             then begin
                    if et[i].h<=2 then exit;
                    dec(et[i].h);
                  end
             else begin
                    write(#7);
                    if (et[i].h>2) and (et[i].e[et[i].h,1]=nx)
                       and (et[i].e[et[i].h,2]=ny)
                    then dec(et[i].h)
                    else eletveszt(i);
                    inc(h);
                    e[h,1]:=e[h-1,1];
                    e[h,2]:=e[h-1,2];
                  end;
             if no in [2,5] then begin
                                   inc(pont[no],100);
                                   kiir;
                                 end;
           end;
      11:begin
           vsziv[no]:=true;
           sztime[no]:=0;
           szmaxtime[no]:=380;
           inc(maxt[no],2);
           if no=2 then szoveg(1);
           inc(pont[no],50);
           kiir;
         end;
      13:begin
           if h>1 then dec(h);
           tabla[e[h+1,1],e[h+1,2]]:=12;
           if maxt[no]>=1 then dec(maxt[no],1)
                          else maxt[no]:=0;
           vsziv[no]:=true;
           sztime[no]:=0;
           szmaxtime[no]:=40;
           if no=2 then szoveg(3);
           inc(pont[no],150);
           kiir;
         end;
      12:begin
           inc(h);
           e[h,1]:=e[h-1,1];
           e[h,2]:=e[h-1,2];
           if no=2 then szoveg(2);
           inc(pont[no],30);
           kiir;
         end;
      14:begin
           vsziv[no]:=true;
           sztime[no]:=0;
           szmaxtime[no]:=40;
           maxt[no]:=100;
           if no=2 then szoveg(4);
           inc(pont[no],30);
           kiir;
         end;

      15:for i:=1 to 8 do kirakvalamit(8);
      16:begin
           if no in [2,5] then inc(elet[no]);
           kiir;
         end;
      17:if no=2 then begin
                        szoveg(7);
                        write(#7);
                        vege;
                      end;
      18:if not(no in[2,5]) then
         begin
           vsziv[3]:=true;
           sztime[3]:=0;
           szmaxtime[3]:=46;
           vsziv[4]:=true;
           sztime[4]:=0;
           szmaxtime[4]:=46;
           maxt[3]:=100;
           maxt[4]:=100;
         end;
      19:begin
           vsziv[no]:=true;
           sztime[no]:=0;
           szmaxtime[no]:=160;
           if maxt[no]>=2 then dec(maxt[no],2)
                          else maxt[no]:=0;
           if no=2 then szoveg(9);
           inc(pont[no],70);
           kiir;
         end;
      20:begin
           for i:=2 to 4 do
           begin
             vsziv[i]:=true;
             sztime[i]:=0;
             szmaxtime[i]:=230;
             maxt[i]:=0;
           end;
           if no=2 then szoveg(10);
           inc(pont[no],200);
           kiir;
         end;
    end;
    tabla[nx,ny]:=no;
    tabla[e[h,1],e[h,2]]:=0;
    ox:=e[1,1];
    oy:=e[1,2];
    kirak(e[1,1],e[1,2],nx,ny,1);
    for i:=2 to h-1 do
    begin
      nx:=ox;ny:=oy;
      ox:=e[i,1];
      oy:=e[i,2];
      kirak(e[i,1],e[i,2],nx,ny,2);
    end;
    nx:=ox;ny:=oy;
    ox:=e[h,1];
    oy:=e[h,2];
    kirak(e[h,1],e[h,2],nx,ny,3);
  end;
procedure tkukac.fordul;
  var p:ptip;
      i:byte;
  begin
    for i:=1 to h div 2 do
    begin
      p:=e[i];
      e[i]:=e[h+1-i];
      e[h+1-i]:=p;
    end;
    putmyimage((e[1,1]-1)*10,(e[1,2]-1)*10,en,true);
    putmyimage((e[h,1]-1)*10,(e[h,2]-1)*10,en2,true);
  end;
procedure init;
  var s:string;
      i,j,size:byte;
      f:text;
      f2:file;
      sx,sy:word;
      p:pointer;
  begin
    fillchar(tabla,sizeof(tabla),#0);
    assign(f,'tabla.dat');
    reset(f);
    for i:=1 to maxy do
    begin
      readln(f,s);
      for j:=1 to maxx do
        if s[j*2]='#' then tabla[j,i]:=1;
    end;
    bgi:='';
    initgr(SVGA256,0);
    assign(f2,'pic.dat');
    reset(f2,1);
    for i:=1 to 12 do
    begin
      blockread(f2,sx,2);
      blockread(f2,sy,2);
      seek(f2,filepos(f2)-4);
      getmem(kiskep[i],sx*sy+4);
      blockread(f2,kiskep[i]^,sx*sy+4);
    end;
    readimagefromfile(f2,et[2].en);
    readimagefromfile(f2,et[2].en2);
    readimagefromfile(f2,et[3].en);
    readimagefromfile(f2,et[3].en2);
    readimagefromfile(f2,et[4].en);
    readimagefromfile(f2,et[4].en2);
    if player2 then
    begin
      readimagefromfile(f2,et[5].en);
      readimagefromfile(f2,et[5].en2);
    end;
    close(f2);

{*****  A t bla fel‚p¡t‚se  *****}
    setfillstyle(1,55);
    bar(0,0,9,9);
    setfillstyle(1,53);
    bar(1,1,8,8);
    putpixel(0,0,52);putpixel(0,9,52);
    putpixel(9,0,52);putpixel(9,9,52);

    getmyimage(0,0,9,9,p);
    for i:=1 to maxx do
      for j:=1 to maxy do
        if tabla[i,j]=1 then putmyimage((i-1)*10,(j-1)*10,p,true);
    freeimage(p);

{*****  Az inform ci¢s r‚sz fel‚p¡t‚se  *****}
    setcolor(58);
    putmyimage(0,172,kiskep[11],false);
    settextjustify(lefttext,toptext);
    outtextxy(20,172,'pont:');
    outtextxy(20,181,'‚let:');
    if player2 then
    begin
      putmyimage(304,172,kiskep[12],false);
      settextjustify(righttext,toptext);
      outtextxy(300,172,':pont');
      outtextxy(300,181,':‚let');
    end;

    getmyimage(10,10,19,19,hatter);

    et[2].h:=4;et[2].no:=2;
    et[2].e[1,1]:=31;et[2].e[1,2]:=14;
    et[2].e[2,1]:=31;et[2].e[2,2]:=15;
    et[2].e[3,1]:=31;et[2].e[3,2]:=16;
    et[2].e[4,1]:=30;et[2].e[4,2]:=16;
    et[2].time:=maxt[2];
    et[2].init;
    et[2].csusztat(31,13);
    et[2].fordul;et[2].fordul;

    if player2 then
    begin
      et[5].h:=4;       et[5].no:=5;
      et[5].e[1,1]:=31; et[5].e[1,2]:=4;
      et[5].e[2,1]:=31; et[5].e[2,2]:=3;
      et[5].e[3,1]:=31; et[5].e[3,2]:=2;
      et[5].e[4,1]:=30; et[5].e[4,2]:=2;
      et[5].time:=maxt[5];
      et[5].init;
      et[5].csusztat(30,4);
      et[5].fordul;et[5].fordul;
    end;

    et[3].h:=3;et[3].no:=3;
    et[3].e[1,1]:=5;et[3].e[1,2]:=2;
    et[3].e[2,1]:=4;et[3].e[2,2]:=2;
    et[3].e[3,1]:=3;et[3].e[3,2]:=2;
    et[3].time:=0;
    et[3].init;

    et[4].h:=3;et[4].no:=4;
    et[4].e[1,1]:=2;et[4].e[1,2]:=2;
    et[4].e[2,1]:=2;et[4].e[2,2]:=3;
    et[4].e[3,1]:=2;et[4].e[3,2]:=4;
    et[4].time:=maxt[4] div 2;
    et[4].init;
  end;
procedure tamad(var t:TKukac);
  const d:array[1..4,1..2]of shortint=((0,-1),(1,0),(0,1),(-1,0));
  var j,ii,i,db:word;
      p:ptip;
  function tovabb:byte;
    var dbb,ib:byte;
    begin
      dbb:=0;
      for ib:=1 to 4 do
        if not(tabla[t.e[1,1]+d[ib,1],t.e[1,2]+d[ib,2]]in[1,3,4])
        then inc(dbb);
      tovabb:=dbb;
    end;
  begin
    db:=0;
    for i:=1 to 4 do
    begin
      if not(tabla[t.e[1,1]+d[i,1],t.e[1,2]+d[i,2]]in[1,2,3,4,5])
      then inc(db);
      if tabla[t.e[1,1]+d[i,1],t.e[1,2]+d[i,2]] in [2,5]
      then begin
             t.csusztat(t.e[1,1]+d[i,1],t.e[1,2]+d[i,2]);
             exit;
           end;
    end;
    if db=1 then begin
                   for i:=1 to 4 do
                     if not(tabla[t.e[1,1]+d[i,1],t.e[1,2]+d[i,2]]in[1,2,3,4,5])
                     then begin
                            t.csusztat(t.e[1,1]+d[i,1],t.e[1,2]+d[i,2]);
                            break;
                          end;
                   if tovabb=0 then t.fordul;
                   exit;
                 end;
    if db=0 then begin
                   t.fordul;
                   exit;
                 end;
    db:=5000;
    ii:=0;
    for i:=1 to 4 do
      if not(tabla[t.e[1,1]+d[i,1],t.e[1,2]+d[i,2]]in[1,2,3,4])
      then begin
             if player2 or (sajat=2) then
             begin
               j:=(t.e[1,1]+d[i,1]-et[2].e[1,1])*(t.e[1,1]+d[i,1]-et[2].e[1,1])+
                  (t.e[1,2]+d[i,2]-et[2].e[1,2])*(t.e[1,2]+d[i,2]-et[2].e[1,2]);
               if j<db then begin
                              db:=j;
                              ii:=i;
                            end;
             end;
             if player2 or (sajat=5) then
             begin
               j:=(t.e[1,1]+d[i,1]-et[5].e[1,1])*(t.e[1,1]+d[i,1]-et[5].e[1,1])+
                  (t.e[1,2]+d[i,2]-et[5].e[1,2])*(t.e[1,2]+d[i,2]-et[5].e[1,2]);
               if j<db then begin
                              db:=j;
                              ii:=i;
                            end;
             end;
           end;
    t.csusztat(t.e[1,1]+d[ii,1],t.e[1,2]+d[ii,2]);
    if tovabb=0 then t.fordul;
  end;
procedure kirakvalamit(m:byte);
  var nx,ny,i:byte;
  begin
    repeat
      nx:=random(32)+1;
      ny:=random(17)+1;
    until tabla[nx,ny]=0;
    if m=0 then i:=random(10)+1
           else i:=m;
    tabla[nx,ny]:=i+10;
    putmyimage((nx-1)*10,(ny-1)*10,kiskep[i],false);
  end;
procedure param;
  begin
{    if paramcount<>2 then halt(8);
    if paramstr(1)<>'úõðëæáÜ×ÒÍÈ' then halt(8);
    if paramstr(2)='2' then player2:=true
                       else if paramstr(2)<>'1' then halt(8);}
  end;
begin
  param;
  CheckBreak:=FALSE;
{  player2:=true;}
  init;
  kiir;
  randomize;
  SetTimerHz(600);
  getintvec($1c,old);
  setintvec($1c,@ora);
  initkey;

  repeat
    for b:=2 to 4 do
    if vsziv[b] and (sztime[b]>=szmaxtime[b]*10)
    then begin
           vsziv[b]:=false;
           maxt[b]:=maxxt[b];
           sound(2000);delay(50);nosound;
         end;

    if player2 or (sajat=2) then
    if (et[2].time>=maxt[2]) then
    begin
      if key[80] and not(tabla[et[2].e[1,1],et[2].e[1,2]+1]in[1,2])
      then et[2].csusztat(et[2].e[1,1],et[2].e[1,2]+1);
      if key[72] and not(tabla[et[2].e[1,1],et[2].e[1,2]-1]in[1,2])
                   then et[2].csusztat(et[2].e[1,1],et[2].e[1,2]-1);
      if key[77] and not(tabla[et[2].e[1,1]+1,et[2].e[1,2]]in[1,2])
                   then et[2].csusztat(et[2].e[1,1]+1,et[2].e[1,2]);
      if key[75] and not(tabla[et[2].e[1,1]-1,et[2].e[1,2]]in[1,2])
                   then et[2].csusztat(et[2].e[1,1]-1,et[2].e[1,2]);
      if key[space] then begin
                           et[2].fordul;
                           repeat until not key[space];
                           et[2].time:=0;
                         end;
      if key[80] or key[72] or key[77] or key[75] or key[space]
      then et[2].time:=0;
    end;
    if player2 or (sajat=5) then
    if (et[5].time>=maxt[5]) then
    begin
      if key[zkey] and not(tabla[et[5].e[1,1],et[5].e[1,2]+1]in[1,5])
      then et[5].csusztat(et[5].e[1,1]  ,et[5].e[1,2]+1);
      if key[wkey] and not(tabla[et[5].e[1,1],et[5].e[1,2]-1]in[1,5])
      then et[5].csusztat(et[5].e[1,1]  ,et[5].e[1,2]-1);
      if key[dkey] and not(tabla[et[5].e[1,1]+1,et[5].e[1,2]]in[1,5])
      then et[5].csusztat(et[5].e[1,1]+1,et[5].e[1,2]);
      if key[akey] and not(tabla[et[5].e[1,1]-1,et[5].e[1,2]]in[1,5])
      then et[5].csusztat(et[5].e[1,1]-1,et[5].e[1,2]);
      if key[ctrl] then begin
                           et[5].fordul;
                           repeat until not key[ctrl];
                           et[5].time:=0;
                         end;
      if key[wkey] or key[zkey] or key[akey] or key[dkey] or key[ctrl]
      then et[5].time:=0;
    end;
    if et[3].time>=maxt[3] then begin
                            tamad(et[3]);
                            et[3].time:=0;
                          end;
    if et[4].time>=maxt[4] then begin
                            tamad(et[4]);
                            et[4].time:=0;
                          end;
    if (random(60000)=0) and (random(20)=0)
    then kirakvalamit(0);
    if szvan and (time>=150) then begin
                                    szoveg(0);
                                    szvan:=false;
                                  end;
  until key[1];
  vege;
end.
