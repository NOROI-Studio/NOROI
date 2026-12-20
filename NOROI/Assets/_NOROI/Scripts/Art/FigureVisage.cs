using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    void Face(CostumeMesh m,Dye d){
        float jaw=profile.face==0?.075f:.087f;
        m.Use(ghost?Mat("FEF3E8",false,"Kiln"):kin?Mat("FFD1B9",false,"LinenFace"):d.skin);
        {
            // Continuous facial surface. Cheeks, sockets, lips and the bridge share vertices.
            float Bell(float x,float width)=>Exp(-x*x/(width*width));
            var rings=new (float y,float a,float b,float z)[]{
                (1.536f,.016f,.024f,.067f),(1.542f,.035f,.041f,.052f),
                (1.55f,jaw*.66f,.06f,.038f),(1.566f,jaw*.88f,.075f,.029f),
                (1.58f,jaw,.087f,.021f),(1.593f,.082f,.094f,.016f),
                (1.604f,.085f,.096f,.014f),(1.612f,.087f,.098f,.013f),
                (1.618f,.088f,.099f,.012f),(1.624f,.089f,.1f,.011f),
                (1.63f,.091f,.102f,.01f),(1.64f,.092f,.103f,.009f),
                (1.65f,.093f,.104f,.008f),(1.659f,.094f,.105f,.008f),
                (1.669f,.094f,.106f,.008f),(1.678f,.095f,.109f,.007f),
                (1.69f,.096f,.11f,.006f),(1.713f,.097f,.113f,.003f),
                (1.742f,.098f,.112f,0f),(1.772f,.085f,.098f,0f),
                (1.796f,.062f,.074f,0f),(1.811f,.036f,.044f,0f),(1.818f,.001f,.001f,0f)};
            m.Loft(head,Vector3.zero,rings,96,0,0,ghost?y=>m.Pin(head,maw,1-SmoothStep(0,1,InverseLerp(1.574f,1.596f,y))):null,(angle,t,y)=>{
                float x=Abs(Sin(angle))*.093f;
                float nose=Bell(x,.012f)*(.024f*Bell(y-1.625f,.013f)+.014f*Bell(y-1.644f,.029f))
                          +.013f*Bell(x-.012f,.008f)*Bell(y-1.62f,.006f);
                float face=.008f*Bell(x-.051f,.026f)*Bell(y-1.633f,.019f)
                    -.006f*Bell(x-.039f,.021f)*Bell(y-1.657f,.012f)
                    +.006f*Bell(x,.031f)*Bell(y-1.588f,.011f);
                return P(0,0,(face+nose)*Max(0,Cos(angle)));
            },ghost||kin);
            if(!ghost){
            m.Use(Mat(profile.skin==0?"AC675F":"743E38",false,"skin"));
            m.Tape(head,new[]{P(-.024f,1.59f,.109f),P(-.011f,1.592f,.116f),P(0,1.591f,.117f),P(.011f,1.592f,.116f),P(.024f,1.59f,.109f)},.0027f,.0022f,.37f);
            m.Use(Mat(profile.skin==0?"C88070":"935449",false,"skin"));
            m.Jewel(head,P(0,1.585f,.115f),.015f,.0036f,.0027f);
            m.Use(Mat("512F32",false,"skin"));
            m.Tape(head,new[]{P(-.021f,1.589f,.111f),P(0,1.588f,.118f),P(.021f,1.589f,.111f)},.001f,.001f,.25f);
            for(int s=-1;s<=1;s+=2){
                m.Use(d.skin);m.Jewel(head,P(.094f*s,1.637f,.002f),.016f,.03f,.017f);
                m.Use(d.metal);m.Jewel(head,P(.101f*s,1.61f,.009f),.005f,.007f,.005f);
                m.Use(Mat("724237",false,"skin"));m.Jewel(head,P(.011f*s,1.616f,.124f),.0036f,.0015f,.003f);
                Vector3 Eye(float u,float v){
                    float x=.016f+.047f*u;
                    return P(s*x,1.653f+.006f*u+Sin(PI*u)*(.0155f*v-.0062f),
                        .009f+.106f*Sqrt(1-x*x/.00884f)+.006f*Sin(PI*u));
                }
                m.Use(Mat("E6DBCD",false,"skin"));m.Panel(head,head,16,4,Eye);
                var lid=new Vector3[13];var brow=new Vector3[13];
                for(int q=0;q<=12;q++){
                    float u=q/12f;
                    lid[q]=Eye(u,1)+P(0,0,.001f);
                    brow[q]=Eye(u,.5f)+P(.004f*s*u,.019f+.005f*Sin(PI*u),.006f);
                }
                m.Use(d.ink);m.Tape(head,lid,.0022f,.0018f,.5f);
                if(kin&&!m.low){
                   for(int k=0;k<7;k++){
                      var start=Eye(.57f+.067f*k,.95f);
                      m.Tape(head,new[]{start,start+P(.002f*s,.001f,.004f),start+P(.005f*s,.004f,.005f)},.0009f,.0006f,.04f,5);
                   }
                }
                m.Tape(head,brow,.0042f,.0028f,.13f,8,null,Vector3.up);
                var iris=Eye(.49f,.53f)+P(0,0,kin?.0021f:0);
                if(kin){
                   // A curved dark limbus remains visible at oblique angles.
                   m.Use(d.ink);m.Jewel(head,iris,.0086f,.0081f,.0046f,22);
                   iris+=P(0,0,.0029f);
                }
                m.Jewel(head,iris,.0074f,.0076f,.003f,16);
                m.Use(Mat(kin?"704228":"956337",false,"skin"));m.Jewel(head,iris+P(0,-.001f,.002f),.0057f,.0055f,.002f,14);
                m.Use(d.ink);m.Jewel(head,iris+P(0,0,.004f),.0034f,.0046f,.001f);
                m.Use(kin?Mat("E7DCC8",true):d.inner);m.Jewel(head,iris+P(-.002f,.002f,.0056f),.0013f,.0013f,.001f);
                if(!kin&&role!=0){
                    m.Use(d.thread);
                    m.Tape(head,new[]{P(.048f*s,1.643f,.111f),P(.054f*s,1.626f,.101f),P(.056f*s,1.61f,.096f)},.0038f,.002f,.22f);
                }
                if(!kin&&role==1){
                    m.Use(d.hide);
                    m.Tape(formation,new[]{P(.051f*s,1.71f,.096f),P(.094f*s,1.779f,.108f),P(.13f*s,1.87f,.103f),P(.136f*s,1.95f,.079f),P(.124f*s,2.03f,.017f)},.039f,.04f,.035f,12);
                    m.Use(d.mark);
                    m.Tape(formation,new[]{P(.055f*s,1.716f,.137f),P(.1f*s,1.779f,.145f),P(.128f*s,1.86f,.134f),P(.136f*s,1.95f,.098f)},.004f,.004f,.036f);
                }
                if(role==2){
                    m.Use(d.mark);
                    for(int j=0;j<3;j++){
                        float y=1.638f+.02f*j;
                        m.Tape(formation,new[]{P(.075f*s,y,-.028f),P(.148f*s,y+.042f,-.094f),P((.205f+j*.036f)*s,y+.068f+j*.038f,-.126f)},.017f,.017f,.03f);
                    }
                }
            }
        }
            }
        if(ghost){
            Mourning(m,d);
            foreach(int s in new[]{-1,1}){
                m.Use(d.trim);
                m.Tube(head,.002f,P(.076f*s,1.622f,.09f),P(.063f*s,1.61f,.103f),P(.068f*s,1.594f,.094f));
                for(int petal=0;petal<6;petal++){
                   float angle=petal*PI/3;
                   m.Use(petal%2==0?d.thread:d.shroud);
                   m.Jewel(head,P(s*(.101f+.024f*Cos(angle)),1.73f+.024f*Sin(angle),.073f),.017f,.018f,.011f);
                }
                m.Use(d.trim);m.Jewel(head,P(.101f*s,1.73f,.085f),.013f,.013f,.009f);
                m.Tube(head,.002f,P(.117f*s,1.71f,.077f),P(.129f*s,1.61f,.08f),P(.133f*s,1.558f,.077f));
                m.Use(d.thread);m.Jewel(head,P(.133f*s,1.554f,.077f),.008f,.021f,.008f);
                m.Use(d.trim);m.Tube(head,.003f,P(0,1.675f,.129f),P(.013f*s,1.697f,.13f),P(0,1.717f,.134f));
            }
            m.Use(d.mark);m.Jewel(head,P(0,1.697f,.132f),.006f,.009f,.004f);
        }
        Hair(m,d);
    }
    void Hair(CostumeMesh m,Dye d){
        bool tied=!ghost&&profile.hair==0;
        m.Use(d.hair);
        // The front hairline sweeps upward, the nape falls over the collar.
        m.Loft(head,Vector3.zero,new[]{
            (1.602f,.103f,.113f,-.009f),(1.667f,.112f,.128f,-.012f),(1.74f,.113f,.13f,-.007f),
            (1.773f,.112f,.13f,-.005f),(1.811f,.082f,.096f,-.008f),(1.829f,.041f,.057f,-.01f),
            (1.832f,.001f,.001f,-.012f)
        },48,12,.024f,null,(a,t,y)=>{
            float front=SmoothStep(0,1,InverseLerp(.26f,.93f,Cos(a)));
            float n=Pow(1-t,1.6f);
            return P(0,n*(.112f*front+.014f*Sin(a*6)-.009f),-.015f*n*(1-front)+.014f*n*front);
        });
        // Temple strands, independent tips on a second joint.
        for(int i=0;i<(m.low?2:6);i++){
            int s=i%2==0?1:-1;
            float k=i/2;
            float bottom=ghost?1.08f+.093f*k:tied?1.583f+.027f*k:1.426f+.071f*k;
            m.Tape(head,new[]{P(.021f*s,1.816f,.063f),P(.065f*s,1.768f,.114f),P((.078f+.011f*k)*s,1.698f,.098f-.019f*k),
                P((.097f+.011f*k)*s,Lerp(1.705f,bottom,.64f),.082f-.032f*k),P((.091f+.011f*k)*s,bottom,.079f+.017f*k)},
                ghost?.014f:kin?.011f:.024f,ghost?.007f:kin?.006f:.012f,.043f,8,t=>m.Pin(head,tail,.32f*t*t));
        }
        if(!ghost){
            // Staggered locks with a side part. Ends are tapered towards the temples.
            for(int j=0;j<12;j++){
                float u=j/11f,side=j<4?-1:1;
                float x=(u-.5f)*.172f;
                float y=1.705f-.043f*Abs(2*u-1)+.016f*Sin(j*4.5f);
                float z=.143f-.041f*Pow(Abs(2*u-1),2);
                m.Use(j%4==0?Mat(profile.dye==0?"342738":"D2D1D1",false,"hair"):d.hair);
                m.Tape(head,new[]{P(x*.54f-.019f,1.811f,.051f),P(x*.77f-.016f,1.785f,.105f),
                   P(x-.004f,1.749f,z),P(x+.007f*side,Lerp(y,1.74f,.55f),z+.004f),
                   P(x+.014f*side,y,z-.016f)},kin?.011f:.016f,kin?.005f:.009f,.012f,9,null,Vector3.right);
            }
            m.Use(d.hair);
        }
        if(tied){
            m.Jewel(head,P(0,1.821f,-.084f),.07f,.062f,.066f,16);
            m.Jewel(head,P(0,1.846f,-.103f),.066f,.058f,.069f,16);
            for(int j=0;j<6;j++){
                float x=(j-2.5f)*.015f;
                m.Tape(head,new[]{P(x*.72f,1.848f,-.106f),P(x,1.825f,-.161f),P(x*1.23f,1.742f,-.19f),P(x*.8f+.016f,1.594f+.044f*Cos(j),-.198f)},.018f,.015f,.07f,8,t=>m.Pin(head,tail,t));
            }
            m.Use(d.sash);
            m.Loft(head,P(0,1.809f,-.084f),new[]{(-.01f,.069f,.075f,0f),(.013f,.072f,.078f,0f)},18);
            m.Use(d.metal);
            m.Tube(head,.004f,P(-.116f,1.799f,-.091f),P(.122f,1.842f,-.09f));
            m.Jewel(head,P(.119f,1.842f,-.09f),.011f,.011f,.011f);
        }else{
            int count=m.low?8:18;
            for(int j=0;j<count;j++){
                float u=j/(float)(count-1)*2-1;
                float length=(ghost?1.055f:.339f)+.064f*Cos(j*4.1f)-.125f*Abs(u);
                m.Tape(head,new[]{P(.067f*u,1.783f,-.082f),P(.105f*u,1.673f,-.136f+.071f*u*u),
                 P(.121f*u,1.54f,-.172f+.045f*u*u),
                 P(.146f*u+.015f*Sin(j),1.53f-length*.45f,-.218f+.044f*u*u),
                 P(.151f*u+.019f*Cos(j),1.53f-length*.84f,-.245f),
                 P(.165f*u+.025f*Sin(j),1.51f-length,-.262f+.024f*Cos(j))},
                 .031f,.024f,.016f,8,t=>m.Pin(head,tail,t));
            }
            m.Use(d.sash);m.Tube(head,.006f,P(-.113f,1.72f,-.067f),P(.114f,1.744f,-.076f));
            m.Use(d.metal);m.Jewel(head,P(.113f,1.742f,-.076f),.011f,.011f,.011f);
        }
    }
    void Haori(CostumeMesh m,Dye d){
        m.Use(d.shroud);
        m.Loft(hip,Vector3.zero,new[]{
            (.052f,.382f,.319f,-.12f),(.129f,.355f,.308f,-.118f),(.24f,.323f,.298f,-.097f),(.39f,.293f,.25f,-.07f),
            (.61f,.272f,.212f,-.032f),(.835f,.25f,.18f,-.005f),(.958f,.182f,.14f,0f)
        },56,12,.073f,null,(a,t,y)=>P(.016f*Cos(5*t+a),.043f*Sin(7*a)*(1-t),0));
        for(int s=-1;s<=1;s+=2){
            Vector3 Strip(float x,float t){
                float angle=(.075f+x*1.59f+t*.32f);
                return P(s*(.19f+.232f*t)*Sin(angle),
                     .968f-(.89f+.084f*Sin(17*x))*t,
                     (.158f+t*.205f)*Cos(angle)+.021f*Sin(17*x)-.074f*t);
            }
            m.Use(d.robe);m.Panel(hip,ribbon[(s+1)/2],25,9,Strip);
            m.Use(d.trim);m.Panel(hip,ribbon[(s+1)/2],22,1,(x,t)=>Strip(x,.859f+t*.015f)+P(.004f*s,0,.004f));
            m.Use(d.thread);
            for(int j=0;j<(m.low?3:10);j++){
                float f=j/10f;
                var thread=new[]{P(s*.111f,1.016f,-.142f),P(s*.241f,.55f,-.27f),P(s*(.3f+f*.25f),.11f,-.48f),P(s*(.43f+f*.36f),.045f,-.821f),P(s*(.55f+.42f*Sin(j)),.11f,-1.47f+.28f*Cos(j))};
                m.Tape(hip,thread,.004f,.004f,.2f,4,t=>m.Pin(hip,ribbon[(s+1)/2],t));
            }
            if(!m.low){
                m.Use(d.inner);
                for(int j=0;j<14;j++){
                    float y=.296f+j*.038f;
                    m.Tube(hip,.003f,P(s*.083f,y,.221f-.076f*y),P(s*.126f,y+.012f,.21f-.076f*y));
                }
            }
        }
    }
    void Puppet(CostumeMesh m,Dye d){
        m.Use(d.hide);
        m.Loft(hip,Vector3.zero,new[]{(.813f,.133f,.096f,0f),(.93f,.155f,.117f,0f),(1.01f,.109f,.092f,0f)},18);
        m.Use(d.skin);
        m.Loft(chest,Vector3.zero,new[]{(1.117f,.082f,.073f,0f),(1.245f,.155f,.105f,0f),(1.37f,.2f,.118f,0f),(1.428f,.231f,.089f,0f),(1.488f,.075f,.063f,0f)},20,6,.036f);
        m.Use(d.ink);m.Tube(neck,.041f,P(0,1.416f),P(0,1.589f));
        m.Loft(head,Vector3.zero,new[]{(1.534f,.029f,.038f,.021f),(1.59f,.067f,.062f,.026f),(1.69f,.089f,.082f,.018f),(1.759f,.071f,.068f,.014f),(1.79f,.01f,.01f,0f)},16);
        m.Use(d.skin);
        m.Panel(head,head,14,11,(x,y)=>{
            float a=Lerp(-1.85f,.594f+.149f*Sin(19*y),x);
            float radius=.076f+.023f*Sin(y*PI);
            return P(radius*Sin(a),1.557f+.218f*y+.027f*x,.012f+radius*Cos(a));
        });
        m.Use(d.mark);m.Jewel(head,P(.051f,1.65f,.091f),.009f,.015f,.006f);
        for(int k=0;k<(m.low?6:19);k++){
            float a=2*PI*k/19;
            m.Use(k%3==0?d.thread:d.hide);
            Vector3[] cord=new Vector3[18];
            for(int j=0;j<18;j++){
                float t=j/17f;
                cord[j]=P((.129f-.042f*Sin(PI*t)+.11f*t*t)*Sin(a+t*6),
                    .93f+t*.49f,(.11f+.022f*Sin(t*12))*Cos(a+t*6));
            }
            m.Tape(hip,cord,.007f,.008f,.8f,4,t=>m.Pin(hip,chest,t));
        }
        m.Use(d.thread);
        for(int k=0;k<9;k++){
            float y=1.577f+.021f*k;
            m.Tape(head,new[]{P(-.068f,y,.078f),P(-.003f,y+.017f,.115f),P(.084f,y-.011f,.086f)},.004f,.003f,.28f);
        }
        m.Use(d.shroud);
        for(int j=0;j<6;j++){
            m.Panel(hip,ribbon[j%2],4,8,(x,t)=>P((j-2.5f)*.062f+(x-.5f)*.08f+.032f*t*Sin(j+t*7),
                .992f-t*(.42f+.13f*Sin(j*3.7f)+x*.086f),-.107f-t*.162f));
        }
    }
}
}
