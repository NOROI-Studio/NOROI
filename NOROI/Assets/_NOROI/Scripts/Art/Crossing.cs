using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
sealed class Crossing {
 readonly Transform garden;
 readonly Figure mother,child;
 readonly Transform spirits;
 readonly ParticleSystem dust;
 readonly Vector3 center=new Vector3(0,0,41);
 readonly Material soul=Spirits.Fire("72DEFA",0,.18f);
 bool joined;
 public Crossing(Transform parent){
    garden=Group("O caminho das garças",parent);
    mother=new Figure(garden,new Profile{role=1,hair=1},resident:true,family:true);
    child=new Figure(garden,new Profile{role=0,hair=0},resident:true,family:true);
    child.head.localScale=Vector3.one*1.16f;
    mother.light.enabled=child.light.enabled=false;
    spirits=Group("Luzes do rio",garden,0,0,41);
    dust=Spirits.Sparks(spirits,"FFDB89",1.35f,30,.039f,.36f);
    var rim=Lamp(spirits,"94D5FF",.73f,2.1f,-.96f,3,1.36f);rim.shadows=LightShadows.None;
    var sun=Lamp(spirits,"FFCD9A",-1,2,2,5,1.84f);sun.shadows=LightShadows.None;
    for(int j=0;j<3;j++){
       var r=Spirits.Orbit(spirits,1.25f+j*.36f,"F8D29A");
       r.localPosition=Vector3.up*(.12f+.045f*j);
    }
 }
 void Spirit(Figure f){
    foreach(var r in f.root.GetComponentsInChildren<SkinnedMeshRenderer>(true)){
       var m=r.sharedMaterials;for(int i=0;i<m.Length;i++)m[i]=soul;
       r.sharedMaterials=m;
    }
 }
 public void Draw(float age){
    garden.gameObject.SetActive(age>2.1f&&age<15);
    if(!garden.gameObject.activeSelf)return;
    float u=SmoothStep(0,1,InverseLerp(2.1f,3.2f,age));
    float meet=SmoothStep(0,1,InverseLerp(5,8.3f,age));
    float away=SmoothStep(0,1,InverseLerp(10,14.8f,age));
    float scale=1-SmoothStep(0,1,InverseLerp(13,14.85f,age));
    if(age>9.55f&&!joined){joined=true;Spirit(mother);Spirit(child);dust.Emit(64);}
    mother.root.localScale=new Vector3(.91f,1,.95f)*Max(.001f,u*scale);
    child.root.localScale=Vector3.one*Max(.001f,.63f*SmoothStep(0,1,InverseLerp(4.8f,5.8f,age))*scale);
    Vector3 rise=new Vector3(0,away*2.7f,-away*4);
    mother.root.position=center+rise+Vector3.left*.29f*meet;
    child.root.position=center+rise+new Vector3(Lerp(1.65f,.29f,meet),.03f*Sin(age*6),.09f);
    mother.root.rotation=Quaternion.Euler(0,-18+meet*84+away*101,0);
    child.root.rotation=Quaternion.Euler(0,-72-away*97,0);
    mother.Reunion(age,false,meet*(1-away));child.Reunion(age,true,meet*(1-away));
    spirits.localRotation=Quaternion.Euler(0,age*21,0);
 }
}
}