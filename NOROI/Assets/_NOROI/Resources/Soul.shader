Shader "Noroi/Wisp" {
 Properties { _NoiseTex("Flow",2D)="white"{} _Color("Tint",Color)=(.12,.95,1,1) _Fade("Dissolution",Range(0,1))=0 _Rim("Edge fire",Range(0,3))=1 _Flow("Flow",Float)=1 }
 SubShader {Tags{"Queue"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass{ZWrite Off Cull Off Blend SrcAlpha One
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_NoiseTex);SAMPLER(sampler_NoiseTex);
 float4 _Color;float _Fade,_Rim,_Flow;
 struct V{float4 p:SV_POSITION;float2 uv:TEXCOORD0;float f:TEXCOORD1;float4 c:COLOR;};
 V vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0,float4 c:COLOR){
    V o;float3 w=TransformObjectToWorld(p);
    w.xz+=.035*_Flow*uv.y*float2(sin(w.y*19-_Time.y*6),cos(w.y*16-_Time.y*4));
    o.p=TransformWorldToHClip(w);o.uv=uv;o.c=c;
    o.f=1-abs(dot(TransformObjectToWorldNormal(n),GetWorldSpaceNormalizeViewDir(w)));return o;}
 half4 frag(V i):SV_Target{
    half n=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,i.uv*float2(1.8,.8)-float2(.1,.71)*_Time.y).r;
    half d=n-_Fade-_Flow*.56*smoothstep(.41,1,i.uv.y);
    clip(d);half rim=1-smoothstep(0,.09,d);
    return half4((_Color.rgb*(.65+n+i.f*i.f)+_Rim*rim*.35)*i.c.rgb,_Color.a*i.c.a);
 }
 ENDHLSL
 }
 }
}