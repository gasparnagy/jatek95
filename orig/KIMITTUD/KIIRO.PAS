{$A+,B-,D-,E+,F-,G+,I+,L-,N-,O-,P-,Q-,R-,S-,T-,V-,X+} {gyors}
{ $A+,B-,D+,E+,F-,G-,I+,L+,N-,O-,P-,Q-,R+,S+,T-,V+,X+}
unit Kiiro;
Interface
const MaxCh=94;
Procedure Betolt;
Procedure Felszabadit;
Procedure MOutTextXY(X,Y:Integer;S:String;Col:Byte);
Function GetTextLen(S:String):Integer;
var BetuP:Array[1..MaxCh] of Pointer;
Implementation
Uses Graph,MGraph;
const
      Chars:Array[1..MaxCh] of Char=
        ('A','B','C','D','E','F','G','H','I',
         'J','K','L','M','N','O','P','Q','R',
         'S','T','U','V','W','X','Y','Z',
         'a','b','c','d','e','f','g','h','i',
         'j','k','l','m','n','o','p','q','r',
         's','t','u','v','w','x','y','z',
         'è','ê','~','~','ô','~','~','ö','~',
         '†','Ç','°','¢','î','ì','£','Å','ñ',
         '0','1','2','3','4','5','6','7','8','9',
         ':','.',' ','-','=','[',']',';','"','?','\',',','/','*');

Function GetP(ch:char):Pointer;
  var a:byte;
  begin
    for a:=1 to MaxCh do if ch=Chars[a] then break;
    GetP:=BetuP[a];
  end;
Procedure Betolt;
  var a:byte;
      f:file;
  begin
    Assign(F,'BETU.DAT');
    Reset(F,1);
    For a:=1 to MaxCh do if ReadImageFromFile(F,BetuP[a])<>0 then write(#7);
    Close(F);
  end;
Procedure Felszabadit;
  var a:byte;
  begin
    For a:=1 to MaxCh do FreeImage(BetuP[a]);
  end;

Procedure MOutTextXY(X,Y:Integer;S:String;Col:Byte);
  var a:byte;
      p:Pointer;
  begin
    if s='' then exit;
    SetBackColor(Col);
    SetFillStyle(1,0);
    For a:=1 to Length(S) do
    begin
      p:=GetP(S[a]);
      PutMyImage(X,Y,P,False);
      Bar(X,Y+GetSY(P),X+GetSX(P)-1,Y+11);
      if a<Length(S) then Bar(X+GetSX(P),Y,X+GetSX(P)+1,Y+11);
      inc(X,GetSX(P)+2);
    end;
  end;
Function GetTextLen(S:String):Integer;
  var a:byte;
      p:Pointer;
      I:integer;
  begin
    I:=0;
    For a:=1 to Length(S) do
    begin
      p:=GetP(S[a]);
      inc(I,GetSX(P)+2);
    end;
    GetTextLen:=I-2;
    if s='' then GetTextLen:=0;
  end;
end.