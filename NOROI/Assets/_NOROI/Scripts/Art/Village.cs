using UnityEngine;
using static Noroi.Shapes;
using static Noroi.Kurohana;
namespace Noroi {
public sealed class Village {
 public Transform root=Group("Kurohana");
 readonly Transform[] relics=new Transform[9],boards=new Transform[2],fires=new Transform[2];
 readonly Transform[] knots=new Transform[3];
 readonly Transform[] blessings=new Transform[3];
 readonly Figure[] residents=new Figure[3];
 readonly Transform blood;readonly Grove grove; readonly Architecture buildings;
 readonly Material sky=SurfaceLibrary.Special("VeilSky"),mist=SurfaceLibrary.Special("VeilMist");
 public Light sun;
 float dawn,dread;
 public Village(){
    Random.InitState(731);
    RenderSettings.skybox=sky;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
    RenderSettings.fogDensity=.023f;RenderSettings.fogColor=Tint("172339");
    RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
    RenderSettings.ambientSkyColor=Tint("ABBDE6");RenderSettings.ambientEquatorColor=Tint("76859B");RenderSettings.ambientGroundColor=Tint("261C2B");
    sun=Lamp(root,"B2D4FF",0,12,0,20,1.42f);sun.type=LightType.Directional;RenderSettings.sun=sun;sun.shadows=VisualQuality.Level==0?LightShadows.None:VisualQuality.Level==1?LightShadows.Hard:LightShadows.Soft;
    RenderSettings.sun=sun;sun.transform.rotation=Quaternion.Euler(27,142,0);
    new Land(root);grove=new Grove(root);
    buildings=new Architecture(root,boards);
    Vale.Rim(root);Physics.SyncTransforms();blood=Vale.Blood(root);
    for(int slot=0;slot<9;slot++){
       int i=Relic(slot);
       var r=relics[slot]=Group(Names[i],root,X[i],1,Z[i]);
       var c=i<3?Ice:Gold;
       Part(r,"DDC894",0,0,0,.14f,.38f,.012f,false,PrimitiveType.Cube,false,"paper").Rotate(0,0,8);
       for(int j=0;j<6;j++)Part(r,Red,0,.14f-j*.05f,-.011f,.038f+.02f*(j%3),.018f,.018f).Rotate(0,0,j*12);
       Spirits.Orbit(r,.29f,c);
    }
    for(int i=0;i<2;i++)fires[i]=Architecture.Lantern(root,X[8+i],0,Z[8+i],false);
    for(int i=10;i<13;i++){
       var f=residents[i-10]=new Figure(root,new Profile{role=i-10,skin=1,hair=i%2,dye=i==10?1:0},resident:true);
       var knot=knots[i-10]=Spirits.Orbit(f.root,.54f,"FF3326");
       knot.localPosition=Vector3.up*.96f;knot.gameObject.SetActive(false);
       f.root.localPosition=new Vector3(X[i],0,Z[i]);f.root.Rotate(0,X[i]>0?-105:119,0);
    }
    for(int i=13;i<16;i++){
       var altar=Group(Names[i],root,X[i],0,Z[i]);
       for(int k=0;k<3;k++)Part(altar,"544F51",0,.11f+k*.22f,0,1.8f-.36f*k,.22f,1.5f-.31f*k,true,PrimitiveType.Cube,false,"stone");
       foreach(int side in new[]{-1,1}){
          Architecture.Lantern(altar,side*1.65f,0,0);
          Part(altar,Red,side*1.15f,1.57f,.55f,.16f,3.14f,.16f,true,PrimitiveType.Cube,false,"wood");
       }
       Part(altar,Wood,0,3.13f,.55f,3.4f,.23f,.32f,false,PrimitiveType.Cube,false,"wood");
       Part(altar,Gold,0,2.68f,.55f,2.78f,.065f,.09f);
       var seal=blessings[i-13]=Spirits.Orbit(altar,.52f,Ice);
       seal.localPosition=Vector3.up*1.23f;
       Orb(seal,Ice,0,0,0,.22f,true);
    }
    var haze=new FieldMesh();
    for(int i=0;i<24;i++){
       var p=new Vector3(Random.Range(-8,9),.44f,Random.Range(-1,50));
       Vector3 side=Quaternion.Euler(0,Random.Range(-47,47),0)*Vector3.right*Random.Range(4f,11f),up=Vector3.up*Random.Range(.85f,2.5f);
       int n=haze.Add(p-side-up,0,0);haze.Add(p-side+up,0,1);haze.Add(p+side+up,1,1);haze.Add(p+side-up,1,0);haze.Quad(n,n+1,n+2,n+3);
    }
    haze.Bake(root,"Bruma de vale",mist,false);
 }
 public void Paint(World w,Actor a){
    float t=Time.deltaTime;
    dawn=Mathf.MoveTowards(dawn,w.stage==Stage.Purificada?1:0,t*.36f);
    if(blood)blood.gameObject.SetActive(dawn<.8f);
    float pressure=a.call>0||a.execution>0?1:w.Haunting&&w.alerted?.55f*Mathf.Clamp01(1-Dist(a.x,a.z,w.enemies[0].x,w.enemies[0].z)/14):0;
    dread=Mathf.MoveTowards(dread,pressure,Time.deltaTime*(pressure>dread?2.2f:.84f));
    VisualQuality.Alarm(dread*.33f,dawn);
    RenderSettings.ambientSkyColor=Color.Lerp(Tint("53699C"),Tint("ABBDE6"),dawn);
    RenderSettings.ambientEquatorColor=Color.Lerp(Tint("354361"),Tint("76859B"),dawn);
    sky.SetFloat("_Peace",dawn);grove.Tick(dawn);buildings.Tick(w,a);
    RenderSettings.fogColor=Color.Lerp(Tint("172339"),Tint("E7C9AC"),dawn);
    RenderSettings.fogDensity=.025f-dawn*.008f+.008f*dread;
    mist.SetFloat("_Opacity",(.24f+.09f*VisualQuality.Level)*(1-.5f*dawn));
    sun.color=Color.Lerp(Tint("B2D4FF"),Tint("FFDFB1"),dawn);
    sun.intensity=.68f+dawn*1.36f-.23f*dread;
    for(int j=0;j<3;j++){
       blessings[j].gameObject.SetActive(Visible(w,j+13));
       blessings[j].Rotate(0,55*t,0);
    }
    for(int i=0;i<residents.Length;i++){
       var f=residents[i];
       bool near=Dist(a.x,a.z,X[10+i],Z[10+i])<28;
       if(f.root.gameObject.activeSelf!=near)f.root.gameObject.SetActive(near);
       if(!near)continue;
       f.Idle();
       bool bound=(w.trapped&(1<<(10+i)))!=0;
       knots[i].gameObject.SetActive(bound||w.hunted==10+i);
       if(knots[i].gameObject.activeSelf){
          knots[i].localPosition=Vector3.up*(1+.25f*Mathf.Sin(Time.time*4));
          knots[i].Rotate(0,130*t,0);
       }
       f.root.localPosition=new Vector3(X[10+i],0,Z[10+i]);
       f.head.localRotation=Quaternion.Euler(bound?40:0,0,0);
       f.light.color=Tint(bound||w.hunted==10+i?Red:Ice);
    }
    for(int i=0;i<2;i++){fires[i].gameObject.SetActive((w.lamps&(1<<(8+i)))!=0);boards[i].gameObject.SetActive((w.floors&(1<<i))==0);}
    for(int slot=0;slot<9;slot++){
       int i=Relic(slot);
       relics[slot].gameObject.SetActive(Visible(w,i) && Dist(a.x,a.z,X[i],Z[i])<(slot>=3?19:Flame(w,a)));
       relics[slot].Rotate(0,68*t,0);relics[slot].position=new Vector3(X[i],1.05f+.09f*Mathf.Sin(Time.time*2+i),Z[i]);
    }
 }
}
}