program menu;
uses crt,graph,dos,zene,repunit;
   var gd,gm,x,y,x1,x2,y1,y2:integer;
       melyik,regi:byte;
       ch:char;
       snev:string[10];
       szam:str3;
   label vissza;
   function ujnev:boolean;
     var f:file of byte;
         s:string[25];
     label rossz;
     begin
       ment:=kep;
       setviewport(getmaxx div 2-104,getmaxy div 2-20,getmaxx div 2+104,getmaxy div 2+20,true);
       clearviewport;
       rectangle(0,0,208,40);
       settextstyle(2,horizdir,5);
       settextjustify(1,2);
       outtextxy(104,3,'  Add be a kÇpfile nevÇt ! ');
       putpixel(195,14,0);
       settextstyle(0,horizdir,0);
       settextjustify(1,0);
       s:='';
       setviewport(getmaxx div 2-103,getmaxy div 2,getmaxx div 2+103,getmaxy div 2+19,true);
       repeat
         rossz:
         clearviewport;
         outtextxy(103,14,s);
         ch:=upcase(readkey);
         if ch in [#33..#126]then s:=s+ch;
         if ch=#8 then delete(s,length(s),1);
         if ch=#0 then ch:=readkey;
       until ch in [#27,#13];
       if ch=#27 then begin
                        setviewport(0,0,getmaxx,getmaxy,true);
                        kep:=ment;
                        ujnev:=true;
                        exit;
                      end;
       {$i-}
         assign(f,s);
         reset(f);
         if  ioresult<>0 then begin
                                clearviewport;
                                settextstyle(2,horizdir,5);
                                outtextxy(103,14,'Hib†s file nÇv');
                                settextstyle(0,horizdir,0);
                                hibahang;
                                readkey;
                                goto rossz;
                              end;
         close(f);
       {$I+}
       setfnev(s);
       ujnev:=false;
     end;
   procedure kuld(m:byte);
   begin
     case m of
       1:moveto(x1+5+(x2-x1-5)div 8,y1+(y2-y1)div 2);
       2:moveto(x1+5+(x2-x1-5)div 8+(x2-x1-5)div 4,y1+(y2-y1)div 2);
       3:moveto(x1+5+(x2-x1-5)div 8+(x2-x1-5)div 2,y1+(y2-y1)div 2);
       4:moveto(x1+5+(x2-x1-5)div 8+3*(x2-x1-5)div 4,y1+(y2-y1)div 2);
     end;
   end;
   begin
     if (paramcount<2) or (paramstr(1)<>'Gù&âE∞6ã') then inditashiba;
     szam:=paramstr(2);
     assignfile(szam);
     gd:=0;initgraph(gd,gm,'');
     setactivepage(0);
     setvisualpage(0);
     cleardevice;
     setcolor(white);
     settextstyle(0,horizdir,18);
     settextjustify(1,1);
     outtextxy(getmaxx div 2,getmaxy div 3,'\>');
     setvisualpage(0);
     settextstyle(1,horizdir,0);
     outtextxy(getmaxx div 2,15,'Ø Ø Ø R E P I Æ Æ Æ');
     settextjustify(2,0);
     settextstyle(2,0,4);
     outtextxy(getmaxx,getmaxy-7,'Copyright (C) Nagy G†sp†r 1994 ');
     settextstyle(2,0,5);
     x1:=50;         y1:=2*getmaxy div 3-20;
     x2:=getmaxx-50; y2:=2*getmaxy div 3+50;
     settextjustify(1,1);
     outtextxy(getmaxx div 2,y2+15,'KînnyÅ             Kîzepes              NehÇz             EgyÇb ');
     settextstyle(0,horizdir,4);
     settextjustify(1,1);
     melyik:=1;snev:=getnev;
     rectangle(x1,y1,x2,y2);
     setfillstyle(11,1);
     rectangle(x1+5,y1+3,x1+3+(x2-x1-10)div 4,y2-3);
     rectangle(x1+8+(x2-x1-10)div 4,y1+3,x1+3+(x2-x1-10)div 2,y2-3);
     rectangle(x1+8+(x2-x1-10)div 2,y1+3,x1+3+3*(x2-x1-10)div 4,y2-3);
     rectangle(x2-5,y1+3,x2-3-(x2-x1-10)div 4,y2-3);
     rectangle(x1,y2+30,x1+3+(x2-x1-10)div 4,y2+45);
     repeat
       vissza:
       while  keypressed do readkey;
       setfillstyle(11,1);
       if melyik<>5
       then begin
              bar(x1+6,y1+4,x1+2+(x2-x1-10)div 4,y2-4);
              bar(x1+9+(x2-x1-10)div 4,y1+4,x1+2+(x2-x1-10)div 2,y2-4);
              bar(x1+9+(x2-x1-10)div 2,y1+4,x1+2+3*(x2-x1-10)div 4,y2-4);
              bar(x2-6,y1+4,x2-2-(x2-x1-10)div 4,y2-4);
            end;
       setfillstyle(0,0);
       settextstyle(2,horizdir,5);
       settextjustify(1,2);
       bar(x1+1,y2+31,x1+2+(x2-x1-10)div 4,y2+44);
       outtextxy(x1+1+(1+(x2-x1-10)div 4)div 2,y2+29,snev);
       settextjustify(2,2);
       outtextxy(x1-9,y2+29,'NÇv :');
       settextstyle(2,0,4);
       settextjustify(1,0);
       if melyik=5 then setcolor(white)
                   else setcolor(0);
       rectangle(x1-3,y2+28,x1+6+(x2-x1-10)div 4,y2+47);
       outtextxy(x1+1+(1+(x2-x1-10)div 4)div 2,getmaxy-4,'Ha Demo-t °rsz be, a gÇp j†tszik.');
       setcolor(white);
       settextstyle(0,horizdir,4);
       settextjustify(1,1);
       case melyik of
         1..4:kuld(melyik);
         5:kuld(regi);
       end;
       outtext('\>');
       lep;
       ch:=readkey;if ch=#0
       then begin
              ch:=readkey;
              case ch of
                #77:case melyik of
                      4:melyik:=1;
                      5:;
                      else inc(melyik);
                    end;
                #75:case melyik of
                      1:melyik:=4;
                      5:;
                      else dec(melyik);
                    end;
                #71:melyik:=1;
                #79:melyik:=4;
                #80,#81:if melyik<>5then begin
                      regi:=melyik;
                      melyik:=5;
                    end;
                #72,#73:melyik:=regi;
              end;
            end
       else begin
              case ch of
                #27:vege;
                #9:case melyik of
                     5:melyik:=1;
                     4:if melyik<>5 then begin
                         regi:=melyik;
                         melyik:=5;
                       end;
                     else inc(melyik);
                   end;
              end;
              if (melyik=5)
              then if ch in [#33..#255]
                   then snev:=snev+ch
                   else if ch=#8 then delete(snev,length(snev),1);

            end;
       if regi=5 then regi:=1;
     until ch=#13;
     if melyik=5 then melyik:=regi;
     case melyik of
       1:setfnev('PALYA1.KEP');
       2:setfnev('PALYA2.KEP');
       3:setfnev('PALYA3.KEP');
       4:if ujnev then goto vissza;
     end;
     setnev(snev);
     for x:=1 to length(snev) do snev[x]:=upcase(snev[x]);
     if snev='DEMO' then setfnev('demo');
     closegraph;
   end.