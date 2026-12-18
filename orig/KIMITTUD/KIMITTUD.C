{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
{$M 2048,0,0}
uses dos{,filer};

Type TKeys=Array[1..5] of Byte;
     TTopTenIt=record
                 Name:String[5];
                 Pont:Longint;
               end;
     TTopTen=Array[1..10] of TTopTenIt;
     FileType=Record
                TopTen:TTopTen;
                Music:Byte;
                Sound:Byte;
                MusicQ:Byte;
                MusicVol:Byte;
                Keys1:TKeys;
                Keys2:TKeys;
                Players:Byte;
                Pont1,Pont2:Longint;
                ExitCode:Byte;
                MenuExitCode:Byte;
              end;
var Data:FileType;
    p,p2:byte;

var F:File of FileType;
Procedure LoadINIFile;
  begin
    Assign(F,'KIMITTUD.INI');
    {$I-}
    Reset(F);
    if IOResult<>0 then begin
{                          Rewrite(F);
                          FillChar(Data,SizeOf(Data),#0);
                          Data.Keys1:=Keys[1];
                          Data.Keys2:=Keys[2];
                          Data.Music:=1;
                          Data.MusicVol:=9;
                          Data.Sound:=1;
                          Data.MusicQ:=GOODQ;
                          Data.Players:=1;
                          Data.ExitCode:=2;
                          Write(F,Data);}
                        end
                   else begin
                          Read(F,Data);
                          Close(F);
                        end;
    {$I+}
  end;
Procedure Done;
  begin
    {$I-}
    Reset(F);
    Write(F,Data);
    Close(F);
    {$I+}
  end;
begin
  p:=11;
  Data.MenuExitCode:=0;
  Done;
  repeat
    exec(FSearch('MENU.PRG',''),'úõðëæáÜ×ÒÍÈ');
    LoadINIFile;
    case Data.MenuExitCode of
      0:begin
          Asm
            MOV AX,0003h
            INT 10h
          end;
          Writeln;
          Writeln('            Programmed by');
          Writeln;
          Writeln('             ÍÍÍÍ   ÉÍÍÍ');
          Writeln('            º       º   º                  NAGY GASPAR');
          Writeln('            º  Í» & ÌÍÍÍ    ÚÄ    Ú¿       VESZPREM H-8200');
          Writeln('            º   º   º   º   ÀÄ¿ÚÄ¿Å Å      DAMJANICH U. 5/A I.4.');
          Writeln('             ÍÍÍ¼   ÈÍÍÍ    ÄÄÙÀÄÙ³ À      TEL:/88/ 421 450');
          Writeln;
          Writeln('            á tester: Nagy Bence');
          Writeln;
          halt;
        end;
      3:exec(FSearch('BEALL.PRG',''),'úõðëæáÜ×ÒÍÈ');
      4:exec(FSearch('INFO.PRG',''),'úõðëæáÜ×ÒÍÈ');
      5:exec(FSearch('GAME.PRG',''),'úõðëæáÜ×ÒÍÈ');
    end;
  until false;
end.
