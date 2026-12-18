uses repunit,crt,graph,zene,dos;
var gd,gm,i,j:integer;
    ch:char;
    szam:str3;
procedure gombnyom;
  begin
    ch:=readkey;
    if ch=#27 then vege;
    while keypressed do readkey;
    exit;
  end;
procedure demo;
  Const Szoveg='\>';
  var k:integer;
      Xszorzo   : Word;
      YSzorzo   : Word;
      ac:byte;
  begin
    ac:=0;
    setactivepage(0);
    setvisualpage(0);
    clearviewport;
    settextjustify(1,1);
    for i:=1 to 22 do begin
                         SetTextStyle(DefaultFont,HorizDir,i);
                         ac:=1-ac;
                         setactivepage(ac);clearviewport;
                         OutTextXY(GetMaxX Div 2,GetMaxY Div 2,Szoveg) ;
                         setvisualpage(ac);
                         if keypressed and(i>3) then begin
                                                       gombnyom;
                                                       exit;
                                                     end;;
                       end;
    SetTextStyle(DefaultFont,HorizDir,2);
    settextjustify(0,2);
    moveto(0,0);
    for i:=1 to 5 do outtext('* REPI * ');
    settextjustify(0,0);
    moveto(0,347);
    for i:=1 to 4 do outtext(' \> ');
    outtext('     ');
    for i:=1 to 4 do outtext(' </ ');
{    setviewport(236,124,484,224,false);}
{    setviewport((GetMaxX div 2)-124,(GetMaxY div 2)-50,
                (GetMaxX div 2)+124,(GetMaxY div 2)+50,false);
    if keypressed then begin
                         gombnyom;
                         exit;
                       end;;
    randomize;
    for i:=1 to 2200 do
    if keypressed then begin
                         gombnyom;
                         exit;
                       end
                  else for j:= 1 to 50 do putpixel(random(248),random(100),0);
    clearviewport;
    SetTextStyle(0,HorizDir,1);
    settextjustify(0,2);
    outtextxy(0,2 ,'* * * * * * * * * * * * * * * *');
    outtextxy(0,12,'*                             *');
    outtextxy(0,22,'*      A programot irta:      *');
    outtextxy(0,32,'*         Nagy Gaspar         *');
    outtextxy(0,42,'*                             *');
    outtextxy(0,52,'*    A palyak tervezeseben    *');
    outtextxy(0,62,'*        segedkezett:         *');
    outtextxy(0,72,'*         Nagy Bence          *');
    outtextxy(0,82,'*                             *');
    outtextxy(0,92,'* * * * * * * * * * * * * * * *');
    outtextxy(2,20,'                   ''          ');
    outtextxy(2,30,'                ''  ''         ');
    outtextxy(2,50,'        ''  ''        '' ''    ');
    outtextxy(2,60,'            ''                 ');
    setviewport(0,0,719,347,true);
    for k:=3 downto 1 do
    if odd(k)
    then begin
           for i:=0 to 347 do
           begin
             if keypressed then begin
                                  gombnyom;
                                  exit;
                                end;
             for j:=0 to 719 do if (k>1)or(i<175)
                                then begin
                                       if random(k)=0 then putpixel(j,i,0);
                                       if random(k)=0 then putpixel(j,347-i,0);
                                     end;
           end;
         end
    else begin
           for i:=0 to 719 do
           begin
             if keypressed then begin
                                  gombnyom;
                                  exit;
                                end;
             for j:=0 to 347 do begin
                                  if random(k)=0 then putpixel(i,j,0);
                                  if random(k)=0 then putpixel(719-i,j,0);
                                end;
           end;
         end;}
  end;
begin
  if (paramcount<2) or (paramstr(1)<>'G&‰E°6‹') then inditashiba;
  szam:=paramstr(2);
  assignfile(szam);
  gd:=VGA;gm:=1;initgraph(gd,gm,'');
  setactivepage(1);
  setvisualpage(1);
  clearviewport;
  setactivepage(0);
  clearviewport;
  settextstyle(0,horizdir,23);
  settextjustify(1,1);
  outtextxy(getmaxx div 2,getmaxy div 2,'\>');
  setvisualpage(0);
  settextstyle(1,horizdir,0);
  outtextxy(getmaxx div 2,15,'¯ ¯ ¯ R E P I ® ® ®');
  settextjustify(2,0);
  settextstyle(2,horizdir,5);
  outtextxy(719,340,'Copyright (C) Nagy G sp r 1994 ');
  ch:=readkey;
  if ch=#27 then vege;
  delay(500);
  cleardevice;
  while keypressed do readkey;
  demo;
  closegraph;
end.
