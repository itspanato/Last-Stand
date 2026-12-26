// Podłoże map kampanii. Czyta tę samą mapę odległości co LastStand/Ground (R droga, G woda, B plamy, A bruk)
// i tę samą fakturę LandGrain co krainy ras, ale wszystkie barwy są w materiale. Nowa kraina to nowy materiał.
Shader "LastStand/CampaignGround" {
Properties {
 [NoScaleOffset] _Field("Odległości",2D)="black"{}
 [NoScaleOffset] _Grain("Faktura",2D)="gray"{}
 [Header(Ziemia)] _SoilDark("Ciemna",Color)=(.3,.5,.2,1) _SoilLight("Jasna",Color)=(.7,.8,.3,1)
 _Speck("Drobiny (alfa: siła)",Color)=(.4,.4,.2,1) _Crack("Spękania",Range(0,1))=0
 [Header(Laty)] _PatchDark("Brzeg łaty",Color)=(1,1,1,1) _PatchLight("Środek łaty",Color)=(1,1,1,1)
 _PatchLevel("Ile łat",Range(0,1))=0 _PatchSoft("Miękkość",Range(.005,.4))=.02 _Plots("Szachownica pól",Range(0,1))=0
 [Header(Droga)] _RoadDark("Ciemna",Color)=(.6,.5,.3,1) _RoadLight("Jasna",Color)=(.9,.8,.6,1) _RoadCrack("Spękania drogi",Range(0,1))=0
 _PaveDark("Fuga bruku",Color)=(.5,.45,.4,1) _PaveLight("Kamień bruku",Color)=(.85,.8,.75,1)
 [Header(Woda)] _Bank("Skarpa",Color)=(.4,.4,.2,1) _Foam("Piana",Color)=(.9,1,.9,1) _Pool("Płycizna",Color)=(.3,.8,.7,1) _Deep("Głębia",Color)=(.1,.5,.6,1)
 _Flow("Falowanie",Range(0,1))=1
}
SubShader {
Tags { "RenderType"="Opaque" "Queue"="Geometry-10" "RenderPipeline"="UniversalPipeline" }
Pass {
Cull Off ZWrite On
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Assets/Map/Shaders/Realm.hlsl"
CBUFFER_START(UnityPerMaterial)
half4 _SoilDark,_SoilLight,_Speck,_PatchDark,_PatchLight,_RoadDark,_RoadLight,_PaveDark,_PaveLight,_Bank,_Foam,_Pool,_Deep;
half _Crack,_PatchLevel,_PatchSoft,_Plots,_RoadCrack,_Flow;
CBUFFER_END
struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 p:TEXCOORD1; };
Out vert(float3 v:POSITION,float2 uv:TEXCOORD0){ Out o; float3 w=TransformObjectToWorld(v); o.pos=TransformWorldToHClip(w); o.uv=uv; o.p=w.xz; return o; }
half4 frag(Out i):SV_Target {
 float4 f=SAMPLE_TEXTURE2D(_Field,sampler_Field,i.uv);
 float road=(f.r-.5)*4,water=(f.g-.5)*4,pave=(f.a-.5)*4,n=f.b;
 float2 p=i.p; float px=max(length(fwidth(p))*.75,.004);
 half4 tile=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p/17.0);
 half4 fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,float2(p.x+p.y,p.y-p.x)/6.7);
 half variation=saturate(.55*n+.58*tile.r+.35*(fine.r-.5)-.08);
 half pathMask=S(road+.025,px+.08);

 // Miedze: działki o lekko różnym odcieniu i kierunku skiby.
 float2 cell=float2(p.x*.97+p.y*.24,p.y*.97-p.x*.24)/float2(11,8.5);
 float id=Hash(floor(cell)+17),turn=step(.5,Hash(floor(cell)+3.7));
 half stripe=.5+.5*sin(lerp(p.x*.97+p.y*.24,p.y*.97-p.x*.24,turn)*4.2);
 float2 rim=abs(frac(cell)-.5); half balk=smoothstep(.45,.5,max(rim.x,rim.y));
 half plot=_Plots*(1-smoothstep(.02,.09,px));
 half3 soil=lerp(_SoilDark,_SoilLight,saturate(variation+_Plots*(id-.5)*.5)).rgb;
 soil*=1+plot*(stripe-.5)*.09-_Plots*balk*.16;

 // Łaty: śnieg, grzęzawisko albo dojrzała trawa. Nie wchodzą na trakt.
 float where_=1-_PatchLevel-(n+.34*(tile.r-.5)+.1*(fine.r-.5))+.5*saturate(.7-road);
 half spot=S(where_,_PatchSoft+px*.1)*step(.001,_PatchLevel);
 half3 patch_=lerp(_PatchDark,_PatchLight,saturate(-where_*9+.3*(fine.r-.5))).rgb;
 half fissure=tile.g*smoothstep(.22,.62,fine.r+.2*n);
 soil*=1-_Crack*(.5*fissure+.12*fine.g)*(1-spot);
 soil+=smoothstep(.6,.8,fine.r)*fine.b*_Speck.rgb*_Speck.a*(1-spot);
 soil=lerp(soil,patch_,spot);
 soil*=1-.29*S(road-.28,px+.18);

 half trail=saturate(.62*variation+.38*saturate(-road*.62));
 half3 worn=lerp(_RoadDark,_RoadLight,trail).rgb*(1-_RoadCrack*(.36*tile.g+.12*fine.g));
 half3 ground=lerp(soil,worn,pathMask);
 half4 slab=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,p/10.0);
 half3 stone=lerp(_PaveLight.rgb*(.86+.28*slab.r),_PaveDark.rgb,smoothstep(.25,.7,slab.g));
 ground=lerp(ground,_PaveDark.rgb,S(pave,px)); ground=lerp(ground,stone,S(pave+.12,px));
 ground*=lerp(.78+.27*tile.a+.18*fine.a+.15*fine.b*(.9-.5*pathMask),1,.35*spot);

 // Skarpa, piana, płycizna i nurt.
 float wave=.05*_Flow*sin(p.x*1.7+p.y*1.1+_Time.y*1.3);
 half3 river=lerp(_Pool,_Deep,saturate(-water*.95+.34*(n-.5)+wave)).rgb;
 river+=_Foam.rgb*(.08+.14*_Flow)*smoothstep(.64,.78,fine.r+wave)*tile.r;
 river=lerp(_Foam.rgb,river,S(water+.13+wave,px));
 ground=lerp(ground,_Bank.rgb,S(water-.27,px));
 ground=lerp(ground,river,S(water,px));
 // Na mapach Last Stand ziemia pod zamkiem należy do rasy. Misje kampanii tego nie włączają.
 if(_TerrainOn>.5) {
    half4 zone=SAMPLE_TEXTURE2D(_Realms,sampler_Realms,i.uv);
    half2 rest=SAMPLE_TEXTURE2D(_Realm5,sampler_Realm5,i.uv).rg;
    ground=Realm(p,zone,rest,ground,road,water,wave,n,px);
 }
 return half4(ground,1);
}
ENDHLSL
}
}
}
