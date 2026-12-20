Shader "Noroi/Distance" {
 SubShader { Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 struct Data {float4 position:POSITION;float3 normal:NORMAL;half4 color:COLOR;};
 struct Pixel {float4 pos:SV_POSITION;half3 rgb:TEXCOORD0;float fog:TEXCOORD1;};
 Pixel vert(Data v){
   Pixel p;p.pos=TransformObjectToHClip(v.position.xyz);
   float3 n=TransformObjectToWorldNormal(v.normal);
   Light key=GetMainLight();
   p.rgb=v.color.rgb*(.14+.69*SampleSH(n)+saturate(dot(n,key.direction))*key.color+v.color.a*2);
   p.fog=ComputeFogFactor(p.pos.z);return p;
 }
 half4 frag(Pixel i):SV_Target{return half4(MixFog(i.rgb,i.fog),1);}
 ENDHLSL
 }
 }
}
