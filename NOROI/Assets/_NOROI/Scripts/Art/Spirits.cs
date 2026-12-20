using UnityEngine;
using static Noroi.Shapes;
using static UnityEngine.Mathf;
namespace Noroi {
public static class Spirits {
 static readonly System.Collections.Generic.Dictionary<(string,float,float),Material> fireCache=new();
 public static Material Fire(string color,float flow=0,float alpha=.65f){
    var id=(color,flow,alpha);
    if(fireCache.TryGetValue(id,out var cached)&&cached)return cached;
    var m=SurfaceLibrary.Special("Soul");var c=Tint(color);c.a=alpha;m.SetColor("_Color",c);m.SetFloat("_Flow",flow);fireCache[id]=m;return m;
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
 readonly Transform circle,ties,frost,dizzy;
 readonly ParticleSystem blood;
 readonly LineRenderer[] veins=new LineRenderer[3];
 float prevDrain;
 readonly Material ritual;
 readonly TrailRenderer sword;
 readonly ParticleSystem flare,petals;
 readonly Transform heal,passive,wave;readonly SpellBloom bloom;
 readonly Material[] trails={Spirits.Fire("BAEDFF"),Spirits.Fire("FFD783"),Spirits.Fire("63FFCF"),Spirits.Fire("FF6443")};
 float lastHeal,lastPulse;
 readonly Transform[] ofuda=new Transform[6];
 readonly BladeArc arc;
 readonly Transform sigil;readonly Invocation invocation;
 readonly Light castLight;
 int strikes;float lastForm,lastCD;
 public Aura(Figure f,int role){
    frost=Spirits.Orbit(f.root,.6f,"61DEFF");
    dizzy=Spirits.Orbit(f.root,.34f,"FFDB7A");
    dizzy.localPosition=Vector3.up*1.92f;
    for(int i=0;i<3;i++){
       var p=Grove.Rad(i*2.094f)*.34f;
       Orb(dizzy,"FDD677",p.x,0,p.z,.06f,true);
       veins[i]=Spirits.Line(f.root,Spirits.Fire("D7132F"),.032f,17);
       veins[i].useWorldSpace=true;
    }
    blood=Spirits.Sparks(f.root,"A50C21",.18f,0,.092f,2.52f,false);
    blood.transform.localPosition=Vector3.up;
    var drops=blood.main;drops.gravityModifier=.95f;
    blood.GetComponent<ParticleSystemRenderer>().sharedMaterial=Mat("790516");
    arc=new BladeArc(f.root);
    bloom=new SpellBloom(f.root,false);
    string hue=role==0?"75FFCA":role==1?"FF6433":"B09AFF";
    castLight=Lamp(f.root,hue,0,1.4f,.61f,4,0);castLight.shadows=LightShadows.None;
    invocation=new Invocation(f.root,role,hue);
    sigil=Spirits.Orbit(f.root,.82f,hue);
    sigil.localPosition=new Vector3(0,1.1f,1.15f);
    heal=Spirits.Orbit(f.root,.72f,"61FFC0");
    petals=Spirits.Sparks(f.root,"7AFFBE",.42f,0,.078f,1.65f,false);
    petals.transform.localPosition=Vector3.up*.87f;
    passive=Spirits.Orbit(f.root,1,"FFD376");
    wave=Spirits.Orbit(f.root,1,role==1?"FF5432":role==0?"75FFCA":"CE9BFF");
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
    heal.gameObject.SetActive(a.heal>0);
    heal.localPosition=Vector3.up*(.08f+1.4f*(1-Clamp01(a.heal)));heal.Rotate(0,Time.deltaTime*156,0);
    if(a.heal>lastHeal)petals.Emit(VisualQuality.Flashes?36:8);
    lastHeal=a.heal;
    passive.gameObject.SetActive(a.pulse>0);
    passive.localScale=Vector3.one*(.6f+2.6f*(1-a.pulse/.72f));passive.Rotate(0,Time.deltaTime*215,0);
    if(a.pulse>lastPulse)flare.Emit(VisualQuality.Flashes?24:5);
    lastPulse=a.pulse;
    frost.gameObject.SetActive(a.slow>0);dizzy.gameObject.SetActive(a.stun>0);
    if(a.slow>0)frost.Rotate(0,-72*Time.deltaTime,0);
    if(a.stun>0)dizzy.Rotate(0,380*Time.deltaTime,0);
    if(a.drain>prevDrain)blood.Emit(VisualQuality.Flashes?38:12);
    prevDrain=a.drain;
    for(int k=0;k<3;k++){
       var line=veins[k];line.enabled=a.drain>0&&w.Haunting;
       if(!line.enabled)continue;
       var e=w.enemies[0];var end=new Vector3(e.x,1.88f,e.z);
       for(int j=0;j<=16;j++){
          float u=j/16f;
          line.SetPosition(j,Vector3.Lerp(f.root.position+Vector3.up,end,u)+Sin(PI*u)*(.36f*Grove.Rad(k*2.09f+t*11-u*5)+Vector3.up*(.42f+.26f*Sin(u*12-t*13+k))));
       }
    }
    arc.Draw(a);invocation.Draw(a);
    float age=7-a.cd;
    bool charge=a.hp>0 && a.motion==5 && a.impact>0;
    sigil.gameObject.SetActive(charge);
    if(charge){
       sigil.localScale=Vector3.one*Lerp(.19f,1.24f,age/.2f);
       sigil.localRotation=Quaternion.Euler(90,age*490,0);
    }
    float pulse=a.hp>0?Clamp01(1-Abs(age-.2f)*3.6f):0;
    castLight.enabled=pulse>0 && VisualQuality.Level>0 && VisualQuality.Flashes;
    castLight.intensity=pulse*2.3f;
    wave.gameObject.SetActive(age>=.2f && age<1.06f && a.hp>0);
    if(wave.gameObject.activeSelf){
       wave.position=new Vector3(a.castX,.115f,a.castZ);
       bloom.Draw(wave.position,a.profile.role,Clamp01((age-.2f)/.86f),8);
    }else bloom.Hide();
    wave.localScale=Vector3.one*Lerp(.32f,8,Clamp01((age-.2f)/.86f));
    sword.emitting=a.swing>.04f && a.motion!=5;
    sword.sharedMaterial=trails[a.pulse>0?1:a.motion==4?3:a.motion==2?2:0];
    sword.startWidth=a.pulse>0?.32f:a.motion==4?.24f:.12f;
    if(strikes!=a.strikes){strikes=a.strikes;flare.Emit(VisualQuality.Flashes?6:2);}
    if(a.form>lastForm||a.cd>lastCD)flare.Emit(VisualQuality.Flashes?45:8);
    lastForm=a.form;lastCD=a.cd;
 }
}
}
