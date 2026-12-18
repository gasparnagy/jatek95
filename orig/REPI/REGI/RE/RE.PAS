program  Repi_Editor;
uses dos,crt,objects,  drivers,  views,  menus,  dialogs,  app,
     stddlg,  msgbox,crtkieg;
type oszlop=string[23];
     tmyapp = object(tapplication)
       procedure handleevent(var event : tevent);  virtual;
       procedure initmenubar;                      virtual;
       procedure initstatusline;                   virtual;
       procedure load;
     end;
const hcn = hcnocontext;  { nincs helpje a programnak }
      cmload  = 104;
      cmedit  = 105;
      cmhlp   = 106;
      cmkov   = 107;
      cmnevj  = 108;
var filename:pathstr;
    myapp : tmyapp;
    ie:tevent;
procedure ablak(x1,y1,x2,y2:integer;cim:string);
  var a:byte;
  begin
    textbackground(lightgray);textcolor(0);
    window(x1,y1,x2,y2);clrscr;
    window(1,1,80,25);
    for a:=x1+1 to x2-1 do begin
                             gotoxy(a,y1);write('Í');
                             gotoxy(a,y2);write('Í');
                           end;
    for a:=y1+1 to y2-1 do begin
                             gotoxy(x1,a);write('º');
                             gotoxy(x2,a);write('º');
                           end;
    gotoxy(x1,y1);write('É');
    gotoxy(x2,y1);write('»');
    gotoxy(x1,y2);write('È');
    gotoxy(x2,y2);write('¼');
    if cim<>'' then cim:=' '+cim+' ';
    gotoxy((x1+round((x2-x1)/2))-round(length(cim)/2),y1);write(cim);
    window(x1+1,y1+1,x2-1,y2-1);
    gotoxy(1,1);
  end;
procedure help;
  var a,b:byte;
  begin
    ablak(11,5,70,21,'Help');
    writeln;
    writeln('  Ctrl-',#27,'    : K‚p cs£sztat sa balra    ');
    writeln('  Ctrl-',#26,'    : K‚p cs£sztat sa jobbra');
    writeln('  Home      : Sor elej‚re        ');
    writeln('  End       : Sor v‚g‚re      ');
    writeln('  PgDown    : K‚p tetej‚re ');
    writeln('  PgUp      : K‚p alj ra');
    writeln('  Shift-Tab : Oszlop t”rl‚se');
    writeln('  Sys Rq    : /Ctrl-PrintScreen/ Ment‚s           ');
    writeln('  Alt-V     : El”z” elmentett k‚p visszahoz sa');
    writeln('  Alt-T     : A k‚p file t”rl‚se');
    writeln('  Alt-C     : K‚perny” t”rl‚se /Alt-V-vel visszahozhat¢/');
    writeln('  Alt-U     : Ugr s a beadott k‚perny”lapra');
    writeln('  F1        : Seg¡ts‚g');
    writeln('  Esc       : V‚ge');
    readkey;
    while keypressed do readkey;
    window(1,1,80,25);
    textcolor(2);textbackground(0);
    desktop^.drawview;
  end;
procedure nevjegy;
var
 d : pdialog;
 r : trect;
 c : word;
 p : pview;
begin
 r.assign(20, 6,60,16);
  d := new(pdialog, init(r, 'N‚vjegy'));
 with d^ do begin
    r.assign(18, 2,20, 3);

p := new(pstatictext, init(r, 'RE' ));
    insert(p);
    r.assign(14, 3,25, 4);

p := new(pstatictext, init(r, 'Repi Editor' ));
    insert(p);
    r.assign(10, 4,30, 5);

p := new(pstatictext, init(r, 'P lyatervez” a REPI' ));
    insert(p);
    r.assign(14, 5,25, 6);

p := new(pstatictext, init(r, 'programhoz.' ));
    insert(p);
    r.assign(14, 7,24, 9);

p := new(pbutton, init(r, '~OK~', cmok, bfdefault));
    insert(p);
    r.assign( 0, 0, 0, 0);
    insert(new(plabel, init(r, '~OK~' , p)));
  end;
  c := desktop^.execview(d);
  dispose(d, done);
end;
procedure tmyapp.load;
  var
    d      : pfiledialog;
    i      : integer;
  begin
    d := new(pfiledialog, init('*.kep', 'Bet”lt‚s', 'File~n~ame ',
                               fdopenbutton, 100));
    if validview(d) <> nil then begin
      if desktop^.execview(d) <> cmcancel then d^.getfilename(filename);
      dispose(d, done);
    end;
  end;
{$I RE.INC}
Procedure edit;
  type adattip=string[23];
  var fajl:file of adattip;
      prob,adat:adattip;
      kar:char;
      ii:integer;
  function fnevstr(s:string):string;
    begin
      while pos('\',s)<>0do s:=copy(s,pos('\',s)+1,255);
      fnevstr:=s;
    end;
  Begin
    {$I-}
    assign(fajl,filename);
    reset(fajl);
    if ioresult=0 then
    begin
      ablak(20,8,60,18,'Kulcssz¢megad s');
      read(fajl,adat);
      close(fajl);prob:='';
      writeln;
      writeln('A szerkeszt‚shez add meg a ',fnevstr(filename),' file kulcsszav t : ');
      window(1,1,80,25);
      textbackground(0);textcolor(lightgray);
      repeat
        kar:=readkey;
        case kar of
          #13:;
          #8:delete(prob,length(prob),1);
          else prob:=prob+kar;
        end;
      until kar=#13;
      for ii:=1 to length(prob) do prob[ii]:=char(ord(prob[ii])*2);
      prob:=prob+'=====================================================';
      if adat<>prob then begin
                           write(#7);
                           desktop^.drawview;
                           exit;
                         end;
    end;
    {$I+}
    re;
    desktop^.drawview;
    statusline^.drawview;
    menubar^.drawview;
  end;

procedure tmyapp.initmenubar;
  var r : trect;
  begin
    getextent(r);
    r.b.y := r.a.y+1;
    menubar := new(pmenubar, init(r, newmenu(
      newsubmenu('~O~pci¢k', hcn, newmenu(
        newitem('~T~”lt', 'F3', kbf3, cmload, hcn,
          newitem('~S~zerkeszt', 'F4', kbf4, cmedit, hcn,
            newitem('~N~‚vjegy', '', kbnokey, cmnevj, hcn,
                    newline(
                      newitem('~V~‚ge', 'Alt-X', kbaltx,
                              cmquit, hcn,
                    nil)))))),
      newsubmenu('~H~elp', hcn, newmenu(
        newitem('~S~zerkeszt‚s', '', kbf1, cmhlp, hcn,
          newitem('~K~”vetelm‚nyek', '', kbnokey, cmkov, hcn,
                    nil))),nil)))));
  end;
  procedure tmyapp.handleevent(var event : tevent);
  var
    i      : integer;
  begin
    tapplication.handleevent(event);
    if event.what = evcommand then begin
      case event.command of
        cmload  : load;
        cmedit  : edit;
        cmhlp   : help;
        cmkov   : ;
        cmnevj  : nevjegy;
        else exit;
      end;
      clearevent(event);
    end;
  end;
procedure tmyapp.initstatusline;
  var
    r : trect;
  begin
    getextent(r);
    r.a.y := r.b.y-1;
    statusline := new(pstatusline, init(r,
      newstatusdef(0, $ffff,
        newstatuskey('', kbf10, cmmenu,
          newstatuskey('~F1~ Help', kbf1, cmhlp,
            newstatuskey('~F3~ Bet”lt‚s', kbf3, cmload,
              newstatuskey('~F4~ Szerkeszt‚s', kbf4, cmedit,
                newstatuskey('~Alt-X~ V‚ge', kbaltx, cmquit,
            nil))))),
          nil)
        ));
  end;

begin
  filename:='repi.kep';
  myapp.init;
  ie.what:= evcommand;
  ie.command:=cmnevj;
  myapp.handleevent(ie);
  myapp.run;
  myapp.done;
  cursoron;
end.
