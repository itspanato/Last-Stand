// Krainy ras: wspólne dla mapy podstawowej i map z własnym podłożem.
TEXTURE2D(_Field); SAMPLER(sampler_Field);
TEXTURE2D(_Realms); SAMPLER(sampler_Realms);
TEXTURE2D(_Realm5); SAMPLER(sampler_Realm5);
TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
float _TerrainOn;
half3 C(half r,half g,half b){ half3 c=half3(r,g,b)/255; return pow(c,2.2); }
float Hash(float2 p){ float3 q=frac(float3(p.xyx)*.1031); q+=dot(q,q.yzx+33.33); return frac((q.x+q.y)*q.z); }
// Płynne przejście o szerokości jednego piksela
half S(float d,float w){ return saturate(.5-d/w); }
// Maska RGBA = ludzie, grzybnia, demony, a rest = nieumarli i Bogoroby. Próbkujemy ten
// sam trakt i koryto co w krajobrazie neutralnym, także na granicy krain.
half3 Realm(float2 p,half4 zone,half2 rest,half3 original,float road,float water,float wave,float n,float px)
{
 half dead=rest.x,shop=rest.y;
 half4 tile=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p/17.0);
 half4 fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,float2(p.x+p.y,p.y-p.x)/6.7);
 half power=dot(zone,half4(1,1,1,1))+dead+shop;
 // Łagodna granica z nieregularnymi skrawkami wchodzącymi w zwykłą łąkę.
 half coverage=saturate(power+power*(1-power)*((tile.r-.5)*2.1+(fine.r-.5)));
 half variation=saturate(.55*n+.58*tile.r+.35*(fine.r-.5)-.08);
 half edge=S(road-.28,px+.18);
 half pathMask=S(road+.025,px+.08);
 half trail=saturate(.62*variation+.38*saturate(-road*.62));

 // Zioła i spłowiałe kłoski, wilgotny mech, zimny łupek, popiół, zeschła trawa cmentarna.
 half3 meadow=lerp(C(86,125,51),C(179,193,78),variation);
 half3 forest=lerp(C(36,81,69),C(109,166,100),variation);
 half3 moor=lerp(C(63,91,99),C(137,159,145),variation);
 half3 ash=lerp(C(49,37,48),C(124,67,60),variation);
 half3 grave=lerp(C(66,60,70),C(157,149,112),variation);
 // Plac budowy: udeptane trociny na oliwkowej łące.
 half3 dust=lerp(C(112,106,58),C(214,176,102),variation);
 half3 soil=zone.r*meadow+zone.g*forest+zone.b*moor+zone.a*ash+dead*grave+shop*dust;
 soil*=1-.29*edge;
 // Kocie łby, torf, kamień i wypalona glina. Jaśniejsze tło pod wojskiem.
 half3 roadDark=zone.r*C(173,125,72)+zone.g*C(113,81,67)+zone.b*C(98,107,125)+zone.a*C(123,62,54)+dead*C(103,91,93)+shop*C(142,92,54);
 half3 roadLight=zone.r*C(247,205,141)+zone.g*C(203,159,113)+zone.b*C(207,200,177)+zone.a*C(196,117,77)+dead*C(188,174,152)+shop*C(236,190,122);
 half3 worn=lerp(roadDark,roadLight,trail);
 half3 ground=lerp(soil,worn,pathMask);
 // Włókna, spękania i odpryski mają różną gęstość. Przy oddaleniu wygasają w mipmapach.
 half fissure=tile.g*smoothstep(.22,.62,fine.r+.2*n);
 half roots=(.52*fissure+.48*fine.g)*smoothstep(.42,.65,n)*(.85-.62*pathMask);
 half embers=fissure*smoothstep(.42,.75,variation)*(.86-.68*pathMask);
 ground+=zone.g*(roots*C(158,164,97)+fine.b*smoothstep(.6,.81,tile.r)*C(132,166,60))+zone.a*embers*C(202,67,22);
 ground*=1-zone.b*(.33*tile.g+.11*fine.g);
 // Popękana, martwa ziemia i blade smugi mgły.
 ground*=1-dead*.3*fissure;
 ground+=dead*smoothstep(.5,.85,n)*smoothstep(.45,.75,tile.r)*(1-.7*pathMask)*C(70,104,96);
 // Wióry i miedziane opiłki.
 ground+=shop*(smoothstep(.62,.82,fine.r)*fine.b*C(196,140,64)+fissure*smoothstep(.55,.8,tile.r)*(1-.6*pathMask)*C(110,62,24));
 ground+=zone.r*smoothstep(.6,.8,fine.r)*fine.b*C(109,93,51);
 ground*=.78+.27*tile.a+.18*fine.a+.15*fine.b*(.9-.5*pathMask);

 // Skarpa pozostaje ciemna. Piana, płycizna i głęboki nurt mają własne kolory.
 half3 bank=zone.r*C(105,100,51)+zone.g*C(42,72,61)+zone.b*C(70,80,96)+zone.a*C(56,29,39)+dead*C(50,46,54)+shop*C(86,64,42);
 half3 foam=zone.r*C(230,250,231)+zone.g*C(216,243,156)+zone.b*C(212,248,255)+zone.a*C(254,152,79)+dead*C(170,232,208)+shop*C(255,238,196);
 half3 pool=zone.r*C(87,197,182)+zone.g*C(117,192,109)+zone.b*C(103,201,218)+zone.a*C(181,57,38)+dead*C(70,122,112)+shop*C(112,184,162);
 half3 deep=zone.r*C(32,136,157)+zone.g*C(29,109,91)+zone.b*C(40,105,154)+zone.a*C(79,20,45)+dead*C(28,56,62)+shop*C(38,108,110);
 half3 current=lerp(pool,deep,saturate(-water*.95+.34*(n-.5)+wave));
 current+=foam*.22*smoothstep(.64,.78,fine.r+wave)*tile.r;
 half3 river=lerp(foam,current,S(water+.13+wave,px));
 ground=lerp(ground,bank,S(water-.27,px));
 ground=lerp(ground,river,S(water,px));
 // Kolory już są pomnożone przez wagi krain. Poza nimi pozostaje oryginalny obraz.
 return original*(1-coverage)+ground*(coverage/max(power,.001));
}
