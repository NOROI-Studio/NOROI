using UnityEngine;
using static Noroi.Shapes;
namespace Noroi {
public sealed class Figure {
 public Transform root,arm,leg,other,skirt,ring,flame,head;
 public Light light;

 public Figure(Transform parent,Profile p,bool monster=false){

    root=Group(monster?"Sem rosto":p.name,parent);
    string cloth=monster?"75233A":new[]{"294669","652837","493567"}[p.role];
    string skin=monster?Paper:p.skin==0?"E6B793":"9A6453";
    string hair=monster||p.dye==0?Ink:"BCCAD5";
    root.localScale=new Vector3(.9f+p.body*.1f,.9f+p.height*.1f,1);
    skirt=Group("Quimono",root);
    Part(skirt,cloth,0,.99f,0,.55f,.73f,.36f);
    Part(skirt,cloth,0,.56f,0,.65f,.53f,.44f);
    Part(skirt,Gold,0,.89f,0,.61f,.15f,.43f);
    foreach(int s in new[]{-1,1}){
       Part(skirt,Paper,.11f*s,1.17f,.19f,.065f,.44f,.035f).Rotate(0,0,-s*32);
       var sleeve=Group("Manga",skirt,s*.36f,1.31f,0);
       Part(sleeve,cloth,0,-.25f,0,.24f,.6f,.4f);
       Orb(sleeve,skin,0,-.57f,0,.16f);
       if(s>0)arm=sleeve;
    }
    head=Orb(skirt,skin,0,1.54f,0,p.face==0?.45f:.5f);
    Part(skirt,hair,0,1.72f,-.04f,.51f,.26f,.5f,false,PrimitiveType.Sphere);
    Part(skirt,hair,0,1.4f,-.18f,.46f,monster?1.4f:p.hair==0?.46f:.84f,.21f);
    if(!monster){
       if(p.hair==0)Orb(skirt,hair,0,1.87f,-.08f,.22f);
       foreach(int s in new[]{-1,1})Part(skirt,Ink,.085f*s,1.55f,.209f,.075f,.028f,.055f);
       flame=Orb(root,Ice,-.57f,1.3f,.1f,.17f,true);light=Lamp(root,Ice,-.4f,1.55f,0,6,5);
    }else{
       for(int j=0;j<8;j++)Part(skirt,Red,j*.11f-.38f,.55f,-.54f,.015f,.015f,2.1f,false,PrimitiveType.Cube,true).Rotate(25,j*8-30,0);
    }
    Part(arm,monster?Paper:Ice,0,-.58f,.53f,.048f,.048f,monster?2:1.28f,false,PrimitiveType.Cube,true);
    leg=Part(root,Ink,-.15f,.23f,0,.2f,.49f,.26f);other=Part(root,Ink,.15f,.23f,0,.2f,.49f,.26f);
 }
 public void Pose(Actor a,World w){
    root.position=new Vector3(a.x,a.y,a.z);
    root.rotation=Quaternion.Slerp(root.rotation,Quaternion.Euler(a.hp<=0?85:0,a.yaw,0),Time.deltaTime*15);
    float step=a.moving?Mathf.Sin(Time.time*(a.running?16:10)):0;
    leg.localRotation=Quaternion.Euler(step*42,0,0);other.localRotation=Quaternion.Euler(-step*42,0,0);
    skirt.localPosition=Vector3.up*(.018f*Mathf.Sin(Time.time*3)+Mathf.Abs(step)*.05f);
    arm.localRotation=Quaternion.Euler(a.swing>0?-90*Mathf.Sin(a.swing*8):a.guard>0?-62:-step*26,a.swing*200,0);
    flame.localPosition=new Vector3(-.57f,1.3f+.1f*Mathf.Sin(Time.time*4),.2f);
    light.range=Kurohana.Flame(w,a);light.color=Tint(a.flash>0?Red:a.form>0?Gold:Ice);
    light.intensity=a.hp<=0?0:light.range*(.95f+Mathf.Sin(Time.time*9)*.09f);
    flame.localScale=Vector3.one*(a.form>0?.34f:.17f);
 }
}
}
