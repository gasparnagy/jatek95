unit repunit;
interface
  uses dos;
  type keptip=array[0..32406]of boolean;
       str10=string[10];
       str3=string[3];
  var ment:keptip;
      kep:keptip absolute $B800:0;
  procedure vege;
  procedure inditashiba;
  function initfile:str3;
  procedure assignfile(szam:str3);
  function getpont:longint;
  function getnev:str10;
  function getfnev:pathstr;
  procedure setpont(ert:longint);
  procedure setnev(s:str10);
  procedure setfnev(s:pathstr);
  function vegevan:boolean;
implementation
uses graph,zene,crt;
var ch:char;
    pfile:file of byte;
procedure vege;
  var igen:boolean;
  begin
    ment:=kep;
    settextstyle(2,horizdir,5);
    settextjustify(0,1);
    setviewport(getmaxx div 2-128,getmaxy div 2-20,
                getmaxx div 2+128,getmaxy div 2+20,false);
    clearviewport;
    rectangle(0,0,256,40);
    outtextxy(0,12,'   Biztosan ki akarsz l‚pni ?');
    putpixel(216,18,0);
    putpixel(216,19,1);
    outtextxy(0,25,'          Igen    Nem        ');
    outtextxy(71,25,'¯    ®');
    hibahang;
    igen:=true;
    repeat
      ch:=upcase(readkey);
      if ch in[#77,#75,#9] then igen:=not igen;
      if igen then setcolor(white)
              else setcolor(0);
      outtextxy(71,25,'¯    ®');
      if igen then setcolor(0)
              else setcolor(white);
      outtextxy(129,25,'¯    ®');
    until ch in ['I','N',#27,#13];
    if ch='I' then igen:=true;
    if ch in ['N',#27] then igen:=false;
    if igen then begin
                   cleardevice;
                   closegraph;
                   textcolor(lightgray);
                   textbackground(black);
                   clrscr;
                   gotoxy(35,13);write('BYE - BYE !');
                   gotoxy(1,1);
                   delay(200);
                   setfnev('vege');
                   halt;
                 end;
    setviewport(0,0,getmaxx,getmaxy,true);
    setcolor(white);
    kep:=ment;
  end;
procedure inditashiba;
  begin
    writeln;
    writeln('A programot a REPIBAT.EXE file-lal kell ind¡tani !');
    writeln;
    halt;
  end;
function initfile:str3;
  var baj,a:byte;
      s:string[12];
      s2:str3;
  begin
    a:=0;
    repeat
      inc(a);
      str(a,s2);
      s:='ini'+s2+'.$$$';
    until Fsearch(s,'')='';
    assign(pfile,s);
    rewrite(pfile);
    baj:=0;
    for a:=1 to 200 do write(pfile,baj);
    close(pfile);
    initfile:=s2;
  end;
procedure assignfile(szam:str3);
  begin
    assign(pfile,'ini'+szam+'.$$$');
    reset(pfile);
    close(pfile);
  end;
function getpont:longint;
  var ert:longint;
      baj:byte;
  begin
    ert:=0;
    reset(pfile);
    seek(pfile,0);
    read(pfile,baj);
     ert:=baj;
    read(pfile,baj);
     ert:=ert+baj*256;
    read(pfile,baj);
     ert:=ert+baj*256*256;
    read(pfile,baj);
     ert:=ert+baj*256*256*256;
    getpont:=ert;
    close(pfile);
  end;
function getnev:str10;
  var a,baj:byte;
      s:str10;
  begin
    reset(pfile);
    s:='';
    seek(pfile,4);
    for a:=1 to 10 do
    begin
      read(pfile,baj);
      s:=s+char(baj);
    end;
    while s[length(s)]=' ' do delete(s,length(s),1);
    getnev:=s;
    close(pfile);
  end;
function getfnev:pathstr;
  var a,baj:byte;
      s:str10;
  begin
    reset(pfile);
    s:='';
    seek(pfile,14);
    for a:=1 to 10 do
    begin
      read(pfile,baj);
      s:=s+char(baj);
    end;
    getfnev:=s;
    close(pfile);
  end;
procedure setpont(ert:longint);
  var a,baj:byte;
  begin
    reset(pfile);
    seek(pfile,0);
    for a:=1 to 4 do
    begin
      baj:=ert mod 256;
      write(pfile,baj);
      ert:=ert div 256;
    end;
    close(pfile);
  end;
procedure setnev(s:str10);
  var a,baj:byte;
  begin
    reset(pfile);
    s:=s+'                  ';
    seek(pfile,4);
    for a:=1 to 10 do
    begin
      baj:=ord(s[a]);
      write(pfile,baj);
    end;
    close(pfile);
  end;
procedure setfnev(s:pathstr);
  var a,baj:byte;
  begin
    reset(pfile);
    s:=s+'                                                                            ';
    seek(pfile,14);
    for a:=1 to 10 do
    begin
      baj:=ord(s[a]);
      write(pfile,baj);
    end;
    close(pfile);
  end;
function vegevan:boolean;
  var s:string[4];
  begin
    s:=getfnev;
    if s='vege'
    then begin
           vegevan:=true;
           erase(pfile);
         end
    else vegevan:=false;
  end;
end.