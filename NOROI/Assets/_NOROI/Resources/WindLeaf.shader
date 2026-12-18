Shader "Noroi/WindLeaf" {
 Properties{_NoiseTex("Grain",2D)="white"{} _Wind("Wind",Range(0,2))=1 _Peace("Dawn",Range(0,1))=0}
 SubShader{Tags{"Queue"="Geometry" "RenderPipeline"="UniversalPipeline"}
 Pass{Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_fog
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_NoiseTex);SAMPLER(sampler_NoiseTex);float _Wind,_Peace;
 struct V{float4 pos:SV_POSITION;float3 uv:TEXCOORD0;float4 color:COLOR;};
 V vert(float4 p:POSITION,half4 c:COLOR,float2 uv:TEXCOORD0,float3 normal:NORMAL){
 V o;float3 w=TransformObjectToWorld(p.xyz);
 float t=w.x*.74+w.z*.4+_Time.y*1.85;
 w.x+=_Wind*uv.y*(.036*sin(t)+.014*cos(t*2.21))*clamp(w.y,.3,2.5);
 o.pos=TransformWorldToHClip(w);o.uv=float3(uv,ComputeFogFactor(o.pos.z));
 Light l=GetMainLight();
 float glow=c.a;float3 base=SRGBToLinear(c.rgb);
 float light=.23+.25*abs(dot(l.direction,normal))+.35*uv.y;
 o.color=float4(base*light+base*glow*1.8,smoothstep(10,76,length(_WorldSpaceCameraPos-w)));
 if(glow>.01)o.color.rgb=lerp(o.color.rgb,float3(1.2,.86,.54),_Peace);
 return o;}
 half4 frag(V i):SV_Target{
 float n=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,i.uv.xy).r;
 half3 col=i.color.rgb*(.7+n*.52+.15*abs(2*i.uv.x-1));
 col=lerp(col,lerp(half3(.14,.19,.28),half3(.51,.38,.29),_Peace),i.color.a*.85);
 return half4(col,1);
 }
 ENDHLSL
 }
 }
}
