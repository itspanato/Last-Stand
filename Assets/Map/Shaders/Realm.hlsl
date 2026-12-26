// Krainy ras: wspólne dla mapy podstawowej i map z własnym podłożem.
TEXTURE2D(_Field); SAMPLER(sampler_Field);
TEXTURE2D(_Realms); SAMPLER(sampler_Realms);
TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
float _TerrainOn;
// Osiem barw na narożnik: gleba ciemna i jasna, droga ciemna i jasna, skarpa, piana, płycizna, głębia.
float4 _RealmColor[32];
// Cztery wektory na narożnik: (kłosy, korzenie, łupek, żar), (cmentarz, warsztat, spękania, -), barwa żył, barwa iskier.
float4 _RealmMood[16];
half3 C(half r,half g,half b){ half3 c=half3(r,g,b)/255; return pow(c,2.2); }
float Hash(float2 p){ float3 q=frac(float3(p.xyx)*.1031); q+=dot(q,q.yzx+33.33); return frac((q.x+q.y)*q.z); }
// Płynne przejście o szerokości jednego piksela
half S(float d,float w){ return saturate(.5-d/w); }
// Maska RGBA = cztery narożniki mapy. Barwy narożnika ustawia Homelands według rasy, która tam mieszka,
// więc nowa rasa nie potrzebuje kolejnej maski. W jednym punkcie leży zawsze najwyżej jedna kraina.
half3 Realm(float2 p,half4 zone,half3 original,float road,float water,float wave,float n,float px)
{
 half power=max(max(zone.r,zone.g),max(zone.b,zone.a));
 int corner=zone.r>=power?0:(zone.g>=power?1:(zone.b>=power?2:3));
 int c=corner*8,m=corner*4;
 half4 mood=_RealmMood[m],rest=_RealmMood[m+1];
 half3 vein=_RealmMood[m+2].rgb,glint=_RealmMood[m+3].rgb;
 half4 tile=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p/17.0);
 half4 fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,float2(p.x+p.y,p.y-p.x)/6.7);
 // Łagodna granica z nieregularnymi skrawkami wchodzącymi w zwykłą łąkę.
 half coverage=saturate(power+power*(1-power)*((tile.r-.5)*2.1+(fine.r-.5)));
 half variation=saturate(.55*n+.58*tile.r+.35*(fine.r-.5)-.08);
 half edge=S(road-.28,px+.18);
 half pathMask=S(road+.025,px+.08);
 half trail=saturate(.62*variation+.38*saturate(-road*.62));

 half3 soil=lerp(_RealmColor[c].rgb,_RealmColor[c+1].rgb,variation)*(1-.29*edge);
 half3 worn=lerp(_RealmColor[c+2].rgb,_RealmColor[c+3].rgb,trail);
 half3 ground=lerp(soil,worn,pathMask);
 // Włókna, spękania i odpryski mają różną gęstość. Przy oddaleniu wygasają w mipmapach.
 half fissure=tile.g*smoothstep(.22,.62,fine.r+.2*n);
 half roots=(.52*fissure+.48*fine.g)*smoothstep(.42,.65,n)*(.85-.62*pathMask);
 half embers=fissure*smoothstep(.42,.75,variation)*(.86-.68*pathMask);
 ground+=mood.g*(roots*C(158,164,97)+fine.b*smoothstep(.6,.81,tile.r)*C(132,166,60))+mood.a*embers*C(202,67,22);
 ground*=1-mood.b*(.33*tile.g+.11*fine.g);
 // Popękana, martwa ziemia i blade smugi mgły.
 ground*=1-rest.r*.3*fissure;
 ground+=rest.r*smoothstep(.5,.85,n)*smoothstep(.45,.75,tile.r)*(1-.7*pathMask)*C(70,104,96);
 // Wióry i miedziane opiłki.
 ground+=rest.g*(smoothstep(.62,.82,fine.r)*fine.b*C(196,140,64)+fissure*smoothstep(.55,.8,tile.r)*(1-.6*pathMask)*C(110,62,24));
 ground+=mood.r*smoothstep(.6,.8,fine.r)*fine.b*C(109,93,51);
 // Nowsze rasy: ciemne spękania, żyły w ich barwie i drobne, jasne punkty.
 ground*=1-rest.b*fissure;
 ground+=vein*(fissure*smoothstep(.35,.7,tile.r)*(1-.6*pathMask))+glint*(smoothstep(.6,.8,fine.r)*fine.b*(1-.5*pathMask));
 ground*=.78+.27*tile.a+.18*fine.a+.15*fine.b*(.9-.5*pathMask);

 // Skarpa pozostaje ciemna. Piana, płycizna i głęboki nurt mają własne kolory.
 half3 bank=_RealmColor[c+4].rgb,foam=_RealmColor[c+5].rgb;
 half3 current=lerp(_RealmColor[c+6].rgb,_RealmColor[c+7].rgb,saturate(-water*.95+.34*(n-.5)+wave));
 current+=foam*.22*smoothstep(.64,.78,fine.r+wave)*tile.r;
 half3 river=lerp(foam,current,S(water+.13+wave,px));
 ground=lerp(ground,bank,S(water-.27,px));
 ground=lerp(ground,river,S(water,px));
 return lerp(original,ground,coverage);
}
