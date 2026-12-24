// Paski zdrowia, kręgi i efekty: kolor wierzchołka bez światła.
Shader "LastStand/Flat" {
Properties { [Enum(UnityEngine.Rendering.CompareFunction)] _Test("Głębia",Float)=4 }
SubShader {
Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
Pass {
Cull Off ZWrite Off ZTest [_Test] Blend SrcAlpha OneMinusSrcAlpha
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
struct Out { float4 pos:SV_POSITION; half4 c:COLOR; };
Out vert(float3 v:POSITION,half4 c:COLOR){ Out o; o.pos=TransformObjectToHClip(v); o.c=half4(pow(abs(c.rgb),2.2),c.a); return o; }
half4 frag(Out i):SV_Target { return i.c; }
ENDHLSL
}
}
}
