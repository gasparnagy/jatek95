uses crt,MTime,dos;
Var F:File;
Const Max=64000;
      Delay=680;
Type TBuf=Array[1..Max] of Byte;
     PBuf=^TBuf;

Var Buf:PBuf;
    Count:LongInt;
    Size:Word;
    W,DEL:Word;
    pause:boolean;
Function SBInit:Boolean;
         Var B:Byte;
             B2:Word;
         begin
              Port[$226]:=1;
              for b:=1 to 250 do;
              Port[$226]:=0;
              Repeat
              Until (Port[$22E] and $80)=$80;
              B2:=0;
              Repeat
                    Inc(B2);
                    B:=Port[$22A];
              Until (B=$AA) or (B2>100);
              SBInit:=True;
              If B2>100 then SBInit:=False
                 else Port[$22C]:=$D1;
         end;
Procedure WriteDMA(B:Byte);
  begin
    Repeat Until (Port[$22C] and $80)=0;
    Port[$22C]:=B;
  end;
Procedure SBOut(B:Byte);Assembler;
  Asm
     mov dx,22Ch
  @1:in al,dx
     rol al,1
     jb @1
     mov al,10h
     out dx,al
     mov dx,22Ch
  @2:in al,dx
     rol al,1
     jb @2
     mov al,B
     out dx,al
  end;
Procedure ReadyToSend;Assembler;
          Asm
             mov dx,22ch
          @4:in al,dx
             rol al,1
             jb @4
             ret
          end;
(*Procedure SBOut(S:Byte);far;
          begin
{               ReadyToSend;}
               Port[$22C]:=8;
{               ReadyToSend;}
               Port[$22C]:=S;
          end;*)
var outbyte:byte;
procedure ora;interrupt;
  begin
    if (count<0)or pause then exit;
    SBOut(Buf^[W]);
    if w<Size then inc(W)
              else pause:=true;
{    if (count<0)or pause then exit;
    SBOut(Buf^[W]);
    if w<Size then inc(W)
              else pause:=true;}
  end;
var i:byte;
    p:pointer;
begin
  if not sbinit then halt;
  New(Buf);
{  Assign(F,'mod2.mod');{}
  Assign(F,paramstr(1));{}
  Reset(F,1);
  Seek(F,0);
  Count:=FileSize(F);
  If Count>Max then Size:=Max
                   else Size:=Count;
  BlockRead(F,Buf^,Size);
  Dec(Count,Size);
  W:=1;
  pause:=false;
  GetIntVec($1c,p);
  SetIntVec($1c,@Ora);
  SetTimerHz(22050);{}
{  SetTimerHz(11025);{}
{  SetTimerHz(5802);{}
  Repeat
    if pause then begin

                     if count=0 then begin
                                       count:=-1;
                                       continue;
                                     END;
                     If Count>Max then Size:=Max
                                  else Size:=Count;
                     BlockRead(F,Buf^,Size);
                     Dec(Count,Size);
                     W:=1;
                     pause:=false;
                   end;

  until (count=-1) or keypressed;
  Close(F);
  SetDefaultTimer;
  SetTimeFromCMOS;
  SetIntVec($1c,p);
end.
