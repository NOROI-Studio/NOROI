using UnityEngine;
using static Noroi.Shapes;
using static UnityEngine.Mathf;
namespace Noroi {
sealed class Pyre {
 readonly Pallbearer procession;
 readonly Transform globe,prison,wrath,healing;
 readonly ParticleSystem embers;
 readonly LineRenderer[] lashes=new LineRenderer[7];
 readonly Light glow;
 readonly LineRenderer[] cords=new LineRenderer[6];
 public Pyre(Transform group,Transform root){
    procession=new Pallbearer(group);
    globe=Group("Sol de cinzas",group);
    Orb(globe,"FF7B16",0,0,0,.54f,true);
    for(int i=0;i<lashes.Length;i++){
       var l=lashes[i]=Spirits.Line(globe,i%2==0?Mat("420E1A"):Spirits.Fire("FF5210"),.15f,19);
       l.widthCurve=AnimationCurve.EaseInOut(0,1,1,0);
    }
    for(int k=0;k<3;k++){
       var band=Spirits.Orbit(globe,.255f+k*.033f,k==0?"FFDD44":"FF4112");
       band.localRotation=Quaternion.Euler(k*59,k*27,k*8);
    }
    embers=Spirits.Sparks(globe,"FF7B1F",.23f,68,.083f,1.15f);
    glow=Lamp(globe,"FF4F13",0,0,0,3.5f,3);
    glow.shadows=LightShadows.None;
    prison=Group("Casulo de Fusuma",group,0,0,World.CentreZ);
    Spirits.Orbit(prison,2.19f,"CE3649").localPosition=Vector3.up*.12f;
    for(int k=0;k<6;k++){
       var a=Grove.Rad(k*PI/3)*2.06f;
       Part(prison,"45282F",a.x,.53f,a.z,.105f,1.18f,.105f,false,PrimitiveType.Cylinder);
       Orb(prison,"FFAA53",a.x,1.14f,a.z,.115f,true);
       cords[k]=Spirits.Line(prison,Spirits.Fire(k%2==0?"E12847":"FFA25F"),.024f,68);
    }
    healing=Spirits.Orbit(root,.62f,"68FACC");
    Spirits.Sparks(healing,"72FFBC",.42f,23,.047f,.55f);
    wrath=Group("Fúria",root,0,1.21f,0);
    Spirits.Sparks(wrath,"FC3628",.53f,25,.049f,.44f);
    for(int j=0;j<2;j++){
       var l=Spirits.Line(wrath,Spirits.Fire("FF4921"),.029f,48);
       for(int k=0;k<48;k++){
          float u=k/47f;l.SetPosition(k,Grove.Rad(PI*j+u*8)*(.42f+.27f*u)+Vector3.up*(u*1.4f-.76f));
       }
    }
 }
 public void Show(Spirit e,bool bound){
    procession.Show(e);
    prison.gameObject.SetActive(bound);
    bool fire=e!=null&&e.hp>0&&e.mode==8&&(e.wind>0||e.fire>0);
    globe.gameObject.SetActive(fire);
    healing.gameObject.SetActive(e!=null&&e.regenerating>0);
    wrath.gameObject.SetActive(e!=null&&e.fury>0);
    float t=Time.time;
    if(fire){
       float u=e.fire>0?Clamp01(1-e.fire/e.flight):0;
       Vector3 from=e.fire>0?new Vector3(e.ox,2.28f,e.oz):new Vector3(e.x,2.28f,e.z);
       globe.position=Vector3.Lerp(from,new Vector3(e.tx,.32f,e.tz),u)+Vector3.up*Sin(PI*u)*.86f;
       globe.localScale=Vector3.one*(e.wind>0?1-e.wind:1+.1f*Sin(t*23));
       var aim=new Vector3(e.tx,.32f,e.tz)-from;
       globe.rotation=Quaternion.LookRotation(aim);
       for(int i=0;i<lashes.Length;i++)for(int j=0;j<19;j++){
          float f=j/18f,a=i*2*PI/7+f*4+t*8;
          float r=(.23f+.16f*Sin(PI*f))*(1-.56f*f);
          lashes[i].SetPosition(j,new Vector3(Cos(a)*r,Sin(a)*r,.12f-f*(e.fire>0?1.67f:.52f)));
       }
       glow.enabled=VisualQuality.Level>0&&VisualQuality.Flashes;
    }
    if(healing.gameObject.activeSelf){healing.localPosition=Vector3.up*(.6f+Sin(t*5)*.53f);healing.Rotate(0,140*Time.deltaTime,0);}
    if(wrath.gameObject.activeSelf)wrath.Rotate(0,230*Time.deltaTime,0);
    if(!bound)return;
    for(int j=0;j<6;j++)for(int k=0;k<68;k++){
       float u=k/67f,coil=Clamp01((u-.35f)/.65f);
       float h=Lerp(1.09f,.56f+.1f*j,Clamp01(u/.35f))+coil*.59f+.027f*Sin(u*14+t*4+j);
       cords[j].SetPosition(k,Grove.Rad(j*PI/3+coil*PI*3)*Lerp(2.06f,.46f,Clamp01(u/.35f))+Vector3.up*h);
    }
 }
}
}