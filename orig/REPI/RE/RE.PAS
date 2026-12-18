uses Objects,Drivers,Views,Menus,Dialogs,App,stddlg,msgbox,dos,reunit,crt;
const wincount:integer=0;
      Nyitott:set of byte=[];
      OpenWindow:set of byte=[];
      all=0;
      Left=true;
      Right=False;
      cmMouseauto=100;
      cmDongolo=101;
      cmDenever=102;
      cmInsert=103;
      cmLeggomb=104;
      cmTamado=105;
      cmAbout=106;
      cmBalLo=107;
      cmJobbLo=108;
      cmFelLo=109;
      cmLeLo=110;
      cmTegla=111;
      cmSelect=112;
      cmASCII=113;
      cmVanASCII=114;
      setEdit=[cmCut,cmCopy,cmPaste,cmClear];
      setInsert=[cmDongolo,cmDenever,cmLeggomb,cmTamado,cmTegla,
                 cmBalLo,cmJobbLo,cmFelLo,cmLeLo,cmCloseAll];
      setWindow=[cmNext,cmPrev,cmClose,cmResize,cmZoom];
      hcMFile=1000;
      hcMFNew=1001;
      hcMFOpen=1002;
      hcMFSave=1003;
      hcMFSaveAs=1004;
      hcMFChDir=1005;
      hcMFDOSShell=1006;
      hcMFExit=1007;
      hcMEdit=1010;
      hcMEUndo=1011;
      hcMECut=1012;
      hcMECopy=1013;
      hcMEPaste=1014;
      hcMEDel=1015;
      hcMWindow=1019;
      hcMWCloseAll=1020;
      hcMWNext=1021;
      hcMWPrev=1022;
      hcMWClose=1023;
      hcMWResize=1024;
      hcMWZoom=1025;
      hcMWAbout=1026;
      hcMInsert=1030;
      hcMIDongolo=1031;
      hcMIDenever=1032;
      hcMILoAllas=1033;
      hcMILBal=1034;
      hcMILJobb=1035;
      hcMILFel=1036;
      hcMILLe=1037;
      hcMILeggomb=1038;
      hcMITamado=1039;
      hcMITegla=1040;
      hcMKeyBoard=1050;
      hcMKASCII=1051;
type DataTip=record
               Name:pathstr;
               Pos:longint;
               FSize:longint;
               Work,F:Filetip;
               Open,Save,ScreenSave:boolean;
               Screen:^ScreenTip;
               WCursor,WPosition:TPoint;
             end;
     PWindow=^TWindow;
     PEvent = ^TEvent;
     TMYapp=object(TApplication)
              constructor Init;
              destructor Done; virtual;
              procedure HandleEvent(var event:TEvent);virtual;
              procedure InitMenuBar;virtual;
              procedure InitStatusLine;virtual;
              procedure About;
              procedure NewWindow(WinTitle:string);
              procedure NewASCIIWin;
              procedure NewFile;
              procedure CD;
              function GetFName(Maszk,WinTitle,
                                InpLnTitle:string;Gomb:word):PathStr;
              procedure Load;
              procedure SaveAs;
              procedure LovAllBeilleszt;
            end;

     PPosition = ^TPosition;
     TPosition = object(TView)
                   Num:byte;
                   constructor init(var Bounds: TRect;Mnum:byte);
                   procedure draw;virtual;
                 end;
     PSave = ^TSave;
     TSave = object(TView)
               Num:byte;
               constructor init(Bounds: TRect;Mnum:byte);
               procedure draw;virtual;
             end;

     PDemoWindow=^TDemoWindow;
     TDemoWindow=object(TWindow)
                   MPosition:PPosition;
                   MSave:PSave;
                   constructor init(Bounds:TRect;WinTitle:String;
                                    WindowNo:Word);
                   function CloseWin:boolean;
                   destructor done;virtual;
                   function getnumber:word;
                   procedure HandleEvent(var event:TEvent);virtual;
                   procedure MakeInterior(Bounds:TRect);
                 end;
     PASCIIWindow=^TASCIIWindow;
     TASCIIWindow=object(TWindow)
                    procedure HandleEvent(var event:TEvent);virtual;
                    constructor init(Bounds:TRect);
                  end;

     PInterior=^TInterior;
     TInterior=object(TScroller)
                 constructor init(Var Bounds:TRect;AHScrollbar,
                                  AVScrollbar:Pscrollbar;MNum:byte);
                 procedure HandleEvent(var Event:TEvent);virtual;
                 procedure setstate(AState:Word;Enable:boolean);virtual;
                 Procedure SetCursor(MX,MY:integer);
                 Procedure Draw;virtual;
               end;
     PASCIIInt=^TASCIIInt;
     TASCIIInt=object(TScroller)
                 constructor init(Var Bounds:TRect;AHScrollbar,
                                  AVScrollbar:Pscrollbar);
                 function GetPalette:PPalette;virtual;
                 Procedure Draw;virtual;
               end;

     PTVStatusLine = ^TTVStatusLine;
     TTVStatusLine = object(TStatusLine)
                       function Hint(AHelpCtx: Word): String; virtual;
                     end;


     TClipboard = object
                    x1,y1,x2,y2:array[1..5] of integer;
                    Inited:boolean;
                    Selected:array [1..5] of boolean;
                    WNo:byte;
                    MFile:file of char;
                    procedure init;
                    procedure done;
                    procedure UjKijeloles(MX1,MY1,MX2,MY2:integer;MWNo:byte);
                    procedure KijelolesKi(MWNo:byte);
                    function VanKivagas:boolean;
                    function VanKijeloles(MWNo:byte):boolean;
                    Procedure SetHW(MX,MY:word);
                    procedure kiir(ch:char);
                    Procedure GetHW(var MX,MY:word);
                    function beolvas:char;
                    Procedure FEnd;
                    procedure copy;
                    Procedure SetNo(MWNo:byte);
                    Procedure SetXY(mx,my:integer;MWNo:byte);
                    function GetLoX:integer;
                    function GetHiX:integer;
                    function GetLoY:integer;
                    function GetHiY:integer;
                  end;

     TFiler=object
              Fnum:byte;
              procedure Init(PFName:pathstr;PFNum:byte);
              Procedure Done(PFnum:byte);
              procedure UjFile(Nev:pathstr);
              procedure SaveAs(PFNum:byte;OldName,NewName:String);
              procedure SaveWorkFile(PFNum:byte);
              procedure DelWorkFile(PFNum:byte);
              procedure ReadLine(Irany:boolean);
              procedure ReadScr(No:byte;NewPos:Longint);
              procedure WriteLine(MX:integer);
              procedure WriteScr(No:Byte;NewPos:Longint);
           end;
var Filer:TFiler;
    MClipboard:TClipboard;
    FileData:array[1..5] of DataTip;
    Myapp:TMyApp;
    SelectWin:Byte;
    FirstEvent:TEvent;

{************************************}
{************************************}
{************************************}

Procedure Megnyit(Var f:filetip);Forward;
Function NextWindow:byte;Forward;

{************************************}
{*******        TMyApp        *******}
{************************************}
constructor TMyApp.Init;
  Var i,j:byte;
  begin
    for i:=1 to 5 do with filedata[i] do
    begin
      Name:='';
      Pos:=0;
      Open:=false;
      WCursor.X:=0;
      WCursor.Y:=0;
      FSize:=0;
    end;
    MinWinSize.X:=24;
    TApplication.Init;
    DisableCommands(setEdit+[cmUndo,cmSave,cmSaveAs]+setInsert);
    MClipboard.Init;
    FirstEvent.What:=evCommand;
    FirstEvent.Command:=cmAbout;
    HandleEvent(FirstEvent);
  end;
procedure TMyApp.About;
  var d:pdialog;
      r:trect;
      c:word;
      p:pview;
  begin
    r.assign(20, 6,60,16);
    d:=new(pdialog,init(r,'NÇvjegy'));
    with d^ do
    begin
      r.assign(18,2,20,3);
      p:=new(pstatictext,init(r,'RE'));
      insert(p);
      r.assign(14,3,25,4);
      p:=new(pstatictext,init(r,'Repi Editor'));
      insert(p);
      r.assign(10,4,30,5);
      p:=new(pstatictext,init(r,'P†lyatervezî a REPI'));
      insert(p);
      r.assign(14,5,25,6);
      p:=new(pstatictext,init(r,'programhoz.'));
      insert(p);
      r.assign(14,7,24,9);
      p:=new(pbutton,init(r,'~OK~',cmok,bfdefault));
      insert(p);
    end;
    d^.options:=options+ofcentered;
    c:=desktop^.execview(d);
    dispose(d,done);
  end;
procedure TMyApp.NewWindow(WinTitle:string);
  var Window:PDemoWindow;
      R:TRect;
      WindowNo:byte;
      PWin:PView;
  begin
    PWin:=message(DeskTop,evBroadCast,cmSelect,@WinTitle);
    if PWin<>nil then begin
                        PWin^.Select;
                        exit;
                      end;
    inc(wincount);
    if ClipboardOn
    then if MClipboard.VanKivagas then EnableCommands([cmPaste]);
    EnableCommands(setInsert+[cmSave,cmSaveAs]);
    If wincount>=5 then DisableCommands([cmOpen,cmNew]);
    WindowNo:=NextWindow;
    R.Assign(0,0,81-WindowNo,24-WindowNo);
    R.Move(WindowNo-1,WindowNo-1);
    OpenWindow:=OpenWindow+[WindowNo];
    Filer.Init(WinTitle,WindowNo);
    Window:=New(PDemoWindow,init(r,Csonkol(WinTitle),WindowNo));
    window^.setstate(sfcursorvis,false);
    desktop^.Insert(Window);
  end;
procedure TMyApp.NewASCIIWin;
  var Window:PASCIIWindow;
      R:TRect;
      PWin:PView;
  begin
    PWin:=message(DeskTop,evBroadCast,cmVanASCII,nil);
    if PWin<>nil then begin
                        PWin^.Select;
                        exit;
                      end;
    R.Assign(0,0,80,22);
    R.Move(0,1);
    Window:=New(PASCIIWindow,init(r));
    desktop^.Insert(Window);
  end;
procedure TMyApp.CD;
  var d:PChDirDialog;
  begin
    d := New(PChDirDialog,Init(cdNormal,200));
    if ValidView(d) <> nil then
    begin
      DeskTop^.ExecView(d);
      Dispose(d, done);
    end;
  end;
function TMyApp.GetFName(Maszk,WinTitle,InpLnTitle:string;Gomb:word):PathStr;
  var d:PFileDialog;
      FileName:PathStr;
  begin
    GetFName:='';
    d := New(PFileDialog,Init(Maszk,WinTitle,InpLnTitle,Gomb,100));
    if ValidView(d) <> nil then
    begin
      if DeskTop^.ExecView(d) <> cmCancel then d^.GetFilename(Filename)
                                          else FileName:='';
      Dispose(d, done);
      GetFName:=FileName;
    end;
  end;
procedure TMyApp.load;
  var d:PFileDialog;
      FileName:PathStr;
  begin
    FileName:=GetFName('*.kep','BetîltÇs','A betîltendî ~F~ile neve',fdOpenButton);
    Nagyit(FileName);
    If FileName<>'' then begin
                           case filehiba(FileName) of
                             1:messagebox(#3'A megadott file'#13+
                                          #3+FileName+#13+
                                          #3'nem megnyithat¢ !',
                                          nil, mfError+mfokbutton);
                             3:messagebox(#3'A megadott file'#13+
                                          #3+FileName+#13+
                                          #3'nem olvashat¢ !',
                                          nil, mfError+mfokbutton);
                             4:messagebox(#3'A megadott file'#13+
                                          #3+FileName+#13+
                                          #3'nem °rhat¢ !',
                                          nil, mfError+mfokbutton);
                             5:messagebox(#3'File kezelÇsi hiba a'#13+
                                          #3+FileName+#13+
                                          #3'file-ban !',
                                          nil, mfError+mfokbutton);
                             else NewWindow(FileName);
                           end;
                         end;
  end;
procedure TMyApp.NewFile;
  var S:string;
  begin
    str(NewNum,S);
    if NewNum<10 then S:='0'+S;
    S:='ANONIM'+S+'.KEP';
    NewWindow(GetMDir+s);
    Inc(NewNum);
  end;
procedure TMyApp.SaveAs;
  var d:PFileDialog;
      FileName:PathStr;
      WName:Pathstr;
  begin
    FileName:=GetFName('*.KEP','MentÇs £j nÇven','~F~ile nÇv',fdOkButton);
    if Filename<>''
    then with FileData[SelectWin] do
         begin
           WName:=Name;
           system.delete(WName,system.pos('.',Wname),255);
           WName:=WName+'.TMP';
           Filer.SaveAs(SelectWin,WName,FileName);
           Name:=FileName;
           WName:=Name;
           system.delete(WName,system.pos('.',Wname),255);
           WName:=WName+'.TMP';
           close(work);
           Filer.DelWorkFile(SelectWin);
           masol(Name,WName,False);
           assign(Work,Wname);
           Megnyit(Work);
         end;
  end;
procedure TMyApp.LovAllBeilleszt;
  var d:pdialog;
      r:trect;
      c:word;
      p:pview;
  begin
    r.assign(5,2,45,13);
    d:=new(pdialog,init(r,'Lîvì†ll†s beillesztÇse'));
    with d^ do
    begin
      r.assign( 5, 8,18,10);
      p:=new(pbutton,init(r,'~B~eilleszt ',cmOK,bfDefault));
      insert(p);
      r.assign(23,8,33,10);
      p:=new(pbutton,init(r,'MÇgsem ',cmCancel,bfNormal));
      insert(p);
      r.assign(3,3,37,7);
      p := new(pradiobuttons,init(r,
               newsitem('Balra',
               newsitem('Jobbra',
               newsitem('Fel',
               newsitem('Le',
               nil))))
               ));
      insert(p);
      r.assign(3,2,18,3);
      insert(new(plabel,init(r,'A lîvÇs ~i~r†nya',p)));
    end;
    d^.options:=options+ofcentered;
    c:=desktop^.execview(d);
    dispose(d,done);
  end;
procedure TMyApp.InitMenuBar;
var R: TRect;
begin
  GetExtent(R);
  R.B.Y := R.A.Y + 1;
  MenuBar := New(PMenuBar, Init(R, NewMenu(
    NewSubMenu('F~i~le', hcMFile, NewMenu(
      NewItem('§~j~', '', kbNoKey, cmNew, hcMFNew,
      NewItem('M~e~gnyit...', 'F3', kbF3, cmOpen, hcMFOpen,
      NewItem('~M~ent', 'F2', kbF2, cmSave, hcMFSave,
      NewItem('Men~t~ £j nÇven...', '', kbNoKey, cmSaveAs, hcMFSaveAs,
      NewLine(
      NewItem('~K~înyvt†rv†lt†s...', '', kbNoKey, cmChDir, hcMFChDir,
      NewItem('DOS Shell', '', kbNoKey, cmDOSShell, hcMFDOSShell,
      NewItem('~V~Çge', 'Alt+X', kbAltX, cmQuit, hcMFExit,
      nil))))))))),
    NewSubMenu('~S~zerkeszt', hcMEdit, NewMenu(
      NewItem('~V~isszavon', 'Alt+BkSp', kbAltBack, cmUndo, hcMEUndo,
      NewLine(
      NewItem('~K~iv†g','Shift+Del',kbShiftDel, cmCut, hcMECut,
      Newitem('~M~†sol', 'Ctrl+Ins', kbCtrlIns, cmCopy, hcMECopy,
      NewItem('~B~eilleszt', 'Shift+Ins', kbShiftIns, cmPaste, hcMEPaste,
      NewItem('~T~îrîl', 'Ctrl+Del', kbCtrlDel, cmClear, hcMEDel,
      nil))))))),
    NewSubMenu('Beillesz~t~', hcMInsert, NewMenu(
      NewItem('~D~îngîlì', 'Alt+D', kbAltD, cmDongolo, hcMIDongolo,
      NewItem('De~n~evÇr','Alt+N',kbAltN, cmDenever, hcMIDenever,
      NewItem('LÇ~g~gîmb', 'Alt+G', kbAltG, cmLeggomb, hcMILeggomb,
      NewSubMenu('~L~îvì†ll†s', hcMILoallas, NewMenu(
        NewItem('~B~alra', 'Alt+B', kbAltB, cmBalLo, hcMILBal,
        NewItem('~J~obbra','Alt+J',kbAltJ, cmJobbLo, hcMILJobb,
        NewItem('~F~el', 'Alt+F', kbAltF, cmFelLo, hcMILFel,
        NewItem('~L~e', 'Alt+L', kbAltL, cmLeLo, hcMILLe,
        nil))))),
      NewItem('~E~llensÇges repÅlì', 'Alt+E', kbAltE, cmTamado, hcMITamado,
      NewItem('~T~Çgla', 'Shift+Tab', kbShiftTab, cmTegla, hcMITegla,
      nil))))))),
    NewSubMenu('Billentyñzet', hcMKeyBoard, NewMenu(
      NewItem('~A~SCII', '        ', kbNoKey, cmASCII, hcMKASCII,
      nil)),
    NewSubMenu('~A~blak', hcMWindow, NewMenu(
      NewItem('Mindent bez†r', '', kbNoKey, cmCloseAll, hcMWCloseAll,
      NewItem('LÇpcsìzetes', '', kbNoKey, cmCascade, hcMWCloseAll,
      NewItem('Mozaik', '', kbNoKey, cmTile, hcMWCloseAll,
      NewLine(
      NewItem('~K~îvetkezì', 'F6', kbF6, cmNext, hcMWNext,
      NewItem('~E~lìzì', 'Shift+F6', kbShiftF6, cmPrev, hcMWPrev,
      NewItem('~B~ez†r', 'Alt+F3', kbAltF3, cmClose, hcMWClose,
      NewItem('~M~ozgat/ètmÇretez', 'Ctrl+F5', kbCtrlF5, cmResize, hcMWResize,
      NewItem('~T~eljesmÇret', 'F5', kbF5, cmZoom, hcMWZoom,
      NewLine(
      NewItem('NÇvjegy', '', kbNoKey, cmAbout, hcMWAbout,
      nil)))))))))))),
    nil))
  ))))));
end;
procedure TMyApp.InitStatusLine;
  var R:TRect;
  begin
    GetExtent(R);
    R.A.Y:=R.B.Y-1;
    StatusLine := New(PTVStatusLine, Init(R,
      NewStatusDef(hcDragging, hcDragging,
        NewStatusKey('~'#24#25#26#27'~ Mozgat', kbNoKey, cmError,
        NewStatusKey('~Shift+'#24#25#26#27'~ ètmÇretez', kbNoKey, cmError,
        NewStatusKey('~Enter~ Elfogad', kbNoKey, cmError,
        NewStatusKey('~Esc~ Elvet' , kbNoKey, cmError,
        nil)))),
      NewStatusDef(hcMFile, hcMFExit,
        NewStatusKey('~Alt+X~ VÇge', kbAltX, cmQuit,
        nil),
      NewStatusDef(hcMEdit, hcMEDel,
        NewStatusKey('~V~isszavon Alt+BkSp', kbAltBack, cmUndo,
        nil),
      NewStatusDef(hcMILoallas, hcMILLe,
        NewStatusKey('Lîvì†ll†s beillesztÇse', kbNoKey, cmError,
        nil),
      NewStatusDef(hcMInsert, hcMITegla,
        NewStatusKey('Mozg¢ objektum beillesztÇse', kbNoKey, cmError,
        nil),
      NewStatusDef(hcMWindow, hcMWAbout,
        NewStatusKey('~K~îvetkezî F6', kbF6, cmNext,
        nil),
      NewStatusDef(0,$FFFF,
        NewStatusKey('',kbF10,cmMenu,
        NewStatusKey('~F2~ Ment',kbF2,cmSave,
        NewStatusKey('~F3~ Megnyit',kbF3,cmOpen,
        NewStatusKey('~Alt+X~ VÇge',kbAltX,cmQuit,
        nil)))),nil)))))))));
  end;
destructor TMyApp.Done;
  begin
    TApplication.Done;
    MClipboard.done;
  end;
procedure TMyApp.HandleEvent(var event:TEvent);
  var R:TRect;
      MEvent:TEvent;
      i:byte;
      p:PView;
  begin
    if Event.What=evCommand then
    case Event.command of
      cmClose:message(DeskTop,evBroadCast,cmClose,nil);
      cmQuit,
      cmCloseAll:While message(DeskTop,evBroadCast,cmQuit,nil)<>nil do ;
      cmCascade:cascade;
      cmTile:Tile;
    end;
    TApplication.HandleEvent(event);
    MClipBoard.SetNo(SelectWin);
    if Event.What=EvCommand
    then begin
           case Event.Command of
             cmDOSShell:DOSShell;
             cmCopy:MClipboard.Copy;
             cmOpen:Load;
             cmSaveAs:begin
                        SaveAs;
                        exit;
                      end;
             cmChDir:begin
                       CD;
                       exit;
                     end;
             cmSave:Filer.SaveWorkFile(SelectWin);
             cmNew:NewFile;
             cmASCII:NewASCIIWin;
             cmAbout:About;
             else exit;
           end;
           ClearEvent(event);
         end;
  end;

{************************************}
{*******     TDemoWindow      *******}
{************************************}
constructor TDemoWindow.Init(Bounds:Trect;WinTitle:string;WindowNo:Word);
  var R:Trect;
  begin
    TWindow.init(Bounds,WinTitle,WindowNo);
    getbounds(R);
    FileData[WindowNo].WPosition:=R.A;
    GetExtent(Bounds);
    Bounds.Grow(-1,-1);
    MakeInterior(Bounds);
    options:=options or ofTileable;
  end;
destructor TDemoWindow.done;
  begin
    dispose(MPosition,Done);
    dispose(MSave,Done);
    TWindow.Done;
  end;
function TDemoWindow.CloseWin:boolean;
  begin
    CloseWin:=false;
    if not FileData[SelectWin].Save then
    case messagebox(#3+Csonkol(FileData[SelectWin].Name)+#13+
                    #3'A file m¢dos°tva lett az elìzì mentÇs ¢ta !'#13+
                    #3'Mentsem ?',
                    nil, mfInformation+mfYesbutton+mfNobutton+mfCancelbutton)
         of
      11:exit;
      12:Filer.SaveWorkFile(SelectWin);
      13:;
    end;
    CloseWin:=true;
    OpenWindow:=OpenWindow-[SelectWin];
    if WinCount=5 then EnableCommands([cmOpen,cmNew]);
    if OpenWindow=[] then DisableCommands(setEdit+[cmUndo,cmSave,cmSaveAs]+setInsert+SetWindow);
    Dec(WinCount);
    Filer.Done(SelectWin);
  end;
procedure TDemoWindow.HandleEvent(var event:TEvent);
  var R:Trect;
      ch:char;
  begin
    SelectWin:=GetNumber;
    if Csonkol(Title^)<>csonkol(filedata[selectwin].name)
    then begin
           Title^:=csonkol(filedata[selectwin].name);
           Frame^.drawView;
         end;
    if event.what=evMouseAuto
    then begin
           message(owner,evBroadcast,cmMouseAuto,@event);
           exit;
         end;
    TWindow.HandleEvent(event);
    getbounds(R);
    if Event.What=evBroadCast then
    Case Event.Command of
      cmClose:begin
                CloseWin;
                ClearEvent(Event);
              end;
      cmQuit:begin
                CloseWin;
                Close;
                ClearEvent(Event);
              end;
      cmSelect:if FileData[GetNumber].Name=PString(Event.InfoPtr)^ then
                 clearevent(event);
    end;
    if event.what=evcommand then
    begin
      case event.command of
        cmUndo:begin
                 message(owner,evBroadCast,cmUndo,nil);
                 exit;
               end;
        cmPaste:begin
                  message(owner,evBroadCast,cmPaste,nil);
                  exit;
                end;
        cmCut:begin
                message(owner,evBroadCast,cmCut,nil);
                exit;
              end;
        cmClear:begin
                  message(owner,evBroadCast,cmClear,nil);
                  exit;
                end;
        cmTegla:begin
                  message(owner,evBroadCast,cmTegla,nil);
                  exit;
                end;
        cmDongolo:ch:='Ó';
        cmDenever:ch:='Ô';
        cmLeggomb:ch:='µ';
        cmTamado:ch:='‘';
        cmBalLo:ch:='˜';
        cmJobbLo:ch:='ˆ';
        cmFelLo:ch:='ı';
        cmLeLo:ch:='Ù';
      end;
      if event.Command in setInsert
      then begin
             message(owner,evBroadCast,cmInsert,@ch);
             exit;
           end;
    end;
    getbounds(R);
    FileData[SelectWin].WPosition:=R.A;
    Mposition^.drawView;
    MSave^.drawView;
  end;
function TDemoWindow.getnumber:word;
  begin
    GetNumber:=Number;
  end;
procedure TDemoWindow.MakeInterior(Bounds:TRect);
  var HScrollbar,VScrollbar:PScrollbar;
      Interior:PInterior;
      R:TRect;
  Begin
    VScrollbar:=StandardScrollBar(sbVertical);
    HScrollbar:=StandardScrollbar(sbHorizontal);
    Interior:=New(PInterior,Init(Bounds,HScrollbar,VScrollbar,Number));
    Insert(Interior);
    MSave:=new(PSave,init(Bounds,Number));
    insert(MSave);
    Mposition:=new(Pposition,init(Bounds,Number));
    insert(Mposition);
  end;


{************************************}
{*******    TASCIIWindow      *******}
{************************************}
constructor TASCIIWindow.init(Bounds:TRect);
  var Interior:PASCIIInt;
      HScrollbar,VScrollbar:PScrollbar;
  begin
    TWindow.init(Bounds,'ASCII k¢dt†bla',wnNoNumber);
    GetExtent(Bounds);
    Bounds.Grow(-1,-1);
    options:=options or ofTileable;
    VScrollbar:=StandardScrollBar(sbVertical);
    HScrollbar:=StandardScrollbar(sbHorizontal);
    Interior:=New(PASCIIInt,Init(Bounds,HScrollbar,VScrollbar));
{    Interior:=New(PASCIIInt,Init(Bounds));}
    Insert(Interior);
  end;
procedure TASCIIWindow.HandleEvent(var event:TEvent);
  var R:Trect;
      ch:char;
  begin
    TWindow.HandleEvent(event);
    if Event.What=evBroadCast then
    Case Event.Command of
      cmClose:ClearEvent(Event);
      cmQuit:begin
                Close;
                ClearEvent(Event);
              end;
      cmVanASCII:ClearEvent(Event);
    end;
  end;

{************************************}
{*******      TPosition       *******}
{************************************}
constructor TPosition.init(var Bounds: TRect;MNum:byte);
  begin
    Bounds.grow(1,1);
    Bounds.A.Y:=Bounds.B.Y-1;
    inc(Bounds.A.X,6);
    Bounds.B.X:=Bounds.A.X+5;
    TView.Init(Bounds);
    GrowMode:=gfGrowHiY+gfGrowLoY;
    dragmode:=dmLimitAll;
    Num:=MNum;
  end;
procedure TPosition.draw;
  var col:word;
      B:TDrawBuffer;
      s,s2:string;
      Siz:Integer;
  begin
    s2:='ÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕÕ';
    if state and sfActive<>0
    then col:=$02
    else col:=$01;
    With FileData[Num].WCursor do s:=' '+GetStr(X+1)+':'+GetStr(Y+1)+' ';
    Siz:=Size.X-Length(s);
    if Siz<0
    then begin
           size.X:=length(s);
           WriteStr(0,0,S,col);
         end;
    if Siz>0
    Then begin
           WriteStr(0,0,S+s2,col);
           size.x:=length(s);
         end;
    if Siz=0
    then WriteStr(0,0,S,col);
  end;

{*********************************}
{*******      TSave        *******}
{*********************************}
constructor TSave.init(Bounds: TRect;MNum:byte);
  begin
    Bounds.grow(1,1);
    Bounds.A.Y:=Bounds.B.Y-1;
    inc(Bounds.A.X,2);
    Bounds.B.X:=Bounds.A.X+1;
    TView.Init(Bounds);
    GrowMode:=gfGrowHiY+gfGrowLoY;
    dragmode:=dmLimitAll;
    Num:=MNum;
  end;
procedure TSave.draw;
  var col:word;
      B:TDrawBuffer;
      ch:char;
  begin
    if state and sfActive<>0
    then begin
           col:=getcolor($02);
           ch:='Õ';
         end
    else begin
           col:=getcolor($01);
           ch:='ƒ';
         end;
    If not FileData[num].Save
    Then begin
           if size.X<>1 then Size.X:=1;
           movestr(B,#15,col);
           WriteLine(0,0,5,1,B);
         end
    Else begin
           if size.X=1
           then begin
                  movestr(B,ch,col);
                  WriteLine(0,0,5,1,B);
                end;
           Size.X:=1;
         end;
  end;


{************************************}
{*******      TInterior       *******}
{************************************}
constructor TInterior.init(Var Bounds:TRect;
                           AHScrollbar,AVScrollbar:Pscrollbar;MNum:byte);
  var R:Trect;
  begin
    TScroller.Init(Bounds,AHScrollbar,AVScrollbar);
    GrowMode:=gfGrowHix+gfGrowHiy;
    SetLimit(FileData[SelectWin].FSize,21);
    HScrollbar^.getbounds(R);
    inc(R.A.X,15);
    HScrollbar^.Changebounds(R);
  end;
procedure TInterior.HandleEvent(var Event:TEvent);
  var i,j,rx,ry:integer;
       R:Trect;
      MDraw:boolean;
      Shift,ShiftBef:boolean;
      MEvent:tEvent;
      ch:char;
  procedure ugrik;
    begin
      if cursor.x<0 then HScrollBar^.SetValue(delta.X+cursor.x);
      if cursor.x>Size.X-1 then HScrollBar^.SetValue(delta.X+(cursor.x-(Size.X-1)));
      if cursor.Y<0 then VScrollBar^.SetValue(delta.Y+cursor.Y);
      if cursor.Y>Size.Y-1 then VScrollBar^.SetValue(delta.Y+(cursor.Y-(Size.Y-1)));
    end;
  procedure BJLeptet(irany:boolean);
    begin
      ugrik;
      if irany=bal
      then begin
             if cursor.X=0
             then begin
                    if Delta.X>0
                    then begin
                           HScrollBar^.SetValue(delta.X-1);
                           SetCursor(Cursor.X-1,Cursor.Y);
                         end;
                  end
             else SetCursor(Cursor.X-1,Cursor.Y);
           end
      else begin
             if cursor.X=size.X-1
             then begin
                    if delta.X+size.X<limit.X
                    then begin
                           HScrollBar^.SetValue(delta.X+1);
                           SetCursor(Cursor.X+1,Cursor.Y);
                         end;
                  end
             else SetCursor(Cursor.X+1,Cursor.Y);
           end;
    end;
  procedure FLLeptet(irany:boolean);
    begin
      ugrik;
      if irany=Fel
      then begin
             if cursor.Y=0
             then begin
                    if Delta.Y>0
                    then begin
                           VScrollBar^.SetValue(delta.Y-1);
                           SetCursor(Cursor.X,Cursor.Y-1);
                         end;
                  end
             else SetCursor(Cursor.X,Cursor.Y-1);
           end
      else begin
             if cursor.Y=size.Y-1
             then begin
                    if delta.Y+size.Y<limit.Y
                    then begin
                           VScrollBar^.SetValue(delta.Y+1);
                           SetCursor(Cursor.X,Cursor.Y+1);
                         end;
                  end
             else SetCursor(Cursor.X,Cursor.Y+1);
           end;
    end;
  procedure del;
    var x,y,x2:integer;
    begin
      with FileData[SelectWin] do
      begin
        for y:=MClipboard.GetLoY to MClipboard.GetHiY do
          for x:=MClipboard.GetLoX to MClipboard.GetHiX do
            begin
              for x2:=MClipboard.GetLoX to size.X do
                Screen^[Y,x2-1+1]:=Screen^[Y,x2+1];
              Screen^[Y,Size.X]:=' ';
            end;
      end;
      Mdraw:=true;
      EnableCommands([cmUndo]);
      FileData[selectWin].save:=false;
    end;
  procedure paste;
    var sizeX,sizeY:word;
        x,y,x2:integer;
    begin
      MClipboard.GetHW(SizeX,SizeY);
      MClipboard.UjKijeloles(Cursor.X+1,Cursor.Y+1,Cursor.X+SizeX,Cursor.Y+SizeY,SelectWin);
      if not inser then del;
      if SizeY>Size.Y-cursor.Y then SizeY:=Size.Y-cursor.Y;
      for y:=1 to SizeY do
        for x:=1 to SizeX do
          with FileData[SelectWin] do
          begin
            for x2:=size.X downto cursor.x+1 do
              Screen^[cursor.Y+Y+Delta.Y,x2]:=Screen^[cursor.Y+Y+Delta.Y,x2-1];
            Screen^[cursor.Y+Y+Delta.Y,cursor.x+1]:=MClipboard.beolvas;
          end;
      MClipboard.FEnd;
      MDraw:=True;
      ShiftBef:=False;
      EnableCommands([cmUndo]);
      FileData[selectWin].save:=false;
    end;
  procedure cut;
    begin
      MClipboard.Copy;
      Del;
      Shift:=false;
    end;


  begin
    Shift:=ShiftDown;
    ShiftBef:=True;
    rx:=cursor.x;ry:=cursor.y;
    TScroller.HandleEvent(Event);
    MDraw:=false;
    case Event.What of
      evBroadCast:case Event.Command of
                    cmUndo:begin
                             Filer.ReadScr(SelectWin,FileData[SelectWin].Pos);
                             MDraw:=true;
                           end;
                    cmPaste:Paste;
                    cmClear:Del;
                    cmCut:Cut;
                    cmInsert:begin
                               ch:=PChar(Event.infoptr)^;
                               with FileData[SelectWin] do
                                 Screen^[cursor.Y+1+Delta.Y,cursor.x+1]:=ch;
                               MDraw:=True;
                               Shift:=False;
                               EnableCommands([cmUndo]);
                               FileData[selectWin].save:=false;
                             end;
                    cmTegla:with FileData[SelectWin] do
                            begin
                              for j:=1 to 3 do
                              begin
                                if inser then for i:=size.X downto cursor.x+1 do
                                                Screen^[cursor.Y+1+Delta.Y,i]:=Screen^[cursor.Y+1+Delta.Y,i-1];
                                Screen^[cursor.Y+1+Delta.Y,cursor.x+1]:='¡';
                                BJLeptet(Jobb);
                              end;
                              if inser then for i:=size.X downto cursor.x+1 do
                                              Screen^[cursor.Y+1+Delta.Y,i]:=Screen^[cursor.Y+1+Delta.Y,i-1];
                              Screen^[cursor.Y+1+Delta.Y,cursor.x+1]:='≈';
                              BJLeptet(Jobb);
                              MDraw:=True;
                              Shift:=False;
                              EnableCommands([cmUndo]);
                              FileData[selectWin].save:=false;
                            end;
                    cmMouseAuto:begin
                                  Shift:=True;
                                  MEvent:=PEvent(Event.infoptr)^;
                                  with MEvent do
                                  if Double
                                  then begin
                                    ShiftBef:=False;
                                  end
                                  else if buttons=mbFoButton
                                       then with FileData[SelectWin].WPosition do
                                            begin
                                              if Where.X-X-1<0
                                              then begin
                                                     SetCursor(0,Cursor.Y);
                                                     BJLeptet(Bal);
                                                   end
                                              else if Where.X-X-1>Size.X-1
                                                   then begin
                                                          SetCursor(Size.X-1,Cursor.Y);
                                                          BJLeptet(Jobb);
                                                        end
                                                   else SetCursor(Where.X-X-1,Cursor.Y);
                                              if Where.Y-Y-2<0
                                              then begin
                                                     SetCursor(Cursor.X,0);
                                                     FLLeptet(Fel);
                                                   end
                                              else if Where.Y-Y-2>Size.Y-1
                                                   then begin
                                                          SetCursor(Cursor.X,Size.Y-1);
                                                          FLLeptet(Le);
                                                        end
                                                   else SetCursor(Cursor.X,Where.Y-Y-2);
                                            end
                                       else ShiftBef:=False;
                                  clearevent(Event);
                                end;
                    else exit;
                  end;
      evKeyDown:begin
                  Ugrik;
                  if Event.CharCode=#0
                  then case Event.KeyCode of
                         kbUp:FLLeptet(Fel);
                         kbDown:FLLeptet(Le);
                         kbLeft:BJLeptet(Bal);
                         kbRight:BJLeptet(Jobb);
                         kbCtrlLeft:begin
                                      i:=Cursor.X;
                                      j:=Cursor.Y;
                                      if Delta.X>0
                                      then HScrollBar^.SetValue(delta.X-1);
                                      SetCursor(i,j);
                                    end;
                         kbCtrlRight:begin
                                       i:=Cursor.X;
                                       j:=Cursor.Y;
                                       if delta.X+size.X<limit.X
                                       then HScrollBar^.SetValue(delta.X+1);
                                       SetCursor(i,j);
                                     end;
                         kbHome:begin
                                  if ElsoPos(FileData[SelectWin].Screen^[cursor.Y+1+Delta.Y])-1>=cursor.X
                                  then setcursor(0,cursor.Y)
                                  else setcursor(ElsoPos(FileData[SelectWin].Screen^[cursor.Y+1+Delta.Y])-1,
                                                 cursor.Y);
                                  if Cursor.X<0 then SetCursor(0,Cursor.Y);
                                end;
                         kbEnd:begin
                                 if UtolsoPos(copy(FileData[SelectWin].Screen^[cursor.Y+1+Delta.Y],1,size.X))<=cursor.X
                                 then setcursor(Size.X-1,cursor.Y)
                                 else setcursor(UtolsoPos(copy(FileData[SelectWin].Screen^[cursor.Y+1+Delta.Y],1,size.X)),
                                                cursor.Y);
                                 if Cursor.X>Size.X-1 then setcursor(Size.X-1,cursor.Y);
                               end;
                         kbCtrlPgUp:begin
                                      i:=Cursor.X;
                                      j:=Cursor.Y;
                                      if Delta.X=0 then i:=0;
                                      if Delta.X>Size.X-1
                                      then HScrollBar^.SetValue(delta.X-(Size.X-1))
                                      else HScrollBar^.SetValue(0);
                                      SetCursor(i,j);
                                      Shift:=False;
                                    end;
                         kbCtrlPgDn:begin
                                      i:=Cursor.X;
                                      j:=Cursor.Y;
                                      if delta.X<limit.X-Size.X
                                      then HScrollBar^.SetValue(delta.X+(Size.X-1))
                                      else i:=size.x-1;
                                      SetCursor(i,j);
                                      Shift:=False;
                                    end;
                         kbCtrlHome:begin
                                      HScrollBar^.SetValue(0);
                                      SetCursor(0,0);
                                      Shift:=False;
                                    end;
                         kbCtrlEnd:begin
                                     HScrollBar^.SetValue(limit.X-Size.X);
                                     SetCursor(Size.x-1,Size.Y-1);
                                     Shift:=False;
                                   end;
                         kbPgUp:if Delta.Y=0
                                then setcursor(Cursor.X,0)
                                else begin
                                       i:=Cursor.X;
                                       j:=Cursor.Y;
                                       VScrollBar^.SetValue(delta.Y-(size.Y-1));
                                       SetCursor(i,j);
                                     end;
                         kbPgDn:if delta.Y+size.Y>=limit.Y
                                then setcursor(Cursor.X,Size.Y-1)
                                else begin
                                       i:=Cursor.X;
                                       j:=Cursor.Y;
                                       VScrollBar^.SetValue(delta.Y+(size.Y-1));
                                       SetCursor(i,j);
                                     end;
                         kbIns:Begin
                                 inser:=not inser;
                                 setstate(sfCursorIns,not inser);
                                 ShiftBef:=False;
                               end;
                         kbDel:with FileData[SelectWin] do
                               begin
                                 for i:=cursor.x+1 to size.X do
                                   Screen^[cursor.Y+1+Delta.Y,i-1+1]:=Screen^[cursor.Y+1+Delta.Y,i+1];
                                 Screen^[cursor.Y+1+Delta.Y,Size.X]:=' ';
                                 MDraw:=True;
                                 Shift:=False;
                                 EnableCommands([cmUndo]);
                                 FileData[selectWin].save:=false;
                               end;
                         else exit;
                       end
                  else case Event.CharCode of
                         #13:begin
                               FLLeptet(Le);
                               if autoindent
                               then setcursor(ElsoPos(FileData[SelectWin].Screen^[cursor.Y+1+Delta.Y])-1,
                                              cursor.Y)
                               else setcursor(0,cursor.Y);
                               if cursor.x<0 then setcursor(0,cursor.Y);
                             end;
                         #27:ShiftBef:=False;
                         #9:with FileData[SelectWin] do
                            for j:=1 to TabSize do
                            begin
                              if inser then for i:=size.X downto cursor.x+1 do
                                                Screen^[cursor.Y+1+Delta.Y,i]:=Screen^[cursor.Y+1+Delta.Y,i-1];
                              Screen^[cursor.Y+1+Delta.Y,cursor.x+1]:=' ';
                              BJLeptet(Jobb);
                              MDraw:=True;
                              Shift:=False;
                              EnableCommands([cmUndo]);
                              FileData[selectWin].save:=false;
                            end;
                         #8:with FileData[SelectWin] do
                            begin
                              BJLeptet(Bal);
                              for i:=cursor.x+2 to size.X do
                                Screen^[cursor.Y+1+Delta.Y,i-1]:=Screen^[cursor.Y+1+Delta.Y,i];
                              Screen^[cursor.Y+1+Delta.Y,Size.X]:=' ';
                              MDraw:=True;
                              Shift:=False;
                              EnableCommands([cmUndo]);
                              FileData[selectWin].save:=false;
                            end;
                         else with FileData[SelectWin] do
                              begin
                                if inser then for i:=size.X downto cursor.x+1 do
                                                Screen^[cursor.Y+1+Delta.Y,i]:=Screen^[cursor.Y+1+Delta.Y,i-1];
                                Screen^[cursor.Y+1+Delta.Y,cursor.x+1]:=event.charcode;
                                BJLeptet(Jobb);
                                MDraw:=True;
                                Shift:=False;
                                EnableCommands([cmUndo]);
                                FileData[selectWin].save:=false;
                              end;
                       end;
                end;
      evMouseDown:with Event do
                  if Double
                  then begin
                         ShiftBef:=False;
                       end
                  else if buttons=mbFoButton
                       then with FileData[SelectWin].WPosition do
                              SetCursor(Where.X-X-1,Where.Y-Y-2)
                       else ShiftBef:=False;
      else exit;
    end;
    if (ShiftBef)
    then begin
           MClipBoard.SetNo(SelectWin);
           if shift
           then if (MClipboard.VanKijeloles(SelectWin))
                then MClipboard.SetXY(Cursor.X+1,Cursor.Y+Delta.Y+1,SelectWin)
                else MClipboard.UjKijeloles(RX+1,RY+Delta.Y+1,
                                            Cursor.X+1,Cursor.Y+Delta.Y+1,SelectWin)
           else MClipboard.KijelolesKi(SelectWin);
           Mdraw:=true;
         end;
    if MDraw then DrawView;
    ClearEvent(Event);
  end;
Procedure Tinterior.SetCursor(MX,MY:integer);
  begin
    TScroller.SetCursor(MX,MY);
    with FileData[SelectWin].WCursor do begin
                                          X:=Delta.X+MX;
                                          y:=Delta.Y+MY;
                                        end;
  end;
Procedure Tinterior.Draw;
  var Color:byte;
      X,Y,I:integer;
      B:TDrawBuffer;
      Event:TEvent;
  begin
    MClipBoard.SetNo(SelectWin);
    with FileData[SelectWin] do
    begin
      if delta.x<>Pos
      then begin
             Filer.readscr(SelectWin,Delta.X);
           end;
      for y:=0 to Size.y-1 do
        if (not MClipBoard.VanKijeloles(SelectWin)) or
           (Y+Delta.Y+1<MClipBoard.GetLoY) or
           (Y+Delta.Y+1>MClipBoard.GetHiY)
        then WriteStr(0,Y,Screen^[Y+Delta.Y+1],$01);
      if MClipBoard.VanKijeloles(SelectWin)
      then begin
             for Y:=MClipBoard.GetLoY to MClipBoard.GetHiY do
               for X:=1 to size.X do
                 if (X<MClipBoard.GetLoX) or
                    (X>MClipBoard.GetHiX)
                 then WriteChar(X-1,Y-Delta.Y-1,Screen^[Y,X],$01,1)
                 else WriteChar(X-1,Y-Delta.Y-1,Screen^[Y,X],$02,1);
           end;
      If MindenLathato then
      for Y:=1 to Size.Y do
        for X:=1 to Size.X do
          case Screen^[Y,X] of
           'Ó':case random(2) of
                 0:if (Y<Size.Y) and (X<Size.X-1) and (X>2)
                   then WriteStr(X-3,Y-Delta.Y,'Œœ–—Ï',$01);
                 1:if Y<Size.Y-1
                   then begin
                          if (X<Size.X-1) and (X>2)
                          then
                          begin
                            WriteChar(X-1,Y-Delta.Y,'Ì',$01,1);
                            WriteStr(X-3,Y-Delta.Y+1,'Œœ–—Ï',$01);
                          end;
                        end
                   else if (Y<Size.Y) and (X<Size.X-1) and (X>2)
                        then WriteStr(X-3,Y-Delta.Y,'Œœ–—Ï',$01);
               end;
           'Ô':case random(2) of
                 0:if (Y>1) and (X<Size.X) and (X>1) then
                   begin
                     WriteChar(X-2,Y-Delta.Y-2,'',$01,1);
                     WriteChar(X,Y-Delta.Y-2,'Ò',$01,1);
                   end;
                 1:if (X<Size.X) and (X>1) then
                   begin
                     WriteChar(X-2,Y-Delta.Y-1,'Ú',$01,1);
                     WriteChar(X,Y-Delta.Y-1,'Û',$01,1);
                   end;
               end;
           'µ':if (Y>1) and (Y<Size.Y-2) and (X<Size.X-4) then
               begin
                 WriteStr(X-1,Y-Delta.Y-2,'æΩπ∏∑∂',$01);
                 WriteStr(X-1,Y-Delta.Y-1,'µáØØÆ™',$01);
                 WriteStr(X-1,Y-Delta.Y,'©¶•üûò',$01);
                 WriteStr(X,Y-Delta.Y+1,'ïéåã',$01);
                 WriteStr(X+1,Y-Delta.Y+2,'äâ',$01);
               end;
           '‘':if x<size.x-1 then WriteStr(X,Y-Delta.Y-1,'’‚',$01);
          end;
    end;
  end;
procedure TInterior.setstate(AState:Word;Enable:boolean);
  begin
    TScroller.SetState(AState,Enable);
    if Astate and (sfSelected+sfActive)<>0
    then begin
           TScroller.SetState(sfCursorVis,True);
           SetState(sfCursorIns,not inser);
         end;
  end;

{********************************}
{*******    TASCIIInt     *******}
{********************************}
constructor TASCIIInt.init(Var Bounds:TRect;AHScrollbar,AVScrollbar:Pscrollbar);
  var R:Trect;
  begin
    TScroller.Init(Bounds,AHScrollbar,AVScrollbar);
    SetLimit(78,20);
    GrowMode:=gfGrowHix+gfGrowHiy;
  end;
function TASCIIInt.GetPalette:PPalette;
  const CASCIIInt=#1#2;
        PASCIIInt:string[length(CASCIIInt)]=CASCIIInt;
  begin
    getpalette:=@PASCIIInt;
  end;
Procedure TASCIIInt.Draw;
  var x,y,my:integer;
      s,s2:string;
  begin
    for my:=0 to Size.Y-1 do
      for x:=0 to (Size.X-1+Delta.X) div 6 do
      begin
        y:=my+Delta.Y;
        s2:='   ';
        if (Y<20) and (X*20+Y+1<256)
        then begin
               if char(X*20+Y+1) in BillSet
               then S:='<'+Billentyuje[char(X*20+Y+1)]+'>'
               else str(X*20+Y+1:3,S);
               s2:=' '+char(X*20+Y+1)+' ';
             end
        else s:='   ';
        writestr(X*6-Delta.X,mY,S,$01);
        writestr(X*6-Delta.X+3,mY,S2,$02);
      end;
  end;

{************************************}
{*******    TTVStatusLine     *******}
{************************************}
function TTVStatusLine.Hint(AHelpCtx: Word): String;
  begin
    case AHelpCtx of
      hcMFNew       : Hint:='§j p†lya lÇtrehoz†sa';
      hcMFOpen      : Hint:='P†lya betîltÇse';
      hcMFSave      : Hint:='A p†lya mentÇse';
      hcMFSaveAs    : Hint:='MentÇs m†s nÇven, vagy m†s kînyvt†rba';
      hcMFChDir     : Hint:='Kînyvt†r, vagy meghajt¢ v†lt†s';
      hcMFExit      : Hint:='KilÇpÇs a programb¢l';
      hcMEUndo      : Hint:='Mñvelet, vagy visszavon†s visszavon†sa';
      hcMECut       : Hint:='A kijelîlt rÇsz kiv†g†sa, Çs v†g¢lapra helyezÇse';
      hcMECopy      : Hint:='A kijelîlt rÇsz v†g¢lapra helyezÇse';
      hcMEPaste     : Hint:='A v†g¢lap tartalm†nak beillesztÇse';
      hcMEDel       : Hint:='A kijelîlt rÇsz tîrlÇse';
      hcMWNext      : Hint:='Ugr†s a kîvetkezì ablakra';
      hcMWPrev      : Hint:='Ugr†s az elìzì ablakra';
      hcMWClose     : Hint:='Az ablak bez†r†sa';
      hcMWResize    : Hint:='Az ablak mozgat†sa, †tmÇretezÇse';
      hcMWZoom      : Hint:='V†lt†s elìzì Çs teljes mÇretre';
      hcMWAbout     : Hint:='Inorm†ci¢ a programr¢l';
      hcMIDongolo   : Hint:='Dîngîlì';
      hcMIDenever   : Hint:='DenevÇr';
      hcMILBal      : Hint:='A lîvÇs ir†nya : bal';
      hcMILJobb     : Hint:='A lîvÇs ir†nya : jobb';
      hcMILFel      : Hint:='A lîvÇs ir†nya : fel';
      hcMILLe       : Hint:='A lîvÇs ir†nya : le';
      hcMILeggomb   : Hint:='LÇggîmb';
      hcMITamado    : Hint:='EllensÇges t†mad¢repÅlì';
    else
      Hint:='';
    end;
  end;

{************************************}
{*******      TClipboard      *******}
{************************************}
procedure TClipboard.init;
  var i:integer;
  begin
    inited:=false;
    for i:=1 to 5 do selected[i]:=false;
  end;
procedure TClipboard.done;
  begin
    {$I-}
      if inited then erase(MFile);
    {$I+}
  end;
function TClipboard.VanKivagas:boolean;
  begin
    VanKivagas:=inited;
  end;
procedure TClipboard.UjKijeloles(MX1,MY1,MX2,MY2:integer;MWNo:byte);
  begin
    Selected[MWNo]:=true;
    x1[MWNo]:=MX1;y1[MWNo]:=MY1;
    x2[MWNo]:=MX2;y2[MWNo]:=MY2;
    MyApp.EnableCommands([cmCopy,cmCut,cmClear]);
  end;
procedure TClipboard.KijelolesKi(MWNo:byte);
  begin
    Selected[MWNo]:=False;
    x1[MWNo]:=1;y1[MWNo]:=1;x2[MWNo]:=1;y2[MWNo]:=1;
    MyApp.DisableCommands([cmCopy,cmCut,cmClear]);
  end;
function TClipboard.VanKijeloles(MWNo:byte):boolean;
  begin
    VanKijeloles:=Selected[MWNo];
  end;
Procedure TClipboard.SetHW(MX,MY:Word);
  begin
    If Not Inited
    then begin
           Assign(Mfile,'RE.CLB');
         end;
    {$I-}
      rewrite(MFile);
      if ioresult<>0
      then begin
             messagebox(#3'A v†g¢lap file-ja'#13+
                        #3'nem megnyithat¢, °gy ez a funkci¢'#13+
                        #3'nem aktiviz†lhat¢ !',
                        nil, mfError+mfokbutton);
             ClipboardOn:=False;
             MyApp.DisableCommands(setEdit-[cmClear]);
             exit;
           end;
    {$I+}
    inited:=true;
    kiir(chr(Hi(MX)));
    kiir(chr(Lo(MX)));
    kiir(chr(Hi(MY)));
    kiir(chr(Lo(MY)));
    MyApp.EnableCommands([cmPaste]);
  end;
procedure TClipboard.kiir(ch:char);
  begin
    {$I-}
      write(MFile,ch);
    {$I+}
  end;
Procedure TClipboard.GetHW(var MX,MY:word);
  var ch1,ch2:char;
  begin
    {$I-}
      reset(Mfile);
      ch1:=beolvas;
      ch2:=beolvas;
      mx:=ord(ch1)*$FF+ord(ch2);
      ch1:=beolvas;
      ch2:=beolvas;
      my:=ord(ch1)*$FF+ord(ch2);
    {$I+}
  end;
function TClipboard.beolvas:char;
  var ch:char;
  begin
    {$I-}
      read(Mfile,ch);
      beolvas:=ch;
    {$I+}
  end;
Procedure TClipboard.FEnd;
  begin
    Close(MFile);
  end;
procedure TClipboard.copy;
  var x,y:integer;
  begin
    SetHW(GetHiX-GetLoX+1,GetHiY-GetLoY+1);
    For y:=GetLoY to GetHiY do
      For X:=GetHiX downto GetLoX do
        begin
          Kiir(FileData[WNo].Screen^[Y,X]);
        end;
    FEnd;
  end;
Procedure TClipboard.SetNo(MWNo:byte);
  begin
    WNo:=MWNo;
  end;
Procedure TClipboard.SetXY(mx,my:integer;MWNo:byte);
  begin
    x2[MWNo]:=mx;y2[MWNo]:=my;
  end;
function TClipboard.GetLoX:integer;
  begin
    if x1[WNo]<x2[WNo] then GetLoX:=x1[WNo]
                       else GetLoX:=x2[WNo];
  end;
function TClipboard.GetHiX:integer;
  begin
    if x1[WNo]>x2[WNo] then GetHiX:=x1[WNo]
                       else GetHiX:=x2[WNo];
  end;
function TClipboard.GetLoY:integer;
  begin
    if y1[WNo]<y2[WNo] then GetLoY:=y1[WNo]
                       else GetLoY:=y2[WNo];
  end;
function TClipboard.GetHiY:integer;
  begin
    if y1[WNo]>y2[WNo] then GetHiY:=y1[WNo]
                       else GetHiY:=y2[WNo];
  end;

{************************************}
{*******         TFiler       *******}
{************************************}
procedure TFiler.init(PFName:pathstr;PFNum:byte);
  var i:byte;
      WName:pathstr;
  begin
    with filedata[PFnum] do
    begin
      WName:=PFName;
      delete(WName,system.pos('.',Wname),255);
      WName:=WName+'.TMP';
      case filehiba(PFName) of
        2,6:begin
              ujfile(PFname);
            end;
        0:;
        else messagebox(#3'File kezelÇsi hiba a'#13+
                        #3+PFName+#13+
                        #3'file-ban !',
                        nil, mfError+mfokbutton);
      end;
      masol(PFName,WName,False);
      SelectWin:=PFnum;
      Name:=PFname;
      Pos:=0;
      Open:=True;
      Save:=true;
      Screensave:=True;
      Fnum:=PFnum;
      new(screen);
      for i:=1 to 21 do
      Screen^[i]:='                                                                              ';
      Assign(Work,WName);
      Megnyit(Work);
      FSize:=MFSize(Work);
      ReadScr(PFnum,-1);
      Nyitott:=Nyitott+[PFnum];
      {$I-}
        assign(F,Name);
        IF copy(Name,Length(name)-11,6)='ANONIM'
        then erase(F);
      {$I+}
    end;
  end;
Procedure Tfiler.done(PFnum:Byte);
  begin
    with filedata[PFnum] do
    begin
      Name:='';
      Pos:=0;
      Open:=False;
      Dispose(screen);
      Close(Work);
      DelWorkFile(PFnum);
      Nyitott:=Nyitott-[PFnum];
    end;
  end;
procedure TFiler.UjFile(Nev:pathstr);
  var mf:filetip;
      i:integer;
  begin
    assign(mf,Nev);
    {$I-}
      reset(mf);
      if ioresult<>0 then rewrite(mf);
      for i:=1 to 240 do write(mf,uresoszlop);
      close(mf);
    {$I+}
  end;
procedure Tfiler.SaveAs(PFNum:byte;OldName,NewName:String);
  begin
    with filedata[PFnum] do
    begin
      WriteScr(PFNum,Pos);
      close(work);
      masol(OldName,NewName,false);
      reset(work);
      Save:=true;
    end;
    MyApp.DisableCommands([cmUndo]);
  end;
procedure TFiler.SaveWorkFile(PFNum:byte);
  var WName:pathstr;
  begin
    with filedata[PFnum] do
    begin
      IF copy(Name,Length(name)-11,6)='ANONIM'
      then begin
             MyApp.SaveAs;
             exit;
           end;
      WName:=Name;
      delete(WName,system.pos('.',Wname),255);
      WName:=WName+'.TMP';
      SaveAs(PFNum,WName,Name);
    end;
  end;
procedure TFiler.DelWorkFile(PFNum:byte);
  begin
    with filedata[PFnum] do
    begin
      erase(work);
    end;
  end;
Procedure TFiler.ReadLine(Irany:boolean);
  var data:oszloptip;
      i:integer;
  begin
    With Filedata[Fnum] Do
    begin
      {$I-}
        read(Work,Data);
        if ioresult<>0 then data:=uresoszlop;
      {$I+}
      for i:=1 to 21 do if irany=right
                        then begin
                               delete(Screen^[i],1,1);
                               screen^[i]:=Screen^[i]+Data[i];
                             end
                        else Screen^[i]:=Data[i]+Screen^[i];
    end;
  end;
Procedure TFiler.WriteLine(MX:integer);
  var data:oszloptip;
      i:integer;
  begin
    With Filedata[Fnum] Do
    begin
      for i:=1 to 21 do Data[i]:=Screen^[i,MX];
      {$I-}
        Write(Work,Data);
        if ioresult<>0 then write(#7);
      {$I+}
    end;
  end;
procedure TFiler.ReadScr(No:byte;NewPos:Longint);
  var i,mx:integer;
      Count:LongInt;
      data:oszloptip;
  begin
    WriteScr(No,NewPos);
    Fnum:=No;
    With FileData[Fnum] do
    begin
      If NewPos=Pos
      Then Begin
             new(Buffer);
             Buffer^:=Screen^;
             Seek(Work,Pos);
             For i:=1 to 78 do readline(Right);
             Seek(Work,Pos);
             for Mx:=1 to 78 do
             begin
               for i:=1 to 21 do Data[i]:=Buffer^[i,MX];
               {$I-}
                  Write(Work,Data);
                  if ioresult<>0 then write(#7);
               {$I+}
             end;
             MyApp.EnableCommands([cmUndo]);
             Dispose(Buffer);
             exit;
           End;
      if (NewPos=-1)or(abs(NewPos-Pos)>=77) then MyApp.DisableCommands([cmUndo]);
      If (NewPos=-1)or(abs(NewPos-Pos)>=78)
      Then Begin
             If NewPos=-1 then Pos:=0
                          else Pos:=NewPos;
             Seek(Work,Pos);
             For i:=1 to 78 do readline(Right);
             exit;
           End;
      if NewPos>Pos
      then Begin
             Count:=NewPos-Pos;
             Seek(work,Pos+78);
             For i:=1 to count do ReadLine(Right);
             Pos:=NewPos;
           end
      else Begin
             Count:=Pos-NewPos;
             For i:=1 to count do begin
                                    Seek(Work,Pos-i);
                                    ReadLine(Left);
                                  end;
             Pos:=NewPos;
           end;
    end;
  end;
procedure TFiler.WriteScr(No:byte;NewPos:Longint);
  var i,mx:integer;
      Count:LongInt;
      data:oszloptip;
  begin
    Fnum:=No;
    With FileData[Fnum] do
    begin
      If (NewPos=-1) then exit;
      If (NewPos=Pos)or(abs(NewPos-Pos)>=78)
      Then Begin
             Seek(Work,Pos);
             For i:=1 to 78 do writeline(i);
             exit;
           End;
      if NewPos>Pos
      then Begin
             Count:=NewPos-Pos;
             Seek(work,Pos);
             For i:=1 to count do WriteLine(i);
           end
      else Begin
             Count:=Pos-NewPos;
             Seek(Work,Pos+78-count);
             For i:=79-count to 78 do WriteLine(i);
           end;
    end;
  end;

{************************************}
{************************************}
{************************************}

Procedure Megnyit(Var f:filetip);
  begin
    {$I-}
      Reset(f);
      If IOResult<>0 then Begin
                            ReWrite(f);
                            If IOResult<>0
                            then MessageBox('Nem tudom lÇtrehozni a file-t !', nil, mfError + mfOkButton);
                          end;
    {$I+}
  end;
Function NextWindow:byte;
  var i:byte;
  begin
    NextWindow:=0;
    for i:=1 to 6 do if not(i in OpenWindow) then break;
    if i<>6 then NextWindow:=i;
  end;

begin
  myApp.Init;
  myApp.Run;
  myApp.Done;
end.
