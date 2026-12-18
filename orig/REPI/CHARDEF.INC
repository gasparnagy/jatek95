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
