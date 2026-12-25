// Teren z mapy odległości: R = droga, G = woda, B = plamy, A = bruk. Krawędzie liczone są na ekranie,
// więc pozostają ostre przy każdym zbliżeniu. Teksturę robi Last Stand › Mapa › Wypiecz teren.
Shader "LastStand/Ground" {
Properties { [NoScaleOffset] _Field("Odległości",2D)="black"{} }
SubShader {
Tags { "RenderType"="Opaque" "Queue"="Geometry-10" "RenderPipeline"="UniversalPipeline" }
Pass {
Cull Off ZWrite On
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Field); SAMPLER(sampler_Field);
TEXTURE2D(_Realms); SAMPLER(sampler_Realms);
TEXTURE2D(_Realm5); SAMPLER(sampler_Realm5);
TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
float _TerrainOn;
struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 p:TEXCOORD1; };
Out vert(float3 v:POSITION,float2 uv:TEXCOORD0){ Out o; float3 w=TransformObjectToWorld(v); o.pos=TransformWorldToHClip(w); o.uv=uv; o.p=w.xz; return o; }
half3 C(half r,half g,half b){ half3 c=half3(r,g,b)/255; return pow(c,2.2); }
float Hash(float2 p){ float3 q=frac(float3(p.xyx)*.1031); q+=dot(q,q.yzx+33.33); return frac((q.x+q.y)*q.z); }
// Płynne przejście o szerokości jednego piksela
half S(float d,float w){ return saturate(.5-d/w); }
// Maska RGBA = ludzie, grzybnia, kamienny krąg, demony, a dead = nieumarli. Próbkujemy ten
// sam trakt i koryto co w krajobrazie neutralnym, także na granicy krain.
half3 Realm(float2 p,half4 zone,half dead,half3 original,float road,float water,float wave,float n,float px)
{
 half4 tile=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p/17.0);
 half4 fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,float2(p.x+p.y,p.y-p.x)/6.7);
 half power=dot(zone,half4(1,1,1,1))+dead;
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
 half3 soil=zone.r*meadow+zone.g*forest+zone.b*moor+zone.a*ash+dead*grave;
 soil*=1-.29*edge;
 // Kocie łby, torf, kamień i wypalona glina. Jaśniejsze tło pod wojskiem.
 half3 roadDark=zone.r*C(173,125,72)+zone.g*C(113,81,67)+zone.b*C(98,107,125)+zone.a*C(123,62,54)+dead*C(103,91,93);
 half3 roadLight=zone.r*C(247,205,141)+zone.g*C(203,159,113)+zone.b*C(207,200,177)+zone.a*C(196,117,77)+dead*C(188,174,152);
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
 ground+=zone.r*smoothstep(.6,.8,fine.r)*fine.b*C(109,93,51);
 ground*=.78+.27*tile.a+.18*fine.a+.15*fine.b*(.9-.5*pathMask);

 // Skarpa pozostaje ciemna. Piana, płycizna i głęboki nurt mają własne kolory.
 half3 bank=zone.r*C(105,100,51)+zone.g*C(42,72,61)+zone.b*C(70,80,96)+zone.a*C(56,29,39)+dead*C(50,46,54);
 half3 foam=zone.r*C(230,250,231)+zone.g*C(216,243,156)+zone.b*C(212,248,255)+zone.a*C(254,152,79)+dead*C(170,232,208);
 half3 pool=zone.r*C(87,197,182)+zone.g*C(117,192,109)+zone.b*C(103,201,218)+zone.a*C(181,57,38)+dead*C(70,122,112);
 half3 deep=zone.r*C(32,136,157)+zone.g*C(29,109,91)+zone.b*C(40,105,154)+zone.a*C(79,20,45)+dead*C(28,56,62);
 half3 current=lerp(pool,deep,saturate(-water*.95+.34*(n-.5)+wave));
 current+=foam*.22*smoothstep(.64,.78,fine.r+wave)*tile.r;
 half3 river=lerp(foam,current,S(water+.13+wave,px));
 ground=lerp(ground,bank,S(water-.27,px));
 ground=lerp(ground,river,S(water,px));
 // Kolory już są pomnożone przez wagi krain. Poza nimi pozostaje oryginalny obraz.
 return original*(1-coverage)+ground*(coverage/max(power,.001));
}

half4 frag(Out i):SV_Target {
 float4 f=SAMPLE_TEXTURE2D(_Field,sampler_Field,i.uv);
 float road=(f.r-.5)*4,water=(f.g-.5)*4,pave=(f.a-.5)*4,n=f.b;
 float px=max(length(fwidth(i.p))*.75,.004),pn=max(fwidth(n),.0015);
 // trawa: trzy zielenie
 half3 rgb=lerp(C(133,190,62),C(150,204,76),S(.6-n,pn));
 rgb=lerp(rgb,C(118,176,54),S(n-.36,pn));
 // ciemniejsza darń przy drodze, brzeg i piasek
 rgb=lerp(rgb,C(94,156,44),S(road-.24-.2*n,px));
 half3 sand=lerp(C(240,196,116),C(248,213,142),S(.53-n,pn));
 sand=lerp(sand,C(230,180,98),S(n-.33,pn));
 sand=lerp(sand,C(221,166,86),S(-road-.24,px));
 // drobne ślady na piasku
 float2 g=i.p*1.35,c=floor(g); float2 q=frac(g)-(.25+.5*float2(Hash(c),Hash(c+7.7))); q.y*=2.1;
 sand=lerp(sand,C(219,163,84),S(length(q)-.05-.05*Hash(c+3.1),px*1.6)*step(.72,Hash(c+1.9)));
 rgb=lerp(rgb,C(188,126,55),S(road,px));
 rgb=lerp(rgb,sand,S(road+.07,px));
 // bruk placu: kamienne kręgi wokół środka
 float r=length(i.p),ring=floor(r/.92),cnt=max(1,floor(ring*6.2)+5),a=(atan2(i.p.y,i.p.x)/6.28318+.5)*cnt+ring*.37;
 float2 t=float2((frac(a)-.5)*6.28318*max(r,.3)/cnt,(frac(r/.92)-.5)*.92); float id=Hash(float2(floor(a),ring));
 float2 b=abs(t)-float2(3.14159*max(r,.3)/cnt,.46)+.13; float e=length(max(b,0))-.085;
 half3 stone=id<.3?C(203,190,170):(id<.75?C(221,209,188):C(236,226,206));
 half3 paved=lerp(C(170,140,104),stone,S(e,px));
 rgb=lerp(rgb,C(150,116,78),S(pave,px)); rgb=lerp(rgb,paved,S(pave+.1,px));
 // rzeka: skarpa, piana, płycizna i głębia
 rgb=lerp(rgb,C(84,140,44),S(water-.3,px)); rgb=lerp(rgb,C(92,82,44),S(water-.1,px));
 rgb=lerp(rgb,C(214,250,243),S(water,px));
 float wave=.05*sin(i.p.x*1.7+i.p.y*1.1+_Time.y*1.3);
 rgb=lerp(rgb,C(92,212,220),S(water+.13+wave,px)); rgb=lerp(rgb,C(48,184,204),S(water+.42+wave,px));
 rgb=lerp(rgb,C(36,164,190),S(water+1.0+.5*(n-.5),px));
 if(_TerrainOn>.5) {
    half4 zone=SAMPLE_TEXTURE2D(_Realms,sampler_Realms,i.uv);
    half dead=SAMPLE_TEXTURE2D(_Realm5,sampler_Realm5,i.uv).r;
    rgb=Realm(i.p,zone,dead,rgb,road,water,wave,n,px);
 }
 return half4(rgb,1);
}
ENDHLSL
}
}
}
