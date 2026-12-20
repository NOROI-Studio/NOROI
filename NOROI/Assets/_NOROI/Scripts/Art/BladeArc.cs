using UnityEngine;
using static UnityEngine.Mathf;
namespace Noroi {
// Reuse the same triangle strip for every attack. The inner edge follows the hand.
sealed class BladeArc {
 readonly Transform pivot;
 readonly Mesh ribbon;
 const int Segments=32;
 readonly Vector3[] points=new Vector3[2*(Segments+1)];
 readonly ParticleSystem sparks;
 readonly Renderer surface;
 readonly Material gold=Spirits.Fire("FFD579",0,.67f),ice=Spirits.Fire("89E4FF",0,.54f),heat=Spirits.Fire("FF6C48",0,.61f);
 int last;
 public BladeArc(Transform actor){
    pivot=Shapes.Group("Corte lunar",actor);
    ribbon=new Mesh{name="Arco de aço"};ribbon.MarkDynamic();
    pivot.gameObject.AddComponent<MeshFilter>().sharedMesh=ribbon;
    surface=pivot.gameObject.AddComponent<MeshRenderer>();
    surface.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    var uv=new Vector2[points.Length];var triangles=new int[Segments*12];
    for(int i=0;i<=Segments;i++){
       int j=2*i;uv[j]=new Vector2(i/(float)Segments,0);uv[j+1]=uv[j]+Vector2.up;
       if(i==Segments)break;
       int n=12*i;
       int[] quad={j,j+1,j+2,j+1,j+3,j+2};
       for(int k=0;k<6;k++){triangles[n+k]=quad[k];triangles[n+11-k]=quad[k];}
    }
    ribbon.vertices=points;ribbon.uv=uv;ribbon.triangles=triangles;
    ribbon.bounds=new Bounds(Vector3.up,Vector3.one*9);
    sparks=Spirits.Sparks(actor,"FFDB96",.24f,0,.045f,3.5f,false);
    sparks.transform.localPosition=new Vector3(0,1,1.6f);
    actor.gameObject.AddComponent<ArcLifetime>().owned=ribbon;
 }
 public void Draw(Actor a){
    if(last!=a.hits){last=a.hits;sparks.Emit(VisualQuality.Flashes?18:4);}
    float age=a.Duration-a.swing;
    float u=InverseLerp(a.Windup-.095f,a.Windup+.17f,age);
    bool active=a.swing>0 && a.motion!=5 && u>0 && u<1 && a.hp>0;
    if(surface.enabled!=active)surface.enabled=active;
    if(!active)return;
    surface.sharedMaterial=a.pulse>0||a.motion==3?gold:a.motion==4?heat:ice;
    float strength=Sin(u*PI)*(VisualQuality.Flashes?1:.52f);
    pivot.localRotation=Quaternion.Euler(0,0,a.motion==4?78:a.motion==3?35:-14);
    pivot.localPosition=Vector3.up*(a.motion==4?1.22f:1);
    for(int i=0;i<=Segments;i++){
       float v=i/(float)Segments;
       float angle=Lerp(-1.46f,1.46f,Clamp01(u*1.4f-(1-v)*.58f));
       float r=a.motion==2?1.9f+strength*.51f:a.motion==4?2.21f:1.86f;
       if(a.motion==2)angle*=.27f;
       var radial=new Vector3(Sin(angle)*(a.motion==3?-1:1),0,Cos(angle));
       points[2*i]=radial*r;
       points[2*i+1]=radial*(r-strength*(a.motion>=3?.33f:.19f)*Sin(v*PI));
    }
    ribbon.vertices=points;
 }
}
}