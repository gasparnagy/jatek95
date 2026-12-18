uses graph,mgraph,crt;
begin
  if (paramcount<>1) or (paramstr(1)<>'úõğëæáÜ×ÒÍÈ') then halt(8);
  bgi:='';
  initgr(svga256,0);
  pcxview('INFO.kpc');
  readkey;
end.