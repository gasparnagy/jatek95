program csucs;
uses dos,crt,graph,repunit;
type mentett=record
               nev:string[10];
               pont:longint;
             end;
var nev:string[10];
    gd,gm:integer;
    f:file of mentett;
    s:string;
    adat:array[1..30] of mentett;
    a,me,i,j:integer;
    pont:word;
    egy:mentett;
    ir,beir:boolean;
    mely:byte;
    s2:string[10];
    szam:str3;
  procedure kiir(b:integer);
    var c:integer;
        pot:string[10];
    begin
      gd:=VGA;gm:=1;initgraph(gd,gm,'c:\tp7\bgi');
      setvisualpage(1);
      setactivepage(0);
      clearviewport;
      settextjustify(1,1);
      settextstyle(2,horizdir,7);
      rectangle(getmaxx div 4,0,3*getmaxx div 4,getmaxy);
      rectangle(getmaxx div 2-120,0,getmaxx div 2+120,25);
      outtextxy(getmaxx div  2,10,'Ø Ø REKORDEREK Æ Æ');
      settextstyle(3,1,1);
      settextjustify(2,0);
      setfillstyle(11,1);floodfill(0,0,1);floodfill(getmaxx,getmaxy,1);
      outtextxy(getmaxx-5,getmaxy-2,'Copyright (C) Nagy G†sp†r');
      settextstyle(0,horizdir,5);
      settextjustify(0,2);
      outtextxy(0,20,' \>');
      settextjustify(2,2);
      outtextxy(getmaxx,20,'</ ');
      settextjustify(1,1);
      while keypressed do readkey;
      setvisualpage(0);
      settextstyle(1,horizdir,0);
      for c:=b to b+9 do begin
                            str(adat[c].pont:6,pot);
                            outtextxy(getmaxx div 2,(c-b)*30+50,adat[c].nev+'  '+pot);
                          end;
      if me<>123 then begin
                        str(adat[me].pont:6,pot);
                        outtextxy(getmaxx div 2+1,(me-b)*30+50,adat[me].nev+'  '+pot);
                        outtextxy(getmaxx div 2+2,(me-b)*30+50,adat[me].nev+'  '+pot);
                      end;
      readkey;
      closegraph;
    end;

  procedure feltolt;
    var g:file of mentett;
        sg:pathstr;
    begin
      sg:=fsearch('csucs.rep',getenv('PATH'));
      rewrite(f);
      if sg<>''
      then begin
             assign(g,sg);
             reset(g);
             for i:=1 to 30 do begin
                                 read(g,egy);
                                 write(f,egy);
                               end;
             close(g);
           end
      else begin
             with egy do begin
                           nev:='              ';
                           pont:=0;
                         end;
            for i:=1 to 30 do write(f,egy);
          end;
    end;
function nagy(s:string):string;
  begin
    for i:=1 to length(s) do s[i]:=upcase(s[i]);
    nagy:=s;
  end;
  begin
    while keypressed do readkey;
    if (paramcount<1) or (paramstr(1)<>'Gù&âE∞6ã')
    then begin
           nev:='';
           pont:=0;
           s2:='palya1.kep';
         end
    else begin
           szam:=paramstr(2);
           assignfile(szam);
           nev:=getnev;
           pont:=getpont;
           s2:=getfnev;
         end;
    mely:=0;
    if nagy(s2)='PALYA1.KEP' then mely:=1;
    if nagy(s2)='PALYA2.KEP' then mely:=2;
    if nagy(s2)='PALYA3.KEP' then mely:=3;
    if mely=0 then halt;

    assign(f,'csucs.rep');
    s:=Fsearch('csucs.rep','');
    {$I-}
       if s='' then begin
                      feltolt;
                      if ioresult<>0 then halt;
                    end
               else begin

                      reset(f);
                      if ioresult<>0 then halt;
                      read(f,egy);
                      if ioresult<>0 then  halt;
                      seek(f,filesize(f));
                      write(f,egy);
                      if ioresult<>0 then halt;
                      seek(f,filesize(f)-1);truncate(f);
                      if ioresult<>0then halt;
                    end;
       seek(f,0);
       for i:=1 to 30 do read(f,adat[i]);
       case mely of
         1:a:=1;
         2:a:=11;
         3:a:=21;
       end;
       beir:=false;me:=123;
       for i:=a to a+9 do begin
                             if beir=false then
                             if adat[i].pont<=pont then begin
                                                      beir:=true;
                                                      for j:=a+9 downto i+1 do adat[j]:=adat[j-1];
                                                      adat[i].pont:=pont;
                                                      adat[i].nev:=nev+'                     ';
                                                      me:=i;
                                                      i:=a+9
                                                  end;
                           end;
       kiir(a);
       close(f);
       assign(f,'csucs.rep');
       rewrite(f);
       for  i:=1 to 30 do write(f,adat[i]);
       close(f);
    {$i+}
  end.

