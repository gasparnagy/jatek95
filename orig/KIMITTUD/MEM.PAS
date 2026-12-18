Type TTomb=Array[0..65521] of byte;
     PTomb=^TTomb;
     MPointer=record
                case byte of
                  0:(P:Pointer);
                  1:(OFSW,SEGW:Word);
                end;
var MusicP:Array[1..4] of MPointer;
    MusicCount,MusicPos:Array[1..4] of word;
    aa,bb,cc,dd:array[1..2] of byte;
    p1,p2:pointer;
    p:MPointer;
    b,c:^byte;
function GetB:Byte;
  begin
    getb:=111;
  end;

Procedure Ora;{Interrupt;}
  begin
    asm
       call getb
       mov ah,0
       mov cx,0
       mov dl,0
       cmp [MusicCount].WORD,0
       je  @1
       pushf
       push ds
       push si
       lds si,([MusicP].MPOINTER).P
       cld
       lodsb
       pop si
       pop ds
       popf
       mov ah,0
       add cx,ax
       inc dl
       dec [MusicCount].WORD
       inc ([MusicP].MPOINTER).OFSW
    @1:cmp [MusicCount+2].WORD,0
       je  @2
       pushf
       push ds
       push si
       lds si,([MusicP+4].MPOINTER).P
       cld
       lodsb
       pop si
       pop ds
       popf
       mov ah,0
       add cx,ax
       inc dl
       dec [MusicCount+2].WORD
       inc ([MusicP+4].MPOINTER).OFSW
    @2:cmp [MusicCount+4].WORD,0
       je  @3
       pushf
       push ds
       push si
       lds si,([MusicP+8].MPOINTER).P
       cld
       lodsb
       pop si
       pop ds
       popf
       mov ah,0
       add cx,ax
       inc dl
       dec [MusicCount+4].WORD
       inc ([MusicP+8].MPOINTER).OFSW
    @3:cmp [MusicCount+6].WORD,0
       je  @4
       pushf
       push ds
       push si
       lds si,([MusicP+12].MPOINTER).P
       cld
       lodsb
       pop si
       pop ds
       popf
       mov ah,0
       add cx,ax
       inc dl
       dec [MusicCount+6].WORD
       inc ([MusicP+12].MPOINTER).OFSW
    @4:mov ax,cx
       div dl
    end;
  end;
begin
  musiccount[1]:=2;musiccount[2]:=0;
  musiccount[3]:=2;musiccount[4]:=2;
  aa[1]:=1;aa[2]:=2;
  bb[1]:=11;bb[2]:=12;
  cc[1]:=21;cc[2]:=22;
  dd[1]:=31;dd[2]:=32;
  MusicP[1].P:=@aa;
  MusicP[2].P:=@bb;
  MusicP[3].P:=@cc;
  MusicP[4].P:=@dd;
  ora;
  ora;
end.
