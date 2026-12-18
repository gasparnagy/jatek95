unit CountL2;

Interface
const HIGHQ=5;    {25000 Hz}
      GOODQ=4;    {22050 Hz}
      NORMALQ=3;  {20000 Hz}
      LOWQ=2;     {18000 Hz}
      LOWESTQ=1;  {15000 Hz}
      QMax=5;
      QMin=1;
      ModVolumeMax:Byte=10;
var Stopped:Byte;
    MusicQuality:Byte;
Procedure InitModFile;
Procedure DoneModFile;
Procedure Play;
Function GetNextSound:Byte;
Procedure IncVolume;
Procedure DecVolume;
Procedure Mute;
Procedure SetQuality(B:Byte);
Procedure IncQuality;
Procedure DecQuality;

Implementation
Const Shift=256;
      ShRight=8;
      NoSlide=32767;
      NoPorta=32767;
      CurSpeed=4.7;
      PlayHz:Longint=22000;

Type TBest=Record
             Case Byte of
               1:(L:LongInt);
               2:(B1:Byte;W:Word;B2:Byte);
           end;
     SampA=Array[0..65534] of ShortInt;
     TSampA=^SampA;
     OrderType=Array[1..128] of Byte;
     Channel=Record
               Note:Word;
               Command:Byte;
               X:Byte;
             end;
     Row=Array[1..4] of Channel;
     PPattern=^PatternType;
     PatternType=Array[1..64] of Row;
     SampleType=Record
                  Name:Array[1..22] of Char;
                  Size,Vol:Word;
                  LStart,LLength:Word;
                end;
     Csat=record
            NoLoop:Boolean;
            Hz:LongInt;
            Vol:Byte;
            Vol2:Integer;
            LS,LE:LongInt;
            P:Pointer;
            Played:Boolean;
            SampNo:Byte;
            Pos:TBest;
            Step:Word;
            CsStart:LongInt;
            CsEnd:LongInt;
            SlideTo:Integer;
          end;
var Wait:Word;
    Count:Integer;
    RPattern,ROrder,RRow:LongInt;
    BeepOut:Word;
    OrdN:Byte;
    Tempo:Byte;
    Orders:OrderType;
    Channels:Array[1..4] of Csat;
    Pattern:Array[1..99] of PPattern;
    PSample:Array[0..31] of Pointer;
    Hang:Array[0..1000] of LongInt;
    Sample:Array[0..31] of SampleType;
    Samp,PatN:Byte;

Procedure SetHz(C:Byte;NHz:LongInt);forward;
Procedure Init(C:Byte;NP:Pointer;NHz:LongInt;NLS,NLE:LongInt;NSize:LongInt;NCsatNo:Byte);
  begin
  With Channels[C] do
  begin
    P:=NP;
    LS:=NLS*Shift;
    LE:=(NLE+LS)*Shift;
    Pos.L:=0;
    Played:=False;
    SetHz(C,NHz);
    SlideTo:=NoSlide;
    NoLoop:=False;
  end;
  end;
Procedure Change(C:Byte;NP:Pointer;NHz:LongInt;NLS,NLE:LongInt;NSize:LongInt);
  begin
  With Channels[C] do
  begin
    P:=NP;
    LS:=NLS*Shift;
    LE:=(NLE+NLS)*Shift;
    Pos.L:=0;
    Played:=False;
    CsStart:=0;
    CsEnd:=NSize*Shift*2;
    SlideTo:=NoSlide;
    SetHz(C,NHz);
    NoLoop:=False;
  end;
  end;
Procedure SetHz(C:Byte;NHz:LongInt);
  begin
  With Channels[C] do
  begin
    Hz:=NHz;
    Step:=Round(Shift*Hz/PlayHz);
  end;
  end;
Procedure SetVol(C:Byte;NVol:Integer);
  begin
  With Channels[C] do
  begin
    Vol2:=NVol;
    If Vol2<0 then Vol:=0
              else If Vol2>64 then Vol:=64
                              else Vol:=Vol2;
  end;
  end;
Procedure SetPos(C:Byte;O:Word);
  begin
  With Channels[C] do
  begin
    Pos.L:=0;
    Pos.W:=O*256;
  end;
  end;
Procedure VolSlide(C:Byte;O:Word);
  begin
  With Channels[C] do
  begin
    If O<>0
    then begin
           If O>15 then SlideTo:=Vol2+(O div 16)*5
                   else SlideTo:=Vol2-O*5;
         end
    else SlideTo:=NoSlide;
  end;
  end;
Function Next(C:Byte):ShortInt;
  Var B:ShortInt;
      Poss:Longint;
  begin
  With Channels[C] do
  begin
    Inc(Pos.L,Step);
    If Pos.L>=CsEnd
    then begin
           If not Played
           then begin
                  Played:=True;
                  CsStart:=LS;
                  CsEnd:=LE;
                  Pos.L:=CsStart;
                  If LE-LS<4 then NoLoop:=True;
                end
           else Pos.L:=CsStart;
         end;
    Poss:=Pos.W;
    B:=TSampA(P)^[Poss];
    If NoLoop then B:=0;
    Next:=B;
  end;
  end;
Function GetNote(P,Ch,R:Byte):LongInt;
          Var A:LongInt;
          begin
               A:=Pattern[P]^[R,Ch].Note;
               A:=Hi(A)+(Lo(A) and 15)*256;
               GetNote:=A;
          end;
Function GetSamp(P,Ch,R:Byte):Byte;
          Var A,B:LongInt;
              Q:Byte;
          begin
               B:=Pattern[P]^[R,Ch].Command;
               B:=(B and 240) div 16;
               A:=Pattern[P]^[R,Ch].Note;
               A:=(Lo(A) and 16) div 16;
               Q:=B+A*16;
               GetSamp:=Q;
          end;
Function GetCommand(P,Ch,R:Byte):Byte;
          Var A:LongInt;
          begin
               A:=Pattern[P]^[R,Ch].Command;
               GetCommand:=A and 15;
          end;
Function GetOperand(P,Ch,R:Byte):Byte;
          Var A:LongInt;
          begin
               GetOperand:=Pattern[P]^[R,Ch].X;
          end;

Procedure SWait;
  begin
    Wait:=Round(1/CurSpeed*Tempo*1000);
  end;

Procedure NextRow;
  var OKIncRRow,NewSample:Boolean;
      B,S,C,O:Byte;
      W:Word;
  begin
    Count:=1;
    If RRow>64 then begin
                      RRow:=1;
                      Inc(ROrder);
                    end;
    If ROrder>OrdN then Stopped:=1;
    RPattern:=Orders[ROrder]+1;
    OKIncRRow:=True;
    For B:=1 to 4 do
    begin
      With Channels[B] do
      begin
        If SlideTo<>NoSlide then begin
                                   SetVol(B,SlideTo);
                                   SlideTo:=NoSlide;
                                 end;
      end;
      W:=GetNote(RPattern,B,RRow);
      S:=GetSamp(RPattern,B,RRow);
      C:=GetCommand(RPattern,B,RRow);
      O:=GetOperand(RPattern,B,RRow);
      If S=0 then begin
                    S:=Channels[B].SampNo;
                    NewSample:=False;
                  end
             else NewSample:=True;
      If (W<>0) then begin
                       {Channels[B].}Change(B,PSample[S],Hang[W],
                         Sample[S].LStart,Sample[S].LLength,Sample[S].Size);
                       If NewSample then {Channels[B].}SetVol(B,Sample[S].Vol);
                       Channels[B].SampNo:=S;
                     end;
      Case C of
        09:{Channels[B].}SetPos(B,O);
        10:{Channels[B].}VolSlide(B,O);
        11:begin
             ROrder:=O;
             RRow:=1;
             OKIncRRow:=False;
           end;
        12:{Channels[B].}SetVol(B,O);
        13:begin
             Inc(ROrder);
             RRow:=1;
             OKIncRRow:=False;
           end;
        15:begin
             Tempo:=O;
             SWait;
           end;
      end;
    end;
    If OKIncRRow then Inc(RRow);
  end;


Procedure Beep;Assembler;
  asm

  end;
{  Var a:byte;
      l:longint;
  begin
    l:=0;
    For a:=1 to 4 do l:=l+Next(A)*Channels[a].Vol;
    BeepOut:=l*ModVolumeMax div 4096+128;
  end;}

Procedure InitModFile;
  Var B:Byte;
      PP:PatternType;
      Q1:LongInt;
      QQ,Osz:LongInt;
      F:File;
      OrdBegin,PattBegin:Longint;
  begin
    Assign(F,'COUNTRY.MOD');
    Reset(F,1);
    Samp:=31;
    OrdBegin:=950;
    PattBegin:=1084;
    For B:=1 to 22 do Sample[0].Name[B]:=' ';
    Seek(F,20);
    For B:=1 to Samp do
    begin
      BlockRead(F,Sample[B],SizeOf(Sample[B]));
      With Sample[B] do
      begin
        Size:=Swap(Size);
        Vol:=Swap(Vol);
        LStart:=Swap(LStart);
        LLength:=Swap(LLength);
      end;
    end;

    Seek(F,OrdBegin);
    BlockRead(F,OrdN,1);
    Seek(F,OrdBegin+2);
    BlockRead(F,Orders,SizeOf(Orders));
    PatN:=0;
    For B:=1 to OrdN do
      If Orders[B]>PatN then PatN:=Orders[B];

    Seek(F,PattBegin);
    For B:=1 to PatN+1 do
    begin
      BlockRead(F,PP,SizeOf(PP));
      New(Pattern[B]);
      Pattern[B]^:=PP;
    end;

    Osz:=0;
    For B:=1 to Samp do Osz:=Osz+Sample[B].Size*2;
    Seek(F,FileSize(F)-Osz);

    For B:=1 to Samp do
    begin
      Q1:=Sample[B].Size*2;
      GetMem(PSample[B],Q1+1);
      BlockRead(F,PSample[B]^,Q1);
    end;

    For B:=1 to Samp do
    begin
      Q1:=Sample[B].Size*2;
      For QQ:=1 to Q1 do
        TSampA(PSample[B])^[QQ]:=(TSampA(PSample[B])^[QQ]+128)and 255-128;
    end;

    Close(F);

    For q1:=3 to 1000 do Hang[q1]:=Round((3557098.32/q1-0.91)*4);
  end;

Procedure DoneModFile;
  var B:Byte;
      Q1:Longint;
  begin
    For B:=1 to Samp do
    begin
      Q1:=Sample[B].Size*2;
      FreeMem(PSample[B],Q1+1);
    end;
    For B:=1 to PatN+1 do Dispose(Pattern[B]);
  end;

Procedure Play;
  Var B:Integer;
  begin
    Tempo:=6;
    ROrder:=1;
    RRow:=1;
    Count:=1;
    SWait;
    For B:=1 to 4 do {Channels[B].}Init(B,nil,0,0,0,0,B);
    Stopped:=0;
  end;

Function GetNextSound:Byte;
  begin
    GetNextSound:=0;
    If Stopped=1 then exit;
    If Count>Wait then NextRow
                  else Beep;
    if BeepOut>255 then BeepOut:=255;
    GetNextSound:=BeepOut;
    Inc(Count);
    if Stopped=1 then Play;
  end;
Function GetNextSound2:Byte;Assembler;
  asm
     mov  al,0
     cmp  Stopped,1
     je   @VEGE
     mov  cx,Wait
     cmp  Count,cx
     jg   @1
     call Beep
  @1:call NextRow
  @2:cmp  BeepOut,255
     jng  @3
     mov  BeepOut,255
  @3:inc  Count
     mov  al,BeepOut.BYTE
  @VEGE:
  end;
{  begin
    GetNextSound:=0;
    If Stopped=1 then exit;
    If Count>Wait then NextRow
                  else Beep;
    if BeepOut>255 then BeepOut:=255;
    GetNextSound:=BeepOut;
    Inc(Count);
    if Stopped=1 then Play;
  end;}
Procedure IncVolume;
  begin
    if ModVolumeMax<50 then inc(ModVolumeMax);
  end;
Procedure DecVolume;
  begin
    if ModVolumeMax>0 then dec(ModVolumeMax);
  end;
Procedure Mute;
  begin
    Stopped:=1-Stopped;
  end;
Procedure SetQuality(B:Byte);
  begin
    case B of
      HIGHQ:PlayHz:=25000;
      GOODQ:PlayHz:=22050;
      NORMALQ:PlayHz:=20000;
      LOWQ:PlayHz:=18000;
      LOWESTQ:PlayHz:=15000;
    end;
    MusicQuality:=B;
  end;
Procedure IncQuality;
  begin
    if MusicQuality<5 then SetQuality(MusicQuality+1);
  end;
Procedure DecQuality;
  begin
    if MusicQuality>1 then SetQuality(MusicQuality-1);
  end;
begin
  Stopped:=1;
end.