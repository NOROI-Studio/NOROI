Shader "Noroi/BlackSilk" {
 Properties { _NoiseTex("Flow",2D)="white"{} _Tint("Pigment",Color)=(1,.08,.02,1) _Phase("Cycle",Vector)=(0,0,0,0)}
 SubShader {Tags{"Queue"="Transparent-5" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
 Pass{ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_NoiseTex);SAMPLER(sampler_NoiseTex);
 CBUFFER_START(UnityPerMaterial)
 float4 _Tint,_Phase;
 CBUFFER_END
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
    V o; o.uv=uv;
    float u=uv.x*6.2831853, v=uv.y,t=_Phase.x,k=_Phase.y;
    float lobes=sin(9*u+2*t)+.45*sin(17*u-6*t)+.36*sin(24*u+5*t);
    float twist=_Phase.z;
    float a=u+twist*(v*.72+t*1.35)+.065*lobes*v;
    float r=.96+.043*lobes;
    if(k<.5){
       r*=v;
       p.y=.014+.02*v;
    }else{
       r*=lerp(.58,1.06,v)+.105*sin(v*5+t*7+3*u);
       p.y=v*(.82+.21*lobes);
    }
    p.xz=float2(cos(a),sin(a))*r;
    o.pos=TransformObjectToHClip(p);return o;
 }
 half4 frag(V i):SV_Target{
    float u=i.uv.x,v=i.uv.y,t=_Phase.x;
    float2 p=float2(5*u,v*1.25-1.7*t);
    half n=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,p).r;
    half f=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,p*float2(2,1.3)+float2(.1,-t)).r;
    half grit=saturate(n*.7+f*.55);
    half edge,core;
    if(_Phase.y<.5){
       half crack=abs(frac(u*17+n*.75+f*.35)-.5);
       half rim=abs(v-.86+.06*grit);
       edge=max(.075-crack,.07-rim)*8;
       core=max(.024-crack,.019-rim)*36;
       edge+=.25*(1-v);
    }else{
       edge=grit+.36-v*.99;
       core=edge-.36+f*.22;
    }
    half a=saturate(edge*4)*smoothstep(0,.085,v)*smoothstep(0,.15,1-v)*_Phase.w;
    half3 color=lerp(half3(.013,.005,.024),_Tint.rgb*1.65,smoothstep(.03,.46,core));
    color+=half3(1,.81,.55)*smoothstep(.53,.88,core);
    return half4(color,a);
 }
 ENDHLSL
 }
 }
}