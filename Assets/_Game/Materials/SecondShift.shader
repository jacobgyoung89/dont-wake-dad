Shader "House/Second Shift"
{
 SubShader
 {
    Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
    Pass
    {
        HLSLPROGRAM
        #pragma vertex vert
        #pragma fragment frag
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        struct Input {float4 pos:POSITION; float3 n:NORMAL; half4 color:COLOR; float2 uv:TEXCOORD0;};
        struct Output {float4 clip:SV_POSITION;float3 n:TEXCOORD0;half4 color:COLOR;float2 uv:TEXCOORD1;float3 world:TEXCOORD2;};
        Output vert(Input v)
        {
            Output o;
            o.clip=TransformObjectToHClip(v.pos.xyz);
            o.world=TransformObjectToWorld(v.pos.xyz);
            o.n=TransformObjectToWorldNormal(v.n);
            o.color=v.color;o.uv=v.uv;
            return o;
        }
        half stripe(float x,float w,float aa)
        {
            return 1-smoothstep(w-aa,w+aa,abs(frac(x+.5)-.5));
        }
        half4 frag(Output i):SV_Target
        {
            half3 color=i.color.rgb;
            float2 p=i.uv*6;
            float2 a=clamp(fwidth(p)*.55,.004,.23);
            if(i.color.a<.2)
            {
                half bars=stripe(p.x,.236,a.x)+stripe(p.y,.236,a.y);
                color=lerp(half3(.13,.24,.31),half3(.31,.55,.59),bars*.5);
                color=lerp(color,half3(.90,.65,.41),.69*max(stripe(p.x+.5,.028,a.x),stripe(p.y+.5,.028,a.y)));
                color*=1-.29*max(stripe(p.x,.058,a.x),stripe(p.y,.058,a.y));
            }
            half3 n=normalize(i.n), v=normalize(GetCameraPositionWS()-i.world);
            half3 l=normalize(half3(.52,.78,-.46));
            half key=saturate(.49+.51*dot(n,l));
            half edge=1-saturate(dot(n,v));
            half3 light=half3(.25,.31,.46)+key*half3(.60,.48,.35);
            light+=half3(.20,.12,.06)*saturate(dot(n,v));
            light*=.89+.11*n.y;
            half3 result=color*color*light;
            result+=half3(.11,.19,.32)*edge*edge*edge*saturate(n.y+.53);
            result+=pow(saturate(dot(n,normalize(l+v))),24)*.024;
            return half4(result,1);
        }
        ENDHLSL
    }
 }
}
