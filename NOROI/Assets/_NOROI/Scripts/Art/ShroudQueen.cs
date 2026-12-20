using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    // The shrine widow is built directly on the combat rig, including her four dorsal limbs.
    void ShroudQueen(CostumeMesh m,Dye d){
       var ivory=Mat("C9BBA9",false,"skin");
       var tendon=Mat("651320",false,"wet");
       var voidSkin=Mat("120F1B",false,"wet");
       var vein=Mat("F33627",true);
       var brass=Mat("B58455",false,"metal");
       BoneWeight Torso(float y)=>y<1.13f?m.Pin(hip,spine,InverseLerp(.96f,1.13f,y)):m.Pin(spine,chest,InverseLerp(1.13f,1.3f,y));
       m.Use(voidSkin);
       m.Loft(chest,Vector3.zero,new[]{
         (.84f,.179f,.12f,0f),(.93f,.204f,.144f,0f),(1.03f,.133f,.102f,0f),
         (1.13f,.107f,.086f,0f),(1.21f,.135f,.106f,0f),(1.3f,.164f,.129f,0f),
         (1.4f,.212f,.121f,0f),(1.45f,.191f,.097f,0f),(1.49f,.079f,.069f,0f)
       },54,11,.027f,Torso);
       m.Use(ivory);
       m.Loft(neck,Vector3.zero,new[]{(1.427f,.071f,.07f,0f),(1.48f,.059f,.054f,0f),
         (1.54f,.041f,.046f,.005f),(1.62f,.057f,.061f,.018f)},36,7,.033f,y=>m.Pin(chest,head,InverseLerp(1.46f,1.591f,y)));
       m.Use(brass);
       for(int i=0;i<6;i++){
          float h=1.45f+i*.022f,r=.076f-i*.0045f;
          var collar=new Vector3[29];
          for(int j=0;j<29;j++){float a=j*PI/14;collar[j]=P(r*Cos(a),h+.006f*Sin(2*a),r*Sin(a));}
          m.Tube(neck,.004f,collar);
       }
       m.Use(d.shroud);
       m.Loft(hip,Vector3.zero,new[]{(.046f,.402f,.39f,-.155f),(.19f,.34f,.31f,-.099f),(.46f,.24f,.235f,-.051f),
          (.78f,.221f,.174f,0f),(.93f,.202f,.15f,0f),(1.05f,.135f,.109f,0f)},72,18,.062f,null,
          (a,t,y)=>P(0,(.081f*Sin(9*a)+.023f*Cos(17*a))*(1-t),.026f*Sin(t*5+a)));
       for(int b=0;b<2;b++){
          int s=b*2-1;
          // Overlapping plates follow the breathing chest.
          for(int j=0;j<9;j++){
             float u=j/8f,y=1.095f+.039f*j,r=.124f+u*.084f;
             var path=new Vector3[21];
             for(int k=0;k<=20;k++){
                float v=k/20f,a=v*PI*.87f+.22f;
                path[k]=P(s*(r*Sin(a)+.014f),y+v*.04f-.043f*Cos(a*1.28f),-r*.79f*Cos(a));
             }
             m.Use(j%3==0?brass:ivory);
             m.Tape(chest,path,.014f,.013f,.075f,10,v=>Torso(y),Vector3.up);
          }
          // Jointed arms taper into long hooked sewing needles.
          Vector3 shoulder=P(.227f*s,1.427f),wrist=P(.27f*s,.875f,.014f);
          m.Use(tendon);
          m.Tape(upper[b],new[]{shoulder,P(.25f*s,1.29f),P(.258f*s,1.122f),P(.265f*s,.97f),wrist},
             .066f,.055f,.39f,14,u=>m.Pin(upper[b],elbow[b],SmoothStep(0,1,InverseLerp(.4f,.6f,u))));
          m.Use(ivory);
          m.Jewel(upper[b],shoulder,.085f,.071f,.072f,20);
          for(int k=-1;k<=1;k++){
             m.Tape(elbow[b],new[]{P(.26f*s,1.126f,.027f*k),P(.306f*s,1.03f,.033f*k),P(.278f*s,.88f,.014f*k)},.019f,.012f,.26f);
          }
          m.Jewel(hand[b],wrist+P(0,-.042f,.012f),.034f,.071f,.054f,14);
          for(int j=-2;j<=2;j++){
             var p=wrist+P(0,-.071f,.023f*j);
             m.Use(j==2?brass:ivory);
             m.Tape(hand[b],new[]{p,p+P(s*.019f,-.064f,.011f*j),p+P(-s*.006f,-.145f,.017f*j),
                p+P(-s*.057f,-.222f+.013f*Abs(j),.023f*j+.061f)},.013f,.012f,.018f,9);
          }
          for(int j=0;j<8;j++){
             float angle=j*.38f;
             m.Use(j%3==0?d.robe:d.shroud);
             Vector3 Hem(float x,float v){
                float a=angle+x*.49f-.061f+.31f*v;
                float r=.148f+.112f*Sin(v*PI)+.39f*v*v+.019f*Sin(x*7+j+v*6);
                return P(s*r*Sin(a),1.037f-v*(.79f+.196f*Sin(5*j)+.089f*Sin(4*x+j)),r*Cos(a)-.237f*v*v);
             }
             m.Panel(hip,ribbon[b],9,17,Hem);
             m.Use(j%2==0?brass:tendon);m.Panel(hip,ribbon[b],1,13,(x,y)=>Hem(.027f*x,y)+P(.004f*s,0,.003f));
          }
          for(int j=0;j<7;j++){
             float f=j/6f;
             m.Use(j%2==0?d.shroud:d.robe);
             m.Panel(chest,cloak,10,19,(x,v)=>{
                float a=f+.164f*x;
                return P(s*(.176f+.61f*v)*Cos(a*1.36f),1.46f+.055f*Sin(a*8)-v*(1.124f+.262f*Cos(j*2.4f)+.073f*Sin(x*9)), 
                      -.069f-.85f*v*(a+.23f)+.062f*Sin(x*7+v*9));
             });
          }
       }
       m.Use(tendon);m.Jewel(chest,P(0,1.31f,.145f),.065f,.097f,.039f,22);
       m.Use(vein);m.Jewel(chest,P(0,1.314f,.186f),.012f,.046f,.007f,12);
       NeedleLegs(m,d);
       VeiledFace(m,d,ivory,tendon,voidSkin,brass);
    }
    void VeiledFace(CostumeMesh m,Dye d,Material ivory,Material red,Material abyss,Material gold){
       var pearl=Mat("FDD3B6",true);
       m.Use(Mat("EBDECA",false,"Kiln"));
       float Bell(float x,float w)=>Exp(-x*x/(w*w));
       var sections=new (float,float,float,float)[49];
       for(int i=0;i<=48;i++){
          float t=i/48f,r=Sqrt(Max(.0003f,1-Pow(2*t-1,2)));
          sections[i]=(1.506f+.329f*t,.116f*r*(.53f+.53f*SmoothStep(0,1,t*1.82f)),.114f*r,.017f+.049f*Pow(1-t,3));
       }
       m.Loft(head,Vector3.zero,sections,94,0,0,y=>m.Pin(maw,head,InverseLerp(1.57f,1.617f,y)),(a,t,y)=>{
          float x=Abs(Sin(a))*.107f;
          float sculpt=.019f*Bell(x,.012f)*Bell(y-1.643f,.022f)-.023f*Bell(y-1.59f,.037f)-.014f*Bell(x-.043f,.031f)*Bell(y-1.673f,.02f)
            +.009f*Bell(x-.063f,.021f)*Bell(y-1.635f,.02f);
          return P(0,0,sculpt*Max(0,Cos(a)));
       },true);
       for(int b=0;b<2;b++){
          int s=2*b-1;
          for(int j=0;j<3;j++){
             float scale=1-.19f*j;
             var p=P(s*(.043f+.011f*j),1.667f+.036f*j,.129f-.011f*j);
             Vector3 Socket(float x,float v){
                float a=x-.5f;
                float arch=Pow(Clamp01(Sin(PI*x)),.76f);
                return p+P(s*a*.084f*scale,.017f*a+(v-.5f)*.042f*arch*scale,
                   .011f*arch-.036f*a-.024f*a*a);
             }
             m.Use(abyss);
             m.Panel(head,head,24,7,Socket);
             if(!m.low){
                var lid=new Vector3[19];
                for(int side=0;side<2;side++){
                   for(int k=0;k<lid.Length;k++)lid[k]=Socket(k/18f,side)+P(0,0,.0008f);
                   m.Use(side==0?red:abyss);
                   m.Tape(head,lid,.0019f*scale,.0015f*scale,.28f);
                }
                m.Use(gold);
                m.Panel(head,head,20,2,(x,v)=>Socket(x,.98f+.038f*v)+P(0,.001f,.0018f));
             }
             m.Use(red);m.Jewel(head,p+P(0,0,.011f),.015f*scale,.014f*scale,.009f,20);
             m.Use(pearl);m.Jewel(head,p+P(0,0,.018f),.007f*scale,.01f*scale,.004f,20);
             m.Use(abyss);m.Jewel(head,p+P(0,0,.022f),.0024f*scale,.008f*scale,.001f,15);
             m.Use(pearl);m.Jewel(head,p+P(-.0024f,.0041f,.0232f),.00145f,.0014f,.0007f,10);
          }
          for(int j=0;j<5;j++){
             float x=.029f+.009f*j;
             m.Use(j%2==0?red:abyss);
             m.Tape(head,new[]{P(s*x,1.655f,.141f-.003f*j),P(s*(x+.003f),1.636f,.135f-.003f*j),
                  P(s*(x-.002f),1.624f,.131f-.003f*j),P(s*(x+.01f),1.6f-.004f*j,.129f-.003f*j)},.0025f,.002f,.05f);
          }
          for(int j=0;j<(m.low?8:21);j++){
             float a=j*2.4f;
             var hair=new Vector3[23];
             for(int k=0;k<23;k++){
                float v=k/22f;
                hair[k]=P(s*(.016f+.086f*SmoothStep(0,1,v*6)+v*(.185f+.09f*Cos(a))+.021f*Sin(v*14+a)),
                   1.823f-v*(.89f+.38f*Sin(a)),.035f+.053f*Sin(a)-v*(.34f+.38f*Cos(a))+.032f*Sin(v*13+j));
             }
             m.Use(j%6==0?d.shroud:d.hair);m.Tape(head,hair,.019f,.01f,.011f,7,v=>m.Pin(head,tail,v*v));
          }
          for(int j=0;j<8;j++){
             float a=j*.209f+.09f;
             Vector3 Fan(float x,float v){
                float angle=a+.21f*x+.23f*v*v;
                float r=.104f+v*(.179f+.106f*Sin(PI*x)+.019f*Cos(4*j));
                return P(s*Sin(angle)*r,1.697f+Cos(angle)*r,-.047f-.115f*v+.025f*Sin(x*PI));
             }
             m.Use(j%2==0?d.robe:d.shroud);m.Panel(head,head,10,10,Fan);
             m.Use(gold);m.Tape(head,new[]{Fan(0,0),Fan(0,.65f),Fan(0,1),Fan(0,1.24f)},.006f,.006f,.02f);
          }
       }
       for(int side=-1;side<=1;side+=2){
          m.Use(gold);
          m.Tube(head,.002f,P(0,1.687f,.148f),P(.019f*side,1.714f,.139f),P(0,1.75f,.131f));
          for(int i=0;i<8;i++){
             float k=i/7f;
             m.Use(i%3==0?gold:abyss);
             m.Tape(head,new[]{P(side*.083f,1.635f+.108f*k,.088f),
                P(side*.074f,1.64f+.105f*k,.106f),P(side*.087f,1.65f+.106f*k,.09f),P(side*.104f,1.669f+.098f*k,.049f)},.0025f,.002f,.05f,6);
          }
       }
       m.Use(d.hair);m.Jewel(head,P(0,1.783f,-.04f),.123f,.087f,.132f,32);
       m.Use(gold);m.Tape(head,new[]{P(0,1.765f,.103f),P(0,1.714f,.131f),P(0,1.668f,.145f)},.012f,.006f,.01f);
       Vector3 Lip(float u,float v){
          float x=2*u-1;
          return P(x*.069f,1.583f+.034f*x*x+.056f*(v-.5f)*(1-x*x),.152f-.039f*x*x);
       }
       m.Use(red);m.Panel(maw,head,38,9,(x,y)=>Lip(x,y*1.24f-.12f));
       m.Use(abyss);m.Panel(maw,head,38,9,(x,y)=>Lip(x,y)+P(0,0,.002f));
       for(int i=1;i<22;i++){
          float x=i/22f;
          for(int j=0;j<2;j++){
             float s=j==0?1:-1;
             var p=Lip(x,j)+P(0,0,.003f);
             m.Use(ivory);float length=(.019f+.006f*Sin(i*5+j))*Sin(PI*x);
             m.Tape(j==0?maw:head,new[]{p,p+P(.0005f,s*length*.32f,.002f),p+P(.0012f,s*length*.68f,.0025f),p+P(.0018f,s*length,.001f)},.0033f,.0031f,.028f,10);
          }
          if(i%4==1){
             m.Use(red);m.Tape(maw,new[]{Lip(x,0)+P(0,0,.006f),Lip(x,.5f)+P(.006f,0,.008f),Lip(x,1)+P(0,0,.006f)},.0016f,.001f,.5f,5,u=>m.Pin(maw,head,u));
          }
       }
    }
}
}