using UnityEngine;
using static Noroi.Shapes;
using static UnityEngine.Mathf;
namespace Noroi {
public static class Spirits {
 public static Material Fire(string color,float flow=0,float alpha=.65f){
    var m=SurfaceLibrary.Special("Soul");var c=Tint(color);c.a=alpha;m.SetColor("_Color",c);m.SetFloat("_Flow",flow);return m;
 }
 public static LineRenderer Line(Transform root,Material m,float size,int n=48){
    var l=Group("Filamento",root).gameObject.AddComponent<LineRenderer>();
    l.useWorldSpace=false;l.widthMultiplier=size;l.positionCount=n;l.sharedMaterial=m;l.generateLightingData=true;
    l.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    return l;
 }
 public static Transform Orbit(Transform root,float radius,string c){
    var pivot=Group("Selo",root);
    var m=Fire(c);
    for(int j=0;j<2;j++){
       var l=Line(pivot,m,j==0?.019f:.007f,65);
       for(int k=0;k<65;k++){
          float a=k*PI/32;
          l.SetPosition(k,Grove.Rad(a)*radius*(j==0?1:.78f+.14f*Cos(8*a))+Vector3.up*.03f);
       }
    }
    return pivot;
 }
 public static void Ember(Transform anchor){
    var m=Fire(Ice,1,.86f);
    for(int k=0;k<3;k++){
       var g=new FieldMesh();
       for(int i=0;i<=10;i++)for(int j=0;j<=14;j++){
          float v=i/10f,u=j/14f;
          float r=.082f*Pow(Sin((.02f+.97f*v)*PI),.65f)*(1.25f-v);
          var pos=Grove.Rad(2*PI*u)*r+Vector3.up*(v*.38f-.08f)+Grove.Rad(v*6+k*2.09f)*v*.087f;
          int n=g.Add(pos,u,v,Color.white);if(i*j>0)g.Quad(n-16,n-1,n,n-15);
       }
       var t=g.Bake(anchor,"Fogo-fátuo",m,false);
       t.localScale=Vector3.one*(1-.19f*k);
    }
 }
 public static ParticleSystem Sparks(Transform root,string c,float radius,int rate,float size,float speed,bool loop=true){
    var go=Group("Cinzas",root).gameObject;
    var sys=go.AddComponent<ParticleSystem>();sys.Stop();
    var main=sys.main;main.loop=loop;main.playOnAwake=false;main.startSize=new ParticleSystem.MinMaxCurve(.27f*size,size);
    main.maxParticles=128;main.simulationSpace=ParticleSystemSimulationSpace.World;
    main.startSpeed=speed;main.startLifetime=new ParticleSystem.MinMaxCurve(.38f,loop?1.8f:.64f);main.gravityModifier=loop?-.057f:.27f;
    var shape=sys.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=radius;
    var emit=sys.emission;emit.rateOverTime=loop?rate:0;
    var rend=go.GetComponent<ParticleSystemRenderer>();rend.sharedMaterial=Fire(c,0,.75f);
    rend.renderMode=ParticleSystemRenderMode.Stretch;rend.velocityScale=.034f;rend.lengthScale=1;
    var scale=sys.sizeOverLifetime;scale.enabled=true;scale.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
    if(loop)sys.Play();return sys;
 }
}
sealed class Aura {
 readonly Transform circle,ties;
 readonly Material ritual;
 readonly TrailRenderer sword;
 readonly ParticleSystem flare;
 readonly Transform[] ofuda=new Transform[6];
 int strikes;float lastForm,lastCD;
 public Aura(Figure f){
    Spirits.Ember(f.flame);Spirits.Sparks(f.flame,Ice,.091f,18,.026f,.11f);
    circle=Spirits.Orbit(f.root,1.1f,Gold);
    for(int i=0;i<6;i++){
       var pos=Grove.Rad(i*PI/3);
       ofuda[i]=Part(circle,Paper,pos.x,.73f,pos.z,.1f,.31f,.008f,false,PrimitiveType.Cube,false,"paper");
       ofuda[i].rotation=Quaternion.LookRotation(pos);
       Part(ofuda[i],Red,0,0,0,.38f,.74f,1.2f);
    }
    ties=Group("Laço",f.root);ritual=Spirits.Fire("EF3C40");
    var coil=Spirits.Line(ties,ritual,.018f,132);
    for(int i=0;i<132;i++)coil.SetPosition(i,Grove.Rad(i*.397f)*(.44f+.08f*Cos(i)) + Vector3.up*(.12f+.011f*i));
    sword=f.bladeTip.gameObject.AddComponent<TrailRenderer>();sword.time=.17f;sword.startWidth=.14f;sword.endWidth=0;sword.minVertexDistance=.016f;
    sword.sharedMaterial=Spirits.Fire("BAEDFF",0,.39f);sword.emitting=false;
    flare=Spirits.Sparks(f.root,Gold,.45f,0,.062f,3,false);
 }
 public void Draw(Figure f,Actor a,World w){
    float t=Time.time;
    f.flame.localScale=Vector3.one*(a.call>0?.46f:w.stage==Stage.Purificada?1.4f:1);
    f.flame.Rotate(0,Time.deltaTime*90,0);
    circle.gameObject.SetActive(a.form>0||a.cd>6.45f);circle.Rotate(0,Time.deltaTime*68,0);
    for(int i=0;i<6;i++)ofuda[i].localPosition=Grove.Rad(i*PI/3)+Vector3.up*(.86f+.29f*Sin(t*3+i));
    ties.gameObject.SetActive(a.root>0||a.execution>0);ties.Rotate(0,180*Time.deltaTime,0);
    sword.emitting=a.swing>.04f;
    if(strikes!=a.strikes){strikes=a.strikes;flare.Emit(VisualQuality.Flashes?6:2);}
    if(a.form>lastForm||a.cd>lastCD)flare.Emit(VisualQuality.Flashes?45:8);
    lastForm=a.form;lastCD=a.cd;
 }
}
}
