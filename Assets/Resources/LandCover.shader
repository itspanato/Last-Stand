// Aktywne spaczenie i grzybnia. Kolce i zarodniki używają palety modeli.
// Wstęgi lawy w siatkach Plama i Ziemia mają odwróconą kolejność wierzchołków.
Shader "LastStand/LandCover" {
Properties {
 [NoScaleOffset] _Palette("Paleta",2D)="white"{}
 [NoScaleOffset] _Grain("Faktura",2D)="gray"{}
 _Fungi("Grzybnia",Float)=0
}
SubShader {
Tags { "RenderType"="Opaque" "Queue"="Geometry-5" "RenderPipeline"="UniversalPipeline" }
Pass {
Cull Off ZWrite On
HLSLPROGRAM
#pragma target 3.5
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
TEXTURE2D(_Grain); SAMPLER(sampler_Grain);
Texture2D<half4> _Palette;
float _Fungi;
struct In { float3 pos:POSITION; float3 normal:NORMAL; float4 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Out { float4 pos:SV_POSITION; float2 p:TEXCOORD0; nointerpolation float3 style:TEXCOORD1; };
Out vert(In v) {
 UNITY_SETUP_INSTANCE_ID(v);
 Out o;
 float3 w=TransformObjectToWorld(v.pos);
 // Bez odwróconej otoczki konturu. Pierwsza warstwa to grunt, druga to żyłki.
 o.pos=v.uv.w>.5 ? float4(0,0,0,1) : TransformWorldToHClip(w);
 o.p=w.xz;
 float d=dot(TransformObjectToWorldNormal(v.normal),normalize(float3(-.5,.78,-.42)));
 float layer=_Fungi>.5 ? (v.pos.y<.016 ? 0 : (v.normal.y>.999 ? 1 : 2))
                        : (v.normal.y>.999 ? 0 : (v.normal.y<-.999 ? 1 : 2));
 o.style=float3(layer,v.uv.x+4,d>.62?2:(d>-.08?1:0));
 return o;
}
half4 frag(Out i):SV_Target {
 half4 field=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,i.p/17.0);
 half4 fine=SAMPLE_TEXTURE2D(_Grain,sampler_Grain,float2(i.p.x+i.p.y,i.p.y-i.p.x)/6.7);
 if(i.style.x>1.5) return _Palette.Load(int3(i.style.yz+.5,0));
 half mixValue=saturate(field.r+.46*(fine.r-.5));
 half3 rgb;
 if(_Fungi>.5) {
    half3 loam=lerp(half3(.145,.076,.056),half3(.415,.246,.113),mixValue);
    rgb=lerp(loam,half3(.076,.158,.066),smoothstep(.59,.78,mixValue));
    rgb+=field.g*half3(.11,.072,.022);
    if(i.style.x>.5) rgb=lerp(half3(.47,.33,.13),half3(.96,.91,.54),fine.r);
 } else {
    rgb=lerp(half3(.024,.012,.026),half3(.166,.048,.045),mixValue);
    half heat=field.g*smoothstep(.33,.75,fine.r+.2*field.b);
    rgb+=heat*half3(.74,.081,.009);
    if(i.style.x>.5) {
       half glow=saturate(mixValue+.12*sin(_Time.y*1.6+i.p.x+i.p.y*.6));
       rgb=lerp(half3(.65,.044,.008),half3(1,.38,.034),glow);
    }
 }
 return half4(rgb*(.76+.31*field.a+.18*fine.a+.12*fine.b),1);
}
ENDHLSL
}
}
}
