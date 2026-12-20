using UnityEngine;
using static UnityEngine.Mathf;
using static Noroi.Shapes;
namespace Noroi {
public sealed partial class Figure {
    public void Limp(float lift,float flight,float time){
       hip.localRotation=R(12+flight*14,0,12);
       spine.localRotation=R(-26+Sin(time*4)*6-19*lift);
       chest.localRotation=R(20+22*flight,10,0);
       head.localRotation=R(37-66*lift,13,23);
       for(int j=0;j<2;j++){
          float s=j*2-1,q=Sin(time*5+s);
          upper[j].localRotation=R(18+26*lift+37*flight+q*15,0,s*(20+16*flight));
          elbow[j].localRotation=R(-28-q*14-22*flight,0,7*s);
          hand[j].localRotation=R(62,24*s);
          thigh[j].localRotation=R(-15-23*flight+q*18,0,s*11);
          knee[j].localRotation=R(37+24*flight+q*13);
          foot[j].localRotation=R(32);
       }
       Flow(time,lift);
    }
}
sealed class Pallbearer {
    readonly Transform pivot;
    readonly Figure body;
    readonly LineRenderer[] thread=new LineRenderer[4];
    readonly ParticleSystem dust;readonly Light lantern;
    float time,rest;
    bool inAir;
    public Pallbearer(Transform parent){
       pivot=Group("Cortejo",parent);
       body=new Figure(pivot,new Profile{role=2,hair=0,skin=1},resident:true);
       body.root.localPosition=Vector3.down*.94f;
       lantern=Lamp(pivot,"FFD4A5",.24f,.19f,1.03f,2.65f,2.6f);lantern.shadows=LightShadows.None;
       body.flame.gameObject.SetActive(false);body.light.enabled=false;
       foreach(var r in body.root.GetComponentsInChildren<SkinnedMeshRenderer>()){
          var m=r.sharedMaterials;
          for(int i=0;i<m.Length;i++)m[i]=Mat(i%3==0?"C7AD99":"786774",false,"cloth");
          r.sharedMaterials=m;
       }
       dust=Spirits.Sparks(parent,"C7514C",.65f,0,.085f,3.2f,false);
       for(int i=0;i<4;i++){
          thread[i]=Spirits.Line(parent,Spirits.Fire("E71B3A"),.018f,14);
          thread[i].useWorldSpace=true;
       }
       pivot.gameObject.SetActive(false);
    }
    public void Show(Spirit e){
       bool active=e!=null&&e.hp>0&&e.mode==12&&(e.wind>0||e.fire>0);
       bool flying=active&&e.fire>0;
       if(!active&&inAir&&e!=null&&e.hp>0&&e.mode==12){
          rest=.71f;pivot.position=new Vector3(e.tx,.24f,e.tz);
          pivot.rotation=Quaternion.Euler(88,44,0);
          dust.transform.position=pivot.position;dust.Emit(33);
       }
       inAir=flying;
       if(!active){
          rest=e==null?0:Max(0,rest-Time.deltaTime);
          if(rest>0)pivot.position+=Vector3.down*Time.deltaTime*.76f;
          if(pivot.gameObject.activeSelf&&rest==0)pivot.gameObject.SetActive(false);
          foreach(var line in thread)line.enabled=false;
          return;
       }
       time+=Time.deltaTime;rest=0;
       pivot.gameObject.SetActive(true);
       float lift=SmoothStep(0,1,1-e.wind/1.32f);
       float u=flying?Clamp01(1-e.fire/Max(.01f,e.flight)):0;
       var origin=new Vector3(flying?e.ox:e.x,0,flying?e.oz:e.z);
       var end=new Vector3(e.tx,.26f,e.tz);
       var dir=Vector3.ProjectOnPlane(end-origin,Vector3.up).normalized;
       if(dir.sqrMagnitude<.1f)dir=Vector3.forward;
       var start=origin+Vector3.up*3.21f+dir*.69f;
       float duration=e.flight;
       pivot.position=flying?Vector3.Lerp(start,end,u)+Vector3.up*(4.905f*duration*duration*u*(1-u)):
          Vector3.Lerp(origin+dir*1.27f+Vector3.up*.27f,start,lift);
       pivot.rotation=Quaternion.LookRotation(dir)*Quaternion.Euler(82-73*lift+u*270,0,81*lift+Sin(time*5)*6);
       lantern.transform.position=pivot.position+dir*.84f+Vector3.up*.52f;
       body.Limp(lift,Sin(u*PI),time);
       for(int j=0;j<4;j++){
          var l=thread[j];l.enabled=!flying;
          if(flying)continue;
          float s=j%2==0?-1:1;
          var source=origin+Vector3.up*(1.55f+.95f*lift)+Vector3.Cross(dir,Vector3.up)*s*.69f;
          var anchor=pivot.TransformPoint(new Vector3(s*.17f,j<2?.47f:-.36f,0));
          for(int k=0;k<14;k++)l.SetPosition(k,Vector3.Lerp(source,anchor,k/13f)-Vector3.up*(Sin(PI*k/13)*.16f*(1-lift)));
       }
    }
}
}