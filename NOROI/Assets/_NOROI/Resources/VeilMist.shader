Shader "Noroi/GroundMist" {
 Properties{_NoiseTex("Noise",2D)="gray"{} _Opacity("Thickness",Float)=.36}
 SubShader{Tags{"Queue"="Transparent-10" "RenderPipeline"="UniversalPipeline"}
 Pass{Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float _Opacity;
 TEXTURE2D(_NoiseTex);SAMPLER(sampler_NoiseTex);
 struct V{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float3 world:TEXCOORD1;};
 V vert(float4 p:POSITION,float2 uv:TEXCOORD0){V o;o.world=TransformObjectToWorld(p.xyz);o.pos=TransformWorldToHClip(o.world);o.uv=uv;return o;}
 half4 frag(V i):SV_Target{
 float2 uv=i.world.xz*.058+float2(i.world.y*.14,i.world.y*.19);
 float2 drift=float2(_Time.y*.009,0);
 float n=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,uv+drift).r;
 n*=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,uv*2.5-drift).g;
 float fade=smoothstep(2,7,length(i.world-_WorldSpaceCameraPos))*saturate(1-length(i.uv*2-1));
 return half4(.09,.135,.206,fade*n*_Opacity);
 }
 ENDHLSL
 }
 }
}