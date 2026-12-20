using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    void Leg(CostumeMesh m,Dye d,int i){
        int s=2*i-1;var u=thigh[i];var k=knee[i];var f=foot[i];
        Vector3 origin=P(.105f*s,0);
        BoneWeight Weight(float y)=>y>.75f?m.Pin(u,hip,InverseLerp(.76f,.975f,y)):m.Pin(k,u,InverseLerp(.428f,.576f,y));
        if(echo){
            m.Use(d.skin);
            m.Loft(k,origin,new[]{(.115f,.025f,.026f,0f),(.275f,.043f,.041f,-.015f),(.44f,.032f,.033f,0f),(.494f,.018f,.02f,.015f)},12);
            m.Jewel(k,origin+P(0,.495f,.016f),.048f,.05f,.05f);
            m.Loft(u,origin,new[]{(.51f,.033f,.039f,.014f),(.613f,.048f,.059f,0f),(.81f,.067f,.071f,0f),(.921f,.048f,.06f,0f)},12);
            m.Use(d.thread);
            for(int j=0;j<3;j++)m.Tape(k,new[]{origin+P(.048f*Sin(j*2),.086f,.052f*Cos(j*2)),origin+P(.057f*Sin(j*2),.45f,.06f*Cos(j*2)),origin+P(.09f*Sin(j*2),.85f,.095f*Cos(j*2))},.0045f,.0045f,.33f,5,t=>Weight(.086f+.77f*t));
        }else{
            // Shin guards sit beneath pleated hakama. Cuff and fabric folds blend across the knees.
            m.Use(d.hide);
            m.Loft(k,origin,new[]{(.083f,.055f,.056f,0f),(.119f,.051f,.057f,0f),(.161f,.054f,.055f,0f),(.26f,.063f,.068f,-.01f),(.379f,.069f,.073f,0f),(.41f,.061f,.068f,0f)},16);
            if(!m.low)for(int j=0;j<6;j++){
                float y=.153f+j*.035f,r=.057f+j*.0028f;
                m.Use(j==0||j==5?d.trim:d.pants);
                m.Loft(k,origin+P(0,y,-.006f),new[]{(-.013f,r,r+.004f,0f),(.015f,r+.002f,r+.006f,0f)},14,0,0,null,
                    (a,t,h)=>P(0,.015f*Sin(a+j*PI),0));
            }
            m.Use(d.pants);
            m.Loft(u,origin,new[]{
                (.345f,.061f,.065f,0f),(.375f,.075f,.08f,0f),(.401f,.073f,.08f,.002f),
                (.428f,.075f,.081f,.004f),(.466f,.069f,.076f,.015f),(.493f,.072f,.079f,.021f),
                (.518f,.071f,.078f,.02f),(.544f,.077f,.089f,.014f),(.568f,.08f,.092f,.011f),
                (.632f,.087f,.104f,.01f),(.72f,.094f,.115f,.007f),(.804f,.1f,.124f,.002f),
                (.875f,.102f,.13f,-.01f),(.936f,.094f,.117f,0f),(.997f,.069f,.101f,0f)
            },40,9,.043f,Weight,(a,t,y)=>P(0,.012f*Sin(2*a+t*16),0));
            // Open coat tails, one for each thigh.
            if(!ghost){
                Vector3 Fold(float x,float t){
                    float a=Lerp(.23f,PI-.27f,x);
                    return P(s*(.033f+Sin(a)*(.168f+t*.064f)+.012f*Sin(28*x+t*2)),
                        .995f-t*(.23f+.138f*x+.025f*Sin(9*x)),
                        (.162f+.028f*t)*Cos(a)-.036f*t);
                }
                m.Use(d.robe);m.Panel(hip,u,21,7,Fold);
                m.Use(d.trim);m.Panel(hip,u,21,2,(x,t)=>Fold(x,.94f+t*.018f)+P(.004f*s,0,.005f*Cos(x*PI)),.94f,.958f);
                m.Use(d.shroud);m.Panel(hip,u,21,2,(x,t)=>Fold(x,.96f+t*.04f)+P(.004f*s,0,.005f*Cos(x*PI)),.96f,1);
            }
        }
        m.Use(ghost?d.skin:d.pants);
        m.Loft(f,P(.11f*s,0),new[]{(.02f,.056f,.133f,.054f),(.055f,.061f,.136f,.054f),(.069f,.057f,.119f,.05f),(.093f,.044f,.079f,.02f),(.14f,.045f,.045f,0f)},16);
        m.Use(d.hide);m.Loft(f,P(.11f*s,0),new[]{(.003f,.058f,.138f,.054f),(.027f,.062f,.14f,.054f)},16);
        if(!m.low){
            m.Use(d.sash);
            m.Tape(f,new[]{P(.048f*s,.038f,.066f),P(.11f*s,.087f,.134f),P(.17f*s,.034f,.055f)},.012f,.009f);
        }
    }
    void Sleeve(CostumeMesh m,Dye d,int i){
        int s=i*2-1;var u=upper[i];var e=elbow[i];
        Vector3 origin=P(.253f*s,0);
        BoneWeight Muscle(float y)=>m.Pin(e,u,InverseLerp(1.045f,1.197f,y));
        if(echo){
            m.Use(d.skin);
            m.Loft(u,origin,new[]{(1.13f,.02f,.027f,0f),(1.265f,.04f,.043f,0f),(1.384f,.061f,.058f,0f),(1.431f,.014f,.023f,0f)},12);
            m.Jewel(e,origin+P(0,1.122f),.038f,.041f,.04f);
            m.Loft(e,origin,new[]{(.85f,.024f,.023f,0f),(1.032f,.037f,.041f,0f),(1.1f,.018f,.021f,0f)},12);
            m.Use(d.sash);
            for(int k=0;k<7;k++){
                var path=new Vector3[13];
                for(int j=0;j<13;j++){
                    float angle=j*.5f+k*.88f;
                    path[j]=origin+P(.051f*Sin(angle),.868f+j*.044f,.055f*Cos(angle));
                }
                m.Tape(e,path,.004f,.005f,1,4,t=>Muscle(.868f+t*.528f));
            }
            if(i==0)return;
        }
        if(!ghost){
            m.Use(d.hide);
            m.Loft(e,P(.267f*s,0),new[]{(.851f,.041f,.048f,.012f),(.996f,.055f,.057f,0f),(1.066f,.043f,.045f,-.006f)},16);
            for(int j=0;j<3;j++){
                float y=.863f+.052f*j,r=.05f+.006f*j;
                m.Use(j==2?d.trim:d.sash);
                m.Loft(e,P(.266f*s,y,.008f),new[]{(-.011f,r,r,0f),(.01f,r,r,0f)},16);
            }
        }
        if(!ghost){
            // Fit the cloth around the upper arm and flex the seam across the elbow.
            m.Use(d.robe);
            m.Loft(u,origin,new[]{
                (1.033f,.066f,.073f,-.004f),(1.052f,.071f,.078f,-.004f),
                (1.081f,.066f,.072f,-.006f),(1.107f,.061f,.065f,-.01f),
                (1.126f,.058f,.066f,-.012f),(1.15f,.063f,.072f,-.009f),
                (1.183f,.061f,.067f,0f),(1.247f,.067f,.079f,.004f),
                (1.304f,.073f,.082f,.001f),(1.374f,.079f,.086f,0f),
                (1.422f,.075f,.082f,0f),(1.458f,.057f,.066f,0f),(1.474f,.036f,.045f,0f),(1.481f,.017f,.021f,0f),(1.483f,0f,0f,0f)
            },32,7,.039f,Muscle,(a,t,y)=>P(-s*.034f*t*t,.008f*Sin(2*a+t*17)*Clamp01((1.483f-y)*24),0));
            m.Use(d.shroud);
            m.Loft(e,P(.258f*s,1.04f,-.004f),new[]{(-.028f,.068f,.075f,0f),(.017f,.074f,.081f,0f)},24);
            m.Use(d.trim);
            m.Loft(e,P(.258f*s,1.04f,-.004f),new[]{(-.015f,.072f,.079f,0f),(-.009f,.073f,.08f,0f)},24);
        }else{
        float cuff=.817f;
        m.Use(echo?d.shroud:d.robe);
        m.Loft(u,origin,new[]{
            (cuff,.112f,.161f,-.018f),(cuff+.03f,.111f,.152f,-.014f),(1.09f,.107f,.137f,-.013f),
            (1.147f,.099f,.121f,-.019f),(1.175f,.107f,.134f,-.022f),(1.28f,.093f,.112f,-.013f),
            (1.393f,.093f,.109f,-.007f),(1.436f,.082f,.09f,0f),(1.462f,.054f,.067f,0f),(1.474f,.027f,.035f,0f),(1.478f,0f,0f,0f)
        },32,8,.065f,Muscle,(a,t,y)=>P(-.037f*s*t*t*t,-.09f*Pow(1-t,4)*(1-Cos(a)),0));
        m.Use(d.shroud);
        m.Loft(e,P(.253f*s,cuff,-.018f),new[]{(-.02f,.116f,.165f,0f),(.025f,.116f,.161f,0f)},28,8,.05f,null,
              (a,t,y)=>P(0,-.089f*(1-Cos(a)),0));
        m.Use(d.trim);m.Loft(e,P(.253f*s,cuff,-.018f),new[]{(-.012f,.12f,.17f,0f),(-.004f,.12f,.17f,0f)},28,8,.048f,null,(a,t,y)=>P(0,-.089f*(1-Cos(a)),0));
        }
        if(role==1&&!ghost){
            for(int j=0;j<4;j++){
                float y=1.39f-j*.053f;
                Vector3 Plate(float x,float t){
                    float a=(x-.5f)*PI*.9f;
                    return P(s*(.253f+(.089f+t*.012f)*Cos(a)),y-.067f*t-.013f*Cos(a),.103f*Sin(a));
                }
                m.Use(d.hide);m.Panel(u,u,10,2,Plate);
                m.Use(d.metal);m.Panel(u,u,10,1,(x,t)=>Plate(x,.86f+t*.14f)+P(.003f*s,0));
            }
        }
    }
    void Wrist(CostumeMesh m,Dye d,int i){
        int s=2*i-1;var h=hand[i];Vector3 origin=P(s*.27f,.868f,.014f);
        m.Use(d.skin);
        m.Loft(h,origin,new[]{(-.094f,.019f,.04f,.001f),(-.075f,.024f,.044f,.003f),(-.038f,.026f,.039f,.003f),(-.01f,.029f,.031f,0f),(.024f,.03f,.032f,0f)},14);
        for(int j=0;j<4;j++){
            float z=-.031f+.021f*j,len=.054f+.013f*Sin(j);
            float inward=i==1?.039f:.018f;
            var ends=origin+P(-s*inward,-.092f-len,z+.006f);
            if(ghost)ends+=P(.014f*s,-.042f,.037f);
            m.Tape(h,new[]{origin+P(0,-.074f,z),origin+P(.002f*s,-.092f-len*.54f,z),ends},.0105f,.0105f,ghost?.1f:.56f,6);
        }
        m.Tape(h,new[]{origin+P(-.012f*s,-.03f,.022f),origin+P(-.039f*s,-.061f,.04f),origin+P(-.043f*s,-.094f,.021f)},.016f,.016f,.56f);
        if(ghost)return;
        m.Use(d.hide);m.Loft(h,origin,new[]{(-.072f,.028f,.046f,0f),(-.019f,.032f,.04f,0f)},12);
    }
    void Weapon(CostumeMesh m,Dye d){
        var h=hand[1];Vector3 c=P(.252f,.769f,.014f);
        m.Use(d.hide);m.Tube(h,.017f,c+P(0,0,-.185f),c+P(0,0,.164f));
        m.Use(d.metal);
        m.Tube(h,.025f,c+P(0,0,-.19f),c+P(0,0,-.164f));
        if(!m.low)for(int i=0;i<9;i++)m.Tube(h,.0185f,c+P(0,0,-.147f+.035f*i),c+P(0,0,-.139f+.035f*i));
        if(ghost){
            Vector3 back=c+P(0,0,-.46f);
            var loop=new Vector3[21];
            for(int j=0;j<=20;j++)loop[j]=back+P(0,.051f*Sin(PI*j/10),.14f*Cos(PI*j/10));
            m.Tube(h,.012f,loop);m.Tube(h,.016f,c+P(0,0,-.33f),c+P(0,0,-.18f));
            m.Use(d.thread);
            for(int j=0;j<4;j++)m.Tape(h,new[]{back,back+P(.12f,.154f,.07f),back+P(.25f,.02f,-.25f),back+P(.21f,-.42f,-.58f-j*.055f),back+P(.36f,-.74f,-.96f-j*.102f)},.005f,.004f,.4f);
            m.Use(Mat("DDC8BB",false,"metal"));
            m.Tape(h,new[]{c+P(0,0,.125f),c+P(0,0,.31f),c+P(0,0,1.06f),c+P(0,0,1.426f)},.023f,.024f,.015f,12);
            return;
        }
        m.Tube(h,.067f,c+P(0,0,.143f),c+P(0,0,.159f));
        Vector3[] arc={c+P(0,0,.154f),c+P(0,0,.196f),c+P(0,0,.415f),c+P(0,.004f,.635f),c+P(0,.017f,.939f),c+P(0,.03f,1f)};
        m.Use(Mat("D7E3EF",false,"metal"));
        m.Tape(h,arc,.022f,.006f,.04f,8,null,Vector3.up);
        m.Use(d.mark);
        for(int j=0;j<arc.Length;j++)arc[j]+=P(0,.02f*(1-Pow(j/5f,2)),0);
        m.Tape(h,arc,.002f,.002f,.04f,5);
    }
}
}
