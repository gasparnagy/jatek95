{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
{$M 2048,0,0}
uses msystem,dos,filer;
var p,p2:byte;
{procedure vege;
  begin
    Asm
      MOV AX,0003h
      INT 10h
    end;
    halt;
  end;}
begin
  p:=11;
  Data.MenuExitCode:=0;
  Done;
  repeat
    exec(FSearch('MENU.PRG',''),'úõğëæáÜ×ÒÍÈ');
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
      3:exec(FSearch('BEALL.PRG',''),'úõğëæáÜ×ÒÍÈ');
      4:exec(FSearch('INFO.PRG',''),'úõğëæáÜ×ÒÍÈ');
      5:exec(FSearch('GAME.PRG',''),'úõğëæáÜ×ÒÍÈ');
    end;
  until false;
end.
