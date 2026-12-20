using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
 Transform maw;
 Transform[] stalk,hook;
 float gape,reach;
 static Vector3 Anchor(int i)=>P(i%2==0?-.119f:.119f,i<2?1.36f:1.2f,-.12f);
 static Vector3 Hinge(int i)=>P((i%2==0?-1:1)*(i<2?.48f:.57f),i<2?1.9f:1.43f,-.32f);
 void NightmareRig(){
    maw=Joint(head,"Maxilar",P(0,1.605f,.072f),false);
    stalk=new Transform[4];hook=new Transform[4];
    for(int i=0;i<4;i++){
       stalk[i]=Joint(chest,"Costela"+i,Anchor(i),false);
       hook[i]=Joint(stalk[i],"Garra"+i,Hinge(i),false);
    }
 }
 void NeedleLegs(CostumeMesh m,Dye d){
    var carapace=Mat("1C1220",false,"leather");
    var horn=Mat("947363",false,"skin");
    for(int i=0;i<4;i++){
       float s=i%2==0?-1:1;
       var a=Anchor(i);var b=Hinge(i);
       var c=b+P(s*.215f,i<2?-.32f:-.51f,.49f);
       m.Use(carapace);
       m.Tape(stalk[i],new[]{a,Vector3.Lerp(a,b,.42f)+P(0,.063f,-.09f),b},.076f,.062f,.46f,10);
       m.Jewel(hook[i],b,.047f,.052f,.047f);
       m.Tape(hook[i],new[]{b,b+P(.1f*s,-.045f,.095f),Vector3.Lerp(b,c,.58f)+P(s*.085f,0,0),c},.052f,.045f,.34f,10);
       m.Use(d.thread);
       m.Tape(hook[i],new[]{b+P(0,.035f,0),b+P(.106f*s,-.012f,.095f),Vector3.Lerp(b,c,.58f)+P(s*.091f,.035f,0),c},.011f,.009f,.08f);
       m.Use(horn);
       for(int k=-1;k<=1;k++){
          m.Tape(hook[i],new[]{c,c+P(k*.03f,-.076f,.047f),c+P(k*.052f-.032f*s,-.154f,.087f),c+P(k*.048f-.1f*s,-.236f+.03f*k,.104f)},.016f,.014f,.023f);
       }
       for(int k=1;k<5;k++){
          var tip=Vector3.Lerp(b,c,k/6f)+P(s*.082f,.017f,0);
          m.Tape(hook[i],new[]{tip,tip+P(s*.064f,.02f,-.022f),tip+P(s*.097f,.076f,-.048f)},.019f,.017f,.02f);
       }
    }
 }
 void Unravel(float wind,float rage,bool rush,int mode){
    float dt=Time.deltaTime,t=Time.time;
    float breath=.5f+.5f*Sin(3*t);
    float snap=Pow(Max(0,Sin(t*2.84f)),14);
    gape=Lerp(gape,rush?1:Clamp01(.05f+breath*.09f+snap*.21f+rage*.38f+wind*.38f+release),1-Exp(-dt*15));
    maw.localPosition=P(0,.033f-.077f*gape,.06f+.013f*gape);
    reach=Lerp(reach,rush?1:Clamp01(wind+rage*.65f+release),1-Exp(-dt*9));
    for(int i=0;i<4;i++){
       float s=i%2==0?-1:1;
       float beat=Sin(t*2.4f+i*1.64f);
       stalk[i].localRotation=R((i<2?13:-18)*reach+beat*6,s*(-16*reach+beat*8),s*(beat*8+12*reach));
       hook[i].localRotation=R(-16*reach+beat*9,s*(-22*reach+snap*13),s*(beat*6+reach*14));
    }
    if(rush){head.localRotation=R(-8,3*Sin(28*t),-16+7*Sin(21*t));return;}
    if(mode==10&&wind>0){
       float q=Clamp01(wind/.86f);
       head.localRotation=R(28-32*q,0,-26*q);
       upper[0].localRotation=R(-24-139*q,0,-32);
       hand[0].localRotation=R(59*q);
    }
    if(mode==11&&wind>0){
       float q=Sin(PI*Clamp01((1.4f-wind)/.6f));
       hip.localPosition+=Vector3.down*q*.37f;
       spine.localRotation*=R(q*42,38*wind,0);
       head.localRotation=R(-27*q,-36*wind,18);
       upper[1].localRotation=R(-82,22,67);
    }
 }
}
}