using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
sealed class Invocation {
 readonly Transform root;
 readonly LineRenderer[] lashes=new LineRenderer[6];
 readonly ParticleSystem[] pops=new ParticleSystem[3];
 readonly MeshRenderer tide;
 readonly MaterialPropertyBlock props=new();
 static Material lacquer;
 readonly int kind;
 int count;
 float elapsed=2;
 public Invocation(Transform owner,int role,string hue){
    kind=role;
    root=Group("Selo do portador",owner);
    if(!lacquer)lacquer=SurfaceLibrary.Special("BlackSilk");
    var shell=Group("Coroa",root).gameObject;
    shell.AddComponent<MeshFilter>().sharedMesh=Eruption.Surface();
    tide=shell.AddComponent<MeshRenderer>();tide.sharedMaterial=lacquer;
    tide.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;tide.receiveShadows=false;
    props.SetColor("_Tint",Tint(hue));
    for(int k=0;k<3;k++){
       pops[k]=Spirits.Sparks(root,hue,.34f,0,.093f,4.5f,false);
       for(int j=0;j<2;j++){
          var beam=lashes[2*k+j]=Spirits.Line(root,Spirits.Fire(j==0?hue:"FFE7AB"),.053f,23);
          beam.widthCurve=new AnimationCurve(new Keyframe(0,0),new Keyframe(.24f,.93f),new Keyframe(.75f,.55f),new Keyframe(1,0));
       }
    }
    root.gameObject.SetActive(false);
 }
 public void Draw(Actor a){
    if(count!=a.invocations){
       count=a.invocations;elapsed=0;
       root.gameObject.SetActive(true);
       root.SetPositionAndRotation(new Vector3(a.castX,.14f,a.castZ),Quaternion.identity);
       for(int k=0;k<3;k++){
          bool struck=(a.castMask&(1<<k))!=0;
          lashes[k*2].enabled=lashes[k*2+1].enabled=struck;
          if(!struck)continue;
          pops[k].transform.position=new Vector3(a.castTargets[k*2],k==0?1.53f:1.07f,a.castTargets[k*2+1]);
          pops[k].Emit(VisualQuality.Flashes?39:9);
       }
    }
    if(elapsed>=1.08f||a.hp<=0){
       if(root.gameObject.activeSelf)root.gameObject.SetActive(false);
       return;
    }
    root.SetPositionAndRotation(new Vector3(a.castX,.14f,a.castZ),Quaternion.identity);
    float u=Clamp01(elapsed/.88f),r=1-Pow(1-u,3),h=Sin(PI*u);
    float height=kind==0?.48f:kind==1?1.65f:2.2f;
    tide.transform.localScale=new Vector3(.47f+7.53f*r,.08f+h*height,.47f+7.53f*r);
    props.SetVector("_Phase",new Vector4(u,1,kind==2?-2:1,h*(VisualQuality.Flashes?.49f:.18f)));
    tide.SetPropertyBlock(props);
    for(int j=0;j<6;j++){
       var beam=lashes[j];if(!beam.enabled)continue;
       if(u>.72f){beam.enabled=false;continue;}
       var end=pops[j/2].transform.localPosition;
       var fwd=(end-Vector3.up).normalized;var side=Vector3.Cross(Vector3.up,fwd);
       beam.widthMultiplier=(j%2==0?.137f:.059f)*(1-u/.72f)*(VisualQuality.Flashes?1:.55f);
       for(int k=0;k<23;k++){
          float v=k/22f,p=Sin(v*PI),theta=v*PI*3+u*11+j*PI;
          Vector3 point=Vector3.Lerp(Vector3.up,end,v);
          if(kind==0)point+=p*(Vector3.up*(1+u)+side*Cos(theta)*.68f);
          if(kind==1)point+=p*(side*Sin(theta*.5f)*.76f+Vector3.up*(j%2==1?1:-1)*.53f);
          if(kind==2)point+=p*.84f*(Vector3.up*Sin(theta)+side*Cos(theta));
          beam.SetPosition(k,point);
       }
    }
    elapsed+=Time.deltaTime;
 }
}
}