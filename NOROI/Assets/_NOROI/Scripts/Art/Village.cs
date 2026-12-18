using UnityEngine;
using static Noroi.Shapes;
using static Noroi.Kurohana;
namespace Noroi {
public sealed class Village {
 public Transform root=Group("Kurohana");
 readonly Transform[] relics=new Transform[6],boards=new Transform[2],fires=new Transform[2];
 readonly Figure[] residents=new Figure[3];
 readonly Grove grove; readonly Architecture buildings;
 readonly Material sky=SurfaceLibrary.Special("VeilSky"),mist=SurfaceLibrary.Special("VeilMist");
 public Light sun;
 float dawn;
 public Village(){
    Random.InitState(731);
    RenderSettings.skybox=sky;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
    RenderSettings.fogDensity=.023f;RenderSettings.fogColor=Tint("71809C");
    RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
    RenderSettings.ambientSkyColor=Tint("ABBDE6");RenderSettings.ambientEquatorColor=Tint("76859B");RenderSettings.ambientGroundColor=Tint("4B4246");
    sun=Lamp(root,"B2D4FF",0,12,0,20,1.42f);sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;
    RenderSettings.sun=sun;sun.transform.rotation=Quaternion.Euler(27,142,0);
    new Land(root);grove=new Grove(root);
    buildings=new Architecture(root,boards);
    for(int i=0;i<6;i++){
       var r=relics[i]=Group(Names[i],root,X[i],1,Z[i]);
       var c=i<3?Ice:Gold;
       Part(r,"DDC894",0,0,0,.14f,.38f,.012f,false,PrimitiveType.Cube,false,"paper").Rotate(0,0,8);
       for(int j=0;j<6;j++)Part(r,Red,0,.14f-j*.05f,-.011f,.038f+.02f*(j%3),.018f,.018f).Rotate(0,0,j*12);
       Spirits.Orbit(r,.29f,c);
    }
    for(int i=0;i<2;i++)fires[i]=Architecture.Lantern(root,X[8+i],0,Z[8+i],false);
    for(int i=10;i<13;i++){
       var f=residents[i-10]=new Figure(root,new Profile{role=i-10,skin=1,hair=i%2,dye=i==10?1:0});
       f.root.localPosition=new Vector3(X[i],0,Z[i]);f.root.Rotate(0,X[i]>0?-105:119,0);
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
    VisualQuality.Alarm(a.call);
    sky.SetFloat("_Peace",dawn);grove.Tick(dawn);buildings.Tick(w,a);
    RenderSettings.fogColor=Color.Lerp(Tint("71809C"),Tint("E7C9AC"),dawn);
    RenderSettings.fogDensity=.022f-dawn*.005f;
    mist.SetFloat("_Opacity",(.38f+.16f*VisualQuality.Level)*(1-.5f*dawn));
    sun.color=Color.Lerp(Tint("B2D4FF"),Tint("FFDFB1"),dawn);
    sun.intensity=1.42f+dawn*.62f-(a.call>0?.43f:0);
    foreach(var f in residents)f.Idle();
    for(int i=0;i<2;i++){fires[i].gameObject.SetActive((w.lamps&(1<<(8+i)))!=0);boards[i].gameObject.SetActive((w.floors&(1<<i))==0);}
    for(int i=0;i<6;i++){
       relics[i].gameObject.SetActive(Visible(w,i) && Dist(a.x,a.z,X[i],Z[i])<Flame(w,a));
       relics[i].Rotate(0,68*t,0);relics[i].position=new Vector3(X[i],1.05f+.09f*Mathf.Sin(Time.time*2+i),Z[i]);
    }
 }
}
}