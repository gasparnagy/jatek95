unit reunit;
interface
  uses dos,Drivers;
  const bal=true;
        jobb=false;
        fel=true;
        le=false;
        inser:boolean=True;
        AutoIndent:boolean=true;
        TabSize:byte=8;
        MindenLathato:boolean=true;
        FirstData=1;
        NewNum:byte=0;
        ClipboardOn:boolean=True;
        mbFoButton:byte=mbLeftButton;
        mbAlButton:byte=mbRightButton;
  type OszlopTip=array[1..21]of char;
       FileTip=file of oszloptip;
       PChar=^char;
       PByte=^Byte;
       Str78=String[78];
       ScreenTip=array[1..21] of Str78;
       PointTip=record
                  X,Y:Integer;
                end;
  const uresoszlop:oszloptip=(' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',' ',
                              ' ',' ',' ',' ',' ',' ',' ',' ',' ');
  var Buffer:^ScreenTip;
      BillSet:set of char;
      BillErt:Array['!'..'~'] of char;
      Billentyuje:array[#1..#255] of char;
  function FileHiba(Nev:pathstr):byte;
  function masol(mit,mive:pathstr;ell:boolean):byte;
  function InsertDown:boolean;
  function ShiftDown:boolean;
  function ElsoPos(s:string):byte;
  function UtolsoPos(s:string):byte;
  Function GetStr(i:integer):string;
  procedure Nagyit(var s:PathStr);
  Procedure Seek(Var f:filetip;MPos:LongInt);
  function MFSize(var f:filetip):longint;
  function csonkol(s:Pathstr):PathStr;
  function GetMDir:String;
implementation
  var ch:char;
  function FileHiba(Nev:pathstr):byte;
    var mf:filetip;
        b:oszloptip;
    begin
      {$I-}
        FileHiba:=0;
        assign(mf,Nev);
        reset(mf);
        if ioresult<>0 then begin
                              rewrite(mf);
                              if ioresult<>0 then begin
                                                    Filehiba:=1;
                                                    exit;
                                                  end;
                              close(mf);
                              erase(mf);
                              filehiba:=2;
                              exit;
                            end;
        read(mf,b);
        if ioresult<>0 then begin
                              Filehiba:=3;
                              exit;
                            end;
        system.seek(mf,filesize(mf));
        write(mf,b);
        if ioresult<>0 then begin
                              Filehiba:=4;
                              exit;
                            end;
        system.seek(mf,filesize(mf)-1);
        if ioresult<>0 then begin
                              Filehiba:=5;
                              exit;
                            end;
        truncate(mf);
        if ioresult<>0 then begin
                              Filehiba:=5;
                              exit;
                            end;
        if MFSize(MF)<100 then FileHiba:=6;
        close(mf);
        if ioresult<>0 then begin
                              Filehiba:=5;
                              exit;
                            end;
      {$I+}
    end;
  function masol(mit,mive:pathstr;ell:boolean):byte;
    var f,g:file;
        p:pointer;
        max,size,buf:longint;
        regi:word;
    begin
      {$i-}
        masol:=0;
        assign(f,mit);
        reset(f,1);
        if ioresult<>0 then begin
                              masol:=1;
                              exit;
                            end;
        assign(g,mive);
        reset(g,1);
        if ioresult=0 then begin
                             masol:=2;
                             close(g);
                             if ell then exit;
                           end;
        rewrite(g,1);
        size:=filesize(f);
        max:=maxavail;
        if max>65535 then max:=65535;
        repeat
          if size<max then buf:=size
                      else buf:=max;
          getmem(p,buf);
          blockread(f,p^,buf);
          if ioresult<>0 then begin
                                masol:=3;
                                exit;
                              end;
          blockwrite(g,p^,buf);
          if ioresult<>0 then begin
                                masol:=4;
                                exit;
                              end;
          freemem(p,buf);
          size:=size-buf;
        until size<=0;
        close(f);
        close(g);
      {$i+}
    end;
  procedure chardef;
    type fonttip=array[1..255,1..16]of byte;
    var r:registers;
        f:file of fonttip;
        font:fonttip;
    begin
      assign(f,'REPI.CHR');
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
  function InsertDown:boolean;
    begin
      InsertDown:=(mem[0:$417]and $80)<>0;
    end;
  function ShiftDown:boolean;
    begin
      ShiftDown:=((mem[0:$417]and $02)<>0)or((mem[0:$417]and $01)<>0);
    end;
  function ElsoPos(s:string):byte;
    var i:byte;
    begin
      ElsoPos:=0;
      for i:=1 to length(s) do if s[i]<>' '
      then begin
             ElsoPos:=i;
             exit;
           end;
    end;
  function UtolsoPos(s:string):byte;
    var i:byte;
    begin
      UtolsoPos:=0;
      for i:=length(s) downto 1 do if s[i]<>' '
      then begin
             UtolsoPos:=i;
             exit;
           end;
    end;
  Function GetStr(i:integer):string;
    var s:string;
    begin
      str(i,s);
      GetStr:=s;
    end;
  procedure Nagyit(var s:PathStr);
    var i:integer;
    begin
      for i:=1 to length(s) do s[i]:=UpCase(s[i]);
    end;
  Procedure Seek(Var f:filetip;MPos:LongInt);
    var i:integer;
        Size:LongInt;
    begin
      Inc(MPos,FirstData);
      Size:=Filesize(f);
      {$I-}
        if MPos<=Size
        then System.Seek(f,MPos)
        else begin
               System.Seek(f,Size);
               for i:=1 to MPos-Size do write(f,uresoszlop);
             end;
      {$I+}
    end;
  function MFSize(var f:filetip):longint;
    begin
      MFSize:=FileSize(f)-FirstData;
    end;
  function csonkol(s:Pathstr):PathStr;
    var MDir:PathStr;
    begin
      Nagyit(s);
      MDir:=GetMDir;
      if Pos(Mdir,S)=1 then delete(s,1,length(MDir));
      Csonkol:=s;
    end;
  function GetMDir:String;
    var MDir:PathStr;
    begin
      Getdir(0,Mdir);
      Nagyit(MDir);
      if Mdir[Length(MDir)]<>'\' then MDir:=Mdir+'\';
      GetMDir:=MDir;
    end;
begin
  chardef;
  randomize;
  BillSet:=[];
  for ch:='!' to '~' do begin
                          BillErt[ch]:=ch;
                          BillSet:=BillSet+[ch];
                        end;
  for ch:=#1 to #255 do Billentyuje[ch]:=ch;
end.