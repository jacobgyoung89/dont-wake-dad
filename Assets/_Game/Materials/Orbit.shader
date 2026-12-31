Shader "After Hours/Orbit"
{
    Properties { _MainTex("Picture", 2D) = "black" {} }
    SubShader
    {
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Out { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Out vert(float4 p:POSITION,float2 uv:TEXCOORD0)
            {
                Out o; o.pos=TransformObjectToHClip(p.xyz); o.uv=uv; return o;
            }
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            half4 frag(Out i):SV_Target
            {
                float2 d=i.uv*2-1;
                float2 q=d*(1+.019*dot(d,d));
                if(max(abs(q.x),abs(q.y))>1) discard;
                half3 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,q*.5+.5).rgb;
                return half4(c*(1-.15*dot(d,d))*(.94+.06*sin(i.uv.y*392)),1);
            }
            ENDHLSL
        }
    }
}
