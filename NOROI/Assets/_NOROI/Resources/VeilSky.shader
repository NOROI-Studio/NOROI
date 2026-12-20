Shader "Noroi/VeilSky" {
 Properties{_NoiseTex("Cloud field",2D)="white"{} _Peace("Dawn",Range(0,1))=0}
 SubShader{Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
 Cull Off ZWrite Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_NoiseTex);SAMPLER(sampler_NoiseTex);
 float _Peace;
 struct V{float4 pos:SV_POSITION;float3 d:TEXCOORD0;};
 V vert(float4 p:POSITION){V o;o.pos=TransformObjectToHClip(p.xyz);o.d=p.xyz;return o;}
 half4 frag(V i):SV_Target{
 float3 d=normalize(i.d);
 float a=max(0,d.y);
 float2 uv=d.xz/(.23+a)*.19;
 float2 wind=float2(_Time.y*.0016,0);
 half3 cloud=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,uv+wind).rgb;
 half3 fine=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,uv*3.7-wind).rgb;
 float3 axis=normalize(float3(-.104,.167,1));
 float r=length(d-axis);
 float3 horizon=lerp(float3(.34,.293,.31),float3(.96,.555,.28),_Peace);
 float3 top=lerp(float3(.018,.041,.105),float3(.12,.33,.48),_Peace);
 float3 sky=lerp(horizon,top,saturate(pow(a*1.8,.57)));
 float3 moon=float3(1.14,.91,.67);
 sky+=.32*moon*exp(-10*r);
 float maria=SAMPLE_TEXTURE2D(_NoiseTex,sampler_NoiseTex,(d.xy-axis.xy)*6).b;
 sky=lerp(sky,moon*(1.4+.7*maria),1-smoothstep(.047,.0485,r));
 float cover=smoothstep(.37,.8,cloud.r+.26*fine.g-.1*cloud.g);
 sky=lerp(sky,top*.7+float3(.08,.085,.115)*cloud.b+moon*.38*exp(-r*7),cover*.84);
 sky+=float3(.07,.08,.09)*fine.r*cloud.g;
 sky*=lerp(float3(.135,.18,.32),float3(1,1,1),max(_Peace,1-smoothstep(.05,.16,r)));
 return half4(sky,1);
 }
 ENDHLSL
 }
 }
}
