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
struct In { float3 pos:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
float4 vert(In v):SV_POSITION { UNITY_SETUP_INSTANCE_ID(v); return TransformObjectToHClip(v.pos); }
half4 frag():SV_Target { return half4(.56,.60,.44,1); }
ENDHLSL
}
}
}
