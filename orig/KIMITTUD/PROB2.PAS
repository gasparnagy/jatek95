uses dos,mtime,crt,CountL3;
var p:pointer;
    ch:char;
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
procedure ora;interrupt;
  var b:byte;
  begin
    if stopped=1 then exit;
    SBOut(GetNextSound);
  end;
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
var l:longint;
begin
  clrscr;
  l:=memavail;
  if not SBInit then halt;
  getintvec($1c,p);
  SetTimerHz(11025);
  InitMODFile;
  SetQuality(HighQ);
  SetQuality(LowestQ);
  Play;
  SetIntVec($1c,@Ora);
  ch:=#1;
  l:=l-memavail;
  writeln(l);
  repeat
    if keypressed then
    begin
      ch:=upcase(readkey);
      case ch of
        '-':decvolume;
        '+':incvolume;
        'M':Mute;
      end;
      Writeln(ModVolumeMax);
    end;
  until {stopped or} (ch=#27);
  Stopped:=1;
  SetDefaultTimer;
  SetTimeFromCMOS;
  SetIntVec($1C,p);
end.