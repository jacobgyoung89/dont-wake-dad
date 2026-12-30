Shader "House/After Hours"
{
 Properties { _MainTex ("Surface atlas", 2D) = "white" {} }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Cull Back
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 struct V {float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0;float2 id:TEXCOORD1;half4 c:COLOR;};
 struct F {float4 p:SV_POSITION;float3 n:TEXCOORD2;float2 uv:TEXCOORD0;float2 id:TEXCOORD1;half4 c:COLOR;float3 view:TEXCOORD3;};
 // A small contact shadow follows the visual pelvis on horizontal surfaces.
 float4 _DadContact;
 F vert(V v){
    F o;
    float3 world=TransformObjectToWorld(v.p.xyz);
    o.view=GetCameraPositionWS()-world;
    o.n=TransformObjectToWorldNormal(v.n);
    o.c=v.c; o.id=v.id;o.uv=v.uv;
    float3 delta=world-_DadContact.xyz;
    float bed=1-smoothstep(.24,.71,-delta.y);
    float2 spread=lerp(float2(.57,.57),float2(.48,1.13),bed);
    float2 local=delta.xz/spread;
    float contact=saturate(1-dot(local,local))*saturate(o.n.y)*_DadContact.w;
    o.c.rgb*=1-.49*contact*saturate(1.25-abs(delta.y+.48));
    // Restrict the quilt correction to the parents' plaid bedspread.
    if (v.id.x==5 && world.y>3.25 && world.y<3.57 && world.x>.4 && world.x<2.14 && world.z>7.26 && world.z<8.79)
        world.y+=.035*saturate(o.n.y)-.017*contact;
    o.p=TransformWorldToHClip(world);
    return o;
 }
 half4 frag(F i):SV_Target{
    float t=round(i.id.x);
    float2 uv=(float2(t-4*floor(t/4),3-floor(t/4))+.012+.976*frac(i.uv))*.25;
    float2 dx=ddx(i.uv)*.244,dy=ddy(i.uv)*.244;
    float scale=min(1,.007/max(.0001,max(length(dx),length(dy))));
    half3 tex=SAMPLE_TEXTURE2D_GRAD(_MainTex,sampler_MainTex,uv,dx*scale,dy*scale).rgb;
    half3 n=normalize(i.n);
    half3 v=normalize(i.view);
    half grain=tex.g;
    half3 variation=half3(ddx(grain),0,ddy(grain));
    n=normalize(n+variation*(t<8?.19:0));
    half edge=1-saturate(abs(dot(n,v)));
    half3 r=reflect(-v,n);
    half3 shine=half3(.28,.42,.68)*(edge*edge+.25*saturate(r.y));
    shine+=half3(1,.78,.5)*pow(saturate(dot(r,half3(-.48,.75,.45))),24);
    return half4(tex*i.c.rgb*i.c.rgb+i.id.y*shine,1);
 }
 ENDHLSL
 }
 }
}
