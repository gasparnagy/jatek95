{$M 65520,0,655360}
uses crt,graph,mgraph,mcrt;
var f,g:file;
    PNo,p0,p2,ac,maxk:Integer;
    GRBe:boolean;
    ch:char;
    P:array[1..100] of pointer;
    VP:Array[1..100] of Boolean;
    fn:string;
function Kiir:integer;
  var y,t,i:integer;
      s:string;
  begin
    if not GRBe
    then begin
           GRBe:=True;
           InitGr(SVGA256,0);
           if paramcount>1 then LoadPalette(ParamStr(2));
           setfillstyle(0,0);
           Settextjustify(toptext,righttext);
         end;
    Y:=0;
    T:=p0-1;
    Repeat
      inc(t);
      if t>MaxK then break;
      if not VP[t] then begin
                          if SeekToImage(F,T)>0 then begin
                                                       MaxK:=T-1;
                                                       if ac=t then dec(ac);
                                                       break;
                                                     end;
                          i:=1;
                          While ReadImageFromFile(F,P[t])=2 do
                          begin
                            if i>100 then halt;
                            if VP[i] then begin
                                            FreeImage(P[i]);
                                            VP[i]:=false;
                                          end;
                            inc(i);
                          end;
                          VP[T]:=True;
                        end;
      PutMyImage(1,Y+1,P[t],true);
      if t<>ac then setcolor(LightGray)
              else setcolor(Yellow);
      Rectangle(0,Y,GetSx(P[t])+1,Y+GetSy(P[t])+1);
      Bar(GetSx(P[t])+2,Y,319,Y+GetSy(P[t])+1);
      inc(y,GetSy(P[t])+2);
      if Y<=199 then kiir:=t;
    until Y>=199;
    if Y<199 then Bar(0,Y,319,199);
    str(ac,s);
    outtextxy(319,0,s);
  end;
procedure beszur;
  var f2:file;
      s,as,ip:longint;
      ps:word;
      Buf:Array[1..60000] of byte;
  begin
    for s:=ac to MaxK do
    if vp[s] then begin
                    FreeImage(p[s]);
                    vp[s]:=false;
                  end;
    Assign(f2,'PICMAN.TMP');
    ReWrite(f2,1);
    SeekToImage(F,ac);
    ip:=FilePos(f);
    s:=FileSize(f)-FilePos(F);
    While s>0 do
    begin
      if s<60000 then as:=s
                 else as:=60000;
      {$I-}
      BlockRead(F,Buf,As);
      BlockWrite(F2,Buf,As,ps);
      {$I+}
      dec(s,as);
    end;
    Seek(F,Ip);
    S:=FileSize(G);
    While s>0 do
    begin
      if s<60000 then as:=s
                 else as:=60000;
      BlockRead(G,Buf,As);
      BlockWrite(F,Buf,As,ps);
      dec(s,as);
    end;
    Close(G);
    Seek(F2,0);
    S:=FileSize(F2);
    While s>0 do
    begin
      if s<60000 then as:=s
                 else as:=60000;
      BlockRead(F2,Buf,As);
      BlockWrite(F,Buf,As);
      dec(s,as);
    end;
    Close(F2);
    erase(f2);
    MaxK:=100;
  end;
procedure Torol;
  var s2,ip,s:longint;
      ks,sx,sy,i:word;
      pp:pointer;
  begin
    if vp[ac] then freeimage(p[ac]);
    SeekToImage(F,ac);
    ip:=FilePos(f);
    BlockRead(F,Sx,2);
    BlockRead(F,Sy,2);
    ks:=Sx*Sy+4;
    s:=ip+ks;
    While S<FileSize(F) do
    begin
      seek(f,s);
      i:=1;
      While ReadImageFromFile(F,Pp)=2 do
      begin
        if i>100 then halt;
        if VP[i] then begin
                      FreeImage(P[i]);
                      VP[i]:=false;
                    end;
        inc(i);
      end;
      s2:=FilePos(F);
      Seek(F,S-ks);
      WriteImageToFile(F,Pp);
      FreeImage(Pp);
      s:=s2;
    end;
    Seek(F,S-ks);
    TrunCate(F);
    for i:=ac to MaxK-1 do begin
                             p[i]:=p[i+1];
                             vp[i]:=vp[i+1];
                           end;
    vp[MaxK]:=false;
    Dec(MaxK);
    if ac>MaxK then ac:=MaxK;
  end;
procedure kimas;
  var Pp:Pointer;
      i:integer;
  begin
    seek(g,filesize(g));
    SeekToImage(F,ac);
    i:=1;
    While ReadImageFromFile(F,Pp)=2 do
    begin
      if i>100 then halt;
      if VP[i] then begin
                      FreeImage(P[i]);
                      VP[i]:=false;
                    end;
      inc(i);
    end;
    WriteImageToFile(G,Pp);
    FreeImage(Pp);
    Close(g);
  end;
Procedure Kivag;
  begin
    Kimas;
    Torol;
  end;
begin
  If Paramcount=0 then halt;
  Assign(f,Paramstr(1));
  BGI:='C:\tp7\bgi';
  p0:=1;
  ac:=1;
  FillChar(VP,SizeOf(VP),#0);
  MaxK:=100;
  Reset(f,1);
  GRBe:=false;
  repeat
    p2:=kiir;
    ch:=upcase(readkey);
    if ch=#0 then ch:=readkey;
    case ch of
      #80:if ac<MaxK then inc(ac);
      #72:if ac>1 then dec(ac);
      #82:begin   {ins}
            closegraph;
            grbe:=false;
            Write('Besz£rand¢ file: ');readln(fn);
            Assign(G,FN);
            {$I-}
            reset(g,1);
            if ioresult<>0 then continue;
            {$I+}
            Beszur;
          end;
      #83:begin         {del}
            closegraph;
            grbe:=false;
            write('Biztos, hogy tîrîlni akarod? (I/N)');
            repeat ch:=upcase(readkey); until ch in ['I','N',#27];
            if ch<>'I' then begin
                              ch:=#1;
                              continue;
                            end;
            Torol;
          end;
      #63:begin        {F5}
            closegraph;
            grbe:=false;
            Write('M†sol†s cÇlfileja: ');readln(fn);
            Assign(G,FN);
            {$I-}
            reset(g,1);
            if ioresult=0 then begin
                                 Write('M†r lÇtezik! (ESC/Hozz†°r/FelÅl°r)');
                                 repeat ch:=upcase(readkey); until ch in ['H','F',#27];
                                 if ch=#27 then begin
                                                  ch:=#1;
                                                  continue;
                                                end;
                                 if ch='F' then begin
                                                  close(g);
                                                  rewrite(g,1);
                                                end;
                               end
                          else rewrite(g,1);
            {$I+}
            Kimas;
          end;
      #64:begin                 {F6}
            closegraph;
            grbe:=false;
            Write('Kiv†g†s cÇlfileja: ');readln(fn);
            Assign(G,FN);
            {$I-}
            reset(g,1);
            if ioresult=0 then begin
                                 Write('M†r lÇtezik! (ESC/Hozz†°r/FelÅl°r)');
                                 repeat ch:=upcase(readkey); until ch in ['H','F',#27];
                                 if ch=#27 then begin
                                                  ch:=#1;
                                                  continue;
                                                end;
                                 if ch='F' then begin
                                                  close(g);
                                                  rewrite(g,1);
                                                end;
                               end
                          else rewrite(g,1);
            {$I+}
            Kivag;
          end;
    end;
    if ac<p0 then p0:=ac;
    if ac>p2 then begin
                    While ac>p2 do
                    begin
                      inc(p0);
                      p2:=kiir;
                    end;
                  end;
  until ch=#27;
  close(f);
  closegraph;
end.