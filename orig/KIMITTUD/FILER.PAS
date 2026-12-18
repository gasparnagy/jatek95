{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
unit filer;
Interface
const MusicNames:Array[0..1] of String=
        ('Ink bb csend','J¢ kis kantrimuzik');
      SoundNames:Array[0..2] of String=
        ('Kussolnak a kukacok','Szp¡ker z”r”g','SB vagy eff‚le');
      QualityNames:Array[1..5] of String=
        ('M‚g sz¢l...','Rossz','Elmegy','J¢','A legjobb');
      KeyNames:array[1..84] of String =
        ('ESC', '1', '2', '3', '4', '5', '6', '7', '8', '9',
         '0', '-', '=', 'BKSPACE', 'TAB', 'Q', 'W', 'E', 'R', 'T',
         'Y', 'U', 'I', 'O', 'P', '[', ']', 'ENTER', 'CTRL', 'A',
         'S', 'D', 'F', 'G', 'H', 'J', 'K', 'L', ';', '"',
         '?', 'SHLeft', '\', 'Z', 'X', 'C', 'V', 'B', 'N', 'M',
         ',', '.', '/', '?', '*', 'ALT', 'SPACE', 'CAPS', 'F1', 'F2',
         'F3', 'F4', 'F5', 'F6', 'F7', 'F8', 'F9', 'F10', 'NUMLOCK', 'SCROLL',
         'HOME', 'UP', 'PGUP', 'GMINUS', 'LEFT', 'NUM5', 'RIGHT', 'GPLUS', 'END', 'DOWN',
         'PGDN', 'INS', 'DEL', 'SYS' );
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
Procedure Done;
Procedure LoadINIFile;

Implementation
Uses KeyInt,CountLej;
const Keys:Array[1..2] of TKeys=
        ((77,72,75,80,Space),
        (DKey,WKey,AKey,ZKey,Ctrl));
var F:File of FileType;

Procedure Done;
  begin
    {$I-}
    Reset(F);
    Write(F,Data);
    Close(F);
    {$I+}
  end;

Procedure LoadINIFile;
  begin
    Assign(F,'KIMITTUD.INI');
    {$I-}
    Reset(F);
    if IOResult<>0 then begin
                          Rewrite(F);
                          FillChar(Data,SizeOf(Data),#0);
                          Data.Keys1:=Keys[1];
                          Data.Keys2:=Keys[2];
                          Data.Music:=1;
                          Data.MusicVol:=9;
                          Data.Sound:=1;
                          Data.MusicQ:=GOODQ;
                          Data.Players:=1;
                          Data.ExitCode:=2;
                          Write(F,Data);
                        end
                   else Read(F,Data);
    Close(F);
    {$I+}
  end;
begin
  LoadINIFile;
end.