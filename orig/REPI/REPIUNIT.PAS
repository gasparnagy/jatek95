unit repiunit;

interface
  uses crt;
  const maxOszlopInLap=780;
        FirstData=1;
        jobb=true;
        bal=false;
        fel=true;
        le=false;
        maxtime:longint=7;
        maxTamado=15;
        maxBalJobb=200;
        maxFelLe=80;
        maxTamadoBomb=40;
        maxRepiBomb=100;
        maxDongi=5;
        maxDenever=5;
        maxBalJobbAll=20;
        maxFelLeAll=20;
        maxLegGomb=5;
        mgFal=1;
        mg0Fal=2;
        mgECsokk=3;
        mgKiloheto=4;
        mgElet=5;
        mg10Pont=6;
        mg50Pont=7;
        mgEnergia=8;
        mgLeggomb=9;
        mgDenever=10;
        mgBalJobb=11;
        mgFelLe=12;
        mgDongi=13;
        mgRepiBomb=14;
        mgTamadoBomb=15;
        mgRepi=16;
        mgTamado=17;
        mgBalJobbAll=18;
        mgFelLeAll=19;
        cmSemmi=0;
        cmTargy=1;
        cmAjandek=2;
        cmLoves=3;
        cmKilove=4;
        cmMozgo=5;
        cmDongol=6;
        cmRepi=7;

        cFekete=Black;
        cKek=Blue;
        cZold=Green;
        cTurkiz=Cyan;
        cPiros=Red;
        cLila=Magenta;
        cBarna=Brown;
        cVSzurke=LightGray;
        cSSzurke=DarkGray;
        cVKek=LightBlue;
        cVZold=LightGreen;
        cVTurkiz=LightCyan;
        cVPiros=LightRed;
        cVLila=LightMagenta;
        cSarga=Yellow;
        cFeher=White;
        cVillog=Blink;
        sFal:set of byte=[mgFal,mg0Fal,mgECsokk,mgKiloheto];
        sAji:set of byte=[mgElet,mg10Pont,mg50Pont,mgEnergia];

  type screenpos=record
                   ch:char;
                   at:byte;
                 end;
       screentip=array[1..25,1..80] of screenpos;
       adresstip=record
                   tip,num:byte;
                 end;
       hattertip=array[1..25,-5..85] of adresstip;
       uzenettip=record
                   Command:byte;
                   kitol:adresstip;
                   x,y:byte;
                 end;
       Teglatip=object
                  x1,x2,y1,y2:byte;
                  procedure init(mx1,my1,mx2,my2:byte);
                end;
       Bytehalmaz=set of byte;
       OszlopTip=Array[1..21] of char;
       FileTip=file of OszlopTip;
       TombTip=array[1..maxOszlopInLap] of oszloptip;
       CharSetTip=array[1..255] of char;
       Str255=array[#1..#255] of char;

  const semmi:adresstip=(tip:(0);num:(0));
        uresoszlop:oszloptip=(' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',
                              ' ',' ',' ',' ',' ',' ',' ',' ',' ');
(*        NormalChar:Str255='     !"#$%&''()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ'+
                          '[\]^_`abcdefghijklmnopqrstuvwxyz{|}~ÄÅÇÉÑÖÜáàâäãåçéèêëíìîïñóòôöõúùûü†°¢£§•¶ß®©™´¨≠ÆØ∞±≤≥¥µ'+
                          '∂∑∏π∫ªºΩæø¿¡¬√ƒ≈∆«»… ÀÃÕŒœ–—“”‘’÷◊ÿŸ⁄€‹›ﬁﬂ‡·‚„‰ÂÊÁËÈÍÎÏÌÓÔÒÚÛÙıˆ˜¯˘˙˚¸˝˛ˇ';*)
        NormalChar:Str255='     !"#$%&''()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ'+
                          '[\]^_`abcdefghijklmnopqrstuvwxyz{|}~ÄÅÇÉÑÖÜ à≤≤/ ç èêëíìî\ñó/ôöõúù__†°¢£§__ß®\ﬁ´¨≠  ∞±≤≥¥›'+
                          '\ﬂﬂﬂ∫ªºﬂ/ø¿#¬√ƒ#∆«»… ÀÃÕÕÕ Õ\<÷◊ÿŸ⁄€‹›ﬁﬂ‡·/>‰ÂÏÏ'+#26+'Õ∫“\//\¯˘˙[\˛/';
                             {                   ¶•üû}
  var kep:screentip absolute $B800:$0000;
      time:longint;
      VanEMS:boolean;
      MaxLap:word;
      UresPos:ScreenPos;
      MChr:Str255;

  procedure visszair;
  procedure chardef;
  procedure stopperind;
  procedure oraind;
  procedure oraall;
  procedure cursoron;
  procedure Seek(var f:filetip;position:longint);
  function str(n:longint):string;
  function ShiftDown:boolean;
  function MStr(s:string):string;
{  function MChr(ch:char):char;}

implementation

  uses dos,crtkieg;

  const NSzam:array[1..12]of byte=(31,28,31,30,31,30,31,31,30,31,30,31);

  var eredetiora:pointer;
      Ora,Perc,MPerc,SzPerc:Word;
      Y,M,D,DoW:Word;
      mi:byte;

  procedure Teglatip.init(mx1,my1,mx2,my2:byte);
    begin
      x1:=mx1;
      y1:=my1;
      x2:=mx2;
      y2:=my2;
    end;

  procedure visszair;
    var r:registers;
    begin
      with r do begin
                  ah:=$11;
                  al:=$4;
                  bl:=0;
                end;
      intr($10,r);
    end;
  procedure chardef;
    type fonttip=array[1..255,1..16]of byte;
    var r:registers;
        f:file of fonttip;
        font:fonttip;
    begin
      assign(f,'repi.chr');
      reset(f);
      read(f,font);
      close(f);
      with r do begin
                  ah:=$11;
                  al:=$10;
                  es:=seg(font);
                  bp:=ofs(font);
                  cx:=255;
                  dx:=1;
                  bl:=0;
                  BH:=16;
                end;
      intr($10,r);
    end;
  procedure stopperind;
    begin
      time:=0;
    end;
  procedure oravisszair;
    begin
      setdate(y,m,d);
      settime(ora,perc,round(time/100),0);
    end;
  procedure oramegsz;interrupt;
    begin
      inc(time);
      If time>=6000
      then Begin
             time:=time-6000;
             Inc(Perc);
             If Perc = 60 Then Begin
                                 Perc:=0;
                                 Inc(Ora);
                                 if ora=24 then begin
                                                  ora:=0;
                                                  inc(d);
                                                  if (d>NSzam[m])and not
                                                     ((d=29)and(m=2)and
                                                     (((y mod 4=0)and(y mod 100<>0))or(y mod 400=0)))
                                                  then begin
                                                         d:=1;
                                                         inc(m);
                                                         if m=13 then begin
                                                                        m:=1;
                                                                        inc(y);
                                                                      end;
                                                       end;
                                                end;
                               End;
             oravisszair;
           End;
    end;
  procedure oraind;
    begin
      stopperind;
      getintvec($1C,eredetiora);
      GetDate(y,m,d,dow);
      GetTime(Ora,Perc,MPerc,SzPerc) ;
      setintvec($1C,@oramegsz);
      port[$40]:=154;
      port[$40]:=46;
    end;
  procedure oraall;
    begin
      port[$40]:=0;
      port[$40]:=0;
      SetIntvec($1C,eredetiora);
      OraVisszair;
    end;
  procedure cursoron;
    begin
      crtkieg.Cursoron;
    end;
  procedure Seek(var f:filetip;position:longint);
    begin
      System.Seek(f,Position+FirstData);
    end;
  function str(n:longint):string;
    var s:string;
    begin
      system.str(n,s);
      str:=s;
    end;
  function ShiftDown:boolean;
    begin
      ShiftDown:=((mem[0:$417]and $02)<>0)or((mem[0:$417]and $01)<>0);
    end;
  function MStr(s:string):string;
    var a:byte;
    begin
      for a:=1 to length(s) do s[a]:=MChr[s[a]];
      MStr:=s;
    end;
{  function MChr(ch:char):char;
    begin
      MChr:=CharSet[ord(ch)];
    end;}

begin
  textbackground(0);
  clrscr;
  textcolor(LightGreen);
  textbackground(Blue);
  window(1,1,80,21);
  clrscr;
  window(1,1,80,25);
  UresPos:=kep[1,1];
  for mi:=1 to 255 do MChr[chr(mi)]:=chr(mi);
  if true
  then chardef
  else MChr:=NormalChar;
  randomize;
  cursoroff;
  OraInd;
end.