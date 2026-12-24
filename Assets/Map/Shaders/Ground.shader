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
struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 p:TEXCOORD1; };
Out vert(float3 v:POSITION,float2 uv:TEXCOORD0){ Out o; float3 w=TransformObjectToWorld(v); o.pos=TransformWorldToHClip(w); o.uv=uv; o.p=w.xz; return o; }
half3 C(half r,half g,half b){ half3 c=half3(r,g,b)/255; return pow(c,2.2); }
float Hash(float2 p){ float3 q=frac(float3(p.xyx)*.1031); q+=dot(q,q.yzx+33.33); return frac((q.x+q.y)*q.z); }
// Płynne przejście o szerokości jednego piksela
half S(float d,float w){ return saturate(.5-d/w); }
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
 return half4(rgb,1);
}
ENDHLSL
}
}
}
