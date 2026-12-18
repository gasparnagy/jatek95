procedure EditOpt;
  var d:pdialog;
      r:trect;
      c:word;
      p:pview;
  begin
    r.assign(5,2,53,18);
    d:=new(pdialog,init(r,'Be†ll°t†sok'));
    with d^ do
    begin
      r.assign(4,3,30,10);
      p:=new(pcheckboxes,init(r,
             newsitem('~T~abul†l†s EnternÇl',
             newsitem('~M~indent kirajzol',
             newsitem('Be~s~z£r¢ m¢d',
             newsitem('A~l~ul tÇgl†k',
             newsitem('~F~elÅl tÇgl†k',
             newsitem('~B~ACKUP kÇsz°tÇs',
             newsitem('Balkezes ~e~gÇr',
             nil)))))))));
      insert(p);
      r.assign(4,2,11,3);
      insert(new(plabel,init(r,'~O~pci¢k',p)));
      r.assign(16,11,22,12);
      p:=new(plongint,init(r,4));
      insert(p);
      r.assign(4,11,14,12);
      insert(new(plabel,init(r,'T~a~b mÇret',p)));
      r.assign(34,4,44,6);
      p:=new(pbutton,init(r,'~O~K',cmok,bfDefault));
      insert(p);
      r.assign(34,8,44,10);
      p:=new(pbutton,init(r,'MÇgsem',cmCancel,bfNormal));
      insert(p);
      r.assign(19,13,45,14);
      p:=new(pinputline,init(r,68));
      insert(p);
      r.assign(4,13,18,14);
      insert(new(plabel,init(r,'M~u~nkakînyvt†r',p)));
    end;
    c:=desktop^.execview(d);
    dispose(d,done);
  end;
