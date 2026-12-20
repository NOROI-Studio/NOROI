Shader "Noroi/Portrait" {
 Properties {
  _MainTex ("Map", 2D) = "white" {}
  _Color ("Tint",Color)=(1,1,1,1)
  _Cut ("Cut",Float)=0
  _Hair ("Hair",Float)=0
 }
 SubShader{
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
  Pass {
   Tags {"LightMode"="UniversalForward"}
   Cull Off
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_fog
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   TEXTURE2D(_MainTex);SAMPLER(sampler_MainTex);
   CBUFFER_START(UnityPerMaterial)
   half4 _Color;
   float _Cut,_Hair;
   CBUFFER_END
   struct V {float4 pos:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0;};
   struct F {float4 pos:SV_POSITION; float3 n:TEXCOORD0;float2 uv:TEXCOORD1;float3 view:TEXCOORD2;float fog:TEXCOORD3;};
   F vert(V v){
    F o;float3 w=TransformObjectToWorld(v.pos.xyz);o.pos=TransformWorldToHClip(w);
    o.n=TransformObjectToWorldNormal(v.n);o.uv=v.uv;o.view=GetCameraPositionWS()-w;o.fog=ComputeFogFactor(o.pos.z);return o;
   }
   half4 frag(F i):SV_Target{
    half4 map=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
    clip(map.a-_Cut);
    float3 n=normalize(i.n);float3 v=normalize(i.view);
    Light key=GetMainLight();
    float k=saturate(dot(n,key.direction)*.62+.38);
    float fill=saturate(dot(n,normalize(v+float3(-.45,.68,.07))));
    float rim=pow(1-saturate(abs(dot(v,n))),3);
    float3 albedo=map.rgb*_Color.rgb;
    float3 light=.2+.35*SampleSH(n)+.45*fill*float3(1,.89,.80)+k*.49*key.color;
    float3 lit=albedo*light+rim*float3(.045,.076,.10)*(1+.26*_Hair);
    float3 halfDirection=normalize(v+key.direction+float3(.0001,0,0));
    float sheen=pow(saturate(dot(n,halfDirection)),lerp(25,55,_Hair));
    lit+=key.color*sheen*lerp(.047,.126,_Hair);
    return half4(MixFog(lit,i.fog),1);
   }
   ENDHLSL
  }
 }
}
