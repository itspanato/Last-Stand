// Jeden shader dla wszystkich modeli gry: trzy płaskie tony z palety, kontur jako odwrócona powłoka
// i barwa drużyny. Jednostki mają kości zapisane w teksturze _Anim, więc cała armia to kilka wywołań.
// Siatka: normal = cieniowanie, UV0 = (kolor palety, kość, grubość konturu, znacznik konturu).
Shader "LastStand/Toon" {
Properties {
 [NoScaleOffset] _Palette("Paleta",2D)="white"{}
 [NoScaleOffset] _Anim("Kości",2D)="black"{}
 _Inst("Drużyna, klatka, błysk, kraina",Vector)=(4,0,0,0)
}
SubShader {
Tags { "RenderType"="Opaque" "Queue"="Geometry" "RenderPipeline"="UniversalPipeline" }
Pass {
Cull Back
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#pragma shader_feature_local _BONES
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
Texture2D<half4> _Palette; float4 _Palette_TexelSize;
Texture2D<float4> _Anim;
float _LS_Ink; // jeden piksel ekranu w metrach
UNITY_INSTANCING_BUFFER_START(Props)
UNITY_DEFINE_INSTANCED_PROP(float4,_Inst)
UNITY_INSTANCING_BUFFER_END(Props)
struct In { float3 pos:POSITION; float3 normal:NORMAL; float4 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Out { float4 pos:SV_POSITION; float3 normal:TEXCOORD0; nointerpolation float4 look:TEXCOORD1; };
Out vert(In v){
 Out o; UNITY_SETUP_INSTANCE_ID(v);
 float4 inst=UNITY_ACCESS_INSTANCED_PROP(Props,_Inst);
 float3 p=v.pos,n=v.normal;
 #ifdef _BONES
 int x=(int)(v.uv.y+.5)*3,y=(int)(inst.y+.5);
 float4 a=_Anim.Load(int3(x,y,0)),b=_Anim.Load(int3(x+1,y,0)),c=_Anim.Load(int3(x+2,y,0));
 p=float3(dot(a.xyz,p)+a.w,dot(b.xyz,p)+b.w,dot(c.xyz,p)+c.w);
 n=float3(dot(a.xyz,n),dot(b.xyz,n),dot(c.xyz,n));
 #endif
 float3 w=TransformObjectToWorld(p);
 n=normalize(mul((float3x3)GetObjectToWorldMatrix(),n)+float3(0,1e-5,0));
 // Z daleka kontur nie znika: ma co najmniej piksel, ale nigdy więcej niż 2,6 swojej grubości.
 float size=length(GetObjectToWorldMatrix()._m00_m10_m20);
 float ink=v.uv.z*size;
 w+=n*clamp(_LS_Ink*1.15,ink,ink*2.6)*step(1e-5,ink);
 o.pos=TransformWorldToHClip(w); o.normal=n;
 float k=v.uv.x<.5?inst.x:v.uv.x+4;
 o.look=float4(k,v.uv.w,inst.z,inst.w); return o;
}
half4 frag(Out i):SV_Target {
 // Znacznik .25 to materiał Blask Księżycowych Elfów: gaśnie razem z maną, a uniform z ujemną krainą mówi, jak bardzo.
 if(i.look.y>.5) return half4(.024,.0103,.0052,1);
 float d=dot(normalize(i.normal),normalize(float3(-.5,.78,-.42)));
 half3 rgb=_Palette.Load(int3((int)(i.look.x+.5),d>.62?2:(d>-.08?1:0),0)).rgb;
 if(i.look.y>.1 && i.look.w<0) rgb=lerp(rgb,half3(.045,.06,.13)+rgb*half3(.1,.07,.05),min(1,-i.look.w));
 #ifndef _BONES
 // Wspólny materiał dekoracji. Kolory drużyny i sylwetki żołnierzy pozostają bez zmian.
 if(i.look.w>0 && i.look.x>=4.5) {
    half l=dot(rgb,half3(.24,.64,.12));
    half3 tint;
    if(i.look.w<1) tint=rgb*half3(1.09,.92,.78)+half3(.026,.012,.003);
    else if(i.look.w<2) tint=rgb*half3(.46,.79,.78)+l*half3(.03,.08,.28);
    else if(i.look.w<3) tint=rgb*half3(.29,.32,.49)+l*half3(.44,.55,.72);
    else if(i.look.w>=11) tint=rgb*half3(.26,.34,.58)+l*half3(.1,.2,.52);
    else if(i.look.w>=10) tint=rgb*half3(.7,.62,.42)+l*half3(.62,.5,.26);
    else if(i.look.w>=9) tint=rgb*half3(.2,.18,.3)+l*half3(.24,.16,.62);
    else if(i.look.w>=8) tint=rgb*half3(.3,.26,.34)+l*half3(.22,.16,.4);
    else if(i.look.w>=7) tint=rgb*half3(.16,.17,.18)+l*half3(.42,.45,.46);
    else if(i.look.w>=6) tint=rgb*half3(.36,.2,.26)+l*half3(.46,.2,.36);
    else if(i.look.w>=4) tint=l*half3(.6,.57,.52)+rgb*half3(.2,.17,.22);
    else tint=half3(.025,.013,.022)+l*half3(.43,.17,.13)+rgb*half3(.15,.024,.016);
    rgb=lerp(rgb,tint,frac(i.look.w));
 }
 #endif
 return half4(lerp(rgb,half3(1,.95,.82),i.look.z),1);
}
ENDHLSL
}
}
}
