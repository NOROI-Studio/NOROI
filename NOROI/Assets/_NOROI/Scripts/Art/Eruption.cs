using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
sealed class Eruption {
 static Mesh surface;
 static Material silk;
 static readonly int phase=Shader.PropertyToID("_Phase"),pigment=Shader.PropertyToID("_Tint");
 readonly MaterialPropertyBlock props=new();
 readonly MeshRenderer[] wave=new MeshRenderer[3];
 readonly Transform pivot;
 readonly ParticleSystem spray,shards;
 readonly Light flash;
 readonly Color[] palette;
 float elapsed=2,range;
 int spell;
 bool charging;
 internal static Mesh Surface(){
    if(surface)return surface;
    const int N=96,H=12;
    var v=new Vector3[(N+1)*(H+1)];var uv=new Vector2[v.Length];var tris=new int[N*H*6];
    for(int j=0;j<=H;j++)for(int i=0;i<=N;i++){
       int a=j*(N+1)+i;
       uv[a]=new Vector2(i/(float)N,j/(float)H);
       if(i==N||j==H)continue;
       int b=a+N+1,k=(j*N+i)*6;
       tris[k]=a;tris[k+1]=b;tris[k+2]=a+1;tris[k+3]=b;tris[k+4]=b+1;tris[k+5]=a+1;
    }
    surface=new Mesh{name="Seda em combustão",vertices=v,uv=uv,triangles=tris,bounds=new Bounds(Vector3.up*.6f,Vector3.one*3)};
    return surface;
 }
 public Eruption(Transform parent){
    pivot=Group("Ruptura do véu",parent);
    if(!silk)silk=SurfaceLibrary.Special("BlackSilk");
    palette=System.Array.ConvertAll(new[]{"FF172B","B549FF","FF0A45","FF8C24","BC0019","26CEFF","FFD782","9855FF","FF4505","FF174D","CC2445","9473FF","CC1E40"},Tint);
    for(int k=0;k<wave.Length;k++){
       var go=Group("Maré",pivot).gameObject;
       go.AddComponent<MeshFilter>().sharedMesh=Surface();
       var r=wave[k]=go.AddComponent<MeshRenderer>();
       r.sharedMaterial=silk;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
    }
    spray=Spirits.Sparks(pivot,"FFCA77",.56f,0,.102f,8.4f,false);
    shards=Spirits.Sparks(pivot,"72102A",.55f,0,.17f,6.2f,false);
    var render=shards.GetComponent<ParticleSystemRenderer>();render.sharedMaterial=Mat("231122");render.velocityScale=.062f;
    var main=shards.main;main.gravityModifier=1.45f;main.startLifetime=.88f;
    flash=Lamp(pivot,"FF3611",0,1.48f,0,7,0);flash.shadows=LightShadows.None;
    Clear();
 }
 public void Clear(){pivot.gameObject.SetActive(false);elapsed=2;charging=false;}
 void Layer(int k,float w,float h,float age,float twist,float strength){
    var r=wave[k];r.enabled=strength>.008f;
    if(!r.enabled)return;
    r.transform.localScale=new Vector3(w,h,w);
    props.SetColor(pigment,palette[spell]);
    props.SetVector(phase,new Vector4(age,k,twist,Clamp01(strength)));
    r.SetPropertyBlock(props);
 }
 public void Draw(Spirit e,bool hit,bool cry,float charge){
    if(e==null){if(pivot.gameObject.activeSelf)Clear();return;}
    bool warning=e.wind>0||e.fire>0;
    if(hit||cry||warning&&(e.mode!=10||elapsed>=.55f)){
       spell=cry?9:e.mode;range=cry?3.6f:Max(1,e.radius);
       pivot.position=new Vector3(cry?e.x:hit&&spell==10?e.strikeX:e.tx,.105f,cry?e.z:hit&&spell==10?e.strikeZ:e.tz);
       if(!pivot.gameObject.activeSelf)pivot.gameObject.SetActive(true);
       if(hit||cry){
          elapsed=0;charging=false;
          int count=VisualQuality.Level==0?26:72;
          spray.GetComponent<ParticleSystemRenderer>().sharedMaterial=Spirits.Fire(spell==5?"86ECFF":spell==7?"D8A3FF":"FFB447");
          spray.Emit(count);shards.Emit(count/2);
       }else if(elapsed>=.55f)charging=true;
    }
    flash.enabled=false;
    if(charging&&warning){
       float u=e.fire>0?1:Clamp01(charge);
       Layer(0,range,1,Time.time*.23f,0,.38f+.39f*u);
       Layer(1,range,.13f+.42f*u*u,Time.time*.41f,1,.6f*u);
       wave[2].enabled=false;
       return;
    }
    if(elapsed>=.85f){if(pivot.gameObject.activeSelf)Clear();return;}
    float t=elapsed/.85f;
    elapsed+=Time.deltaTime;
    float front=1-Pow(1-t,5),fade=1-SmoothStep(0,1,InverseLerp(.27f,1,t));
    float height=spell switch{10=>3.7f,11=>1.6f,5=>1.3f,7=>5.7f,8=>4.6f,9=>2.1f,0=>1.45f,_=>3.25f};
    float rise=Sin(PI*Pow(t,.59f));
    float scale=VisualQuality.Flashes?1:.6f;
    Layer(0,range*(.77f+.32f*front),1,t,0,fade);
    Layer(1,range*(.19f+.87f*front),.24f+rise*height*.66f,t,spell==5?0:1,fade*.86f*scale);
    Layer(2,range*(spell==9?.91f:.38f)*front+.08f,.14f+rise*height,t,-1.6f,VisualQuality.Level==0?0:fade*.76f*scale);
    flash.enabled=VisualQuality.Flashes&&VisualQuality.Level>0&&t<.55f;
    flash.color=palette[spell];flash.intensity=7*Exp(-t*7);
 }
}
}