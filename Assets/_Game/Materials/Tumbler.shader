Shader "House/Tumbler"
{
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct V {float4 p:POSITION;float3 n:NORMAL;};
 struct F {float4 p:SV_POSITION;float3 n:TEXCOORD0;float3 v:TEXCOORD1;};
 F vert(V i){
   F o;o.p=TransformObjectToHClip(i.p.xyz);
   o.n=TransformObjectToWorldNormal(i.n);
   o.v=GetCameraPositionWS()-TransformObjectToWorld(i.p.xyz);return o;
 }
 half4 frag(F i):SV_Target{
   half f=1-abs(dot(normalize(i.v),normalize(i.n)));
   return half4(.38,.78,.93,.074+.5*f*f);
 }
 ENDHLSL
 }
 }
}
