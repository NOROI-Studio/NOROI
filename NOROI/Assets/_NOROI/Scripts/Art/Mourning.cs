using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
 void Mourning(CostumeMesh m,Dye d){
    NeedleLegs(m,d);
    var black=Mat("130E1A",false,"hair");
    var wine=Mat("550B1B",false,"skin");
    var bone=Mat("D7BD9E",false,"skin");
    var ash=Mat("372636",false,"cloth");
    for(int side=0;side<2;side++){
       int s=2*side-1;
       // Lacquer follows the cheekbone and narrows at the outer canthus.
       Vector3 Socket(float u,float v){
          float x=.009f+.073f*u;
          float arch=Pow(Max(.0001f,Sin(PI*u)),.72f);
          return P(s*x,1.652f+.017f*u+(v-.53f)*.032f*arch,
             .015f+.108f*Sqrt(1-x*x/.0096f)+.004f*arch);
       }
       m.Use(black);m.Panel(head,head,24,6,Socket);
       if(!m.low){
          // Lacquered fissures branching from the outer socket.
          for(int k=0;k<3;k++){
             Vector3 p=Socket(.81f-.085f*k,.94f);
             m.Use(k==1?d.metal:wine);
             m.Tape(head,new[]{p,p+P(s*.009f,.009f,-.006f),p+P(s*.004f,.018f,-.002f),p+P(s*.014f,.029f,-.013f),p+P(s*.008f,.051f,-.004f)},.0017f,.0014f,.05f,6);
          }
       }
       m.Use(wine);m.Panel(head,head,24,3,(u,v)=>Socket(u,-.31f*v)+P(0,0,-.001f));
       m.Use(d.mark);m.Jewel(head,P(.038f*s,1.658f,.121f),.0058f,.0076f,.0046f,16);
       m.Use(black);m.Jewel(head,P(.038f*s,1.658f,.126f),.002f,.009f,.001f);
       m.Use(d.inner);m.Jewel(head,P(.036f*s,1.662f,.127f),.002f,.002f,.001f);
       for(int i=0;i<5;i++){
          var a=Socket(.57f+i*.074f,1);
          m.Use(black);m.Tape(head,new[]{a,a+P(.007f*s,.003f,0),a+P(.016f*s,.012f+i*.001f,-.006f)},.0016f,.0015f,.02f);
       }
       m.Use(black);m.Tape(head,new[]{P(.012f*s,1.676f,.123f),P(.035f*s,1.686f,.115f),P(.059f*s,1.694f,.099f),P(.084f*s,1.691f,.071f)},.005f,.004f,.06f);
       m.Use(wine);m.Jewel(head,P(.011f*s,1.617f,.125f),.0036f,.0018f,.002f);
       for(int j=0;j<3;j++){
          float x=.022f+j*.013f;
          m.Use(j==1?wine:black);
          m.Tape(head,new[]{Socket((x-.009f)/.073f,.09f),P(s*x,1.636f,.12f-x*.26f),P(s*(x+.006f),1.622f,.115f-x*.29f),P(s*(x+.011f),1.603f+j*.004f,.117f-x*.44f)},.003f,.002f,.04f);
       }
       // Branches carved from bone with gold repair seams.
       Vector3 Horn(float u)=>P(s*(.073f+.19f*u+.039f*Sin(PI*u*1.55f)),1.726f+u*(side==0?.31f:.245f)-.035f*Sin(2*PI*u),-.005f-.19f*u+.04f*Sin(PI*u*2));
       var horn=new Vector3[23];
       for(int j=0;j<horn.Length;j++)horn[j]=Horn(j/22f);
       m.Use(bone);m.Tape(head,horn,.03f,.028f,.015f,14);
       for(int k=0;k<3;k++){
          float u=.18f+.21f*k;
          var a=Horn(u);
          m.Use(d.metal);m.Jewel(head,a,.032f*(1-u*u),.024f*(1-u*u),.032f*(1-u*u));
          m.Use(bone);m.Tape(head,new[]{a,a+P(.047f*s,.032f,-.014f),a+P(.088f*s,.044f,-.028f),a+P(.12f*s,.11f,-.07f)},.014f,.015f,.02f);
       }
       for(int j=0;j<(m.low?5:14);j++){
          var lockPath=new Vector3[16];
          float q=j*2.39f;
          for(int k=0;k<16;k++){
             float u=k/15f;
             lockPath[k]=P(s*(.086f+(.24f+.13f*Sin(q))*u+.041f*Sin(u*10+q)*u),1.76f-(.73f+.41f*Cos(q))*u+.082f*Sin(q+u*6)*u,.045f-.13f*Abs(Sin(q))-.46f*u+.057f*Sin(10*u+q));
          }
          m.Use(j%4==0?ash:black);
          m.Tape(head,lockPath,.017f,.009f,.018f,6,u=>m.Pin(head,tail,SmoothStep(0,1,u)));
       }
       // Cut cloth panels are skinned to the cloak, with a torn, scalloped edge.
       for(int j=0;j<5;j++){
          Vector3 Train(float x,float u){
             float a=(j+x)*.37f;
             float cut=.09f*Sin(4*PI*x+j)+.14f*Cos(j*7.3f);
             return P(s*(.18f+u*(.31f+.17f*Sin(u*4)))*Cos(a),
              1.437f-u*(1.14f+cut*u*u)+.08f*Sin(a*11)*u,
              -.026f-(.16f+u*.78f)*Sin(a)-.2f*u+.049f*Sin(17*a+u*6));
          }
          m.Use(j%2==0?ash:d.shroud);m.Panel(chest,cloak,12,13,Train);
          m.Use(d.thread);m.Panel(chest,cloak,2,14,(x,u)=>Train(.022f*x,u)+P(.003f*s,0,-.005f));
       }
    }
    Vector3 Mouth(float u,float v){
       float x=u*2-1;
       return P(.063f*x,1.583f+.023f*x*x+.026f*(v-.5f)*(1-x*x),.123f-.025f*x*x);
    }
    m.Use(wine);m.Panel(maw,head,30,5,(x,y)=>Mouth(x,y*1.36f-.18f));
    m.Use(black);m.Panel(maw,head,30,4,(x,y)=>Mouth(x,y)+P(0,0,.001f));
    // The cut threads are weighted between the two lips.
    for(int j=0;j<8;j++){
       float u=(j<4?.065f:.742f)+.061f*(j%4);
       var silk=new Vector3[8];
       for(int k=0;k<8;k++){
          float v=k/7f;
          silk[k]=Mouth(u+.033f*Sin(j*3.61f)*v,v)+P(.002f*Sin(PI*v+j),0,.005f+.002f*Sin(PI*v));
       }
       m.Use(j%3==0?d.thread:wine);
       m.Tape(maw,silk,j%2==0?.0012f:.00072f,.001f,.77f,5,v=>m.Pin(maw,head,v));
    }
    for(int i=0;i<14;i++){
       float u=(i+1)/15f;
       m.Use(bone);
       var q=Mouth(u,.03f)+P(0,0,.002f);
       m.Tape(maw,new[]{q,q+P(0,.003f,0),q+P(-.002f,(.012f+.005f*Cos(i*2.8f))*Sin(PI*u),.003f)},.003f,.002f,.035f);
       var p=Mouth(u,.97f)+P(0,0,.002f);
       m.Tape(head,new[]{p,p+P(0,-.004f,0),p+P(.002f,-(.013f+.008f*Sin(i*3.6f))*Sin(PI*u),.002f)},.0037f,.002f,.07f);
    }
 }
}
}