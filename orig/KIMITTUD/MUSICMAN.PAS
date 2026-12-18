uses dos,MMusic;
var F,G:File;
    Cimk:Array[1..4] of char;
    Music:MusicType;
Begin
  if ParamCount<>3 then halt;
  Assign(F,ParamStr(1));
  Assign(G,ParamStr(2));
  reset(G,1);
  BlockRead(G,Cimk,4);
  While (not Eof(G))and not((Cimk[1]='d')and(Cimk[2]='a')and
                            (Cimk[3]='t')and(Cimk[4]='a')) do
  begin
    Cimk[1]:=Cimk[2];
    Cimk[2]:=Cimk[3];
    Cimk[3]:=Cimk[4];
    BlockRead(G,Cimk[4],1);
  end;
  if not((Cimk[1]='d')and(Cimk[2]='a')and(Cimk[3]='t')and(Cimk[4]='a')) then halt;
  Seek(G,FilePos(G)+4);
  if FileSize(G)-FilePos(G)>65521
  then Music.MusicLen:=65521
  else Music.MusicLen:=FileSize(G)-FilePos(G);
  GetMem(Music.MusicP,Music.MusicLen);
  BlockRead(G,Music.MusicP^,Music.MusicLen);
  close(g);
  {$I-}
  Reset(F,1);
  if ioresult<>0 then rewrite(f,1);
  {$I+}
  Seek(F,FileSize(F));
  WriteMusicToFile(F,Music,ParamStr(3));
  Close(F);
end.