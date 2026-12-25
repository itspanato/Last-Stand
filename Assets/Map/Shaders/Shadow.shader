// Płaskie cienie pod modelami. Szablon pilnuje, żeby nakładające się cienie nie ciemniały podwójnie.
Shader "LastStand/Shadow" {
SubShader {
Tags { "RenderType"="Transparent" "Queue"="Transparent-20" "RenderPipeline"="UniversalPipeline" }
Pass {
Cull Off ZWrite Off Blend DstColor Zero
Stencil { Ref 1 Comp NotEqual Pass Replace }
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
UNITY_INSTANCING_BUFFER_START(Props)
UNITY_DEFINE_INSTANCED_PROP(float4,_Inst)
UNITY_INSTANCING_BUFFER_END(Props)
struct In { float3 pos:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct Out { float4 pos:SV_POSITION; half3 local:TEXCOORD0; };
Out vert(In v) {
 UNITY_SETUP_INSTANCE_ID(v);
 Out o;
 o.pos=TransformObjectToHClip(v.pos);
 o.local=half3(v.pos.xz,UNITY_ACCESS_INSTANCED_PROP(Props,_Inst).x);
 return o;
}
half4 frag(Out i):SV_Target {
 half3 plain=half3(.56,.60,.44);
 half2 offset=i.local.xy+half2(.21,-.13);
 half contact=1-smoothstep(.04,.44,dot(offset,offset));
 half rim=smoothstep(.41,1,dot(i.local.xy,i.local.xy));
 half3 soft=lerp(half3(.61,.65,.61)-.24*contact,half3(1,1,1),rim);
 return half4(lerp(plain,soft,i.local.z),1);
}
ENDHLSL
}
}
}
