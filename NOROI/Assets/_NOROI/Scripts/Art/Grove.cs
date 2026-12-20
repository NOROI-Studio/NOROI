using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Noroi.Shapes;
namespace Noroi {
// Batches are split along the paths, so the frustum can reject entire clusters.
sealed class FieldMesh {
 readonly List<Vector3> verts=new();
 readonly List<Color32> colors=new();
 readonly List<Vector2> uv=new();
 readonly List<int> tris=new();
 public int Count=>verts.Count;
 public int Add(Vector3 p,float u,float v,Color c=default){
    verts.Add(p);colors.Add(c);uv.Add(new Vector2(u,v));return Count-1;
 }
 public void Tri(int a,int b,int c){tris.Add(a);tris.Add(b);tris.Add(c);}
 public void Quad(int a,int b,int c,int d){Tri(a,b,c);Tri(a,c,d);}
 public Transform Bake(Transform parent,string name,Material mat,bool shadow=true,bool collision=false){
    if(Count==0)return null;
    Mesh mesh=new Mesh{name=name,indexFormat=Count>65535?IndexFormat.UInt32:IndexFormat.UInt16};
    mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetColors(colors);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
    var obj=Group(name,parent).gameObject;obj.AddComponent<MeshFilter>().sharedMesh=mesh;
    var r=obj.AddComponent<MeshRenderer>();r.sharedMaterial=mat;
    if(!shadow)r.shadowCastingMode=ShadowCastingMode.Off;
    if(collision)obj.AddComponent<MeshCollider>().sharedMesh=mesh;
    verts.Clear();colors.Clear();uv.Clear();tris.Clear();
    return obj.transform;
 }
 public void Blade(Vector3 p,Vector3 dir,float width,float arch,Color color){
    Vector3 side=Vector3.Cross(Vector3.up,dir).normalized*width;
    Vector3 mid=p+dir*.54f+Vector3.up*arch;
    int n=Add(p,0,0,color);Add(mid-side,0,.56f,color);Add(mid+side,1,.56f,color);Add(p+dir,.5f,1,color);
    Tri(n,n+1,n+2);Tri(n+2,n+1,n+3);
 }
 public void Stem(Vector3 a,Vector3 b,float radius,float tip,int count=6){
    var q=Quaternion.FromToRotation(Vector3.up,(b-a).normalized);
    for(int j=0;j<=count;j++){
       float u=j/(float)count;var d=q*Grove.Rad(u*6.283185f);
       int n=Add(a+d*radius,u,0);Add(b+d*tip,u,1);
       if(j>0)Quad(n-2,n-1,n+1,n);
    }
 }
}
public sealed class Grove {
 readonly Transform root;
 public readonly Material wind=SurfaceLibrary.Special("WindLeaf");
 readonly FieldMesh plants=new(),bark=new(),extra=new();
 readonly List<Transform> premium=new();
 readonly Color fir=Leaf("233937"),cedar=Leaf("30504A"),young=Leaf("4A6754"),sage=Leaf("80966C"),sea=Leaf("476D65");
 static Color Leaf(string hex,float emission=0){var c=Tint(hex);c.a=emission;return c;}
 public static Vector3 Rad(float a)=>new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
 static float R(float min,float max)=>Random.Range(min,max);
 static Vector3 Up(float h)=>Vector3.up*h;
 public Grove(Transform parent){
    root=Group("Jardins do vale",parent);
    Random.InitState(57105);
    Mountains();
    for(int side=-1;side<=1;side+=2){
       for(int zone=0;zone<6;zone++){
          float z=zone*10-10;
          for(int j=0;j<7;j++)Pine(new Vector3(R(24,30)*side,0,z+R(0,10)),R(8,18));
          if(zone==0||zone>=4)Pine(new Vector3(side*R(8.6f,13),0,z+R(0,9)),R(8,13));
          if(zone is 0 or 1 or 3 or 4){
             Vector3 p=new Vector3(side*R(5.1f,6.5f),0,zone==0?-3:zone==1?5:zone==3?22:31);
             for(int j=0;j<7;j++)Bamboo(p+Rad(j*2.4f)*R(.22f,1.2f),R(3,8));
          }
          for(int j=0;j<75;j++){
             var p=new Vector3(R(2.55f,6.25f)*side,.015f,z+R(0,10));
             if(p.z>32)continue;
             for(int k=0;k<14;k++){
                var d=Rad(k*2.4f+R(0,.8f));
                (k<7?plants:extra).Blade(p+d*R(0,.28f),d*R(.05f,.22f)+Up(R(.1f,.56f)),R(.012f,.032f),.07f,Color.Lerp(fir,sage,R(0,1)));
             }
             if(j%8==0)Fern(p);
             if(j%5==0)Flower(p,j%4==0);
          }
          Flush();
       }
    }
    for(int s=-1;s<=1;s+=2){
       for(int i=0;i<14;i++)Pine(new Vector3(s*R(14,27),0,R(52,68)),R(8,16));
       for(int i=0;i<48;i++){
          float z=R(0,54), x=R(17,25);
          if(i%3==0)Bamboo(new Vector3(s*x,0,z),R(3,7));
          Flower(new Vector3(s*x,.03f,z),i%2==0);
       }
       Flush();
    }
    // Small, independently culled banks of grass on both sides of the ridge trail.
    for(int s=-1;s<=1;s+=2){
       for(int band=0;band<3;band++){
          for(int j=0;j<112;j++){
             var p=new Vector3(s*R(2.1f,14),.013f,46+band*7+R(0,7));
             for(int k=0;k<11;k++){
                var d=Rad(2.4f*k+R(0,.42f));
                plants.Blade(p+d*R(.04f,.44f),d*R(.1f,.38f)+Up(R(.13f,.62f)),R(.016f,.045f),.09f,Color.Lerp(cedar,sage,R(0,1)));
             }
             if(j%9==0)Fern(p);
             if(j%4==0)Flower(p,j%8==0);
          }
          Flush();
       }
       for(int i=0;i<4;i++)for(int k=0;k<5;k++)
          Bamboo(new Vector3(s*R(6,9),0,49+i*5+R(-.6f,.6f)),R(3,7));
       Flush();
    }
    for(int i=0;i<21;i++)Pine(new Vector3(R(-30,30),0,R(68,73)),R(7,15));Flush();
 }
 void Flush(){
    bark.Bake(root,"Cedro",Mat("584237",false,"wood"));
    plants.Bake(root,"Folhagem",wind,false);
    var t=extra.Bake(root,"Brotos",wind,false);if(t)premium.Add(t);
 }
 public void Tick(float peace){
    wind.SetFloat("_Peace",peace);
    foreach(var p in premium)if(p.gameObject.activeSelf!=(VisualQuality.Level>0))p.gameObject.SetActive(VisualQuality.Level>0);
 }
 void Mountains(){
    for(int k=0;k<3;k++){
       float r=80+10*k;
       for(int i=0;i<=640;i++){
          float t=i*Mathf.PI/320;
          var dir=Rad(t);
          float h=5+4*k+15*(Mathf.PerlinNoise(dir.x*4+7,dir.z*4+11*k)-.42f)+R(-.46f,.46f);
          int n=plants.Add(dir*r-Up(4),0,0,Leaf("293E57"));plants.Add(dir*r+Up(h),0,0,Leaf("3A4A6B"));
          if(i>0)plants.Quad(n-2,n-1,n+1,n);
       }
    }
    Flush();
 }
 void Pine(Vector3 p,float h){
    var lean=Rad(R(0,6))*R(0,1.4f);bark.Stem(p-Up(.12f),p+lean+Up(h),h*.023f,.024f);
    int rings=VisualQuality.Level==0?12:VisualQuality.Level==1?19:30;
    for(int j=0;j<rings;j++){
       float f=.21f+.77f*j/rings;
       Vector3 a=p+(lean+Up(h))*f,axis=Rad(j*2.4f);
       float len=h*(1.11f-f)*R(.21f,.46f);
       var b=a+axis*len-Up(len*.15f);
       if(j%4==0)bark.Stem(a,b,.083f,.018f,4);
       Color c=Color.Lerp(fir,cedar,R(.05f,1));
       for(int l=-2;l<=2;l+=(VisualQuality.Level==0?2:1)){
          var d=Quaternion.Euler(0,15*l,0)*axis;
          plants.Blade(a,d*(len*R(.75f,1.24f))-Up(.45f),(VisualQuality.Level==0?.47f:.28f)*len,.16f,c);
          for(int m=0;m<(VisualQuality.Level==0?0:VisualQuality.Level<2?1:2);m++)plants.Blade(b-axis*(m*len*.28f),d*.5f-Up(R(.36f,.86f)),.21f,.08f,c);
       }
    }
 }
 void Bamboo(Vector3 p,float h){
    Vector3 d=Up(h)+Rad(R(0,6))*R(.6f,2.2f);
    bark.Stem(p,p+d,.064f,.021f);
    for(int j=2;j<12;j++){
       var a=p+d*(j/12f);var dir=Rad(j*2.4f+R(-1,1));
       var b=a+dir*R(.35f,1.2f)+Up(.32f);
       bark.Stem(a,b,.016f,.004f,4);
       for(int i=0;i<11;i++)plants.Blade(Vector3.Lerp(a,b,R(.4f,1)),Rad(i*2.4f)*R(.15f,.57f)-Up(R(.04f,.43f)),.041f,.12f,i%2==0?sea:young);
    }
 }
 void Fern(Vector3 p){
    for(int i=0;i<7;i++){
       var d=Rad(2.4f*i);var axis=Vector3.Cross(d,Vector3.up);float len=R(.28f,.61f);
       for(int j=0;j<8;j++){
          float u=j/8f;
          var a=p+d*len*u+Up(Mathf.Sin(2.5f*u)*.28f);
          foreach(int s in new[]{-1,1})plants.Blade(a,(axis*s+d*.6f)*(.12f-.08f*u),.023f,.025f,young);
       }
    }
 }
 void Flower(Vector3 p,bool bright){
    var end=p+Up(R(.35f,.73f));
    bark.Stem(p,end,.009f,.006f,4);
    for(int j=0;j<12;j++){
       var d=Rad(j*2.4f);
       plants.Blade(end,d*(.12f-j*.004f)+Up(j*.009f),.034f,-.035f,bright?Leaf("46D4E3",.78f):Leaf("352239",.045f));
       plants.Blade(end,d*.057f+Up(.098f),.005f,.025f,Leaf(bright?"D7FFFF":"DB7648",.69f));
    }
 }
}
}
