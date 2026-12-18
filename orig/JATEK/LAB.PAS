{$M 65520,0,655360}
uses crt,graph,mgraph;
const nx=20;
      ny=20;
      ir:array[0..3,1..2] of shortint=((-1,0),(1,0),(0,-1),(0,1));
      ira:array[1..4,1..2] of shortint=((1,0),(0,1),(-1,0),(0,-1));
      szem=19;
type v2dtip=record
              x,y:real;
            end;
     v3dtip=object
              x,y,z:integer;
              procedure setxyz(mx,my,mz:integer);
              procedure conv2d(var v2d:v2dtip);
            end;
var lab:array[0..nx+1,0..ny+1] of byte;
    szx,szy:byte;
    active,irany:byte;
    ch:char;
    p:pointer;
    size:word;
procedure v3dtip.setxyz(mx,my,mz:integer);
  begin
    x:=mx;
    y:=my;
    z:=mz;
  end;
procedure v3dtip.conv2d(var v2d:v2dtip);
  begin
    v2d.x:=(szem/(szem+z))*x;
    v2d.y:=(szem/(szem+z))*y;
  end;
procedure kiir;
  var a,b:byte;
  begin
    for a:=0 to nx+1 do
      for b:=0 to ny+1 do
        begin
          case lab[a,b] of
            1,2:setfillstyle(1,lightgray);
            else setfillstyle(1,0);
          end;
          bar(a*3+250,b*3+150,a*3+252,b*3+152);
        end;
  end;
function jo(x,y:byte):boolean;
  const air:array[0..3,1..2] of shortint=((-1,-1),(-1,1),(1,-1),(1,1));
        mellett:array[0..3,1..2] of byte=((0,2),(0,3),(1,2),(1,3));
  var db,i,oi:byte;
  begin
    jo:=false;
    db:=0;
    for i:=0 to 3 do
    if lab[x+ir[i,1],y+ir[i,2]] in [1,2] then inc(db);
    if db>1 then exit;
    for i:=0 to 3 do
    if lab[x+ir[i,1],y+ir[i,2]] in [1,2] then break;
    oi:=i;
    for i:=0 to 3 do
      if lab[x+air[i,1],y+air[i,2]]=1
      then if not((mellett[i,1]=oi)or(mellett[i,2]=oi)) then exit;
    jo:=true;
  end;

function getdb(x,y:byte):byte;
  var db,a,b:shortint;
  begin
    db:=0;
    for a:=-1 to 1 do
      for b:=-1 to 1 do
        if lab[x+a,y+b] in [1,2] then inc(db);
    getdb:=db;
  end;
function get1db(x,y:byte):byte;
  var db,a,b:shortint;
  begin
    db:=0;
    for a:=-1 to 1 do
      for b:=-1 to 1 do
        if lab[x+a,y+b]=1 then inc(db);
    get1db:=db;
  end;
function mehet(x,y:byte):boolean;
  begin
    mehet:=((lab[x-1,y]=0) and jo(x-1,y)) or
           ((lab[x+1,y]=0) and jo(x+1,y)) or
           ((lab[x,y-1]=0) and jo(x,y-1)) or
           ((lab[x,y+1]=0) and jo(x,y+1));
  end;
procedure uj;forward;
procedure fal(x,y:byte);
  var dx,dy:shortint;
      i:byte;
  begin
    lab[x,y]:=1;
    while mehet(x,y) do
    begin
      repeat
        i:=random(4);
        dx:=ir[i,1];
        dy:=ir[i,2];
      until (lab[x+dx,y+dy]=0) and jo(x+dx,y+dy);
      if random(30)=0 then uj
                      else fal(x+dx,y+dy);
    end;
  end;
procedure uj;
  var x,y,i:byte;
  begin
    for i:=1 to 20 do
    begin
      case random(2) of
        0:begin
            x:=random(2)*(nx-1)+1;
            y:=random(ny)+1;
          end;
        1:begin
            x:=random(nx)+1;
            y:=random(2)*(ny-1)+1;
          end;
      end;
      if (get1db(x,y)=0) and not((x=1) and (y=1))
                         and not((x=nx) and (y=1))
                         and not((x=1) and (y=ny))
                         and not((x=nx) and (y=ny))
      then begin
             fal(x,y);
             exit;
           end;
    end;
  end;

procedure init;
  var a,b:byte;
  begin
    randomize;
{    randseed:=37;}
    for a:=0 to nx+1 do
      for b:=0 to ny+1 do lab[a,b]:=2;
    for a:=1 to nx do
      for b:=1 to ny do lab[a,b]:=0;
  end;
procedure proba(x,z:integer);
  const von:array[1..12,1..2]of byte=((1,2),(3,4),(5,6),(7,8),
                                      (1,3),(3,7),(7,5),(5,1),
                                      (2,4),(4,8),(8,6),(6,2));
        lap:array[1..2,1..6,1..4]of byte=(((6,8,7,5),(3,4,8,7),
                                           (1,3,7,5),(2,4,8,6),
                                           (1,2,6,5),(1,3,4,2)),
                                          ((6,8,7,5),(1,2,6,5),
                                           (1,3,7,5),(2,4,8,6),
                                           (3,4,8,7),(1,3,4,2)));
{        lap:array[1..6,1..4]of byte=((6,8,7,5),(1,2,6,5),
                                     (3,4,8,7),(1,3,7,5),
                                     (2,4,8,6),(1,3,4,2));}
  var v3d:array[1..8] of v3dtip;
      v2d:array[1..8] of v2dtip;
      poly:array[1..4] of pointtype;
      i,j,f:integer;
      jo:boolean;
  begin
    if x>=-5 then f:=1
             else f:=2;
    v3d[1].setxyz(x,-7,z);
    v3d[2].setxyz(x,3,z);
    v3d[3].setxyz(x+10,-7,z);
    v3d[4].setxyz(x+10,3,z);
    v3d[5].setxyz(x,-7,z+10);
    v3d[6].setxyz(x,3,z+10);
    v3d[7].setxyz(x+10,-7,z+10);
    v3d[8].setxyz(x+10,3,z+10);
    for i:=1 to 8 do v3d[i].conv2d(v2d[i]);
    setcolor(white);
    setfillstyle(1,0);
    for i:=1 to 6 do
    begin
      for j:=1 to 4 do begin
                         poly[j].x:=round(v2d[lap[f,i,j]].x*12.5+100);
                         poly[j].y:=round(v2d[lap[f,i,j]].y*10+80);
                       end;
      jo:=false;
      for j:=1 to 4 do if (poly[j].x<200) and (poly[j].y<160) then jo:=true;
      if jo then fillpoly(4,poly);
    end;
{    for i:=1 to 12 do line(round(v2d[von[i,1]].x*10+80),
                           round(v2d[von[i,1]].y*10+80),
                           round(v2d[von[i,2]].x*10+80),
                           round(v2d[von[i,2]].y*10+80));
{    v3d[1].setxyz(-10,0,10);
    v3d[2].setxyz(10,0,10);
    for i:=1 to 8 do v3d[i].conv2d(v2d[i]);
    line(v2d[1].x*10+80,v2d[1].y*10+40,v2d[2].x*10+80,v2d[2].y*10+40);}
    v3d[1].setxyz(0,0,0);
    v3d[1].conv2d(v2d[1]);
{    putpixel(round(v2d[1].x*10+80),round(v2d[1].y*10+80),yellow);}

  end;
procedure kirajz;
  var i,j:integer;
  begin
    active:=1-active;
    setactivepage(active);
    clearviewport;
    case irany of
      1:begin
          for j:=1 to 40 do if lab[szx+j,szy] in [1,2] then break;
          inc(j,3);
          for i:=j downto 0 do
          begin
            if lab[szx+i,szy-2] in [1,2] then proba(-25,0+(i-1)*10);
            if lab[szx+i,szy+2] in [1,2] then proba(15,0+(i-1)*10);
            if lab[szx+i,szy-1] in [1,2] then proba(-15,0+(i-1)*10);
            if lab[szx+i,szy+1] in [1,2] then proba(5,0+(i-1)*10);
            if lab[szx+i,szy] in [1,2] then proba(-5,0+(i-1)*10);
          end;
        end;
      2:begin
          for j:=1 to 40 do if lab[szx,szy+j] in [1,2] then break;
          inc(j,3);
          for i:=j downto 0 do
          begin
            if lab[szx+2,szy+i] in [1,2] then proba(-25,0+(i-1)*10);
            if lab[szx-2,szy+i] in [1,2] then proba(15,0+(i-1)*10);
            if lab[szx+1,szy+i] in [1,2] then proba(-15,0+(i-1)*10);
            if lab[szx-1,szy+i] in [1,2] then proba(5,0+(i-1)*10);
            if lab[szx,szy+i] in [1,2] then proba(-5,0+(i-1)*10);
          end;
        end;
      3:begin
          for j:=-1 downto -40 do if lab[szx+j,szy] in [1,2] then break;
          dec(j,3);
          for i:=j to 0 do
          begin
            if lab[szx+i,szy+2] in [1,2] then proba(-25,0-(i+1)*10);
            if lab[szx+i,szy-2] in [1,2] then proba(15,0-(i+1)*10);
            if lab[szx+i,szy+1] in [1,2] then proba(-15,0-(i+1)*10);
            if lab[szx+i,szy-1] in [1,2] then proba(5,0-(i+1)*10);
            if lab[szx+i,szy] in [1,2] then proba(-5,0-(i+1)*10);
          end;
        end;
      4:begin
          for j:=-1 downto -40 do if lab[szx,szy+j] in [1,2] then break;
          dec(j,3);
          for i:=j to 0 do
          begin
            if lab[szx-2,szy+i] in [1,2] then proba(-25,0-(i+1)*10);
            if lab[szx+2,szy+i] in [1,2] then proba(15,0-(i+1)*10);
            if lab[szx-1,szy+i] in [1,2] then proba(-15,0-(i+1)*10);
            if lab[szx+1,szy+i] in [1,2] then proba(5,0-(i+1)*10);
            if lab[szx,szy+i] in [1,2] then proba(-5,0-(i+1)*10);
          end;
        end;
    end;
    setcolor(blue);
    rectangle(0,0,200,160);
    bar(201,0,getmaxx,getmaxy);
    bar(0,161,200,getmaxy);
{    floodfill(319,199,blue);}
    putimage(250,150,p^,normalput);
    putpixel(szx*3+251,szy*3+151,yellow);
    setvisualpage(active);
{    kiir;}


  end;
begin
  bgi:='c:\tp7\bgi';
  initgr(VGA,1);
  cleardevice;
  active:=0;
  setactivepage(0);
  setvisualpage(0);
  init;
  uj;
  kiir;
  size:=imagesize(250,150,250+125,150+125)+4;
  getmem(p,size);
  getimage(250,150,250+125,150+125,p^);

{  proba(5,40);
  proba(5,30);
  proba(5,20);
  proba(5,10);
  proba(5,0);
  proba(5,-10);}
{  kirajz;
  kiir;
  readkey;
{  uj;
  kiir;
  readkey;}
  szx:=1;szy:=1;
  irany:=1;
  repeat
    kirajz;
    ch:=readkey;
    if ch=#0 then ch:=readkey;
    case ch of
      #75:if irany=1 then irany:=4
                     else dec(irany);
      #77:if irany=4 then irany:=1
                     else inc(irany);
      #72:if not(lab[szx+ira[irany,1],szy+ira[irany,2]] in [1,2])
          then begin
                 szx:=szx+ira[irany,1];
                 szy:=szy+ira[irany,2];
               end;
    end;
  until ch=#27;
  freemem(p,size);
  Closegraph;
end.