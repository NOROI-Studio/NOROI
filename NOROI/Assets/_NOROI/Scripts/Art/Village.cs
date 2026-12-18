using UnityEngine;
using static Noroi.Shapes;
using static Noroi.Kurohana;
namespace Noroi {
public sealed class Village {
 public Transform root=Group("Kurohana");
 public Transform[] relics=new Transform[6],boards=new Transform[2],fires=new Transform[2];
 public Light sun;
 public Village(){
    Random.InitState(731);
    RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.038f;
    RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
    RenderSettings.ambientLight=Tint("7786A5");
    sun=Lamp(root,"ACCFFF",0,12,0,20,1.15f);sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
    sun.transform.rotation=Quaternion.Euler(36,-38,0);
    Part(root,"293337",0,-.52f,20,52,1,66,true);
    foreach(int side in new[]{-1,1}){
       Part(root,Ink,side*16,1,20,1,5,65,true);
       Part(root,Ink,0,1,20+side*30,34,5,1,true);
       for(int j=0;j<54;j++){
          float h=Random.Range(4f,11f);
          var tree=Group("Cedro",root,side*Random.Range(15f,23f),0,Random.Range(-10,52));
          Part(tree,Wood,0,h/2,0,.55f,h,.55f);
          for(int k=0;k<3;k++)Part(tree,k==0?"142732":"1F3941",0,h*.65f+k*1.6f,0,5-k,2,5-k,false,PrimitiveType.Cylinder).Rotate(0,k*27,0);
       }
       for(int j=0;j<65;j++){
          var t=Group("Lírio",root,side*Random.Range(2.7f,6),0,Random.Range(-5,35));
          Part(t,"275557",0,.18f,0,.03f,.36f,.03f);
          for(int k=0;k<3;k++)Part(t,k==0 && j%4==0?Ice:Ink,0,.35f,0,.33f,.09f,.09f,false,PrimitiveType.Cube,j%4==0&&k==0).Rotate(0,k*60,0);
       }
       for(int j=0;j<3;j++)House(side,10+j*8);
    }
    for(int j=0;j<38;j++)Part(root,j%2==0?"4C4E57":"414850",Random.Range(-.25f,.25f),0,j-4,Random.Range(2.6f,4),.04f,.91f).Rotate(0,Random.Range(-4,5),0);
    Gate(2);Gate(33);Gate(47);
    for(int i=0;i<6;i++){
       var r=relics[i]=Group(Names[i],root,X[i],1,Z[i]);
       Part(r,i<3?Ice:Gold,0,0,0,.18f,.45f,.12f,false,PrimitiveType.Cube,true).Rotate(0,0,28);
       for(int k=0;k<5;k++)Orb(r,Paper,Mathf.Cos(k*1.25f)*.35f,-.4f+k*.14f,Mathf.Sin(k*1.25f)*.35f,.05f,true);
    }
    for(int i=0;i<2;i++){
       var t=Group("Tōrō",root,X[8+i],0,Z[8+i]);
       Part(t,Stone,0,.48f,0,.38f,1,.38f,true);Part(t,Stone,0,1.5f,0,.85f,.15f,.85f);
       fires[i]=Orb(t,Gold,0,1.17f,0,.45f,true);Lamp(t,Gold,0,1.2f,0,7,5).transform.SetParent(fires[i],true);
    }
    for(int i=10;i<13;i++)new Figure(root,new Profile{role=i-10,skin=1}).root.localPosition=new Vector3(X[i],0,Z[i]);
    for(int i=0;i<14;i++)Part(root,Stone,4+Mathf.Sin(i*.449f),.4f,23+Mathf.Cos(i*.449f),.45f,.8f,.46f,true);
    for(int i=0;i<30;i++)Part(root,"54535F",Mathf.Sin(i*.20944f)*8,.01f,41+Mathf.Cos(i*.20944f)*8,1,.1f,1);
    Orb(root,"FFD4A6",0,12,50,6,true);
 }
 void Gate(float z){
    var t=Group("Torii",root,0,0,z);
    foreach(int s in new[]{-1,1}){
       Part(t,Red,s*2.5f,2.6f,0,.42f,5.2f,.42f,true);
       Part(t,Ink,s*2.5f,.5f,0,.56f,1,.56f);
       Orb(t,Gold,s*2.15f,3.3f,0,.45f,true);
       Part(t,Ink,s*3.5f,5.48f,0,1.5f,.26f,.85f).Rotate(0,0,12*s);
    }
    Part(t,Red,0,4,0,6.8f,.28f,.26f);Part(t,Red,0,5,0,7.5f,.42f,.45f);Part(t,Ink,0,5.35f,0,6,.28f,.85f);
    Part(t,Gold,0,4.54f,0,.52f,.95f,.4f);
    Lamp(t,Gold,0,3,0,8,6);
 }
 void House(int side,int z){
    var t=Group("Minka",root,10*side,0,z);t.Rotate(0,-90*side,0);
    Part(t,Wood,0,1.65f,-3,6,3.3f,.2f,true);
    foreach(int s in new[]{-1,1}){
       Part(t,Wood,s*3,1.65f,0,.2f,3.3f,6,true);
       Part(t,"97725D",s*2,1.65f,3,2,3.3f,.12f,true);
       for(int i=0;i<5;i++)Part(t,Ink,s*(1+i*.5f),1.65f,3.1f,.09f,3.4f,.16f);
       for(int i=0;i<4;i++)Part(t,Wood,s*2,.6f+i*.8f,3.12f,2,.08f,.14f);
       Part(t,"232438",0,4,s*1.85f,7.6f,.32f,4.25f,true).Rotate(23*s,0,0);
       for(int k=0;k<9;k++)Part(t,Stone,k*.9f-3.6f,4.18f,s*1.85f,.09f,.08f,4.25f).Rotate(23*s,0,0);
    }
    Part(t,Ink,0,4.94f,0,8,.33f,.42f);
    Part(t,Wood,0,.11f,-1,6,.24f,4,true);
    foreach(int s in new[]{-1,1})Part(t,Wood,s*2,.11f,2,2,.24f,2,true);
    var plank=Part(t,"795243",0,.11f,2,2,.24f,2,true);
    if(side<0 && z==10)boards[0]=plank;if(side>0 && z==18)boards[1]=plank;
    Orb(t,Gold,1,2.5f,3.5f,.38f,true);
    if(z==10 && side<0){
       Part(t,Stone,0,1.6f,-2.8f,2,2,.1f);Orb(t,Paper,0,1.6f,-2.65f,.7f);
       for(int j=0;j<7;j++){
          float x=j*.7f-2;
          Part(t,Red,x,1.8f,-1,.022f,3,.022f).Rotate(0,0,j*9-25);
          Orb(t,Paper,x,1,-1,.33f);Part(t,Ink,x,1,-.84f,.23f,.02f,.02f);
          Part(t,"470F21",x,.25f,-1,.65f,.01f,.6f);
       }
    }
 }
 public void Paint(World w,Actor a){
    bool pure=w.stage==Stage.Purificada;
    RenderSettings.fogColor=Tint(pure?"ACABAF":"394661");sun.intensity=pure?2:1.15f;
    for(int i=0;i<2;i++){fires[i].gameObject.SetActive((w.lamps&(1<<(8+i)))!=0);boards[i].gameObject.SetActive((w.floors&(1<<i))==0);}
    for(int i=0;i<6;i++){
       relics[i].gameObject.SetActive(Visible(w,i) && Dist(a.x,a.z,X[i],Z[i])<Flame(w,a));
       relics[i].Rotate(0,90*Time.deltaTime,0);
    }
 }
}
}
