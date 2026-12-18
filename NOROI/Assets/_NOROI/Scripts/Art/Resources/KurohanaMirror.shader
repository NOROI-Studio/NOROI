Shader "NOROI/KurohanaMirror"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 local : TEXCOORD0;
            };
            Varyings Vert(float3 positionOS : POSITION)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(positionOS);
                o.local = positionOS.xy;
                return o;
            }
            float Dust(float2 v)
            {
                float3 p=frac(float3(v.xyx)*float3(.1031,.1030,.0973));
                p+=dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float4 Frag(Varyings i) : SV_Target
            {
                float2 glass=i.local;
                float3 eye=TransformWorldToObject(GetCameraPositionWS());
                float2 p=glass+clamp(eye.xy/max(1.,eye.z),-1.,1.)*.34;
                p.x+=.015*sin(35*p.y+_Time.y*3)+.035*sin(_Time.y);
                p.y-=.17+.032*sin(_Time.y*1.4);
                float2 uv=p/float2(.285,.415);
                float vignette=1-smoothstep(.46,1.,length(glass/float2(.84,1.58)));
                float3 color=float3(.062,.123,.162)*(.45+vignette*.8);
                float robe=1-smoothstep(.56,.575,length(float2(p.x,(p.y+1.12)*.88)));
                color=lerp(color,float3(.23,.026,.036),robe);
                float neck=step(-.71,p.y)*step(p.y,-.27)*step(abs(p.x),.114);
                color=lerp(color,float3(.31,.34,.35),neck);
                float hair=1-smoothstep(1.01,1.036,length(float2(p.x/.417,max(0.,p.y)/.545)));
                hair*=smoothstep(-1.21,-.72,p.y+.077*sin(p.x*126));
                hair*=step(.24,p.y+abs(p.x)*2.75);
                color=lerp(color,float3(.008,.009,.017),hair);
                uv.x*=1.-.147*uv.y;
                float mask=1-smoothstep(.972,1.,length(uv));
                float glow=saturate(.87-.44*dot(uv,uv)-.42*uv.x+.19*uv.y);
                color=lerp(color,float3(.9,.81,.71)*glow,mask);
                float dust=Dust(floor(glass*343));
                color*=.62+.39*dust;
                color+=.023*(.5+.5*cos(glass.y*154.+glass.x*18.));
                float crack=abs(abs(glass.x+.27*glass.y-.13)-.29+sin(glass.y*22)*.019+.014*dust);
                color+=.19*(1-smoothstep(0.,.008,crack));
                color*=.32+.68*vignette;
                return float4(color,1);
            }
            ENDHLSL
        }
    }
}
