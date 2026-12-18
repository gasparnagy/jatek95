program terbeli_labirintus;
uses dos,crt,graph,zene;
{$M 65520,0,655360}
const maxx=34;
      maxy=34;
      Oszto : Word = 17 ;
      Ora   : Word = 0 ;
      Perc  : Word = 0 ;
      MPerc : ShortInt = 0 ;
      orokelet:boolean=false;
type graf=array[0..255,0..241] of byte;
     pozi=record
            x,y:byte;
          end;
    poi=array[1..2,1..10000]of pozi;
var lab:graf;
    sz,gd,gm,i,j,n,szx,szy:integer;
    max:array[1..2]of integer;
    va:^poi;
    old:boolean;
    active:byte;
    pot,s:string[6];
    eredetiora:pointer;
    mp:shortint;
procedure randi;
  begin
    randomize;
    for i:=0 to random(1000) do j:=random(6);
  end;
Procedure Stopper ; interrupt;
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
      End ;
  End ;
procedure orakiir;
  var  a:byte;
  begin
    str(perc:2,pot);s:=pot+':';
    str(mperc:2,pot);s:=s+pot;
    for a:=1 to 5 do if s[a]=' ' then s[a]:='0';
    if mperc<>mp then begin
                        setviewport(615,10,719,20,true);
                        clearviewport;
                        setviewport(0,0,719,347,true);
                        mp:=mperc;
                      end;
    outtextxy(615,10,s);
  end;
procedure labkeret;
  begin
    for i:=0 to maxx do
    for j:=0 to maxy do lab[i,j]:=0;
    for i:=2 to (maxy-1) do lab[0,i]:=5;
    for i:=1 to maxx-1 do lab[i,maxy]:=10;
    for i:=1 to 67 do lab[maxx,i]:=5;
    for i:=1 to maxx-1 do lab[i,0]:=10;
    lab[0,1]:=12;       lab[0,maxy]:=3;  lab[maxx,maxy]:=10;
    lab[maxx,maxy-1]:=3;lab[maxx,0]:=12;lab[0,0]:=10;
    lab[maxx+1,maxy]:=9;lab[maxx+1,maxy-1]:=12;
    lab[255,0]:=6;      lab[255,1]:=3;
  end;
procedure vonalrajz(a,b:integer);
  var von:integer;
  begin
    von:=lab[a,b];
    moveto(a*sz,b*szy);
    putpixel(a*sz,b*szy,1);
    if odd(von)then begin
                      linerel(0,-szy);
                      moveto(a*sz,b*szy);
                      von:=von-1;
                    end;
    von:=von div 2;
    if odd(von)then begin
                      linerel(sz,0);
                      moveto(a*sz,b*szy);
                      von:=von-1;
                    end;
    von:=von div 2;
    if odd(von)then begin
                      linerel(0,szy);
                      moveto(a*sz,b*szy);
                      von:=von-1;
                    end;
    von:=von div 2;
    if odd(von)then linerel(-szy,0);
  end;
procedure labrajz;
  var a,b:integer;
  begin
    for a:=0 to maxx do
    for b:=0 to maxy do vonalrajz(a,b);
  end;
function rossz(a,b:byte):boolean;
  begin
    rossz:=false;
    if (a=0)or(a=maxx)or(b=0)or(b=maxy)or
       ((lab[a-1,b]<>0)and(lab[a+1,b]<>0)and
       (lab[a,b-1]<>0)and(lab[a,b+1]<>0))then rossz:=true;
  end;
function jo(a,b:byte):boolean;
  begin
    jo:=false;
    if (a>=0)and(a<=maxx)and(b>=0)and(b<=maxy)and
       (lab[a,b]=0)then jo:=true;
  end;

procedure falrajz(x,y,m:byte);
  var dx,dy,db:byte;
  label vissza;
  begin
    repeat
      repeat
         dx:=1;dy:=1;
         case random(4)of
           0:dx:=0;
           1:dx:=2;
           2:dy:=0;
           3:dy:=2;
         end;
         if (rossz(x,y))and(y in[1..(maxy-1)])then begin if not old
                                             then begin
                                                    dec(max[m]);
                                                    exit;
                                                  end
                                             else begin
                                                    inc(n);
                                                    inc(max[m]);
                                                    db:=0;
                                                    repeat
                                                      vissza:
                                                      inc(db);
                                                      case random(3)of
                                                        0:begin
                                                            dx:=(m-1)*maxx;
                                                            dy:=random(maxy+1);
                                                          end;
                                                        else begin
                                                               dy:=(m-1)*maxy;
                                                               dx:=random(maxx+1);
                                                             end;
                                                      end;
                                                      if db>80 then begin
                                                                       old:=false;
                                                                       dec(max[m]);
                                                                       exit;
                                                                     end;
                                                    until lab[dx,dy]in[5,10];
                                                    case dx of
                                                      0:begin
                                                          if lab[1,dy]<>0then goto vissza;
                                                          inc(lab[dx,dy],2);
                                                          dx:=1;
                                                          inc(lab[dx,dy],8);
                                                        end;
                                                      maxx:begin
                                                          if lab[(maxx-1),dy]<>0then goto vissza;
                                                          inc(lab[dx,dy],8);
                                                          dx:=(maxx-1);
                                                          inc(lab[dx,dy],2);
                                                        end;
                                                      else case dy of
                                                             0:begin
                                                                 if lab[dx,1]<>0then goto vissza;
                                                                 inc(lab[dx,dy],4);
                                                                 dy:=1;
                                                                 inc(lab[dx,dy],1);
                                                               end;
                                                             maxy:begin
                                                                  if lab[dx,(maxy-1)]<>0then goto vissza;
                                                                  inc(lab[dx,dy]);
                                                                  dy:=(maxy-1);
                                                                  inc(lab[dx,dy],4);
                                                                end;
                                                           end;
                                                    end;
                                                    va^[m,max[m]].x:=dx;
                                                    va^[m,max[m]].y:=dy;
                                                    if n>100 then old:=false;
                                                    exit;
                                                  end;
                                             end;
      until jo(x+dx-1,y+dy-1);
      case dx of
        0:begin
            inc(lab[x,y],8);
            inc(lab[x-1,y],2);
          end;
        2:begin
            inc(lab[x,y],2);
            inc(lab[x+1,y],8);
          end;
         else case dy  of
                0:begin
                    inc(lab[x,y],1);
                    inc(lab[x,y-1],4);
                  end;
                2:begin
                    inc(lab[x,y],4);
                    inc(lab[x,y+1],1);
                  end;
              end;
      end;
      inc(max[m]);
      va^[m,max[m]].x:=x+dx-1;
      va^[m,max[m]].y:=y+dy-1;
      exit;
    until rossz(x,y);
    dec(max[m]);
  end;

procedure terkep(x,y,irany:integer);
  type faltip=record
                x1,y1,x2,y2:integer;
              end;
      osszfal=array[1..10]of faltip;
  const falossz:array[1..30]of integer=(0,0,347,110,48,267,180,78,217,217,94,190,242,
                                        105,172,259,112,159,271,118,151,279,121,145,
                                        285,123,141,290,125,138);
  var fal:osszfal;
      ker,f:byte;
      dx,dy,ddx,ddy,i1x1,i1x2,i2x1,i2x2:integer;
  procedure init;
    begin
      for i:=0 to 9 do with fal[i+1] do
      begin
        x1:=falossz[i*3+1];
        y1:=falossz[i*3+2];
        y2:=falossz[i*3+3];
        x2:=x1;
      end;
    end;
  procedure terkepold(o:byte);
    begin
      if o=0
      then case irany of
             1:ker:=$8;
             2:ker:=$1;
             3:ker:=$2;
             4:ker:=$4;
           end
      else case irany of
             3:ker:=$8;
             4:ker:=$1;
             1:ker:=$2;
             2:ker:=$4;
           end;
      for i:=0  to 8 do
      begin
        i1x1:=fal[i+1].x1;
        i1x2:=fal[i+1].x2;
        i2x1:=fal[i+2].x1;
        i2x2:=fal[i+2].x2;
        if o=0 then begin
                      i1x1:=600-i1x1;
                      i1x2:=600-i1x2;
                      i2x1:=600-i2x1;
                      i2x2:=600-i2x2;
                    end;
        if (lab[x+i*dx+o*ddx,y+i*dy+o*ddy]and ker)<>0
        then begin
               setcolor(1);
               line(i1x1,fal[i+1].y1,i1x2,fal[i+1].y2);
               setfillstyle(0,0);
               while keypressed do readkey;
               bar(fal[i+1].x1,fal[i+1].y1,
                   600-fal[i+1].x2,fal[i+1].y2);
               while keypressed do readkey;
               rectangle(fal[i+1].x1,fal[i+1].y1,
                         600-fal[i+1].x2,fal[i+1].y2);
               if (x+i*dx=maxx+1)and(y+i*dy=maxy)
               then begin
                      i1x1:=round(7-i);
                      if i1x1<1 then i1x1:=1;
                      settextjustify(centertext,centertext);
                      SetTextStyle(1,HorizDir,0) ;
                      SetUserCharSize(i1x1,4,i1x1,4) ;
                      outtextxy(300,153-3*i,'VEGE');
                      outtextxy(290+i,136-i,' '' ');
                      settextjustify(0,2);
                      SetTextStyle(0,HorizDir,0) ;
                    end;
               if (x+i*dx=-1)and(y+i*dy=0)
               then begin
                      i1x1:=round(7-i);
                      if i1x1<1 then i1x1:=1;
                      settextjustify(centertext,centertext);
                      SetTextStyle(1,HorizDir,0) ;
                      SetUserCharSize(i1x1,4,i1x1,4) ;
                      outtextxy(300,153-3*i,'START');
                      settextjustify(0,2);
                      SetTextStyle(0,HorizDir,0) ;
                    end;
               exit;
             end;
        if (lab[x+i*dx+o*ddx,y+i*dy+o*ddy]and f)<>0
          then setcolor(1)
          else setcolor(0);
        line(i1x1,fal[i+1].y1,i2x1,fal[i+2].y1);
        line(i1x2,fal[i+1].y2,i2x2,fal[i+2].y2);
        while keypressed do readkey;
        if (lab[x+i*dx+o*ddx,y+i*dy+o*ddy]and f)<>0
          then setcolor(0)
          else setcolor(1);
        line(i1x1,fal[i+2].y1,i2x1,fal[i+2].y1);
        line(i1x2,fal[i+2].y2,i2x2,fal[i+2].y2);
        setcolor(1);
        line(i1x1,fal[i+1].y1,i1x2,fal[i+1].y2);
      end;
      while keypressed do readkey;
    end;
  begin
    init;
    rectangle(0,0,600,347);
    line(0,0,300,130);
    line(300,130,600,0);
    line(0,347,300,130);
    line(300,130,600,347);
    setfillstyle(0,0);
    bar(290,120,310,140);
    rectangle(290,125,310,138);
    dx:=0;dy:=0;ddx:=0;ddy:=0;
    case irany of
      1:begin
          dy:=-1;
          ddx:=-1;
          f:=$1;
        end;
      2:begin
          dx:=1;
          ddy:=-1;
          f:=$2;
        end;
      3:begin
          dy:=1;
          ddx:=1;
          f:=$4;
        end;
      4:begin
          dx:=-1;
          ddy:=1;
          f:=$8;
        end;
    end;
    for j:=0 to 1 do terkepold(j);
    setfillstyle(10,1);
    floodfill(300,345,1);
    while keypressed do readkey;
  end;
procedure terlab;
  var x,y,irany,f,ker:byte;
      dx,dy,ddx,ddy:integer;
      ch:char;
      pot1,pot2:string[6];
      valt:boolean;
  begin
    active:=0;
    x:=0;y:=1;irany:=2;
    active:=1-active;
    setactivepage(active);clearviewport;
    terkep(x,y,irany);
    str(x,pot1);
    str(y,pot2);
    outtextxy(615,0,pot1+':'+pot2);
    orakiir;
    setvisualpage(active);
    repeat
      dx:=0;dy:=0;ddx:=0;ddy:=0;
      case irany of
      1:begin
          dy:=-1;ddx:=-1;
          ker:=$8;
          f:=$1;
          pot1:=#24;
        end;
      2:begin
          dx:=1;ddy:=-1;
          ker:=$1;
          f:=$2;
          pot1:=#26;
        end;
      3:begin
          dy:=1;ddx:=1;
          ker:=$2;
          f:=$4;
          pot1:=#25;
        end;
      4:begin
          dx:=-1;ddy:=1;
          ker:=$4;
          f:=$8;
          pot1:=#27;
        end;
    end;
      repeat orakiir until keypressed;
      ch:=readkey;
      if ch=#0 then ch:=readkey;
      valt:=true;
      case ch of
        #72:if ((lab[x+dx,y+dy]and ker)=0)or orokelet then begin
                                                x:=x+dx;
                                                y:=y+dy;
                                              end
                                         else valt:=false;
        #80:begin
              if irany>2 then dec(irany,2)
                         else inc(irany,2);
              x:=x+ddx;
              y:=y+ddy;
            end;
        #77:if (lab[x,y]and f)=0 then if irany=4 then irany:=1
                                                 else inc(irany)
                                 else valt:=false;
        #75:if (lab[x+ddx,y+ddy]and f)=0 then begin
                                                if irany=1 then irany:=4
                                                           else dec(irany);
                                                x:=x+dx+ddx;
                                                y:=y+dy+ddy;
                                              end
                                         else valt:=false;
        #61:begin
              clearviewport;
              labrajz;
              circle(x*sz+(ddx*sz)div 2,y*szy+(ddy*szy)div 2,round(sz*0.3));
              settextjustify(centertext,centertext);
              outtextxy(x*sz+(ddx*sz)div 2,y*szy+(ddy*szy)div 2,pot1);
              settextjustify(0,2);
              readkey;
              clearviewport;
              valt:=false;
            end;
        else valt:=false;
      end;
      while keypressed do readkey;
      if valt or (ch=#61) then
      begin
        active:=1-active;
        setactivepage(active);clearviewport;
        terkep(x,y,irany);
        str(x,pot1);
        str(y,pot2);
        outtextxy(615,0,pot1+':'+pot2);
        orakiir;
        setvisualpage(active);
        if valt then lep;
      end;
      while keypressed do readkey;
      if(x=maxx)and(y=maxy)then begin
                                    settextjustify(centertext,centertext);
                                    SetTextStyle(1,HorizDir,0) ;
                                    SetUserCharSize(6,4,6,4) ;
                                    setviewport(200,120,400,170,true);
                                    clearviewport;
                                    setviewport(0,0,719,347,true);
                                    outtextxy(300,150,'VEGE');
                                    outtextxy(290,135,' '' ');
                                    hibahang;delay(50);
                                    hibahang;delay(50);
                                    hibahang;delay(50);
                                    SetIntVec($1C,eredetiora) ;
                                    readkey;
                                    exit;
                                  end;
    until ch=#27;
  end;
begin
  gd:=VGA;gm:=1;initgraph(gd,gm,'c:\tp7\bgi');
  setvisualpage(0);
  setactivepage(0);
  randi;
  szx:=715 div maxx;
  szy:=530 div maxy;
  if szy<szx then sz:=szy
             else sz:=szx;
  szy:=round(sz*0.65);
  new(va);
  labkeret;
  labrajz;
  old:=true;mp:=0;
  max[1]:=1;max[2]:=1;n:=0;
  va^[1,1].x:=1;va^[1,1].y:=maxy;
  va^[2,1].x:=(maxx-1);va^[2,1].y:=0;
  repeat
    if max[1]>=1 then falrajz(va^[1,max[1]].x,va^[1,max[1]].y,1);
    if max[2]>=1 then falrajz(va^[2,max[2]].x,va^[2,max[2]].y,2);
    if max[1]=1 then  max[1]:=0;
    if max[2]=1 then  max[2]:=0;
  until ((max[1]<=1)and(max[2]<=1))or(max[1]>=10000)or(max[2]>=10000);
  dispose(va);
  labrajz;
  readkey;
  GetIntVec($1C,EredetiOra) ;
  SetIntVec($1C,@Stopper) ;
  clearviewport;terlab;
  setIntVec($1C,EredetiOra) ;
  closegraph;
end.