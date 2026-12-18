Procedure Spree(Kukac,X,Y:Byte);far;forward;
Procedure Kod(Kukac,X,Y:Byte);far;forward;
Procedure Vege;Forward;
const NormalLepes:TimeType=(120,120,97,97);{}
      {NormalLepes:TimeType=(820,820,97,97);{}
      MaxX=32;
      MaxY=17;
      OrokElet=False;
      KisKukacNo=8;
      AlapPos:Array[1..4,1..3,1..2] of byte=
      ((( 4, 2),( 3, 2),( 2, 2)),
       (( 4,16),( 3,16),( 2,16)),
       ((29,16),(30,16),(31,16)),
       ((29, 2),(30, 2),(31, 2)));
      Dx:Array[0..5] of ShortInt=(0,1,0,-1,0,0);
      Dy:Array[0..5] of ShortInt=(0,0,-1,0,1,0);
      Keys:Array[3..4,1..5] of byte=
      ((77,72,75,80,Space),
       (DKey,WKey,AKey,ZKey,Ctrl));
      Ajandek:Array[5..15] of AjandekType=
      ((Szam:5;           { sajt }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:2.1;
        Szivas:6000;
        DHossz:0;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:6;           { alma }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:-1;
        Szivas:65535;
        DHossz:1;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:7;           { toj s }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:0.7;
        Szivas:65535;
        DHossz:-1;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:8;           { H¢ }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65534;
        LepesSz:-1;
        Szivas:2000;
        DHossz:0;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:9;           { Spr‚ }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:-1;
        Szivas:65535;
        DHossz:0;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:Spree;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:10;           { £j ‚let }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:-1;
        Szivas:65535;
        DHossz:0;
        DElet:1;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:11;           { t–z }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:-1;
        Szivas:65535;
        DHossz:0;
        DElet:-1;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:12;           { k”d }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65534;
        LepesSz:-1;
        Szivas:1000;
        DHossz:0;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:Kod;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:13;           { fabulon }
        Szoveg:nil;
        Kiiras:5;
        Lepes:65535;
        LepesSz:0.47;
        Szivas:6000;
        DHossz:0;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
       (Szam:14;           { leves }
        Szoveg:nil;
        Kiiras:3;
        Lepes:0;
        LepesSz:-1;
        Szivas:1000;
        DHossz:0;
        DElet:0;
        DPont:100;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)),
        (Szam:15;           {MeginTizezer}
        Szoveg:nil;
        Kiiras:3;
        Lepes:65535;
        LepesSz:-1;
        Szivas:65535;
        DHossz:0;
        DElet:0;
        DPont:10000;
        Kep:nil;
        VanEgyebProc:FALSE;
        EgyebProc:nil;
        Music:(MusicLen:0;
               MusicP:nil)));
      Speak:Array[0..255] of Byte=
        (64,64,64,64,64,64,64,64,64,64,63,63,63,63,63,63,63,63,63,63,63,63,62,62,62,
         62,62,62,62,62,62,62,61,61,61,61,61,61,61,61,61,60,60,60,60,60,60,60,60,60,
         60,59,59,59,59,59,59,59,59,59,59,58,58,58,58,58,58,58,58,58,58,57,57,57,57,
         57,57,57,57,57,57,56,56,56,56,56,56,56,56,55,55,55,55,55,54,54,54,54,53,53,
         53,53,52,52,52,51,51,50,50,49,49,48,48,47,46,45,44,43,42,41,40,39,38,37,36,
         35,34,33,32,31,30,29,28,27,26,25,24,23,22,21,20,19,18,17,17,16,16,15,15,14,
         14,13,13,13,12,12,12,12,11,11,11,11,10,10,10,10,10, 9, 9, 9, 9, 9, 9, 9, 9,
          9, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 8, 7, 7, 7, 7, 7, 7, 7, 6, 6, 6, 6, 6,
          6, 6, 6, 6, 6, 6, 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 4, 4, 4, 4, 4, 4, 4, 4, 4,
          4, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 2, 2, 2, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1,
          1, 1, 1, 1, 1, 1);