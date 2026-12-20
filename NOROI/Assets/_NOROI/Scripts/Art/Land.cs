using UnityEngine;
using static Noroi.Shapes;
using static UnityEngine.Mathf;
namespace Noroi {
sealed class Land {
 readonly FieldMesh[] pieces={new(),new(),new(),new(),new(),new()};
 static float R(float lo,float hi)=>Random.Range(lo,hi);
 static float Height(float x,float z){
    float slope=SmoothStep(0,1,InverseLerp(2.5f,5.5f,Abs(x)))*(1-SmoothStep(0,1,InverseLerp(5.5f,7,Abs(x))));
    return -.038f+slope*(.42f*PerlinNoise(x*.83f+23,z*.49f)-.14f);
 }
 public Land(Transform root){
    var t=Group("Estrada das oferendas",root);
    var land=new FieldMesh();
    for(int i=0;i<13;i++){
       for(int j=0;j<11;j++){
          for(int r=0;r<=16;r++)for(int s=0;s<=10;s++){
             float x=-32.5f+i*5+s*.5f,z=-14+j*8+r*.5f;
             int n=land.Add(new Vector3(x,Height(x,z),z),x*.28f,z*.28f);
             if(s>0&&r>0)land.Quad(n-12,n-1,n,n-11);
          }
          if(j%3==2||j==10)land.Bake(t,"Barro",Mat("6E6052",false,"soil"),false,true);
       }
    }
    for(int j=-10;j<=66;j++){
       float delta=Sin(j*.36f)*.47f+Sin(j*.83f)*.18f;
       float u=j>32?1.32f:1;
       for(int i=-1;i<=1;i++){
          var x=delta+.91f*i*u+R(-.12f,.12f);float z=j+R(-.13f,.13f);
          if(Random.value>.11f)Pebble(Random.Range(0,3),x,z,R(.48f,.72f)*u,R(.46f,.75f),R(.045f,.095f),8);
          else Pebble(4,x,z,.79f,.63f,.018f,15);
       }
       for(int i=0;i<46;i++){
          float x=R(1.3f,5.6f)*(i%2==0?1:-1)+delta;float radius=i<3?R(.19f,.51f):R(.02f,.125f);
          float z=j+R(-.49f,.49f);
          int type=i<3?3:i%6==0?5:Random.Range(0,3);
          Pebble(type,x,z,radius,radius*.72f,type>=3?.018f:radius*.59f,6);
       }
    }
    for(int j=0;j<64;j++){
       var v=Grove.Rad(j*.098175f)*8.6f;Pebble(1,v.x,v.z+41,.62f,.68f,R(.14f,.36f),7);
    }
    // Two side trails loop around the houses and meet at the northern shrine.
    foreach(int side in new[]{-1,1}){
       Vector2[] route={new(0,-4),new(20,2),new(22,12),new(21,39),new(13,51),new(0,63)};
       for(int k=1;k<route.Length;k++){
          var start=route[k-1];var end=route[k];float dist=Vector2.Distance(start,end);
          for(float u=0;u<dist;u+=.84f){
             var pos=Vector2.Lerp(start,end,u/dist);
             Pebble(1,side*pos.x+R(-.18f,.18f),pos.y,.75f,.62f,.065f,9);
             Pebble(3,side*pos.x+R(-1.35f,1.35f),pos.y+.3f,.33f,.36f,.054f,7);
          }
       }
    }
    for(int i=0;i<100;i++){
       var x=(i%2==0?-1:1)*R(3.4f,15);
       var z=R(49,69);float radius=R(.26f,1.16f);
       Pebble(i%3==0?3:1,x,z,radius,.82f*radius,R(.21f,.8f)*radius,8);
    }
    string[] colors={"857F78","615F5B","646568","495534","506476","A75128"};
    for(int i=0;i<pieces.Length;i++)pieces[i].Bake(t,"Sedimentos",Mat(colors[i],false,i<3?"stone":i==3?"moss":i==4?"wet":"wood"),false);
    foreach(int s in new[]{-1,1}){
       Fence(t,s*28,30,1,84);Fence(t,0,30+s*40,58,1);
    }
 }
 static void Fence(Transform p,float x,float z,float w,float d){
    Group("Limite",p,x,1,z).gameObject.AddComponent<BoxCollider>().size=new Vector3(w,6,d);
 }
 void Pebble(int type,float x,float z,float w,float d,float h,int n){
    var m=pieces[type];float k=R(0,6.28f);float y=Height(x,z);
    int center=m.Add(new Vector3(x,y+h,z),x,z);
    for(int i=0;i<=n;i++){
       float a=k+6.283185f*(i%n)/n;
       float dx=Cos(a)*w*(i%n==0?.89f:R(.73f,1.04f)),dz=Sin(a)*d*(i%n==0?.89f:R(.74f,1.04f));
       float b=Height(x+dx,z+dz);
       int top=m.Add(new Vector3(x+dx,b+h*.77f,z+dz),x+dx,z+dz);
       m.Add(new Vector3(x+dx*1.11f,b-.06f,z+dz*1.11f),x+dx,z+dz+.08f);
       if(i>0){m.Tri(center,top,top-2);m.Quad(top-2,top,top+1,top-1);}
    }
 }
}
}
